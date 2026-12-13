using Dapper;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Arenas;
using MudSharp.Body;
using MudSharp.Body.Needs;
using MudSharp.Celestial;
using MudSharp.Character.Name;
using MudSharp.Climate;
using MudSharp.Climate.Analysis;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Property;
using MudSharp.Editor;
using MudSharp.Effects.Concrete;
using MudSharp.Email;
using MudSharp.Form.Characteristics;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg.Functions;
using MudSharp.Documentation.Export;
using MudSharp.FutureProg.Functions.OpenAI;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Logging;
using MudSharp.Models;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.AI.Groups.GroupTypes;
using MudSharp.NPC.Templates;
using MudSharp.OpenAI;
using MudSharp.PerceptionEngine.Handlers;
using MudSharp.RPG.Dreams;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Crafts;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Numerics;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

namespace MudSharp.Commands.Modules;

/// <summary>
///     Implementor Module is for commands designed to be executed either by the implementor only or used primarily in
///     testing
/// </summary>
public partial class ImplementorModule : Module<ICharacter>
{
    private ImplementorModule()
        : base("Implementor")
    {
        IsNecessary = true;
    }

    public static ImplementorModule Instance { get; } = new();

    [PlayerCommand("CommandLevels", "commandlevels")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("commandlevels", @"The #3commandlevels#0 founder command lists registered commands grouped by their required permission level. With no argument it starts at the lowest permission level; supply a permission level to limit the report.

The syntax is:

	#3commandlevels [<permission level>]#0", AutoHelp.HelpArg)]
    protected static void CommandLevels(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        PermissionLevel minimum = PermissionLevel.Any;
        if (!ss.IsFinished)
        {
            if (!ss.SafeRemainingArgument.TryParseEnum(out minimum))
            {
                actor.OutputHandler.Send(
                    $"The valid permission levels are {Enum.GetValues<PermissionLevel>().OrderBy(x => x).Select(x => x.DescribeEnum().ColourName()).ListToString()}.");
                return;
            }
        }

        StringBuilder sb = new();
        sb.AppendLine($"Commands for permission level {minimum.DescribeEnum().ColourName()} and up:");
        foreach (IGrouping<PermissionLevel, IExecutable<ICharacter>> group in actor.CommandTree.Commands.TCommands.Values
                                   .Where(x => x.PermissionRequired >= minimum).GroupBy(x => x.PermissionRequired)
                                   .OrderBy(x => x.Key))
        {
            sb.AppendLine($"\n{group.Key.DescribeEnum().ColourName()}\n");
            sb.AppendLineColumns((uint)actor.LineFormatLength, (uint)actor.LineFormatLength / 30,
                group.Select(x => x.Name).Distinct().OrderBy(x => x).ToArray());
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("CurrencyTest", "currencytest")]
    [CommandPermission(PermissionLevel.HighAdmin)]
    [HelpInfo("currencytest", @"The #3currencytest#0 diagnostic command shows how a numeric base-currency value is described in every configured currency and description pattern. The #3convert#0 form instead parses a currency amount using your current currency.

The syntax is:

	#3currencytest <base amount>#0
	#3currencytest convert <currency amount>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void CurrencyTest(ICharacter actor, string input)
    {
        if (string.IsNullOrEmpty(input.RemoveFirstWord()))
        {
            actor.OutputHandler.Send("Enter a number to convert.");
            return;
        }

        StringStack ss = new(input.RemoveFirstWord());
        if (ss.Peek().ToLowerInvariant() == "convert")
        {
            ss.PopSpeech();
            decimal amount = actor.Currency.GetBaseCurrency(ss.SafeRemainingArgument, out bool success);
            if (success)
            {
                actor.Send("Equates to {0} base units, and described as follows:", amount);
                foreach (object value in Enum.GetValues(typeof(CurrencyDescriptionPatternType)))
                {
                    actor.OutputHandler.Send(
                        $"\tFor Type {Enum.GetName(typeof(CurrencyDescriptionPatternType), value).Colour(Telnet.Cyan)} the value is {actor.Currency.Describe(amount, (CurrencyDescriptionPatternType)value).Colour(Telnet.Green)}"
                            .NoWrap());
                }
            }
            else
            {
                actor.OutputHandler.Send("Not successful.");
            }
        }
        else
        {
            if (!decimal.TryParse(ss.PopSpeech(), out decimal amount))
            {
                actor.OutputHandler.Send("You must enter a number.");
                return;
            }

            foreach (ICurrency currency in actor.Gameworld.Currencies)
            {
                actor.Send("Showing {0} in the {1} currency.", amount, currency.Name);
                foreach (object value in Enum.GetValues(typeof(CurrencyDescriptionPatternType)))
                {
                    actor.OutputHandler.Send(
                        $"\tFor Type {Enum.GetName(typeof(CurrencyDescriptionPatternType), value).Colour(Telnet.Cyan)} the value is {currency.Describe(amount, (CurrencyDescriptionPatternType)value).Colour(Telnet.Green)}"
                            .NoWrap());
                }

                actor.OutputHandler.Send("");
            }
        }
    }

    [PlayerCommand("TestMXP", "testmxp")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("testmxp", @"The #3testmxp#0 founder diagnostic displays sample MXP formatting, links and image markup so that client support can be verified.

The syntax is:

	#3testmxp#0", AutoHelp.HelpArg)]
    protected static void Showoff(ICharacter actor, string input)
    {
        StringBuilder sb = new();
        sb.AppendLine("This line has a little bit of " + "bold text".FluentTagMXP("B") + " as well as something " +
                      "struck-out".FluentTagMXP("S") + ".");
        sb.AppendLine("This line is in a different font family.".FluentTagMXP("FONT", "FACE=\"Times New Roman\""));
        sb.AppendLine("This line has " + "blinking text".FluentTagMXP("COLOR", "FORE=Blink") + " and text with " +
                      "red foreground".FluentTagMXP("COLOR", "FORE=Red") + " and " +
                      "white text on red".FluentTagMXP("COLOR", "FORE=White BACK=Red") + ".");
        sb.AppendLine("This line contains a " +
                      "clickable link to google".FluentTagMXP("A",
                          "HREF=\"http://www.google.com\" hint=\"Hey look, it has a hint!\"") + ".");
        sb.AppendLine();
        sb.AppendLine("Image!  " +
                      MXP.TagMXP("image batman-thumbs-up-o.gif URL=\"http://stream1.gifsoup.com/view3/3414762/\""));
        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("TestGPT", "testgpt")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("testgpt", @"The #3testgpt#0 founder diagnostic sends a prompt to a configured GPT thread and displays the response. The thread can be named or identified by ID.

The syntax is:

	#3testgpt <thread|id> <prompt>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void TestGPT(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPT Thread shall we test?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            string cmd = ss.PopSpeech();
            if (long.TryParse(cmd, out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == cmd);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What is your prompt for GPT?");
                return;
            }

            string prompt = ss.SafeRemainingArgument;
            string threadName = thread.Name;
            if (!OpenAIHandler.MakeGPTRequest(actor.Gameworld, thread, prompt, actor, text =>
            {
                actor.OutputHandler.Send($"#B[GPT Response for {threadName}]#0\n\n{text.Wrap(actor.InnerLineFormatLength)}".SubstituteANSIColour());
            }, errorCallback: error => actor.OutputHandler.Send(error.ColourError())))
            {
                actor.OutputHandler.Send(OpenAIHandler.MissingGptKey.ColourError());
                return;
            }

            actor.OutputHandler.Send(
                $"You send the following request to the {threadName.ColourName()} GPT thread:\n\n{prompt}");
        }
    }

    [PlayerCommand("TestAnthropic", "testanthropic")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("testanthropic", @"The #3testanthropic#0 founder diagnostic sends a prompt using the selected GPT thread's configured prompt through the Anthropic provider. The thread can be named or identified by ID.

The syntax is:

	#3testanthropic <thread|id> <prompt>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void TestAnthropic(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPT Thread shall we test?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            string cmd = ss.PopSpeech();
            if (long.TryParse(cmd, out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == cmd);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What is your prompt for GPT?");
                return;
            }

            string prompt = ss.SafeRemainingArgument;
            string threadName = thread.Name;
            actor.OutputHandler.Send(
                $"You send the following request to the {thread.Name.ColourName()} Anthropic thread:\n\n{prompt}");
            OpenAI.OpenAIHandler.MakeAnthropicRequest(thread.Prompt, prompt, text =>
            {
                actor.OutputHandler.Send($"#B[Anthropic Response for {threadName}]#0\n\n{text.Wrap(actor.InnerLineFormatLength)}".SubstituteANSIColour());
            }, actor.Gameworld.GetStaticConfiguration("AnthropicDefaultModel"));
        }
    }

    [PlayerCommand("TestGemini", "testgemini")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("testgemini", @"The #3testgemini#0 founder diagnostic sends a prompt using the selected GPT thread's configured prompt through the Gemini provider. The thread can be named or identified by ID.

The syntax is:

	#3testgemini <thread|id> <prompt>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void TestGemini(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPT Thread shall we test?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            string cmd = ss.PopSpeech();
            if (long.TryParse(cmd, out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == cmd);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What is your prompt for GPT?");
                return;
            }

            string prompt = ss.SafeRemainingArgument;
            string threadName = thread.Name;
            actor.OutputHandler.Send(
                $"You send the following request to the {thread.Name.ColourName()} Gemini thread:\n\n{prompt}");
            OpenAI.OpenAIHandler.MakeGeminiRequest(thread.Prompt, prompt, text =>
            {
                actor.OutputHandler.Send($"#B[Gemini Response for {threadName}]#0\n\n{text.Wrap(actor.InnerLineFormatLength)}".SubstituteANSIColour());
            }, actor.Gameworld.GetStaticConfiguration("GeminiDefaultModel"));
        }
    }

    [PlayerCommand("TestUnicode", "testunicode")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("testunicode", @"The #3testunicode#0 founder diagnostic displays sample non-ASCII and combining-character text for client rendering checks.

The syntax is:

	#3testunicode#0", AutoHelp.HelpArg)]
    protected static void Unicode(ICharacter actor, string input)
    {
        actor.OutputHandler.Send("Здравствуйте, комраде! Я скажу в юникоде.");
        actor.OutputHandler.Send("ส็็็็็็็็็็็็็็็็็็็็็็็็็༼ ຈل͜ຈ༽ส้้้้้้้้้้้้้้้้้้้้้้้");
        actor.OutputHandler.Send("(╯°□°）╯︵ ┻━┻");
    }

    protected static void Debug_Flare(ICharacter actor)
    {
        actor.Location.Zone.AddEffect(new FlareEffect(actor.Location.Zone, 1000,
            "A bright white flare burns in the sky.", Telnet.BoldWhite,
            "The flare in the sky burns out and fades to nothing."));
        actor.OutputHandler.Send("Added a flare.");
    }

    [PlayerCommand("ImpDebug", "impdebug")]
    [HelpInfo("impdebug",
        @"This command runs various routines that should generally only be done by an implementor in the course of debugging and/or maintenance. There are the following routines to choose from:

	#3cleanupitems#0 - deletes all 'orphaned' items that have become disconnected from the game world
	#3sun <sun> <minutes>#0 - adds the specified number of minutes to a sun
	#3save#0 - shows debug info about the save queue
	#3character <id>#0 - shows debug info about a character
	#3duplication#0 - checks for duplicated items and characters
	#3reloademail#0 - reloads the email client
	#3reloadstatics#0 - reloads static strings and configs. Some things may not work until a reboot
	#3reloadchargen#0 - reloads the chargen definition
	#3celestials#0 - runs all the celestial objects through 1 year and tracks their position, writing out to file. Do not do this on the live server.
	#3guests <number> <template>#0 - generates the specified number of guest avatars from the template
	#3string <which>#0 - shows the value of a static string
	#3config <which>#0 - shows the value of a static config
	#3dream <who>#0 - gives a dream to the specified PC
	#3combatspeed <multiplier>#0 - sets a global multiplier to combat speed
	#3progfunctions#0 - writes out all the prog function help to a file (saved to disk)
	#3cleanupcorpses#0 - deletes all NPC corpses of skeletal decay level. Loads up all PCs to check their inventories
	#3descriptions short|full [<person>]#0 - writes all valid descriptors for that person to a file on disk.
	#3flare#0 - sends a flare up into the sky.
	#3time#0 - shows the current time where you are
	#3addtime <timespan>#0 - adds the specified amount of time to all in-game clocks
	#3seedrooms#0 - loads the 10 rooms with the highest IDs into the new room queue
	#3failemail#0 - tests the fail email routine
	#3crash#0 - causes the MUD to crash
	#3heartbeat hour|minute|second|5second|10second|30second#0 - manually triggers a heartbeat
	#3payroll [days]#0 - runs employment payroll accrual for all employment hosts as if that many days had elapsed
	#3payroll claim <character|all>#0 - forces EmploymentWorkerAI payroll-claim evaluation now
	#3employment legacy#0 - reports legacy job/new employment-host contract divergence
	#3freezetime#0 - freezes all in game clocks
	#3unfreezetime#0 - resumes all in game clocks
	#3flush#0 - flushes queued saves to the database (useful before persistence checks)
	#3wildlife [here|<npc id>] [prey id]#0 - reports live AnimalAI state and an optional prey assessment
	#3monster [here|<npc id>] [target id]#0 - reports Monster AI motives, activity, pursuit and combat setup
	#3wildlife hungry <npc id>#0 - makes a loaded wildlife NPC hungry for deterministic feeding and pack-hunt tests
	#3npcneeds <local NPC> [starving|satiated|thirsty|quenched]#0 - inspect needs or set one native satiation level
	#3wildlife group <group id>#0 - reports a wildlife group's activity, candidate and threat-filter state
	#3cleartraps#0 - permanently deletes every installed trap and cancels its delayed payloads after confirmation
	#3weatherstats <controller> [years <n>] [burnin <n>] [seed <n>] [file <basename>]#0 - runs a non-destructive Monte Carlo weather analysis and writes multiple CSVs", AutoHelp.HelpArgOrNoArg)]
    [CommandPermission(PermissionLevel.Founder)]
    protected static void ImpDebug(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
        {
            case "freezetime":
                DebugFreezeTime(actor);
                return;
            case "unfreezetime":
                DebugUnfreezeTime(actor);
                return;
			case "flush":
			case "flushsave":
				DebugFlushSaveQueue(actor);
				return;
            case "cleartraps":
            case "deletetraps":
                DebugClearTraps(actor, ss);
                return;
            case "weatherstats":
                DebugWeatherStats(actor, ss);
                return;
            case "exportcrafts":
                DebugExportCrafts(actor, ss);
                return;
            case "testcover":
                DebugTestCover(actor, ss);
                return;
            case "heartbeat":
                Debug_Heartbeat(actor, ss);
                return;
			case "wildlife":
				DebugWildlife(actor, ss);
				return;
			case "npcneeds":
				DebugNpcNeeds(actor, ss);
				return;
			case "monster":
				DebugMonster(actor, ss);
				return;
            case "payroll":
            case "employmentpayroll":
            case "emppayroll":
                DebugEmploymentPayroll(actor, ss);
                return;
            case "employment":
            case "emp":
                DebugEmployment(actor, ss);
                return;
            case "sql":
                DebugSql(actor, ss);
                return;
            case "crash":
                Debug_Crash(actor);
                return;
            case "failemail":
                Debug_FailEmail(actor);
                return;
            case "seedrooms":
                Debug_SeedRooms(actor);
                return;
            case "addtime":
                Debug_AddTime(actor, ss);
                return;
            case "flare":
                Debug_Flare(actor);
                return;
            case "cleanupthedead":
            case "cleanuporphans":
            case "cleanupitems":
                // DebugCleanupOrphanedItems(actor);
                return;
            case "sun":
                DebugSun(actor, ss);
                return;
            case "dead":
                DebugDead(actor);
                return;
            case "save":
                DebugSaveQueue(actor);
                return;
            case "char":
            case "character":
                DebugCharacter(actor, ss);
                return;
            case "duplication":
                DebugDuplication(actor, ss);
                return;
            case "reloademail":
                EmailHelper.SetupEmailClient();
                actor.Send("Mail client reset.");
                return;
            case "reloadstatics":
                using (new FMDB())
                {
                    (actor.Gameworld as IFuturemudLoader).LoadStaticValues();
                }

                actor.Send("Static strings and settings reloaded.");
                return;
            case "reloadchargen":
                (actor.Gameworld as IFuturemudLoader).LoadChargen();
                actor.Send("Chargen reloaded.");
                return;
            case "celestials":
                DebugCelestials(actor);
                return;
            case "guests":
                DebugGuests(actor, ss);
                return;

            case "characteristics":
                DebugCharacteristics(actor, ss);
                return;
            case "string":
                DebugString(actor, ss);
                return;
            case "config":
                DebugStatic(actor, ss);
                return;
            case "dream":
                DebugDream(actor, ss);
                return;
            case "combatspeed":
                DebugCombatSpeed(actor, ss);
                return;
            case "time":
                MudDateTime datetime = new(actor.Location.Date(actor.Location.Calendars.First()),
                    actor.Location.Time(actor.Location.Clocks.First()),
                    actor.Location.OwningZone.GetEditableZone.TimeZones[actor.Location.Clocks.First()]);
                actor.Send("Current Datetime: {0}", datetime.GetDateTimeString());
                break;
            case "descriptions":
                DebugDescriptions(actor, ss);
                return;
            case "progfunctions":
                DebugProgFunctions(actor);
                return;
            case "cleanupcorpses":
                DebugCleanupCorpses(actor);
                return;
            case "backup":
                DebugBackup(actor);
                return;
            case "orphans":
                DebugOrphans(actor);
                return;
            default:
                actor.Send("That's not a known debug routine.");
                return;
        }
    }

    private static void DebugClearTraps(ICharacter actor, StringStack ss)
    {
        if (!ss.IsFinished)
        {
            actor.OutputHandler.Send($"The syntax is {"impdebug cleartraps".ColourCommand()}.");
            return;
        }

        var count = TrapModule.AllTraps(actor.Gameworld, includeOfflineCharacters: true).Count;
        if (count == 0)
        {
            actor.OutputHandler.Send("There are no installed traps to delete.");
            return;
        }

        actor.OutputHandler.Send(
            $"This will permanently delete {count.ToString("N0", actor).ColourValue()} installed traps throughout the game and cancel their delayed payloads and cooldowns. This cannot be undone.\n{Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            DescriptionString = "Deleting all traps",
            AcceptAction = _ =>
            {
                var deleted = TrapModule.DeleteAllTraps(actor.Gameworld);
                actor.OutputHandler.Send($"You delete {deleted.ToString("N0", actor).ColourValue()} traps and cancel their pending trap effects.");
            },
            RejectAction = _ => actor.OutputHandler.Send("You decide not to delete the traps."),
            ExpireAction = () => actor.OutputHandler.Send("You decide not to delete the traps.")
        }), TimeSpan.FromSeconds(120));
    }

    private const int MaximumEmploymentPayrollDebugDays = 31;

    private static void DebugEmployment(ICharacter actor, StringStack ss)
    {
        switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
        {
            case "legacy":
            case "divergence":
            case "bridge":
                var report = EmploymentLegacyBridgeReporter.Build(actor.Gameworld);
                actor.OutputHandler.Send(EmploymentLegacyBridgeReporter.Render(report, actor));
                return;
            default:
                actor.OutputHandler.Send($"The syntax is {"impdebug employment legacy".ColourCommand()}.");
                return;
        }
    }

    private static void DebugEmploymentPayroll(ICharacter actor, StringStack ss)
    {
        if (!ss.IsFinished && ss.Peek().EqualTo("claim"))
        {
            ss.PopSpeech();
            DebugEmploymentPayrollClaim(actor, ss);
            return;
        }

        if (!ss.IsFinished && ss.Peek().EqualTo("advance"))
        {
            ss.PopSpeech();
        }

        var days = 1;
        if (!ss.IsFinished)
        {
            var text = ss.PopSpeech();
            if (!int.TryParse(text, NumberStyles.Integer, actor, out days) ||
                days < 1 ||
                days > MaximumEmploymentPayrollDebugDays)
            {
                actor.OutputHandler.Send(
                    $"You must specify a number of days between {1.ToString("N0", actor).ColourValue()} and {MaximumEmploymentPayrollDebugDays.ToString("N0", actor).ColourValue()}.");
                return;
            }

            if (!ss.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"The syntax is {"impdebug payroll [days]".ColourCommand()} or {"impdebug payroll claim <character|all>".ColourCommand()}.");
                return;
            }
        }

        actor.OutputHandler.Send(DebugAdvanceEmploymentPayrolls(actor.Gameworld, days, actor));
    }

    private static void DebugEmploymentPayrollClaim(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Whose EmploymentWorkerAI payroll claim evaluation do you want to force? Use {"all".ColourCommand()} or a loaded character.");
            return;
        }

        var targetText = ss.SafeRemainingArgument;
        var targets = new List<(ICharacter Character, EmploymentWorkerAI AI)>();
        if (targetText.EqualTo("all"))
        {
            targets.AddRange(actor.Gameworld.NPCs
                                  .OfType<INPC>()
                                  .SelectMany(npc => npc.AIs
                                                       .OfType<EmploymentWorkerAI>()
                                                       .Select(ai => ((ICharacter)npc, ai))));
        }
        else
        {
            var target = ResolvePayrollDebugCharacter(actor, targetText);
            if (target is null)
            {
                actor.OutputHandler.Send($"There is no loaded character matching {targetText.ColourCommand()}.");
                return;
            }

            if (target is not INPC npc)
            {
                actor.OutputHandler.Send($"{target.HowSeen(actor, colour: false).ColourName()} is not an NPC.");
                return;
            }

            targets.AddRange(npc.AIs
                                .OfType<EmploymentWorkerAI>()
                                .Select(ai => ((ICharacter)npc, ai)));
            if (!targets.Any())
            {
                actor.OutputHandler.Send(
                    $"{target.HowSeen(actor, colour: false).ColourName()} does not have an EmploymentWorkerAI.");
                return;
            }
        }

        if (!targets.Any())
        {
            actor.OutputHandler.Send("There are no loaded EmploymentWorkerAI NPCs to evaluate.");
            return;
        }

        actor.OutputHandler.Send(DebugForceEmploymentWorkerPayrollClaims(targets, actor));
    }

    internal static string DebugForceEmploymentWorkerPayrollClaims(
        IEnumerable<(ICharacter Character, EmploymentWorkerAI AI)> targets, ICharacter voyeur)
    {
        var rows = new List<List<string>>();
        var totalClaimed = 0;
        foreach (var (character, ai) in targets
                     .OrderBy(x => x.Character.Name)
                     .ThenBy(x => x.AI.Name))
        {
            var result = ai.EvaluatePayrollClaim(character);
            totalClaimed += result.PayablesClaimed;
            rows.Add(new List<string>
            {
                character.HowSeen(voyeur, colour: false).ColourName(),
                ai.Name.ColourName(),
                result.PayablesClaimed.ToString("N0", voyeur).ColourValue(),
                result.Acted.ToColouredString(),
                result.Message
            });
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Forced EmploymentWorkerAI payroll-claim evaluation for {rows.Count.ToString("N0", voyeur).ColourValue()} AI instance{(rows.Count == 1 ? string.Empty : "s")}.");
        sb.AppendLine($"Claimed {totalClaimed.ToString("N0", voyeur).ColourValue()} payable{(totalClaimed == 1 ? string.Empty : "s")}.");
        sb.AppendLine();
        sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "Character", "AI", "Claimed", "Acted", "Result" },
            voyeur, Telnet.Green));
        return sb.ToString();
    }

    private static ICharacter ResolvePayrollDebugCharacter(ICharacter actor, string targetText)
    {
        if (long.TryParse(targetText, out var id))
        {
            return actor.Gameworld.Actors.Get(id);
        }

        return actor.TargetActor(targetText) ??
               actor.Gameworld.Actors.FirstOrDefault(x =>
                   x.Name.EqualTo(targetText) ||
                   x.HowSeen(actor, colour: false).EqualTo(targetText));
    }

    internal static string DebugAdvanceEmploymentPayrolls(IFuturemud gameworld, int elapsedDays,
        ICharacter voyeur = null)
    {
        return DebugAdvanceEmploymentPayrolls(gameworld, null, elapsedDays, voyeur);
    }

    internal static string DebugAdvanceEmploymentPayrolls(IFuturemud gameworld, DateTimeOffset evaluationTime,
        ICharacter voyeur = null)
    {
        return DebugAdvanceEmploymentPayrolls(gameworld, evaluationTime, 0, voyeur);
    }

    private static string DebugAdvanceEmploymentPayrolls(IFuturemud gameworld, DateTimeOffset? evaluationTime,
        int elapsedDays, ICharacter voyeur)
    {
        var hosts = DebugEmploymentHosts(gameworld)
                    .DistinctBy(x => (x.EmploymentHostType, x.Id))
                    .OrderBy(x => x.EmploymentHostType)
                    .ThenBy(x => x.Name)
                    .ToList();
        if (!hosts.Any())
        {
            return "There are no employment hosts loaded to evaluate payroll for.";
        }

        var rows = new List<List<string>>();
        var totalCreated = 0;
        var totalOutstanding = 0;
        var errors = 0;
        foreach (var host in hosts)
        {
            try
            {
                var hostEvaluationTime = evaluationTime ?? EmploymentClock.CurrentInstant(host).AddDays(elapsedDays);
                var payroll = host.Employment.Payroll;
                var created = payroll.EvaluatePayroll(hostEvaluationTime);
                var outstanding = payroll.OutstandingLiabilities.Count;
                var overdueDays = payroll.MaximumOverdueDays(hostEvaluationTime);
                totalCreated += created.Count;
                totalOutstanding += outstanding;
                rows.Add(new List<string>
                {
                    host.EmploymentHostType.DescribeEnum().ColourName(),
                    $"{host.Name.ColourName()} #{host.Id.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue()}",
                    created.Count.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue(),
                    outstanding.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue(),
                    overdueDays.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue(),
                    "OK".Colour(Telnet.Green)
                });
            }
            catch (Exception ex)
            {
                errors++;
                rows.Add(new List<string>
                {
                    host.EmploymentHostType.DescribeEnum().ColourName(),
                    $"{host.Name.ColourName()} #{host.Id.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue()}",
                    "0".ColourValue(),
                    "?".ColourError(),
                    "?".ColourError(),
                    $"Error: {ex.Message}".ColourError()
                });
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine("Employment payroll debug run complete.");
        sb.AppendLine(evaluationTime.HasValue
            ? $"Evaluation time: {evaluationTime.Value:u}"
            : $"Elapsed in-game days evaluated per host: {elapsedDays.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue()}");
        sb.AppendLine(
            $"Created {totalCreated.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue()} wage payable{(totalCreated == 1 ? "" : "s")} across {hosts.Count.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue()} host{(hosts.Count == 1 ? "" : "s")}; {totalOutstanding.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourValue()} outstanding after evaluation.");
        if (errors > 0)
        {
            sb.AppendLine($"{errors.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).ColourError()} host{(errors == 1 ? "" : "s")} failed payroll evaluation; see the table below.");
        }

        sb.AppendLine();
        var headers = new[] { "Type", "Host", "Created", "Outstanding", "Max Overdue", "Status" };
        sb.AppendLine(voyeur is null
            ? StringUtilities.GetTextTable(rows, headers, 120, true, Telnet.Green)
            : StringUtilities.GetTextTable(rows, headers, voyeur, Telnet.Green));
        return sb.ToString();
    }

    private static IEnumerable<IEmploymentHost> DebugEmploymentHosts(IFuturemud gameworld)
    {
        return EmploymentHostDiscovery.LoadedHosts(gameworld);
    }

    private static void DebugUnfreezeTime(ICharacter actor)
    {
        actor.Gameworld.ClockManager.UnfreezeTime();
        actor.OutputHandler.Send("You unfreeze all in-game time progression.");
    }

    private static void DebugFreezeTime(ICharacter actor)
    {
        actor.Gameworld.ClockManager.FreezeTime();
        actor.OutputHandler.Send("You freeze all in-game time progression.");
    }

    private static void DebugOrphans(ICharacter actor)
    {
        WithAllPCsLoaded(actor.Gameworld, () => DebugOrphansLoaded(actor));
    }

    private static void DebugOrphansLoaded(ICharacter actor)
    {
        StringBuilder sb = new();
        actor.OutputHandler.Send("Show items that are potentially orphans...");
        actor.Gameworld.ForceOutgoingMessages();
        actor.OutputHandler.Send("Ensuring that all items are loaded...");
        actor.Gameworld.ForceOutgoingMessages();
        List<long> ids = new();
        using (new FMDB())
        {
            ids.AddRange(FMDB.Context.GameItems.Select(x => x.Id));
        }

        List<IGameItem> items = new(ids.Count);
        foreach (long id in ids)
        {
            IGameItem item = actor.Gameworld.TryGetItem(id, true);
            if (item is null)
            {
                continue;
            }

            items.Add(item);
        }

        actor.OutputHandler.Send("Done loading items...\nPre-calculating critical item types...");
        actor.Gameworld.ForceOutgoingMessages();

        List<IActiveCraftGameItemComponent> crafts = items.SelectNotNull(x => x.GetItemType<IActiveCraftGameItemComponent>()).ToList();
        List<IRangedWeapon> ranged = items.SelectNotNull(x => x.GetItemType<IRangedWeapon>()).ToList();
        List<Health.IWound> wounds = items.SelectMany(x => x.Wounds).Concat(actor.Gameworld.Characters.SelectMany(x => x.Wounds)).Where(x => x.Lodged is not null).ToList();

        actor.OutputHandler.Send("Done pre-calculating...\nLooking for ophans...");
        actor.Gameworld.ForceOutgoingMessages();

        foreach (IGameItem item in items)
        {
            if (item.Location is not null)
            {
                continue;
            }

            if (item.ContainedIn is not null)
            {
                continue;
            }

            if (item.InInventoryOf is not null)
            {
                continue;
            }

            if (crafts.Any(x => x.GameItemIsPartOfCraft(item)))
            {
                continue;
            }

            if (actor.Gameworld.Properties.Any(x => x.PropertyKeys.Any(y => y.GameItem == item)))
            {
                continue;
            }

            if (item.GetItemType<IBeltable>() is { } beltable)
            {
                if (beltable.ConnectedTo is not null)
                {
                    continue;
                }
            }

            if (item.GetItemType<IDoor>() is { } door)
            {
                if (door.InstalledExit is not null)
                {
                    continue;
                }
            }

            if (item.GetItemType<IImplant>() is { } implant)
            {
                if (implant.InstalledBody is not null)
                {
                    continue;
                }
            }

            if (ranged.Any(x => x.AllContainedItems.Any(y => y == item)))
            {
                continue;
            }

            if (wounds.Any(x => x.Lodged == item))
            {
                continue;
            }

            sb.AppendLine($"Item #{item.Id} ({item.HowSeen(actor, flags: PerceiveIgnoreFlags.TrueDescription)} [proto {item.Prototype.IdAndRevisionFor(actor)}] was potentially orphaned.");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private static void DebugExportCrafts(ICharacter actor, StringStack ss)
    {
        StringBuilder sb = new();
        AppendCraftExportRow(sb,
        [
            "Id", "Revision", "Name", "Category", "Blurb", "Status", "Action", "Item SDesc", "Appear Prog",
            "CanUse Prog", "WhyCantUse Prog", "OnStart Prog", "OnCancel Prog", "OnFinishProg", "Trait", "Difficulty",
            "Threshold", "FreeChecks", "FailPhase", "Interruptable", "PhaseLength1", "PhaseLength2", "PhaseLength3",
            "PhaseLength4", "PhaseLength5", "PhaseLength6", "PhaseLength7", "PhaseLength8", "PhaseLength9",
            "PhaseLength10", "PhaseEcho1", "PhaseEcho2", "PhaseEcho3", "PhaseEcho4", "PhaseEcho5", "PhaseEcho6",
            "PhaseEcho7", "PhaseEcho8", "PhaseEcho9", "PhaseEcho10", "PhaseFailEcho1", "PhaseFailEcho2",
            "PhaseFailEcho3", "PhaseFailEcho4", "PhaseFailEcho5", "PhaseFailEcho6", "PhaseFailEcho7",
            "PhaseFailEcho8", "PhaseFailEcho9", "PhaseFailEcho10", "Input1", "Input2", "Input3", "Input4",
            "Input5", "Input6", "Input7", "Input8", "Input9", "Input10", "Tool1", "Tool2", "Tool3", "Tool4",
            "Tool5", "Tool6", "Tool7", "Tool8", "Tool9", "Tool10", "Product1", "Product2", "Product3",
            "Product4", "Product5", "Product6", "Product7", "Product8", "Product9", "Product10", "FailProduct1",
            "FailProduct2", "FailProduct3", "FailProduct4", "FailProduct5", "FailProduct6", "FailProduct7",
            "FailProduct8", "FailProduct9", "FailProduct10"
        ]);
        foreach (ICraft craft in actor.Gameworld.Crafts)
        {
            List<string> row =
            [
                craft.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),
                craft.RevisionNumber.ToString(System.Globalization.CultureInfo.InvariantCulture),
                craft.Name,
                craft.Category,
                craft.Blurb,
                craft.Status.DescribeEnum(),
                craft.ActionDescription,
                craft.ActiveCraftItemSDesc,
                craft.AppearInCraftsListProg?.Name ?? string.Empty,
                craft.CanUseProg?.Name ?? string.Empty,
                craft.WhyCannotUseProg?.Name ?? string.Empty,
                craft.OnUseProgStart?.Name ?? string.Empty,
                craft.OnUseProgCancel?.Name ?? string.Empty,
                craft.OnUseProgComplete?.Name ?? string.Empty,
                craft.CheckTrait?.Name ?? string.Empty,
                craft.CheckDifficulty.DescribeEnum(),
                craft.FailThreshold.DescribeEnum(),
                craft.FreeSkillChecks.ToString(System.Globalization.CultureInfo.InvariantCulture),
                craft.FailPhase.ToString(System.Globalization.CultureInfo.InvariantCulture),
                craft.Interruptable.ToString(System.Globalization.CultureInfo.InvariantCulture)
            ];

            List<TimeSpan> lengths = craft.PhaseLengths.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < lengths.Count
                    ? lengths[i].TotalSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    : string.Empty);
            }

            List<string> echoes = craft.PhaseEchoes.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < echoes.Count ? echoes[i] : string.Empty);
            }

            List<string> failEchoes = craft.FailPhaseEchoes.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < failEchoes.Count ? failEchoes[i] : string.Empty);
            }

            List<ICraftInput> inputs = craft.Inputs.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < inputs.Count
                    ? $"{inputs[i].InputType} - {inputs[i].HowSeen(actor).StripANSIColour()}"
                    : string.Empty);
            }

            List<ICraftTool> tools = craft.Tools.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < tools.Count
                    ? $"{tools[i].ToolType} - {tools[i].DesiredState.DescribeEnum()} - {tools[i].HowSeen(actor).StripANSIColour()}"
                    : string.Empty);
            }

            List<ICraftProduct> products = craft.Products.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < products.Count
                    ? $"{products[i].ProductType} - {products[i].HowSeen(actor).StripANSIColour()}"
                    : string.Empty);
            }

            List<ICraftProduct> failProducts = craft.FailProducts.ToList();
            for (int i = 0; i < 10; i++)
            {
                row.Add(i < failProducts.Count
                    ? $"{failProducts[i].ProductType} - {failProducts[i].HowSeen(actor).StripANSIColour()}"
                    : string.Empty);
            }

            AppendCraftExportRow(sb, row);
        }

        using FileStream fs = new($"CraftsExport{DateTime.UtcNow.ToFileTimeUtc()}.csv", FileMode.Create);
        using StreamWriter writer = new(fs);
        writer.Write(sb);
        writer.Flush();
        writer.Close();
        actor.OutputHandler.Send($"Successfully exported crafts list to {fs.Name.ColourCommand()}");
        fs.Close();
    }

    private static void AppendCraftExportRow(StringBuilder sb, IEnumerable<string> rooms)
    {
        sb.AppendLine(string.Join(",", rooms.Select(SpreadsheetSafeCsv.EncodeRoom)));
    }

    private static void DebugTestCover(ICharacter actor, StringStack ss)
    {
        Dictionary<IGameItem, WearableItemCoverStatus> covers = actor.Body.GetAllItemsCoverStatus(true);
        foreach (IGameItem item in actor.Body.WornItems)
        {
            List<Tuple<WearableItemCoverStatus, IGameItem>> cover = actor.Body.CoverInformation(item).ToList();
            if (cover.All(x => x.Item1 == WearableItemCoverStatus.Covered))
            {
                if (covers[item] != WearableItemCoverStatus.Covered)
                {
                    actor.OutputHandler.Send($"The item {item.HowSeen(actor)} was {covers[item].DescribeEnum()} instead of covered.");
                }
                continue;
            }

            if (cover.All(x => x.Item1 == WearableItemCoverStatus.Uncovered))
            {
                if (covers[item] != WearableItemCoverStatus.Uncovered)
                {
                    actor.OutputHandler.Send($"The item {item.HowSeen(actor)} was {covers[item].DescribeEnum()} instead of uncovered.");
                }

                continue;
            }

            if (cover.All(x => x.Item1 != WearableItemCoverStatus.Uncovered))
            {
                if (covers[item] != WearableItemCoverStatus.TransparentlyCovered)
                {
                    actor.OutputHandler.Send($"The item {item.HowSeen(actor)} was {covers[item].DescribeEnum()} instead of partially covered.");
                }

                continue;
            }
        }

        actor.OutputHandler.Send("Done");
    }

    private static void DebugBackup(ICharacter actor)
    {
        try
        {
            string destination = new DatabaseUpgradeCoordinator().CreateBackup(new DatabaseUpgradeRequest
            {
                ConnectionString = FMDB.ConnectionString,
                WorkingDirectory = AppContext.BaseDirectory,
                ExecutableType = "MudSharpCore"
            });
            actor.OutputHandler.Send($"Successfully created file {destination.Colour(Telnet.BoldGreen)}");
        }
        catch (System.Exception e)
        {
            actor.OutputHandler.Send($"Backup failed. Reason below.\n\n{e}");
        }
    }

    private static void DebugSql(ICharacter actor, StringStack ss)
    {
        using (new FMDB())
        {
            FMDB.Connection.Execute(ss.RemainingArgument);
        }

        actor.OutputHandler.Send($@"You execute the following SQL command:

{ss.RemainingArgument.ColourCommand()}");
    }

    private static void Debug_Heartbeat(ICharacter actor, StringStack ss)
    {
        switch (ss.PopForSwitch())
        {
            case "hour":
                actor.OutputHandler.Send("Manually triggering hour heartbeat...");
                actor.Gameworld.HeartbeatManager.ManuallyFireHeartbeatHour();
                return;
            case "minute":
                actor.OutputHandler.Send("Manually triggering 1 minute heartbeat...");
                actor.Gameworld.HeartbeatManager.ManuallyFireHeartbeatMinute();
                return;
            case "second":
                actor.OutputHandler.Send("Manually triggering 1 second heartbeat...");
                actor.Gameworld.HeartbeatManager.ManuallyFireHeartbeatSecond();
                return;
            case "5second":
                actor.OutputHandler.Send("Manually triggering 5 second heartbeat...");
                actor.Gameworld.HeartbeatManager.ManuallyFireHeartbeat5Second();
                return;
            case "10second":
                actor.OutputHandler.Send("Manually triggering 10 second heartbeat...");
                actor.Gameworld.HeartbeatManager.ManuallyFireHeartbeat10Second();
                return;
            case "30second":
                actor.OutputHandler.Send("Manually triggering 30 second heartbeat...");
                actor.Gameworld.HeartbeatManager.ManuallyFireHeartbeat30Second();
                return;
        }

        actor.OutputHandler.Send("The valid values are #3hour#0, #3minute#0, #3second#0, #35second#0, #310second#0, and #330second#0.".SubstituteANSIColour());
    }

	private static void DebugMonster(ICharacter actor, StringStack ss)
	{
		IEnumerable<INPC> npcs;
		if (ss.IsFinished || ss.PeekSpeech().EqualTo("here"))
		{
			if (!ss.IsFinished) ss.PopSpeech();
			npcs = actor.Location.Characters.OfType<INPC>();
		}
		else if (long.TryParse(ss.PopSpeech(), out var id)) npcs = actor.Gameworld.NPCs.OfType<INPC>().Where(x => x.Id == id);
		else { actor.OutputHandler.Send("Use impdebug monster [here|<npc id>] [target id]."); return; }
		ICharacter target = null;
		if (!ss.IsFinished)
		{
			if (!long.TryParse(ss.PopSpeech(), out var targetId) || !ss.IsFinished ||
			    (target = actor.Gameworld.Characters.Concat(actor.Gameworld.NPCs).FirstOrDefault(x => x.Id == targetId)) is null)
			{ actor.OutputHandler.Send("Specify the ID of one loaded character to assess."); return; }
		}
		var reports = npcs.SelectMany(npc => npc.AIs.OfType<MonsterAI>().Select(ai =>
			$"#{npc.Id.ToString("N0", actor)}:{npc.InstanceId.ToString("N0", actor)} - {npc.HowSeen(actor)}\n{ai.DebugSummary(npc, target ?? npc.CombatTarget as ICharacter, actor)}")).ToList();
		actor.OutputHandler.Send(reports.Count == 0 ? "There are no loaded NPCs with Monster AI in that scope." :
			"Monster Runtime Diagnostics\n\n" + string.Join("\n", reports));
	}

	private static void DebugWildlife(ICharacter actor, StringStack ss)
	{
		if (!ss.IsFinished && ss.Peek().EqualTo("group"))
		{
			ss.PopSpeech();
			DebugWildlifeGroup(actor, ss);
			return;
		}

		if (!ss.IsFinished && ss.Peek().EqualTo("hungry"))
		{
			ss.PopSpeech();
			DebugWildlifeHunger(actor, ss);
			return;
		}

		IEnumerable<INPC> npcs;
		if (ss.IsFinished || ss.Peek().EqualTo("here"))
		{
			if (!ss.IsFinished) ss.PopSpeech();
			npcs = actor.Location.Characters.OfType<INPC>();
		}
		else if (long.TryParse(ss.PopSpeech(), out var npcId))
		{
			var npc = actor.Gameworld.NPCs.OfType<INPC>().FirstOrDefault(x => x.Id == npcId);
			if (npc is null)
			{
				actor.OutputHandler.Send($"There is no loaded NPC with ID {npcId.ToString("N0", actor).ColourCommand()}.");
				return;
			}

			npcs = [npc];
		}
		else
		{
			actor.OutputHandler.Send($"The syntax is {"impdebug wildlife [here|<npc id>] [prey id]".ColourCommand()}.");
			return;
		}

		ICharacter assessmentTarget = null;
		if (!ss.IsFinished)
		{
			if (!long.TryParse(ss.PopSpeech(), out var preyId) ||
			    (assessmentTarget = actor.Gameworld.Characters.Concat(actor.Gameworld.NPCs)
				    .FirstOrDefault(x => x.Id == preyId)) is null)
			{
				actor.OutputHandler.Send("Specify the ID of a loaded character to inspect as prey.");
				return;
			}
		}

		var diagnostics = npcs
			.Select(npc => new
			{
				Npc = npc,
				AnimalAis = npc.AIs.OfType<AnimalAI>().ToList()
			})
			.Where(x => x.AnimalAis.Any())
			.ToList();
		if (!diagnostics.Any())
		{
			actor.OutputHandler.Send("There are no loaded NPCs with AnimalAI routines in that scope.");
			return;
		}

		StringBuilder sb = new("Wildlife Runtime Diagnostics\n\n");
		foreach (var diagnostic in diagnostics)
		{
			INPC npc = diagnostic.Npc;
			sb.AppendLine($"#{npc.Id.ToString("N0", actor)}:{npc.InstanceId.ToString("N0", actor)} - {npc.HowSeen(actor)}");
			foreach (AnimalAI animalAi in diagnostic.AnimalAis)
			{
				sb.AppendLine($"\t{animalAi.DebugSummary(npc)}");
				if (animalAi.Hunting.Enabled)
				{
					var prey = assessmentTarget ?? npc.CombatTarget as ICharacter ?? animalAi.RankPrey(npc, npc.Location.Characters).FirstOrDefault();
					sb.AppendLine(animalAi.HuntingDiagnostic(npc, prey, actor));
				}
                sb.AppendLine();
			}

			if (npc.GroupAI is { } group)
			{
				GroupRole role = group.GroupRoles.TryGetValue(npc, out var configuredRole)
					? configuredRole
					: GroupRole.Adult;
                sb.AppendLine($"Group #{group.Id.ToString("N0", actor)} ({group.Name.ColourName()})");
                sb.AppendLine($"\tAlertness: {group.Alertness.DescribeEnum().ColourValue()}");
				sb.AppendLine($"\tAction: {group.CurrentAction.DescribeEnum().ColourValue()}");
                sb.AppendLine();
			}
			else
			{
				sb.AppendLine($"\tGroup: {"None".ColourValue()}");
			}
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static void DebugWildlifeGroup(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished || !long.TryParse(ss.PopSpeech(), out var groupId))
		{
			actor.OutputHandler.Send($"The syntax is {"impdebug wildlife group <group id>".ColourCommand()}.");
			return;
		}

		var group = actor.Gameworld.GroupAIs.FirstOrDefault(x => x.Id == groupId);
		if (group?.GroupAIType is not WildlifeGroupAIType wildlifeGroup)
		{
			actor.OutputHandler.Send($"There is no loaded wildlife group with ID {groupId.ToString("N0", actor).ColourCommand()}.");
			return;
		}

		actor.OutputHandler.Send($"Wildlife Group Diagnostics #{group.Id.ToString("N0", actor)} {group.Name}\n\n{wildlifeGroup.DebugSummary(group)}");
	}

	/// <summary>
	/// Drives the existing needs model into hunger for a bounded, repeatable wildlife test. This
	/// does not create an attack or alter an AI definition; the normal individual or group feeding
	/// policy must decide what to do on its next heartbeat.
	/// </summary>
	private static void DebugWildlifeHunger(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished || !long.TryParse(ss.PopSpeech(), out var npcId))
		{
			actor.OutputHandler.Send($"The syntax is {"impdebug wildlife hungry <npc id>".ColourCommand()}.");
			return;
		}

		var npc = actor.Gameworld.NPCs
			.OfType<INPC>()
			.FirstOrDefault(x => x.Id == npcId);
		if (npc is null || !npc.AIs.OfType<AnimalAI>().Any())
		{
			actor.OutputHandler.Send($"There is no loaded wildlife NPC with ID {npcId.ToString("N0", actor).ColourCommand()}.");
			return;
		}

		if (npc.State.IsDead())
		{
			actor.OutputHandler.Send("You cannot change the needs of a dead wildlife NPC.");
			return;
		}

		var before = npc.NeedsModel.Status;
		npc.FulfilNeeds(new NeedFulfiller
		{
			SatiationPoints = -(Math.Max(0.0, npc.NeedsModel.FoodSatiatedHours) + 0.01)
		}, true);
		var after = npc.NeedsModel.Status;
		if (!after.IsHungry())
		{
			actor.OutputHandler.Send($"{npc.HowSeen(actor, true)} uses a needs model that cannot be made hungry by this diagnostic.");
			return;
		}

		actor.OutputHandler.Send($"{npc.HowSeen(actor, true)} is now {after.Describe().ColourValue()} (was {before.Describe().ColourName()}).");
	}


	private static void DebugNpcNeeds(ICharacter actor, StringStack command)
	{
		var target = command.PopSpeech();
		var choice = command.PopForSwitch();
		if (string.IsNullOrWhiteSpace(target) || !command.IsFinished ||
		    choice is not ("" or "starving" or "satiated" or "thirsty" or "quenched"))
		{
			actor.OutputHandler.Send("Use impdebug npcneeds <local NPC> [starving|satiated|thirsty|quenched].");
			return;
		}
		if (actor.TargetActor(target) is not INPC npc || npc.Location != actor.Location ||
		    npc.RoomLayer != actor.RoomLayer || !actor.CanSee(npc) || npc.State.IsDead() ||
		    npc.NeedsModel is not ChangingNeedsModelBase needs)
		{
			actor.OutputHandler.Send("Choose a visible, living NPC here with active native needs.");
			return;
		}
		string Summary() => $"{needs.Status.Describe()} (food {needs.FoodSatiatedHours.ToString("N2", actor)} h, drink {needs.DrinkSatiatedHours.ToString("N2", actor)} h)";
		var before = Summary();
		if (choice.Length == 0)
		{
			actor.OutputHandler.Send($"{npc.HowSeen(actor, true)}: {before.ColourValue()}");
			return;
		}
		var adjustingThirst = choice is "thirsty" or "quenched";
		var multipliers = needs.GetFulfilmentMultipliers();
		var multiplier = adjustingThirst ? multipliers.Thirst : multipliers.Hunger;
		if (!double.IsFinite(multiplier) || multiplier <= 0 ||
		    adjustingThirst && needs.ModelName == ActiveNoThirstNeedsModel.ModelNameValue)
		{
			actor.OutputHandler.Send("The current needs model cannot fulfil that need.");
			return;
		}
		var targetHours = choice switch
		{
			"starving" or "thirsty" => -0.10,
			"satiated" => 0.625 * ChangingNeedsModelBase.GetEffectiveFoodSatiationLimit(npc.Race.MaximumFoodSatiatedHours),
			_ => 0.80 * ChangingNeedsModelBase.GetEffectiveDrinkSatiationLimit(npc.Race.MaximumDrinkSatiatedHours)
		};
		var change = (targetHours - (adjustingThirst ? needs.DrinkSatiatedHours : needs.FoodSatiatedHours)) / multiplier;
		if (!double.IsFinite(change))
		{
			actor.OutputHandler.Send("The current needs multiplier cannot produce that change.");
			return;
		}
		npc.FulfilNeeds(adjustingThirst ? new NeedFulfiller { ThirstPoints = change } : new NeedFulfiller { SatiationPoints = change }, true);
		actor.OutputHandler.Send($"{npc.HowSeen(actor, true)}: {before.ColourName()} -> {Summary().ColourValue()}");
	}

    private static void Debug_Crash(ICharacter actor)
    {
        throw new ApplicationException($"{actor.PersonalName.GetName(NameStyle.FullName)} intentionally crashed the game using IMPDEBUG CRASH.");
    }

    private static void Debug_FailEmail(ICharacter actor)
    {
        EmailHelper.Instance.TestFailSendEmail();
        actor.OutputHandler.Send("Fail email tried.");
    }

    private static void Debug_SeedRooms(ICharacter actor)
    {
        RoomBuilderModule.BuiltRooms.AddRange(actor.Gameworld.Rooms.OrderByDescending(x => x.Id).Take(10).Reverse());
        actor.OutputHandler.Send(
            $"You add the 10 rooms with the highest ID to the 'new room' queue for GOTO/Room building.");
    }

    private static void Debug_AddTime(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(
                "How much time do you want to add to all in-game clocks? Generally speaking the format is days:hours:minutes:seconds and it matches the way your account's cultureinfo handles timespans.");
            return;
        }

        if (!TimeSpan.TryParse(ss.SafeRemainingArgument, out TimeSpan timespan))
        {
            actor.OutputHandler.Send(
                "That is not a valid timespan. Generally speaking the format is days:hours:minutes:seconds and it matches the way your account's cultureinfo handles timespans.");
            return;
        }

        string oldTime = actor.Location.DateTime().ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
        foreach (IClock clock in actor.Gameworld.Clocks)
        {
            using var timeChange = clock.BeginTimeChange();
            clock.CurrentTime.AddSeconds(timespan.Seconds);
            clock.CurrentTime.AddMinutes(timespan.Minutes);
            clock.CurrentTime.AddHours(timespan.Hours);
            clock.AdvanceDays(timespan.Days);
        }

        actor.OutputHandler.Send(
            $"Advanced all clocks by {timespan.Describe().ColourValue()}.\nOld time was {oldTime.ColourValue()} and new time is {actor.Location.DateTime().ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short).ColourValue()}.");
    }


    private static void DebugCleanupOrphanedItems(ICharacter actor)
    {
        // WARNING - this command is making some serious false positives, such as items stored in crafts
        // Do not reenable without some serious work

        void DoCleanupOrphanedItems()
        {
            // Firstly, flush the save manager in case there is anything pending
            actor.Gameworld.SystemMessage("Flushing the save manager...", true);
            actor.Gameworld.SaveManager.Flush();
            // Make sure that the messaging thread gets a chance to resume and send out echoes
            actor.Gameworld.ForceOutgoingMessages();
            Thread.Sleep(100);

            // Next, let's load up all the offline but alive PCs so that their inventory is counted.
            List<ICharacter> loadedPCs = new();
            List<long> onlinePCIDs = actor.Gameworld.Characters.Select(x => x.Id).ToList();
            actor.Gameworld.SystemMessage("Loading offline PCs so their inventory is accounted for...", true);
            using (new FMDB())
            {
                IOrderedQueryable<Models.Character> PCsToLoad =
                    FMDB.Context.Characters.Where(
                            x => !x.NpcsCharacter.Any() && x.Guest == null && !onlinePCIDs.Contains(x.Id) &&
                                 (x.Status == (int)CharacterStatus.Active ||
                                  x.Status == (int)CharacterStatus.Suspended))
                        .OrderBy(x => x.Id);
                int i = 0;
                while (true)
                {
                    bool any = false;
                    foreach (Models.Character pc in PCsToLoad.Skip(i++ * 10).Take(10).ToList())
                    {
                        any = true;
                        ICharacter character = actor.Gameworld.TryGetCharacter(pc.Id, true);
                        character.Register(new NonPlayerOutputHandler());
                        loadedPCs.Add(character);
                        actor.Gameworld.Add(character, false);
                    }

                    if (!any)
                    {
                        break;
                    }
                }
            }

            actor.Gameworld.SystemMessage($"Loaded {loadedPCs.Count} offline PCs", true);
            // Make sure that the messaging thread gets a chance to resume and send out echoes
            actor.Gameworld.ForceOutgoingMessages();
            Thread.Sleep(100);

            // Next, we force all corpses to load their characters, so their inventories are accounted for
            actor.Gameworld.SystemMessage("Forcing all corpses to load their characters...", true);
            HashSet<ICharacter> corpsePCs = new();
            foreach (ICorpse item in actor.Gameworld.Items.SelectNotNull(x => x.GetItemType<ICorpse>()).ToList())
            {
                corpsePCs.Add(item.OriginalCharacter);
            }

            actor.Gameworld.SystemMessage($"Loaded {corpsePCs.Count} corpses", true);
            // Make sure that the messaging thread gets a chance to resume and send out echoes
            actor.Gameworld.ForceOutgoingMessages();
            Thread.Sleep(100);

            // Next, we make sure all exits have been loaded so we can consider their doors
            actor.Gameworld.ExitManager.PreloadCriticalExits();

            // Next, we work out what items aren't registered in the game world. As all living PCs and NPCs should be loaded, their inventories should be in game. Also, dead but resurrectable characters on corpses would also have registered their items in game.
            actor.Gameworld.SystemMessage("Identifying orphaned items...", true);
            List<long> loadedItemIDs = actor.Gameworld.Items.Select(x => x.Id).ToList();
            using (new FMDB())
            {
                FMDB.Context.GameItems.RemoveRange(FMDB.Context.GameItems.Where(x => !loadedItemIDs.Contains(x.Id)));
                actor.Gameworld.SystemMessage($"Found {loadedItemIDs.Count} items, deleting...", true);
                // Make sure that the messaging thread gets a chance to resume and send out echoes
                actor.Gameworld.ForceOutgoingMessages();
                Thread.Sleep(100);
                FMDB.Context.SaveChanges();
                actor.Gameworld.SystemMessage("Successfully removed all orphaned items...", true);
            }

            foreach (ICharacter character in loadedPCs)
            {
                character.Quit(true);
            }
        }

        actor.Send(
            "This can take a long time to complete. Are you sure you wish to do this now? Type ACCEPT to begin.");
        actor.AddEffect(new Accept(actor, new GenericProposal(
            text =>
            {
                actor.Gameworld.SystemMessage(
                    "A maintenance task is due to begin in 30 seconds that may run for a long time, and cause the game to appear to hang.");
                actor.Gameworld.Scheduler.AddSchedule(new Schedule(() =>
                {
                    actor.Gameworld.SystemMessage("The long-running maintenance task has begun.");
                    actor.Gameworld.SaveManager.Flush();
                    DoCleanupOrphanedItems();
                    actor.Gameworld.SystemMessage("The long-running maintenance task has now completed.");
                }, ScheduleType.System,
#if DEBUG
                    TimeSpan.FromSeconds(1),
#else
					TimeSpan.FromSeconds(30), 
#endif
                     "Cleaning Orphaned Items"));
            },
            text => { actor.Send("You decide against cleaning up orphaned items."); },
            () => { actor.Send("You decide against cleaning up orphaned items."); },
            "Cleaning up orphaned items",
            "cleanup",
            "items"
        )), TimeSpan.FromSeconds(120));
    }

    private static void DebugDead(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine("The following characters had weird death states:");
        foreach (IRoom room in actor.Gameworld.Rooms)
        {
            foreach (ICharacter ch in room.Characters.Where(x => x.State == CharacterState.Dead))
            {
                sb.AppendLine(
                    $"Room {room.Id:N0} ({room.CurrentOverlay.RoomName}) had dead character {ch.Id} ({ch.HowSeen(actor)})");
            }
        }

        foreach (ICharacter ch in actor.Gameworld.Characters)
        {
            if (ch.State != CharacterState.Dead && ch.Status == CharacterStatus.Deceased)
            {
                sb.AppendLine($"Character {ch.Id} ({ch.HowSeen(actor)}) was deceased but {ch.State.Describe()}");
            }

            if (ch.State != CharacterState.Dead && ch.State.HasFlag(CharacterState.Dead))
            {
                sb.AppendLine($"Character {ch.Id} ({ch.HowSeen(actor)}) had combo state {ch.State.Describe()}");
            }
        }

        actor.Send(sb.ToString());
    }

    private static void DebugCharacter(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Debug which character?");
            return;
        }

        ICharacter ch = long.TryParse(ss.PopSpeech(), out long value)
            ? actor.Gameworld.Actors.Get(value)
            : actor.TargetActor(ss.Last);
        if (ch == null)
        {
            actor.Send("There is noone like that to debug.");
            return;
        }

        actor.Send(ch.DebugInfo());
    }

    private static void DebugDuplication(ICharacter actor, StringStack ss)
    {
        new Framework.Monitoring.DuplicationMonitor(actor.Gameworld).AuditCharacters();
        actor.Send("Done");
    }

    private static void DebugProgFunctions(ICharacter actor)
    {
        DocumentationCatalogueExporter.WriteLegacyHtml(actor.Gameworld, Directory.GetCurrentDirectory());
        actor.Send("Done.");
    }

    public static void WriteCollectionHelps(IFuturemud gameworld)
    {
        using StreamWriter html = new("ProgCollectionHelps.html");
        html.WriteLine("<html>");
        html.WriteLine(@"<head><style>
table, th, td {
  border: 1px solid black;
  text-align: left;
  padding: 2px;
}
p{
	display: inline-block;
	white-space: pre;
}
span.var-span {
  color: blue;
}
span.func-span{
  color: teal
}
div.function-box{
  border-bottom: 1px solid black;
  padding: 10px;
}
h3{
  color: sienna;
}
div.function-generalhelp {
  color: darkred;
}
</style></head>");
        html.WriteLine(@"<body>
<h1>FutureMUD Collection Extension Reference</h1>
<p>These functions are accessed by doing something in the following form after a collection variable:

	CollectionVariable.FunctionName(ItemVariableName, InnerFunction)

Where:
	
	CollectionVariable is any variable or function returning a collection
	FunctionName is the specific collection extension function you want to run (e.g. Any, Sum, etc)
	ItemVariableName is a variable name that will be used inside the inner function to refer to each item in the collection
	InnerFunction is a function (usually returning a Boolean or Number) that is run on each element in the collection

For example, if you had a Number Collection called fibonacci that contained the following items:

	1, 1, 2, 3, 5, 8, 13

You could run:

	@fibonacci.Sum(number, @number)

And the result would be a number with the value of 33.</p>");

        foreach (CollectionExtensionFunctionCompilerInformation compiler in CollectionExtensionFunction.FunctionCompilerInformations
                                                            .OrderBy(x => x.FunctionName))
        {
            html.WriteLine($"<details><summary>{compiler.FunctionName.ToUpperInvariant()}</summary><p>{compiler.FunctionHelp}</p></details>");
        }

        html.WriteLine("</body></html>");
        html.Flush();
        html.Close();
    }

    public static void WriteTypeHelps(IFuturemud gameworld)
    {
        using StreamWriter html = new("ProgTypeHelps.html");
        html.WriteLine("<html>");
        html.WriteLine(@"<head><style>
table, th, td {
  border: 1px solid black;
  text-align: left;
  padding: 2px;
}
span.var-span {
  color: blue;
}
span.func-span{
  color: teal
}
div.function-box{
  border-bottom: 1px solid black;
  padding: 10px;
}
h3{
  color: sienna;
}
div.function-generalhelp {
  color: darkred;
}
</style></head>");
        html.WriteLine("<body>\n<h1>FutureMUD Type Help Reference</h1>");

        foreach (ProgVariableTypes type in ProgVariableTypes.Anything
                                                    .GetAllFlags()
                                                    .OrderBy(x => x.LegacyCode is ProgVariableTypeCode.Collection or ProgVariableTypeCode.CollectionDictionary or ProgVariableTypeCode.Dictionary)
                                                    .ThenBy(x => x.Describe())
                                                    .ToList())
        {
            FutureProgVariableCompileInfo info = ProgVariable.DotReferenceCompileInfos.GetValueOrDefault(type, null);
            if (info is null)
            {
                continue;
            }

            html.WriteLine($"<details><summary>{type.DescribeEnum()}</summary>");
            html.WriteLine("      <div class=\"function-box\"><table><tr><th>Property</th><th>Return Type</th><th>Property Help</th></tr>");
            foreach (KeyValuePair<string, ProgVariableTypes> item in info.PropertyTypeMap)
            {
                html.WriteLine($"		<tr><td>{item.Key}</td><td>{item.Value.Describe()}</td><td>{info.PropertyHelpInfo.GetValueOrDefault(item.Key, "")}</td></tr>");
            }
            html.WriteLine("</table></div>");
            html.WriteLine("</details>");
        }

        html.WriteLine("</body></html>");
        html.Flush();
        html.Close();
    }

    public static void WriteProgParametersAlphabetically(IFuturemud gameworld,
        IEnumerable<FunctionCompilerInformation> infos)
    {
        using StreamWriter html = new("ProgFunctionsAlphabetically.html");
        html.WriteLine("<html>");
        html.WriteLine(@"<head><style>
table, th, td {
  border: 1px solid black;
  text-align: left;
  padding: 2px;
}
span.var-span {
  color: blue;
}
span.func-span{
  color: teal
}
div.function-box{
  border-bottom: 1px solid black;
  padding: 10px;
}
h3{
  color: sienna;
}
div.function-generalhelp {
  color: darkred;
}
</style></head>");
        html.WriteLine("<body>\n<h1>FutureMUD Function Reference</h1>");
        foreach (FunctionCompilerInformation function in infos.OrderBy(x => x.FunctionName))
        {
            html.WriteLine("  <div class=\"function-box\">");
            html.WriteLine($"    <h3>{function.FunctionName.ToUpperInvariant()}</h3>");
            List<string> parameterNames;
            if (function.ParameterNames != null)
            {
                parameterNames = function.ParameterNames.ToList();
            }
            else
            {
                List<string> list = new();
                foreach (ProgVariableTypes item in function.Parameters)
                {
                    list.Add(list.NameOrAppendNumberToName(item.Describe().ToLowerInvariant()
                                                               .IncrementNumberOrAddNumber()));
                }

                parameterNames = list;
            }

            ProgVariableTypes returnType;
            if (function.ReturnType != ProgVariableTypes.Error)
            {
                returnType = function.ReturnType;
            }
            else
            {
                IFunction compiled = function.CompilerFunction(new List<IFunction>(), gameworld);
                returnType = compiled.ReturnType;
            }

            html.Write("    <div class=\"function-generalform\">");
            html.Write(
                $"<span class=\"var-span\">{returnType.Describe().ToLowerInvariant()}</span> <span class=\"func-span\">{function.FunctionName.ToLowerInvariant()}</span>(");
            int parameterCount = parameterNames.Count();
            for (int i = 0; i < parameterCount; i++)
            {
                if (i >= 1)
                {
                    html.Write(", ");
                }

                html.Write(
                    $"<span class=\"var-span\">{function.Parameters.ElementAt(i).Describe().ToLowerInvariant()}</span> {parameterNames.ElementAt(i).ToLowerInvariant()}");
            }

            html.WriteLine(")</div>");

            IEnumerable<string> parameterHelp;
            if (function.ParameterHelp != null)
            {
                parameterHelp = function.ParameterHelp;
            }
            else
            {
                List<string> list = new();
                foreach (ProgVariableTypes item in function.Parameters)
                {
                    list.Add("This parameter has no help information.");
                }

                parameterHelp = list;
            }

            html.WriteLine("    <div class=\"function-parameters\">");
            html.WriteLine(
                "      <table><tr><th>Parameter</th><th>Variable Type</th><th>Parameter Help</th></tr>");
            for (int i = 0; i < parameterCount; i++)
            {
                html.WriteLine(
                    $"      <tr><td>{parameterNames.ElementAt(i).ToLowerInvariant()}</td><td>{function.Parameters.ElementAt(i).Describe().ToLowerInvariant()}</td><td>{parameterHelp.ElementAt(i).ToLowerInvariant()}</td></tr>");
            }

            html.WriteLine("    </table></div>");

            html.WriteLine("      <div class=\"function-generalhelp\">");
            html.WriteLine(
                $"        <p>{function.FunctionHelp ?? "This function has no general help information."}</p>");
            html.WriteLine("      </div>");

            html.WriteLine("    </div>");
        }

        html.WriteLine("</body></html>");
        html.Flush();
        html.Close();
    }

    public static void WriteProgParametersByCategory(IFuturemud gameworld, IEnumerable<FunctionCompilerInformation> infos)
    {
        using StreamWriter html = new("ProgFunctionsByCategory.html");
        html.WriteLine("<html>");
        html.WriteLine(@"<head><style>
table, th, td {
  border: 1px solid black;
  text-align: left;
  padding: 2px;
}
span.var-span {
  color: blue;
}
span.func-span{
  color: teal
}
div.function-box{
  border-bottom: 1px solid black;
  padding: 10px;
}
h3{
  color: sienna;
}
div.function-generalhelp {
  color: darkred;
}
</style></head>");
        html.WriteLine("<body>\n<h1>FutureMUD Function Reference</h1>");
        foreach (IGrouping<string, FunctionCompilerInformation> group in infos.GroupBy(x => x.Category).OrderBy(x => x.Key))
        {
            html.WriteLine(
                $"<details><summary>{group.Key.TitleCase()}</summary>");
            foreach (FunctionCompilerInformation function in group.OrderBy(x => x.FunctionName))
            {
                html.WriteLine("  <div class=\"function-box\">");
                html.WriteLine($"    <h3>{function.FunctionName.ToUpperInvariant()}</h3>");
                List<string> parameterNames;
                if (function.ParameterNames != null)
                {
                    parameterNames = function.ParameterNames.ToList();
                }
                else
                {
                    List<string> list = new();
                    foreach (ProgVariableTypes item in function.Parameters)
                    {
                        list.Add(list.NameOrAppendNumberToName(item.Describe().ToLowerInvariant()
                                                                   .IncrementNumberOrAddNumber()));
                    }

                    parameterNames = list;
                }

                ProgVariableTypes returnType;
                if (function.ReturnType != ProgVariableTypes.Error)
                {
                    returnType = function.ReturnType;
                }
                else
                {
                    IFunction compiled = function.CompilerFunction(new List<IFunction>(), gameworld);
                    returnType = compiled.ReturnType;
                }

                html.Write("    <div class=\"function-generalform\">");
                html.Write(
                    $"<span class=\"var-span\">{returnType.Describe().ToLowerInvariant()}</span> <span class=\"func-span\">{function.FunctionName.ToLowerInvariant()}</span>(");
                int parameterCount = parameterNames.Count();
                for (int i = 0; i < parameterCount; i++)
                {
                    if (i >= 1)
                    {
                        html.Write(", ");
                    }

                    html.Write(
                        $"<span class=\"var-span\">{function.Parameters.ElementAt(i).Describe().ToLowerInvariant()}</span> {parameterNames.ElementAt(i).ToLowerInvariant()}");
                }

                html.WriteLine(")</div>");

                IEnumerable<string> parameterHelp;
                if (function.ParameterHelp != null)
                {
                    parameterHelp = function.ParameterHelp;
                }
                else
                {
                    List<string> list = new();
                    foreach (ProgVariableTypes item in function.Parameters)
                    {
                        list.Add("This parameter has no help information.");
                    }

                    parameterHelp = list;
                }

                html.WriteLine("    <div class=\"function-parameters\">");
                html.WriteLine(
                    "      <table><tr><th>Parameter</th><th>Variable Type</th><th>Parameter Help</th></tr>");
                for (int i = 0; i < parameterCount; i++)
                {
                    html.WriteLine(
                        $"      <tr><td>{parameterNames.ElementAt(i).ToLowerInvariant()}</td><td>{function.Parameters.ElementAt(i).Describe().ToLowerInvariant()}</td><td>{parameterHelp.ElementAt(i).ToLowerInvariant()}</td></tr>");
                }

                html.WriteLine("    </table></div>");

                html.WriteLine("      <div class=\"function-generalhelp\">");
                html.WriteLine(
                    $"        <p>{function.FunctionHelp ?? "This function has no general help information."}</p>");
                html.WriteLine("      </div>");

                html.WriteLine("    </div>");
            }

            html.WriteLine("</details>");
        }

        html.WriteLine("</body></html>");
        html.Flush();
        html.Close();
    }

    private static void DebugWeatherStats(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which weather controller do you want to analyse?");
            return;
        }

        IWeatherController controller = actor.Gameworld.WeatherControllers.GetByIdOrName(ss.PopSpeech());
        if (controller is null)
        {
            actor.OutputHandler.Send("There is no such weather controller.");
            return;
        }

        if (controller.RegionalClimate is null)
        {
            actor.OutputHandler.Send("That weather controller has no regional climate.");
            return;
        }

        if (controller.RegionalClimate.ClimateModel is null)
        {
            actor.OutputHandler.Send("That weather controller's regional climate has no climate model.");
            return;
        }

        int years = 20;
        int burnInYears = 2;
        int? seed = null;
        string outputBase = $"WeatherStats-{controller.Id}-{DateTime.UtcNow:yyyyMMddHHmmss}";

        while (!ss.IsFinished)
        {
            switch (ss.PopForSwitch())
            {
                case "years":
                    if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out years) || years <= 0)
                    {
                        actor.OutputHandler.Send("You must supply a positive number for years.");
                        return;
                    }

                    break;
                case "burnin":
                case "burn":
                    if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out burnInYears) || burnInYears < 0)
                    {
                        actor.OutputHandler.Send("You must supply a non-negative number for burnin.");
                        return;
                    }

                    break;
                case "seed":
                    if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out int seedValue))
                    {
                        actor.OutputHandler.Send("You must supply a valid integer seed.");
                        return;
                    }

                    seed = seedValue;
                    break;
                case "file":
                    if (ss.IsFinished)
                    {
                        actor.OutputHandler.Send("You must supply a file name.");
                        return;
                    }

                    outputBase = ss.PopSpeech();
                    break;
                default:
                    actor.OutputHandler.Send("Valid options are years <n>, burnin <n>, seed <n>, and file <basename>.");
                    return;
            }
        }

        if (string.IsNullOrWhiteSpace(outputBase))
        {
            actor.OutputHandler.Send("You must supply a valid output filename.");
            return;
        }

        string fullBasePath = GetWeatherStatisticsOutputBasePath(outputBase);

        try
        {
            actor.OutputHandler.Send("Running weather analysis simulation. This may take some time...");
            actor.Gameworld.ForceOutgoingMessages();
            WeatherStatisticsAnalyzer analyzer = new();
            WeatherStatisticsResult result = analyzer.Analyze(new WeatherStatisticsRequest
            {
                Controller = controller,
                Years = years,
                BurnInYears = burnInYears,
                Seed = seed
            });

            string directory = Path.GetDirectoryName(fullBasePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            DateTime generatedAtUtc = DateTime.UtcNow;
            List<(string Label, string Description, string Path, List<WeatherStatisticsCsvRow> Rows)> outputs = new()
            {
                (
                    "Weather Events",
                    "Weather event occupancy by season.",
                    $"{fullBasePath}-weather-events.csv",
                    result.Rows.Where(x => x.MetricType == "WeatherEvent").ToList()
                ),
                (
                    "Precipitation",
                    "Precipitation-state occupancy by season.",
                    $"{fullBasePath}-precipitation.csv",
                    result.Rows.Where(x => x.MetricType == "Precipitation").ToList()
                ),
                (
                    "Wind",
                    "Wind-state occupancy by season.",
                    $"{fullBasePath}-wind.csv",
                    result.Rows.Where(x => x.MetricType == "Wind").ToList()
                ),
                (
                    "Rainfall Proxy",
                    "Rainfall proxy occupancy by season (state-based wet/rain/snow durations).",
                    $"{fullBasePath}-rainfall-proxy.csv",
                    result.Rows.Where(x => x.MetricType == "RainfallProxy").ToList()
                ),
                (
                    "Temperatures",
                    "Hourly seasonal sheltered and outdoors temperature summary with mean and central 95% likely min/max envelopes.",
                    $"{fullBasePath}-temperatures.csv",
                    result.Rows.Where(x => x.MetricType == "TemperatureHourly").ToList()
                )
            };

            foreach ((string Label, string Description, string Path, List<WeatherStatisticsCsvRow> Rows) output in outputs)
            {
                WriteWeatherStatisticsCsv(output.Path, output.Description, output.Rows, controller, result, seed, generatedAtUtc);
            }

            StringBuilder sb = new();
            sb.AppendLine($"Wrote weather statistics for {controller.Name.ColourName()} to the following files:");
            foreach ((string Label, string Description, string Path, List<WeatherStatisticsCsvRow> Rows) output in outputs)
            {
                sb.AppendLine($"{output.Label}: {output.Path.ColourCommand()} ({output.Rows.Count.ToString("N0", actor).ColourValue()} rows)");
            }

            actor.OutputHandler.Send(sb.ToString().TrimEnd());
        }
        catch (Exception ex)
        {
            actor.OutputHandler.Send($"Weather analysis failed: {ex.Message.ColourError()}");
        }
    }

    private static string GetWeatherStatisticsOutputBasePath(string outputBase)
    {
        if (outputBase.EndsWith(".csv", StringComparison.InvariantCultureIgnoreCase))
        {
            outputBase = outputBase[..^4];
        }

        return Path.IsPathRooted(outputBase)
            ? outputBase
            : Path.GetFullPath(outputBase);
    }

    private static void WriteWeatherStatisticsCsv(
        string fullPath,
        string outputDescription,
        IReadOnlyCollection<WeatherStatisticsCsvRow> rows,
        IWeatherController controller,
        WeatherStatisticsResult result,
        int? seed,
        DateTime generatedAtUtc)
    {
        using FileStream file = new(fullPath, FileMode.Create, FileAccess.Write, FileShare.Read);
        using StreamWriter writer = new(file, Encoding.UTF8);
        foreach ((string Label, string Value) entry in BuildWeatherStatisticsHeaderEntries(fullPath, outputDescription, controller, result, seed, generatedAtUtc))
        {
            writer.WriteLine(FormatWeatherStatisticsMetadataCsv(entry.Label, entry.Value));
        }

        writer.WriteLine("Season,MetricType,Key,Hour,Statistic,Value,Unit,SampleCount,SeasonMinutes");
        foreach (WeatherStatisticsCsvRow row in rows)
        {
            writer.WriteLine(FormatWeatherStatisticsRowCsv(row));
        }

        writer.Flush();
    }

    private static IEnumerable<(string Label, string Value)> BuildWeatherStatisticsHeaderEntries(
        string fullPath,
        string outputDescription,
        IWeatherController controller,
        WeatherStatisticsResult result,
        int? seed,
        DateTime generatedAtUtc)
    {
        List<ICelestialObject> celestials = controller.Celestial is null
            ? new List<ICelestialObject>()
            : FlattenCelestialObjects(controller.Celestial).ToList();
        List<string> celestialClocks = celestials
            .Select(GetCelestialClock)
            .Where(x => x is not null)
            .GroupBy(x => x.Id)
            .Select(x => x.First())
            .Cast<IClock>()
            .Select(DescribeItem)
            .OrderBy(x => x)
            .ToList();
        List<string> celestialCalendars = celestials
            .Select(GetCelestialCalendar)
            .Where(x => x is not null)
            .GroupBy(x => x.Id)
            .Select(x => x.First())
            .Cast<ICalendar>()
            .Select(DescribeItem)
            .OrderBy(x => x)
            .ToList();
        List<string> seasonDescriptions = controller.RegionalClimate.Seasons
            .OrderBy(x => x.CelestialDayOnset)
            .ThenBy(x => x.Name)
            .Select(DescribeItem)
            .ToList();
        List<string> weatherEvents = result.Rows
            .Where(x => x.MetricType == "WeatherEvent" && x.Statistic == "Minutes")
            .Select(x => x.Key)
            .ToList();

        yield return ("Analysis", "Non-destructive in-memory Monte Carlo weather simulation.");
        yield return ("Output", outputDescription);
        yield return ("OutputFile", fullPath);
        yield return ("Parameters", $"years={result.Years.ToString(System.Globalization.CultureInfo.InvariantCulture)}, burninYears={result.BurnInYears.ToString(System.Globalization.CultureInfo.InvariantCulture)}, seed={(seed.HasValue ? seed.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "random")}");
        yield return ("GeneratedUtc", $"{generatedAtUtc:O}");
        yield return ("Controller", DescribeItem(controller));
        yield return ("RegionalClimate", DescribeItem(controller.RegionalClimate));
        yield return ("ClimateModel", DescribeItem(controller.RegionalClimate.ClimateModel));
        yield return ("InitialSeason", DescribeItem(controller.CurrentSeason));
        yield return ("InitialWeatherEvent", DescribeItem(controller.CurrentWeatherEvent));
        yield return ("Years", result.Years.ToString(System.Globalization.CultureInfo.InvariantCulture));
        yield return ("BurnInYears", result.BurnInYears.ToString(System.Globalization.CultureInfo.InvariantCulture));
        yield return ("Seed", seed.HasValue ? seed.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "random");
        yield return ("SimulatedMinutes", result.SimulatedMinutes.ToString(System.Globalization.CultureInfo.InvariantCulture));
        yield return ("FeedClock", DescribeItem(controller.FeedClock));
        yield return ("FeedClockPrimaryTimezone", DescribeItem(controller.FeedClock.PrimaryTimezone));
        yield return ("FeedClockAnalysisTimezone", DescribeItem(controller.FeedClockTimeZone));
        yield return ("Geography", $"lat={controller.GeographyForTimeOfDay.Latitude.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}, lon={controller.GeographyForTimeOfDay.Longitude.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}, elevation={controller.GeographyForTimeOfDay.Elevation.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}, radius={controller.GeographyForTimeOfDay.Radius.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}");
        yield return ("CelestialRoot", controller.Celestial is null ? "None" : DescribeItem(controller.Celestial));
        yield return ("CelestialObjects", DescribeItemList(celestials.Select(DescribeItem)));
        yield return ("CelestialClocks", DescribeItemList(celestialClocks));
        yield return ("CelestialCalendars", DescribeItemList(celestialCalendars));
        yield return ("Seasons", DescribeItemList(seasonDescriptions));
        yield return ("WeatherEvents", DescribeItemList(weatherEvents));
        yield return ("TemperatureProfiles", "Shelter; Outdoors");
    }

    private static IEnumerable<ICelestialObject> FlattenCelestialObjects(ICelestialObject root)
    {
        List<ICelestialObject> results = new();
        HashSet<long> visited = new();

        void Visit(ICelestialObject celestial)
        {
            if (celestial is null)
            {
                return;
            }

            if (celestial is IFrameworkItem frameworkItem)
            {
                if (frameworkItem.Id != 0 && !visited.Add(frameworkItem.Id))
                {
                    return;
                }
            }
            else if (results.Any(x => ReferenceEquals(x, celestial)))
            {
                return;
            }

            results.Add(celestial);
            switch (celestial)
            {
                case SunFromPlanetaryMoon sunFromMoon:
                    Visit(sunFromMoon.Moon);
                    Visit(sunFromMoon.Sun);
                    break;
                case PlanetFromMoon planetFromMoon:
                    Visit(planetFromMoon.Moon);
                    if (planetFromMoon.Sun is not null)
                    {
                        Visit(planetFromMoon.Sun);
                    }
                    break;
            }
        }

        Visit(root);
        return results;
    }

    private static IClock GetCelestialClock(ICelestialObject celestial)
    {
        return celestial switch
        {
            NewSun newSun => newSun.Clock,
            PlanetaryMoon moon => moon.Clock,
            _ => null
        };
    }

    private static ICalendar GetCelestialCalendar(ICelestialObject celestial)
    {
        return celestial switch
        {
            NewSun newSun => newSun.Calendar,
            PlanetaryMoon moon => moon.Calendar,
            _ => null
        };
    }

    private static string DescribeItem(object item)
    {
        if (item is null)
        {
            return "None";
        }

        if (item is IFrameworkItem frameworkItem)
        {
            return $"{frameworkItem.Name} (#{frameworkItem.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {frameworkItem.FrameworkItemType})";
        }

        Type type = item.GetType();
        string name = type.GetProperty("Name")?.GetValue(item)?.ToString() ?? type.Name;
        string id = type.GetProperty("Id")?.GetValue(item)?.ToString();
        return string.IsNullOrWhiteSpace(id)
            ? name
            : $"{name} (#{id})";
    }

    private static string DescribeItemList(IEnumerable<string> descriptions)
    {
        List<string> items = descriptions
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.InvariantCultureIgnoreCase)
            .OrderBy(x => x)
            .ToList();
        return items.Count > 0 ? string.Join("; ", items) : "None";
    }

    internal static string FormatWeatherStatisticsMetadataCsv(string label, string value)
    {
        return $"{EscapeCsv($"# {label}")},{EscapeCsv(value)}";
    }

	internal static string FormatWeatherStatisticsRowCsv(WeatherStatisticsCsvRow row)
	{
		return $"{EscapeCsv(row.Season)},{EscapeCsv(row.MetricType)},{EscapeCsv(row.Key)},{(row.Hour.HasValue ? row.Hour.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty)},{EscapeCsv(row.Statistic)},{row.Value.ToString("R", System.Globalization.CultureInfo.InvariantCulture)},{EscapeCsv(row.Unit)},{row.SampleCount.ToString(System.Globalization.CultureInfo.InvariantCulture)},{row.SeasonMinutes.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
	}

	private static string EscapeCsv(string value)
	{
		return SpreadsheetSafeCsv.EncodeCell(value);
	}

    private static void DebugDescriptions(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Debug short or long descriptions?");
            return;
        }

        IEnumerable<IEntityDescriptionPattern> patterns;
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "short":
            case "sdesc":
                patterns =
                    actor.Gameworld.EntityDescriptionPatterns.Where(
                        x => x.Type == EntityDescriptionType.ShortDescription).ToList();
                break;
            case "long":
            case "desc":
            case "full":
                patterns =
                    actor.Gameworld.EntityDescriptionPatterns.Where(
                        x => x.Type == EntityDescriptionType.FullDescription).ToList();
                break;
            default:
                actor.Send("Debug short or long descriptions?");
                return;
        }

        ICharacter target = ss.IsFinished ? actor : actor.TargetActor(ss.PopSpeech());

        if (target == null)
        {
            actor.Send("No such person.");
            return;
        }

        using FileStream file = new($"Debug Descriptions {DateTime.Now.ToFileTime()}.csv", FileMode.Create,
            FileAccess.Write);
        StreamWriter writer = new(file);
        writer.WriteLine("id,text,pattern");
        foreach (
            IEntityDescriptionPattern pattern in patterns.Where(x => x.IsValidSelection(target)).ToList())
        {
            writer.WriteLine(
                $"{pattern.Id},\"{target.ParseCharacteristics(pattern.Pattern, actor)}\",\"{pattern.Pattern}\"");
        }

        actor.Send($"Wrote to file #3{file.Name}#0".SubstituteANSIColour());
        writer.Close();
    }

    private static void DebugString(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which static string do you want to view?");
            return;
        }

        try
        {
            actor.OutputHandler.Send(actor.Gameworld.GetStaticString(ss.PopSpeech()), nopage: true);
        }
        catch
        {
            actor.Send("There is no such static string.");
        }
    }

    private static void DebugStatic(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which static config do you want to view?");
            return;
        }

        try
        {
            actor.OutputHandler.Send(actor.Gameworld.GetStaticConfiguration(ss.PopSpeech()), nopage: true);
        }
        catch
        {
            actor.Send("There is no such static configuration.");
        }
    }

    private static void DebugDream(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Who do you want to give a dream to?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You do not see anyone like that to give a dream to.");
            return;
        }

        if (!target.State.HasFlag(CharacterState.Sleeping))
        {
            actor.Send("{0} is not asleep.", target.HowSeen(actor, true));
            return;
        }

        if (target.EffectsOfType<IDreamingEffect>().Any())
        {
            actor.Send("{0} is already dreaming.", target.HowSeen(actor, true));
            return;
        }

        target.RemoveAllEffects(x => x.IsEffectType<INoDreamEffect>());
        IDream dream =
            actor.Gameworld.Dreams.Where(x => x.CanDream(target))
                 .GetWeightedRandom(x => x.Priority);
        if (dream == null)
        {
            actor.Send("No valid dreams for {0}", target.HowSeen(actor));
            return;
        }

        target.AddEffect(new Dreaming(target, dream));
    }

    private static void DebugCharacteristics(ICharacter actor, StringStack ss)
    {
        actor.Send("Pruning invalid characteristics...");
        actor.Send("Coming soon...");
    }

    private static void DebugGuests(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("There are {0} guests generated.", actor.Gameworld.Guests.Count());
            return;
        }

        if (!int.TryParse(ss.PopSpeech(), out int number))
        {
            actor.Send("How many new guests do you want to generate?");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("Which NPC Template do you want to use to generate guests?");
            return;
        }

        INPCTemplate template = actor.Gameworld.NpcTemplates.GetByIdOrUniqueNameOrName(ss.SafeRemainingArgument);

        if (template == null)
        {
            actor.Send("There is no such template.");
            return;
        }

        if (GuestCharacter.GuestLoungeRoom == null)
        {
            actor.Send("There is no guest lounge room set. You cannot initialise guests.");
            return;
        }

        for (int i = 0; i < number; i++)
        {
            CharacterCreation.ICharacterTemplate newTemplate = template.GetCharacterTemplate(GuestCharacter.GuestLoungeRoom);
            GuestCharacter character = new(newTemplate, actor.Gameworld);
            template.OnLoadProg?.Execute(character);
            actor.Gameworld.AddGuest(character);
        }

        actor.Send("Generated {0} new guests from template {1} (#{2})", number, template.Name, template.Id);
    }

    private static void DebugSun(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which sun do you wish to change the time of?");
            return;
        }

        ICelestialObject sun = long.TryParse(ss.PopSpeech(), out long value)
            ? actor.Gameworld.CelestialObjects.Get(value)
            : actor.Gameworld.CelestialObjects.GetByName(ss.Last);
        if (sun == null)
        {
            actor.Send("No such sun.");
            return;
        }

        if (ss.IsFinished || !int.TryParse(ss.SafeRemainingArgument, out int time))
        {
            actor.Send("How many minutes do you want to change the celestial time by?");
            return;
        }

        actor.Send("Done.");
        sun.AddMinutes(time);
    }

    private static void DebugCelestials(ICharacter actor)
    {
        actor.Send("Debugging Celestials...");
        IZone zone = actor.Location.OwningZone;
        DateTime now = DateTime.UtcNow;
        StreamWriter zoneWriter = new(
            $"Zone {zone.Id} - {zone.Name} - Lat {zone.Geography.Latitude.RadiansToDegrees()} Long {zone.Geography.Longitude.RadiansToDegrees()} - {now:yyyyMMMMddhhmmss}.csv");
        zoneWriter.WriteLine("Date\tTime\tAscension\tAzimuth\tDirection\tIllumination\tLight Level");
        ICalendar calendar = actor.Location.Calendars.First();
        IClock clock = calendar.FeedClock;
        IMudTimeZone timezone = actor.Location.OwningZone.GetEditableZone.TimeZones[clock];
        ICelestialObject celestial = zone.Celestials.First();

        // Approximately 2 years
        for (int i = 0; i < 1000000; i++)
        {
            if (i % 10000 == 0)
            {
                Console.WriteLine(((double)i / 1000000.0).ToString("P0"));
            }

            clock.CurrentTime.AddMinutes(1);
            CelestialInformation celestialInfo = celestial.CurrentPosition(zone.Geography);
            double illumination = celestial.CurrentIllumination(zone.Geography);
            MudDateTime datetime = new(zone.Date(calendar), zone.Time(clock), timezone);
            zoneWriter.WriteLine("\"{0}\"\t\"{1}\"\t{2}\t{3}\t{4}\t{5}\t\"{6}\"",
                calendar.DisplayDate(datetime.Date, CalendarDisplayMode.Short),
                clock.DisplayTime(datetime.Time, TimeDisplayTypes.Short),
                celestialInfo.LastAscensionAngle.RadiansToDegrees().ToString("N3", actor),
                celestialInfo.LastAzimuthAngle.RadiansToDegrees().ToString("N3", actor),
                celestialInfo.Direction.Describe(), illumination,
                actor.Gameworld.LightModel.GetIlluminationDescription(illumination));
        }

        zoneWriter.Close();
        actor.Send("Done debugging Celestials.");
    }

    private static void DebugCombatSpeed(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send($"The current combat speed is {CombatBase.CombatSpeedMultiplier:N5}");
            return;
        }

        if (!double.TryParse(ss.SafeRemainingArgument, out double value) || value <= 0.0)
        {
            actor.Send("You must enter a valid positive number for the combat speed multiplier.");
            return;
        }

        using (new FMDB())
        {
            StaticConfiguration setting = FMDB.Context.StaticConfigurations.Find("CombatSpeedMultiplier");
            setting.Definition = ss.SafeRemainingArgument;
            FMDB.Context.SaveChanges();
            (actor.Gameworld as IFuturemudLoader).LoadStaticValues();
        }

        CombatBase.CombatSpeedMultiplier = value;
        actor.Send($"The combat speed multiplier is now {value:N5}");
    }

    private static void DebugSaveQueue(ICharacter actor)
    {
        actor.Send(actor.Gameworld.SaveManager.DebugInfo(actor.Gameworld));
    }

	/// <summary>
	/// Forces pending asynchronous saves to complete. This is intentionally Founder-only through
	/// <see cref="ImpDebug"/> and is useful when a development server will be restarted immediately.
	/// </summary>
	private static void DebugFlushSaveQueue(ICharacter actor)
	{
		actor.Gameworld.SaveManager.Flush();
		actor.Gameworld.ForceOutgoingMessages();
		actor.Send("All queued saves have been flushed to the database.");
	}

    private static void CleanupAllPCsLoaded(IFuturemud gameworld, IEnumerable<ICharacter> loadedPCs)
    {
        List<Exception> failures = new();
        try
        {
            foreach (ICharacter character in loadedPCs)
            {
                try
                {
                    if (!character.Quit(true)) failures.Add(new InvalidOperationException($"Temporary PC #{character.Id} did not quit."));
                }
                catch (Exception ex)
                {
                    failures.Add(ex);
                }
            }
        }
        finally
        {
            gameworld.GameStatistics.RecordPlayersPaused = false;
        }

        if (failures.Count != 0) throw new AggregateException("Temporary maintenance PC cleanup was incomplete.", failures);
    }

    private static void EnsureAllPCsAreLoaded(IFuturemud gameworld, List<ICharacter> loadedPCs)
    {
        gameworld.GameStatistics.RecordPlayersPaused = true;

        // Firstly, flush the save manager in case there is anything pending
        gameworld.SystemMessage("Flushing the save manager...", true);
        gameworld.SaveManager.Flush();
        // Make sure that the messaging thread gets a chance to resume and send out echoes
        gameworld.ForceOutgoingMessages();
        Thread.Sleep(100);

        // Next, let's load up all the offline but alive PCs so that their inventory is counted.
        List<long> onlinePCIDs = gameworld.Characters.Select(x => x.Id).ToList();
        gameworld.SystemMessage("Loading offline PCs so their inventory is accounted for...", true);
        using (new FMDB())
        {
            IOrderedQueryable<Models.Character> PCsToLoad =
                FMDB.Context.Characters
                    .Include(x => x.NpcsCharacter)
                    .Where(
                        x =>
                            !x.IsArchived && x.BodyId != null &&
                            x.NpcsCharacter.Count == 0 &&
                            x.Guest == null &&
                            !onlinePCIDs.Contains(x.Id) &&
                            (x.Status == (int)CharacterStatus.Active || x.Status == (int)CharacterStatus.Suspended)
                            )
                    .OrderBy(x => x.Id);
            int i = 0;
            while (true)
            {
                bool any = false;
                foreach (Models.Character pc in PCsToLoad.Skip(i++ * 10).Take(10).ToList())
                {
                    any = true;
                    ICharacter character = gameworld.TryGetCharacter(pc.Id, true);
                    if (character is null) continue;
                    loadedPCs.Add(character);
                    character.Register(new NonPlayerOutputHandler());
                    gameworld.Add(character, false);
                }

                if (!any)
                {
                    break;
                }
            }
        }

        gameworld.SystemMessage($"Loaded {loadedPCs.Count} offline PCs", true);
        // Make sure that the messaging thread gets a chance to resume and send out echoes
        gameworld.ForceOutgoingMessages();
        Thread.Sleep(100);

        // Next, we force all corpses to load their characters, so their inventories are accounted for
        gameworld.SystemMessage("Forcing all corpses to load their characters...", true);
        gameworld.ForceOutgoingMessages();
        HashSet<ICharacter> corpsePCs = new();
        foreach (ICorpse item in gameworld.Items.SelectNotNull(x => x.GetItemType<ICorpse>()).ToList())
        {
            corpsePCs.Add(item.OriginalCharacter);
        }

        gameworld.SystemMessage($"Loaded {corpsePCs.Count} corpses", true);
        // Make sure that the messaging thread gets a chance to resume and send out echoes
        gameworld.ForceOutgoingMessages();
        Thread.Sleep(100);

        // Next, we make sure all exits have been loaded so we can consider their doors
        gameworld.ExitManager.PreloadCriticalExits();

    }

    private static void DebugCleanupCorpses(ICharacter actor)
    {
        void DoCleanupCorpses()
        {
            WithAllPCsLoaded(actor.Gameworld, () =>
            {
                // Next we delete all corpses whose players are alive again, as well as skeletal remains of NPCs
                int pcs = 0, npcs = 0;
                actor.Gameworld.SystemMessage("Identifying superfluous corpses...", true);
                List<ICorpse> corpses = actor.Gameworld.Items.Where(x => !x.Deleted).SelectNotNull(x => x.GetItemType<ICorpse>()).ToList();
                foreach (ICorpse corpse in corpses)
                {
                    if (!corpse.RepresentsFinalCharacterDeath || corpse.OriginalCharacter is null || corpse.Body is null)
                    {
                        continue;
                    }

                    if (corpse.OriginalCharacter.Status != CharacterStatus.Deceased)
                    {
                        corpse.Parent.Delete();
                        pcs += 1;
                        continue;
                    }

                    if (corpse.Decay == DecayState.Skeletal && corpse.OriginalCharacter is INPC)
                    {
                        corpse.Parent.Delete();
                        npcs += 1;
                        continue;
                    }
                }

                actor.Gameworld.SystemMessage($"Removed {pcs} superfluous PC Corpses and {npcs} superfluous NPC corpses.",
                    true);

                // Make sure that the messaging thread gets a chance to resume and send out echoes
                actor.Gameworld.ForceOutgoingMessages();
                Thread.Sleep(100);

                CleanupDeadMaintenanceNpcs(actor.Gameworld);
                // Make sure that the messaging thread gets a chance to resume and send out echoes
                actor.Gameworld.ForceOutgoingMessages();
                Thread.Sleep(100);
            });
        }

        actor.Send(
            "This can take a long time to complete. Are you sure you wish to do this now? Type ACCEPT to begin.");
        actor.AddEffect(new Accept(actor, new GenericProposal(
            text =>
            {
                actor.Gameworld.SystemMessage(
                    "A maintenance task is due to begin in 30 seconds that may run for a long time, and cause the game to appear to hang.");
                actor.Gameworld.Scheduler.AddSchedule(new Schedule(() =>
                {
                    actor.Gameworld.SystemMessage("The long-running maintenance task has begun.");
                    actor.Gameworld.SaveManager.Flush();
                    DoCleanupCorpses();
                    actor.Gameworld.SystemMessage("The long-running maintenance task has now completed.");
                }, ScheduleType.System,
#if DEBUG
                TimeSpan.FromSeconds(1)
#else
				TimeSpan.FromSeconds(30)
#endif

                , "Cleaning up corpses"));
            },
            text => { actor.Send("You decide against cleaning up corpses."); },
            () => { actor.Send("You decide against cleaning up corpses."); },
            "Cleaning up corpses",
            "cleanup",
            "items"
        )), TimeSpan.FromSeconds(120));
    }

    private const string GPTHelp =
        @"This command is used to create GPTThreads which can be used in progs, AI and autobuilding.

The syntax is as follows:

#3GPT list#0 - lists all GPT Threads
#3GPT show <which>#0 - shows a GPT Thread
#3GPT create <name> <temp> [<model>]#0 - looks up models and opens the prompt editor if a model is supplied
#3GPT delete <which>#0 - deletes a GPT Thread
#3GPT set <which> name <name>#0 - renames a GPT Thread
#3GPT set <which> temperature <temp>#0 - sets the thread temperature
#3GPT set <which> model [<name>]#0 - looks up models and changes the GPT Model if a model is supplied
#3GPT set <which> prompt#0 - drops into an editor to write the prompt
#3GPT query <which> <prompt>#0 - sends a prompt to the GPT Thread";

    [PlayerCommand("GPT", "gpt")]
    [CommandPermission(PermissionLevel.Founder)]
    [HelpInfo("GPT", GPTHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void GPT(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        switch (ss.PopForSwitch())
        {
            case "list":
                GPTList(actor, ss);
                return;
            case "add":
            case "create":
            case "new":
                GPTCreate(actor, ss);
                return;
            case "delete":
                GPTDelete(actor, ss);
                return;
            case "show":
            case "view":
                GPTShow(actor, ss);
                return;
            case "set":
                GPTSet(actor, ss);
                return;
            case "query":
                GPTQuery(actor, ss);
                return;
            default:
                actor.OutputHandler.Send(GPTHelp.SubstituteANSIColour());
                return;
        }
    }

    private static void GPTQuery(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPT Thread would you like to set the properties of?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            if (long.TryParse(ss.PopSpeech(), out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == ss.Last);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            string prompt = ss.SafeRemainingArgument;
            if (string.IsNullOrWhiteSpace(prompt))
            {
                actor.OutputHandler.Send("What is your prompt for GPT?");
                return;
            }

            if (!OpenAIHandler.MakeGPTRequest(actor.Gameworld, thread, prompt, actor, text =>
            {
                actor.OutputHandler.Send($"GPT Response:\n\n{text}");
            }, errorCallback: error => actor.OutputHandler.Send(error.ColourError())))
            {
                actor.OutputHandler.Send(OpenAIHandler.MissingGptKey.ColourError());
                return;
            }

            actor.OutputHandler.Send($"You make the following request to the GPT Thread:\n\n{prompt}");
        }
    }

    private static void GPTSet(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPT Thread would you like to set the properties of?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            if (long.TryParse(ss.PopSpeech(), out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == ss.Last);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            switch (ss.PopForSwitch())
            {
                case "model":
                    GPTSetModel(actor, thread, ss);
                    return;
                case "temp":
                case "temperature":
                    GPTSetTemperature(actor, thread, ss);
                    return;
                case "prompt":
                    GPTSetPrompt(actor, thread, ss);
                    return;
                case "name":
                    GPTSetName(actor, thread, ss);
                    return;
                default:
                    actor.OutputHandler.Send(
                        "You must either use #3model#0, #3name#0, #3prompt#0 or #3temperature#0 as your argument."
                            .SubstituteANSIColour());
                    return;
            }
        }
    }

    private static void GPTSetName(ICharacter actor, GPTThread thread, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to this GPTThread?");
            return;
        }

        string name = ss.SafeRemainingArgument.Trim();
        if (FMDB.Context.GPTThreads.Any(x => x.Name == name))
        {
            actor.OutputHandler.Send(
                $"There is already a GPTThread called {name.ColourName()}. Names must be unique.");
            return;
        }

        string oldName = thread.Name;
        thread.Name = name;
        FMDB.Context.SaveChanges();
        actor.OutputHandler.Send($"You rename the GPTThread {oldName.ColourName()} to {name.ColourName()}.");
    }

    private static void GPTSetPrompt(ICharacter actor, GPTThread thread, StringStack ss)
    {
        actor.OutputHandler.Send($"Replacing the following prompt:\n\n{thread.Prompt.Wrap(actor.InnerLineFormatLength, "\t")}\n\nEnter your new prompt below.");
        actor.EditorMode(PostAction, CancelAction, 1.0, thread.Prompt, EditorOptions.None, new object[] { thread.Id, thread.Name });
    }

    private static void CancelAction(IOutputHandler handler, object[] args)
    {
        handler.Send($"You decide not to alter the prompt for GPTThread {args[1].ToString().ColourName()}.");
    }

    private static void PostAction(string text, IOutputHandler handler, object[] args)
    {
        using (new FMDB())
        {
            GPTThread thread = FMDB.Context.GPTThreads.Find((long)args[0]);
            if (thread is null)
            {
                handler.Send("The thread had been deleted by the time the post action was made.");
                return;
            }

            thread.Prompt = text;
            FMDB.Context.SaveChanges();
            handler.Send($"You update the prompt for the {args[1].ToString().ColourName()} GPTThread.");
        }
    }

    private static void GPTSetTemperature(ICharacter actor, GPTThread thread, StringStack ss)
    {
        if (ss.IsFinished || !double.TryParse(ss.SafeRemainingArgument, out double value) || value < 0)
        {
            actor.OutputHandler.Send("You must enter a valid number to be the mode temperature.");
            return;
        }

        thread.Temperature = value;
        FMDB.Context.SaveChanges();
        actor.OutputHandler.Send($"The {thread.Name.ColourName()} GPTThread will now have a temperature of {value.ToString("N3", actor).ColourValue()}.");
    }

    private static void GPTSetModel(ICharacter actor, GPTThread thread, StringStack ss)
    {
		long threadId = thread.Id;
		string originalModel = thread.Model;
		string modelText = ss.SafeRemainingArgument;
		GPTLookupModels(actor, models =>
		{
			if (string.IsNullOrWhiteSpace(modelText))
			{
				actor.OutputHandler.Send($"Which model should this GPTThread use?\nThe valid models are {models.Select(x => x.ColourName()).ListToString()}.");
				return;
			}

			string model = models.FirstOrDefault(x => x.EqualTo(modelText)) ??
			               models.FirstOrDefault(x => x.StartsWith(modelText, StringComparison.InvariantCultureIgnoreCase));
			if (model is null)
			{
				actor.OutputHandler.Send($"There is no such model.\nThe valid models are {models.Select(x => x.ColourName()).ListToString()}.");
				return;
			}

			using (new FMDB())
			{
				var currentThread = FMDB.Context.GPTThreads.Find(threadId);
				if (currentThread is null)
				{
					actor.OutputHandler.Send("That GPT thread was deleted while OpenAI was checking the model.");
					return;
				}

				if (currentThread.Model != originalModel)
				{
					actor.OutputHandler.Send("The GPT thread's model changed while OpenAI was checking your request. Please try again.");
					return;
				}

				currentThread.Model = model;
				FMDB.Context.SaveChanges();
				actor.OutputHandler.Send($"The {currentThread.Name.ColourName()} GPTThread will now use the {model.ColourName()} model.");
			}
		});
    }

	private static void GPTLookupModels(ICharacter actor, Action<IReadOnlyList<string>> useModels)
	{
		var controller = actor.Controller as FuturemudControlContext;
		var output = actor.OutputHandler;

		bool CanReceiveResult() => controller is not null
			? controller.IsControlling(actor) && actor.NextContext is null
			: ReferenceEquals(output, actor.OutputHandler);

		void Complete(IReadOnlyList<string> models)
		{
			if (!CanReceiveResult())
			{
				return;
			}

			if (models.Count == 0)
			{
				output.Send("OpenAI returned no models for the configured API key.");
				return;
			}

			useModels(models);
			controller?.ApplyPendingContext();
		}

		void ReportFailure(string error)
		{
			if (CanReceiveResult())
			{
				output.Send(error.ColourError());
			}
		}

		if (!OpenAIHandler.TryGetGptModels(actor.Gameworld, Complete, ReportFailure))
		{
			output.Send(OpenAIHandler.MissingGptKey.ColourError());
			return;
		}

		output.Send("Looking up the models available from OpenAI...");
	}

    private static void GPTShow(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPT Thread would you like to view?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            if (long.TryParse(ss.PopSpeech(), out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == ss.Last);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            StringBuilder sb = new();
            sb.AppendLine($"GPT Thread #{thread.Id.ToString("N0", actor)} - {thread.Name.ColourName()}");
            sb.AppendLine($"Model: {thread.Model.ColourValue()}");
            sb.AppendLine($"Temperature: {thread.Temperature.ToString("N2", actor).ColourValue()}");
            sb.AppendLine($"Messages: {thread.Messages.Count.ToString("N0", actor).ColourValue()}");
            sb.AppendLine($"Prompt:");
            sb.AppendLine();
            sb.AppendLine(thread.Prompt.Wrap(actor.InnerLineFormatLength, "\t").ColourCommand());
            actor.OutputHandler.Send(sb.ToString());
        }
    }

    private static void GPTDelete(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which GPTThread are you trying to delete?");
            return;
        }

        using (new FMDB())
        {
            Models.GPTThread thread;
            if (long.TryParse(ss.PopSpeech(), out long id))
            {
                thread = FMDB.Context.GPTThreads.Find(id);
            }
            else
            {
                thread = FMDB.Context.GPTThreads.Include(x => x.Messages).FirstOrDefault(x => x.Name == ss.Last);
            }

            if (thread is null)
            {
                actor.OutputHandler.Send("There is no such GPT Thread.");
                return;
            }

            actor.OutputHandler.Send(
                $"Are you sure you want to delete the {thread.Name.ColourName()} GPTThread? This cannot be undone.\n{Accept.StandardAcceptPhrasing}");
            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                DescriptionString = "Deleting a GPTThread",
                AcceptAction = text =>
                {
                    actor.OutputHandler.Send($"You delete the {thread.Name.ColourName()} GPTThread.");
                    using (new FMDB())
                    {
                        GPTThread dbitem = FMDB.Context.GPTThreads.Find(thread.Id);
                        if (dbitem == null)
                        {
                            return;
                        }

                        FMDB.Context.GPTThreads.Remove(dbitem);
                        FMDB.Context.SaveChanges();
                    }
                },
                RejectAction = text =>
                {
                    actor.OutputHandler.Send($"You decide not to delete the {thread.Name.ColourName()} GPTThread.");
                },
                ExpireAction = () =>
                {
                    actor.OutputHandler.Send($"You decide not to delete the {thread.Name.ColourName()} GPTThread.");
                }
            }), TimeSpan.FromSeconds(120));
        }
    }

    private static void GPTCreate(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to your new model?");
            return;
        }

        string name = ss.PopSpeech();
        using (new FMDB())
        {
            if (FMDB.Context.GPTThreads.Any(x => x.Name == name))
            {
                actor.OutputHandler.Send(
                    $"There is already a GPTThread called {name.ColourName()}. Names must be unique.");
                return;
            }
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(
                "What should be the temperature of this model? Numbers between 0.3 and 2.0 are common, with higher numbers meaning more randomness.");
            return;
        }

        if (!double.TryParse(ss.PopSpeech(), out double temperature) || temperature < 0)
        {
            actor.OutputHandler.Send("That is not a valid temperature.");
            return;
        }

		string modelText = ss.SafeRemainingArgument;
		GPTLookupModels(actor, models =>
		{
			if (string.IsNullOrWhiteSpace(modelText))
			{
				actor.OutputHandler.Send($"Which GPT Model should your thread use? Valid choices are {models.Select(x => x.ColourName()).ListToString()}.");
				return;
			}

			actor.OutputHandler.Send("Enter a prompt for GPT below:");
			actor.EditorMode(PostActionCreate, CancelActionCreate, 1.0, null, EditorOptions.None,
				new object[] { name, temperature, modelText, actor });
		});
    }

    private static void CancelActionCreate(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to create a new GPTThread.");
    }

    private static void PostActionCreate(string text, IOutputHandler handler, object[] args)
    {
        using (new FMDB())
        {
			string name = (string)args[0];
			if (FMDB.Context.GPTThreads.Any(x => x.Name == name))
			{
				handler.Send($"There is already a GPTThread called {name.ColourName()}. Names must be unique.");
				return;
			}

            GPTThread dbitem = new()
            {
                Name = name,
                Temperature = (double)args[1],
                Model = (string)args[2],
                Prompt = text
            };
            FMDB.Context.GPTThreads.Add(dbitem);
            FMDB.Context.SaveChanges();
            handler.Send($"You create GPTThread #{dbitem.Id.ToString("N0", (ICharacter)args[3])} {dbitem.Name.ColourName()}.");
        }
    }

    private static void GPTList(ICharacter actor, StringStack ss)
    {
        using (new FMDB())
        {
            actor.OutputHandler.Send(StringUtilities.GetTextTable(
                FMDB.Context.GPTThreads.Include(x => x.Messages).Select(x => new[]
                {
                    x.Id.ToString("N0", actor),
                    x.Name,
                    x.Model,
                    x.Temperature.ToString("N2", actor),
                    x.Messages.Count.ToString("N0", actor)
                }),
                new List<string>
                {
                    "Id",
                    "Name",
                    "Model",
                    "Temperature",
                    "Messages"
                },
                actor,
                colour: Telnet.BoldOrange
            ));
        }
    }
}
