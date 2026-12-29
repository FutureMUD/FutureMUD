using ExpressionEngine;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Decorators;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Character.Heritage;
using MudSharp.Accounts;
using MudSharp.Communication.Language;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;
using MudSharp.RPG.Merits;
using System.Globalization;
using TimeZoneConverter;

#nullable enable
#nullable disable warnings

namespace MudSharp.Commands.Modules;

internal class CharacterInformationModule : Module<ICharacter>
{
    private CharacterInformationModule()
        : base("Character Information")
    {
        IsNecessary = true;
    }

    public override int CommandsDisplayOrder => 7;

    public static CharacterInformationModule Instance { get; } = new();

    private const string SetCommandHelp = @"The SET command is used to control various character and account settings. Using the syntax #3set#0 on its own will show you your current settings.

Note that this command does not cover combat settings, and you should see the #3combat set#0 command for more information on those.

The syntax for editing the settings is as follows:

	#3set wrap <normal> <text>#0 - sets the wrap width of ordinary text and text blocks. Usually the second argument should be smaller than the first
	#3set page <length>#0 - sets the number of lines before one requires the use of the #3more#0 command
	#3set unicode#0 - toggles unicode mode on or off
	#3set hints#0 - toggles showing hint echoes
	#3set msp#0 - toggles msp support on or off
	#3set mccp#0 - toggles mccp support on or off
	#3set culture <culture>#0 - changes your out of character culture - e.g. #6en-us#0 or #6fr-fr#0
	#3set timezone <timezone>#0 - changes your out of character timezone. Use #3set timezone ?#0 to show a list
	#3set units <unit system>#0 - changes your unit preferences - e.g. imperial or metric
	#3set currency <currency>#0 - changes the currency you use in economic transactions
	#3set combatbrief#0 - toggles the hiding of combat messages not applying to you
	#3set writing <styles>#0 - sets what style of writing you use. See #3show writingstyles#0
	#3set brief#0 - toggles whether to show room descriptions or not
	#3set prompt full|classic|brief|fullbrief|speaking|stealth|position|magic#0 - sets which prompt you prefer to see
	#3set roomtabs#0 - toggles tabs at the beginning of room descriptions
	#3set roomadditions#0 - toggles coded room description additions (weather, light, temp etc) being on new lines
	#3set newlines#0 - toggles newlines between multiple echoes between prompts
	#3set names none|brackets|replace#0 - sets name replacement overlay options
	#3set mercy#0 - toggles showing no mercy (accepting or not accepting surrender in combat)
	#3set lawful#0 - toggles acting lawfully and preventing actions that would criminalise you
	#3set autotarget#0 - toggles automatically reacquiring combat targets when your current one is incapacitated

Additionally, admins can use the following options:

	#3set telepathy#0 - toggles admin telepathy (seeing player thoughts and feelings)";

    [PlayerCommand("Set", "set")]
    [HelpInfo("set", SetCommandHelp, AutoHelp.HelpArg)]
    protected static void Set(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        StringBuilder sb = new();
        if (ss.IsFinished)
        {
            sb.AppendLine("Account Settings:".Colour(Telnet.Cyan));
            sb.AppendLine();
            sb.AppendLine(
                $"Line Wrap Width: {actor.Account.LineFormatLength.ToString("N0", actor).Colour(Telnet.Green)} (Ordinary) - {actor.Account.InnerLineFormatLength.ToString("N0", actor).Colour(Telnet.Green)} (Text Blocks)");
            sb.AppendLine($"Page Length: {actor.Account.PageLength.ToString().Colour(Telnet.Green)}");
            sb.AppendLine($"Unicode: {actor.Account.UseUnicode.ToString().Colour(Telnet.Green)}");
            sb.AppendLine($"Mud Sound Protocol (MSP): {actor.Account.UseUnicode.ToString().Colour(Telnet.Green)}");
            sb.AppendLine(
                $"Mud Client Compression Protocol (MCCP): {actor.Account.UseUnicode.ToString().Colour(Telnet.Green)}");
            sb.AppendLine($"Culture: {actor.Account.Culture.ToString().Colour(Telnet.Green)}");
            sb.AppendLine($"Timezone: {actor.Account.TimeZone.ToString().Colour(Telnet.Green)}");
            sb.AppendLine($"Unit Preference: {actor.Account.UnitPreference.Colour(Telnet.Green)}");
            sb.AppendLine($"Prompt Type: {actor.Account.PromptType.Describe().Colour(Telnet.Green)}");
            sb.AppendLine($"Show Hints: {actor.Account.HintsEnabled.ToColouredString()}");
            sb.AppendLine($"Tabs in Room Descs: {actor.Account.TabRoomDescriptions.ToString().Colour(Telnet.Green)}");
            sb.AppendLine(
                $"Room Desc Additions on New Line: {actor.Account.CodedRoomDescriptionAdditionsOnNewLine.ToColouredString()}");
            sb.AppendLine(
                $"Newlines between multiple echoes: {actor.Account.AppendNewlinesBetweenMultipleEchoesPerPrompt.ToColouredString()}");
            sb.AppendLine(
                $"Character Name Overlays: {actor.Account.CharacterNameOverlaySetting.DescribeEnum().ColourValue()}");
            sb.AppendLine($"Acting Lawfully: {actor.Account.ActLawfully.ToColouredString()}");
            sb.AppendLine($"Auto Reacquire Combat Targets: {actor.Account.AutoReacquireTargets.ToColouredString()}");
            sb.AppendLine();
            sb.AppendLine("Character Settings:".Colour(Telnet.Cyan));
            sb.AppendLine();
            sb.AppendLine($"Writing Style: {actor.WritingStyle.Describe().Colour(Telnet.Green)}");
            sb.AppendLine($"Currency: {actor.Currency?.Name.Colour(Telnet.Green)}");
            sb.AppendLine($"Showing Mercy: {(!actor.NoMercy).ToColouredString()}");
            if (actor.IsAdministrator())
            {
                sb.AppendLine(
                    $"Admin Telepathy: {actor.Effects.Any(x => x is AdminTelepathy).ToString().Colour(Telnet.Green)}");
            }

            sb.AppendLine(
                $"Brief Combat Mode: {(actor.BriefCombatMode ? "True".Colour(Telnet.Green) : "False".Colour(Telnet.Red))}");
            sb.AppendLine(
                $"Brief Room Descriptions: {(actor.BriefRoomDescs ? "True".Colour(Telnet.Green) : "False".Colour(Telnet.Red))}");
            sb.AppendLine();
            sb.AppendLine("Note - for combat settings, see COMBAT HELP.".Colour(Telnet.Yellow));

            actor.Send(sb.ToString());
            return;
        }

        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "roomtabs":
                actor.Account.TabRoomDescriptions = !actor.Account.TabRoomDescriptions;
                actor.Send(
                    $"You will {(actor.Account.TabRoomDescriptions ? "now" : "no longer")} see tabs at the beginning of room descriptions");
                return;
            case "mercy":
                actor.NoMercy = !actor.NoMercy;
                actor.OutputHandler.Send(
                    $"You will {(actor.NoMercy ? "no longer" : "now")} show mercy to your foes in combat.");
                return;
            case "roomaddition":
            case "addition":
            case "additions":
            case "roomadditions":
                actor.Account.CodedRoomDescriptionAdditionsOnNewLine =
                    !actor.Account.CodedRoomDescriptionAdditionsOnNewLine;
                actor.Send(
                    $"You will {(actor.Account.CodedRoomDescriptionAdditionsOnNewLine ? "now" : "no longer")} see coded room descriptions like light levels on new lines.");
                return;
            case "newlines":
            case "newline":
                actor.Account.AppendNewlinesBetweenMultipleEchoesPerPrompt =
                    !actor.Account.AppendNewlinesBetweenMultipleEchoesPerPrompt;
                actor.OutputHandler.Send(
                    $"You will {(actor.Account.AppendNewlinesBetweenMultipleEchoesPerPrompt ? "now" : "no longer")} see additional new lines between echoes when you get multipler per prompt.");
                return;
            case "lawful":
                actor.Account.ActLawfully = !actor.Account.ActLawfully;
                actor.OutputHandler.Send(
                    $"You will {(actor.Account.ActLawfully ? "now" : "no longer")} act lawfully and refuse to do criminal actions.");
                return;
            case "names":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send(
                        @"Which setting do you want for displaying names with short descriptions? The valid options are:

	#3none#0 - do not display names with short descriptions
	#3brackets#0 - display the name in brackets after the short description
	#3replace#0 - replace the short description with the name".SubstituteANSIColour());
                    return;
                }

                switch (ss.SafeRemainingArgument.ToLowerInvariant())
                {
                    case "none":
                    case "off":
                        actor.Account.CharacterNameOverlaySetting = Accounts.CharacterNameOverlaySetting.None;
                        actor.OutputHandler.Send(
                            "You will no longer see any names added to or replacing short descriptions.");
                        return;
                    case "brackets":
                    case "bracket":
                    case "after":
                        actor.Account.CharacterNameOverlaySetting =
                            Accounts.CharacterNameOverlaySetting.AppendWithBrackets;
                        actor.OutputHandler.Send(
                            "You will now see names appended after short descriptions in brackets.");
                        return;
                    case "replace":
                    case "substitute":
                        actor.Account.CharacterNameOverlaySetting = Accounts.CharacterNameOverlaySetting.Replace;
                        actor.OutputHandler.Send("You will now see names instead of short descriptions.");
                        return;
                }

                actor.OutputHandler.Send("The valid options are none, brackets and replace.");
                return;
            case "hints":
                actor.Account.HintsEnabled = !actor.Account.HintsEnabled;
                actor.OutputHandler.Send($"You will {actor.Account.HintsEnabled.NowNoLonger()} see hint echoes.");
                return;
            case "autoreaquire":
            case "autotarget":
                actor.Account.AutoReacquireTargets = !actor.Account.AutoReacquireTargets;
                actor.OutputHandler.Send($"You will {actor.Account.AutoReacquireTargets.NowNoLonger()} automatically acquire new targets when your current target is incapacitated.");
                return;
            case "prompt":
                switch (ss.PopSpeech().ToLowerInvariant())
                {
                    case "full":
                        actor.Account.PromptType &= ~PromptType.Classic;
                        actor.Account.PromptType &= ~PromptType.FullBrief;
                        actor.Account.PromptType &= ~PromptType.Brief;
                        actor.Account.PromptType |= PromptType.Full | PromptType.PositionInfo;
                        actor.Send("You now use the full, verbose prompt.");
                        return;
                    case "classic":
                        actor.Account.PromptType &= ~PromptType.Full;
                        actor.Account.PromptType &= ~PromptType.FullBrief;
                        actor.Account.PromptType &= ~PromptType.Brief;
                        actor.Account.PromptType |= PromptType.Classic;
                        actor.Send("You now use a classic RPI-Engine style prompt.");
                        return;
                    case "fullbrief":
                        actor.Account.PromptType &= ~PromptType.Classic;
                        actor.Account.PromptType &= ~PromptType.Full;
                        actor.Account.PromptType &= ~PromptType.Brief;
                        actor.Account.PromptType |= PromptType.FullBrief;
                        actor.Send("You now use an abbreviated version of the verbose prompt.");
                        return;
                    case "brief":
                        actor.Account.PromptType &= ~PromptType.Classic;
                        actor.Account.PromptType &= ~PromptType.Full;
                        actor.Account.PromptType &= ~PromptType.FullBrief;
                        actor.Account.PromptType |= PromptType.Brief;
                        actor.Send("You will now use a totally minimal prompt.");
                        return;
                    case "speaking":
                    case "speak":
                    case "language":
                        if (actor.Account.PromptType.HasFlag(PromptType.SpeakInfo))
                        {
                            actor.Account.PromptType &= ~PromptType.SpeakInfo;
                            actor.Send("You will no longer see what language you're speaking in your prompt.");
                        }
                        else
                        {
                            actor.Account.PromptType |= PromptType.SpeakInfo;
                            actor.Send("You will now see what language you're speaking in your prompt.");
                        }

                        return;
                    case "position":
                        if (actor.Account.PromptType.HasFlag(PromptType.PositionInfo))
                        {
                            actor.Account.PromptType &= ~PromptType.PositionInfo;
                            actor.Send("You will no longer see Position info in Full, FullBrief or Classic mode.");
                        }
                        else
                        {
                            actor.Account.PromptType |= PromptType.PositionInfo;
                            actor.Send("You will now see Position info in Full, FullBrief or Classic mode.");
                        }

                        return;
                    case "sneak":
                    case "sneaking":
                    case "stealth":
                    case "hiding":
                    case "hide":
                        if (actor.Account.PromptType.HasFlag(PromptType.StealthInfo))
                        {
                            actor.Account.PromptType &= ~PromptType.StealthInfo;
                            actor.Send("You will no longer see the sneaking field when hiding.");
                        }
                        else
                        {
                            actor.Account.PromptType |= PromptType.StealthInfo;
                            actor.Send(
                                "You will now have a sneaking status field when hiding in Full, FullBrief or Classic mode.");
                        }

                        return;
                    case "magic":
                        if (!actor.Capabilities.Any())
                        {
                            goto default;
                        }

                        if (actor.Account.PromptType.HasFlag(PromptType.IncludeMagic))
                        {
                            actor.Account.PromptType &= ~PromptType.IncludeMagic;
                            actor.OutputHandler.Send("You will no longer see magic resources in the prompt.");
                        }
                        else
                        {
                            actor.Account.PromptType |= PromptType.IncludeMagic;
                            actor.OutputHandler.Send("You will now see magic resources in the prompt.");
                        }

                        return;
                    default:
                        if (ss.IsFinished)
                        {
                            StringBuilder promptb = new();
                            if (actor.Account.PromptType == 0 || actor.Account.PromptType.HasFlag(PromptType.Full))
                            {
                                promptb.Append("Your prompt mode is: #6Full#0\n");
                            }
                            else if (actor.Account.PromptType.HasFlag(PromptType.FullBrief))
                            {
                                promptb.Append("Your prompt mode is: #6Brief#0\n");
                            }
                            else if (actor.Account.PromptType.HasFlag(PromptType.Classic))
                            {
                                promptb.Append("Your prompt mode is: #6Classic#0\n");
                            }

                            promptb.AppendLine(actor.Account.PromptType.HasFlag(PromptType.SpeakInfo)
                                ? "Speaking Field: #2Enabled#0"
                                : "Speaking Field: #1Disabled#0");
                            if (actor.Account.PromptType.HasFlag(PromptType.PositionInfo) &&
                                (actor.Account.PromptType.HasFlag(PromptType.Full) ||
                                 actor.Account.PromptType.HasFlag(PromptType.FullBrief)))
                            {
                                promptb.AppendLine("Position Field: #2Enabled#0");
                            }
                            else
                            {
                                promptb.AppendLine("Position Field: #1Disabled#0");
                            }

                            promptb.AppendLine(actor.Account.PromptType.HasFlag(PromptType.StealthInfo)
                                ? "Stealth Field: #2Enabled#0"
                                : "Stealth Field: #1Disabled#0");
                            actor.Send(promptb.ToString().SubstituteANSIColour());
                        }
                        else
                        {
                            List<string> options = new()
                            { "full", "brief", "fullbrief", "classic", "language", "stealth", "position" };
                            if (actor.Capabilities.Any())
                            {
                                options.Add("magic");
                            }
                            actor.OutputHandler.Send($"That is not a valid type of prompt preference to set. Select {options.Select(x => x.ColourName()).ListToString(conjunction: "or ")}.");
                        }

                        return;
                }
            case "telepathy":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }

                if (actor.Effects.Any(x => x is AdminTelepathy))
                {
                    actor.RemoveAllEffects(x => x is AdminTelepathy);
                    actor.Send("You will no longer tune into player thoughts.");
                    return;
                }

                actor.AddEffect(new AdminTelepathy(actor));
                actor.Send("You are now tuned into player thoughts.");
                return;
            case "wrap":
            case "line":
            case "linewidth":
            case "width":
                if (ss.IsFinished)
                {
                    actor.Send("What width do you want text to wrap at?");
                    return;
                }

                if (!int.TryParse(ss.PopSpeech(), out int outerWrap))
                {
                    actor.Send("You must enter a number for your wrap width.");
                    return;
                }

                if (ss.IsFinished)
                {
                    actor.Send("What width do you want large blocks of text to?");
                    return;
                }

                if (!int.TryParse(ss.PopSpeech(), out int innerWrap))
                {
                    actor.Send("You must enter a number for your wrap width.");
                    return;
                }

                if (outerWrap < 50 || innerWrap < 50)
                {
                    actor.Send("The minimum wrap width is 50.");
                    return;
                }

                actor.Account.LineFormatLength = outerWrap;
                actor.Account.InnerLineFormatLength = innerWrap;
                actor.Send($"You set your wrap width to {outerWrap.ToString("N0", actor).ColourValue()} for ordinary text and {innerWrap.ToString("N0", actor).ColourValue()} for text blocks.");
                return;
            case "page":
                if (ss.IsFinished)
                {
                    actor.Send("What number of lines do you want to break pages at?");
                    return;
                }

                if (!int.TryParse(ss.PopSpeech(), out int pageLength))
                {
                    actor.Send("You must enter a number for your page length.");
                    return;
                }

                if (pageLength < 10)
                {
                    actor.Send("The minimum page length is 10.");
                    return;
                }

                actor.Account.PageLength = pageLength;
                actor.OutputHandler.Send($"You set your page length to {pageLength.ToString("N0", actor).ColourValue()}.");
                return;
            case "unicode":
                actor.Send(actor.Account.UseUnicode
                    ? "You will no longer use unicode."
                    : "You will now use unicode.");
                actor.Account.UseUnicode = !actor.Account.UseUnicode;
                return;
            case "culture":
                if (ss.IsFinished)
                {
                    actor.Send("Which culture do you want to use?");
                    return;
                }

                CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);
                string culturePick = ss.PopSpeech();
                if (!cultures.Any(x => x.Name.Equals(culturePick, StringComparison.InvariantCultureIgnoreCase)))
                {
                    actor.Send("That is not a valid culture for you to select.");
                    return;
                }

                actor.Account.Culture =
                    cultures.First(x => x.Name.Equals(culturePick, StringComparison.InvariantCultureIgnoreCase));
                actor.Send("You will now use the {0} culture.",
                    actor.Account.Culture.EnglishName.Colour(Telnet.Green));
                return;
            case "timezone":
                if (ss.IsFinished)
                {
                    actor.Send("Which timezone do you want to use?");
                    return;
                }

                TimeZoneInfo timezone;
                try
                {
                    timezone = TZConvert.GetTimeZoneInfo(ss.SafeRemainingArgument);
                }
                catch (TimeZoneNotFoundException)
                {
                    actor.Send("There is no such timezone.");
                    return;
                }

                actor.Account.TimeZone = timezone;
                actor.Send("You will now use the {0} timezone.",
                    actor.Account.TimeZone.DisplayName.Colour(Telnet.Green));
                return;
            case "units":
                List<string> unitSystems = actor.Gameworld.UnitManager.Units.Select(x => x.System).Distinct().ToList();
                if (ss.IsFinished)
                {
                    actor.Send("You must select one of the following options: {0}",
                        unitSystems.Select(x => x.Colour(Telnet.Green)).ListToString(conjunction: "or "));
                    return;
                }

                string unitChoice = ss.PopSpeech();
                if (!unitSystems.Any(x => x.Equals(unitChoice, StringComparison.InvariantCultureIgnoreCase)))
                {
                    actor.Send("You must select one of the following options: {0}",
                        unitSystems.Select(x => x.Colour(Telnet.Green)).ListToString(conjunction: "or "));
                    return;
                }

                actor.Account.UnitPreference = unitChoice.ToLowerInvariant().Proper();
                actor.Send("You will now use the {0} system for display of units.",
                    unitChoice.ProperSentences().Colour(Telnet.Green));
                return;
            case "writing":
                if (ss.IsFinished)
                {
                    actor.Send("What writing style do you wish to adopt?");
                    return;
                }

                WritingStyleDescriptors newStyle = WritingStyleDescriptors.None;
                string text = ss.PopSpeech();
                WritingStyleDescriptors value = WritingStyleDescriptors.None.Parse(text);
                if (value == WritingStyleDescriptors.None)
                {
                    actor.Send("There is no such writing style. See SHOW WRITINGSTYLES.");
                    return;
                }

                if (value.IsMachineDescriptor() && !actor.IsAdministrator())
                {
                    actor.Send("Only machines can write with the necessary precision to adopt that writing style.");
                    return;
                }

                if (value.MinimumHandwritingSkill() >
                    actor.TraitValue(actor.Gameworld.Traits.Get(actor.Gameworld.GetStaticLong("HandwritingSkillId"))))
                {
                    actor.Send(
                        $"Your {actor.Gameworld.Traits.Get(actor.Gameworld.GetStaticLong("HandwritingSkillId")).Name} skill is not high enough to adopt that handwriting style.");
                    return;
                }

                if (ss.IsFinished)
                {
                    actor.WritingStyle = value;
                    actor.Send($"Your handwriting style is now {actor.WritingStyle.Describe().Colour(Telnet.Green)}.");
                    return;
                }

                newStyle = value;
                value = WritingStyleDescriptors.None.Parse(ss.PopSpeech());
                if (value == WritingStyleDescriptors.None)
                {
                    actor.Send("There is no such writing style. See SHOW WRITINGSTYLES.");
                    return;
                }

                if (value.IsMachineDescriptor() && !actor.IsAdministrator())
                {
                    actor.Send("Only machines can write with the necessary precision to adopt that writing style.");
                    return;
                }

                if (value.IsModifierDescriptor())
                {
                    actor.Send(
                        "If you specify a second writing style, it can only be a non-modifier style. See SHOW WRITINGSTYLES.");
                    return;
                }

                if (value.MinimumHandwritingSkill() >
                    actor.TraitValue(actor.Gameworld.Traits.Get(actor.Gameworld.GetStaticLong("HandwritingSkillId"))))
                {
                    actor.Send(
                        $"Your {actor.Gameworld.Traits.Get(actor.Gameworld.GetStaticLong("HandwritingSkillId")).Name} skill is not high enough to adopt that handwriting style.");
                    return;
                }

                newStyle |= value;
                actor.WritingStyle = newStyle;
                actor.Send($"Your handwriting style is now {actor.WritingStyle.Describe().Colour(Telnet.Green)}.");
                return;
            case "combatbrief":
                actor.BriefCombatMode = !actor.BriefCombatMode;
                actor.Send(
                    $"You will {(!actor.BriefCombatMode ? "no longer" : "now")} hide messages that do not pertain to you or people you are targeting in combat.");
                actor.Changed = true;
                return;
            case "brief":
                actor.BriefRoomDescs = !actor.BriefRoomDescs;
                actor.Send(
                    $"You will {(actor.BriefRoomDescs ? "no longer" : "now")} see full room descriptions as you move about.");
                actor.Changed = true;
                return;
            case "currency":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send($"Which currency do you want to use?\nThe available currencies are {actor.Gameworld.Currencies.Select(x => x.Name.ColourValue()).ListToString()}.");
                    return;
                }
                ICurrency currency = actor.Gameworld.Currencies.GetByIdOrName(ss.SafeRemainingArgument);
                if (currency is null)
                {
                    actor.OutputHandler.Send("There is no such currency.");
                    return;
                }

                actor.Currency = currency;
                actor.OutputHandler.Send($"You will now use the {currency.Name.ColourName()} currency in financial transactions.");
                return;
            default:
                actor.OutputHandler.Send(SetCommandHelp.SubstituteANSIColour());
                return;
        }
    }

    [PlayerCommand("Consider", "consider", "con")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("consider", @"The #3consider#0 command gives you observational details about a visible character that may not be obvious from their description, including approximate height, weight, relative build, and—where your character can infer it—age or ethnicity.

The syntax is:

	#3consider <target>#0

The alias #3con#0 works the same way.", AutoHelp.HelpArgOrNoArg)]
    protected static void Consider(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string arg = ss.PopSpeech();

        ICharacter target = actor.TargetActor(arg);
        if (target == null)
        {
            actor.OutputHandler.Send("You do not see them here to consider.");
            return;
        }

        Gendering gender = target.ApparentGender(actor);
        StringBuilder sb = new();
        sb.AppendLine($"You consider {target.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreSelf)}:");
        sb.AppendLine();
        if (target.Race == actor.Race || actor.IsAdministrator())
        {
            double age = target.AgeInYears + 0.001;
            sb.AppendLine(
                $"{gender.Subjective(true)}{(gender == Indeterminate.Instance ? " are" : " is ")}between {(Math.Floor(age / 5.0) * 5).ToString("N0", actor).ColourValue()} and {(Math.Ceiling(age / 5.0) * 5).ToString("N0", actor).ColourValue()} years old, making {gender.Objective()} {target.AgeCategory.DescribeEnum(true).A_An(false, Telnet.Green)}.");
        }

        sb.AppendLine(
            $"{gender.Subjective(true)} {gender.Is()} about {actor.Gameworld.UnitManager.Describe(target.Height, UnitType.Length, actor).ColourValue()} tall and {target.DescribeCharacteristic("Height", actor.Body).IfEmpty("of similar height").ColourValue()} relative to you.");
        sb.AppendLine(
            $"{gender.Subjective(true)} {(gender.UseThirdPersonVerbForms ? "weighs" : "weigh")} about {actor.Gameworld.UnitManager.DescribeMostSignificant(target.Weight, UnitType.Mass, actor).ColourValue()}.");
		if (actor.Gameworld.GetStaticBool("EnableWearableSizing") &&
		    actor.Gameworld.FutureProgs.Get(actor.Gameworld.GetStaticLong("DefaultWearableScalarSizeProg")) is { } sizingProg)
		{
			var originalBody = target.Body;
			var garmentSize = sizingProg.ExecuteDouble(target);
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !ReferenceEquals(target.Body, originalBody)) return;
			if (double.IsFinite(garmentSize) && garmentSize >= 0)
				sb.AppendLine($"For garment fitting, {gender.Subjective()} {gender.Is()} size {garmentSize.ToString("N0", actor).ColourValue()}.");
		}
        if (actor.Race.SameRace(target.Race) || target.Race.SameRace(actor.Race) || actor.IsAdministrator())
        {
            sb.AppendLine($"You'd guess their ethnicity to be {target.Ethnicity.Name.ColourValue()}.");
        }

        string consider = target.GetConsiderString(actor);
        if (!string.IsNullOrWhiteSpace(consider))
        {
            sb.AppendLine(consider);
        }

        actor.OutputHandler.Send(sb.ToString(), nopage: true);
    }

    [PlayerCommand("SkillCategories", "skillcategories")]
    [HelpInfo("skillcategories", @"The #3skillcategories#0 command lists your visible skills and current levels grouped by their skill category. It is useful for discovering the category names accepted by #3skills <category>#0.

The syntax is:

	#3skillcategories#0", AutoHelp.HelpArg)]
    protected static void SkillCategories(ICharacter actor, string input)
    {
        StringBuilder sb = new();
        bool adminMode = actor.IsAdministrator();
        foreach (IGrouping<string, ITrait> group in actor.TraitsOfType(TraitType.Skill).Where(x => !x.Hidden).GroupBy(x => x.Definition.Group)
                                   .OrderBy(x => x.Key))
        {
            if (sb.Length > 0)
            {
                sb.AppendLine();
            }

            sb.AppendLine($"Category: {group.Key.TitleCase()}".GetLineWithTitle(actor.LineFormatLength,
                actor.Account.UseUnicode, Telnet.Green, Telnet.Cyan));
            sb.AppendLine();
            List<string> categorySkills = new();
            foreach (ITrait skill in group.OrderBy(x => x.Definition.Name))
            {
                categorySkills.Add(
                    $"{skill.Definition.Name.TitleCase().RawTextPadRight(15)} {(adminMode ? CurrentMaxDecorator.Instance.Decorate(skill, actor) : actor.GetTraitDecorated(skill.Definition))}");
            }

            sb.Append(categorySkills.SplitTextIntoColumns((uint)actor.LineFormatLength / 40,
                (uint)actor.LineFormatLength));
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Skills", "skills", "sk", "ski", "skil")]
    [HelpInfo("skills", @"The #3skills#0 command lists your visible skills and their current levels. Use a category name to narrow the list; #3skillcategories#0 displays the available categories. Administrators may instead name a visible character to inspect that character's skills.

The syntax is:

	#3skills#0
	#3skills <category>#0
	#3skills <target>#0 - administrators only

The aliases #3sk#0, #3ski#0 and #3skil#0 work the same way.", AutoHelp.HelpArg)]
    protected static void Skills(ICharacter actor, string input)
    {
        bool adminMode = actor.IsAdministrator();
        StringStack ss = new(input.RemoveFirstWord());
        string arg = ss.PopSpeech();
        if (arg.Length == 0)
        {
            actor.OutputHandler.Send("Skills:\n\n" +
                                     actor.Body.Traits
                                          .Where(x => x.Definition.TraitType == TraitType.Skill && !x.Hidden)
                                          .OrderBy(x => x.Definition.Name)
                                          .Select(
                                              x =>
                                                  x.Definition.Name.TitleCase().RawTextPadRight(15) +
                                                  (adminMode
                                                      ? CurrentMaxDecorator.Instance.Decorate(x, actor)
                                                      : actor.Body.GetTraitDecorated(x.Definition)))
                                          //.ArrangeStringsOntoLines(3, (uint)actor.LineFormatLength)
                                          .SplitTextIntoColumns((uint)actor.LineFormatLength / 40,
                                              (uint)actor.LineFormatLength, 2)
                , nopage: true
            );
        }
        else
        {
            if (actor.IsAdministrator())
            {
                ICharacter target = actor.TargetActor(arg);
                if (target == null)
                {
                    actor.Send("You do not see anyone like that to check the skills of.");
                    return;
                }

                actor.SendNoPage("{0} Skills:\n\n{1}", target.HowSeen(actor, true, DescriptionType.Possessive),
                    target.Body.Traits
                          .Where(x => x.Definition.TraitType == TraitType.Skill && !x.Hidden)
                          .OrderBy(x => x.Definition.Name)
                          .Select(
                              x =>
                                  x.Definition.Name.TitleCase().ColourName().RawTextPadRight(12) +
                                  (adminMode
                                      ? CurrentMaxDecorator.Instance.Decorate(x, target)
                                      : target.Body.GetTraitDecorated(x.Definition)))
                          .ArrangeStringsOntoLines(Math.Max(1, (uint)actor.LineFormatLength / 30),
                              (uint)actor.LineFormatLength));
                return;
            }

            if (
                actor.Body.Traits.Any(
                    x =>
                        x.Definition.TraitType == TraitType.Skill &&
                        x.Definition.Group.ToLowerInvariant() == arg.ToLowerInvariant()))
            {
                actor.OutputHandler.Send($"Skills for Category ({arg.Proper().ColourName()}):\n\n" +
                                         actor.TraitsOfType(TraitType.Skill)
                                              .Where(x => !x.Hidden && x.Definition.Group.EqualTo(arg))
                                              .OrderBy(x => x.Definition.Name)
                                              .Select(
                                                  x =>
                                                      x.Definition.Name.TitleCase().ColourName().RawTextPadRight(12) +
                                                      actor.Body.GetTraitDecorated(x.Definition)
                                                           .RawTextPadLeft(10)
                                                           .RawTextPadRight(11))
                                              .ArrangeStringsOntoLines(Math.Max(1, (uint)actor.LineFormatLength / 30),
                                                  (uint)actor.LineFormatLength)
                );
            }
            else
            {
                actor.OutputHandler.Send("You do not have any skills in the " + arg.Colour(Telnet.Cyan) +
                                         " category.");
            }
        }
    }

    [PlayerCommand("SkillAudit", "skillaudit", "saudit")]
    [HelpInfo("skillaudit", @"The #3skillaudit#0 command gives a detailed report on each visible skill's current improvement prospects. It identifies the minimum practical and theoretical difficulties at which the skill can still improve, or reports when it cannot improve further. Administrators may supply a visible character to inspect.

The syntax is:

	#3skillaudit#0
	#3skillaudit <visible character>#0 - administrators only

The alias #3saudit#0 works the same way.", AutoHelp.HelpArg)]
    protected static void SkillAudit(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ICharacter subject = actor;
        if (!ss.IsFinished)
        {
            if (!actor.IsAdministrator())
            {
                actor.OutputHandler.Send("You can only inspect another character's skill progression if you are an administrator.");
                return;
            }

            subject = actor.TargetActor(ss.SafeRemainingArgument);
            if (subject == null)
            {
                actor.OutputHandler.Send("You do not see anyone like that to audit.");
                return;
            }
        }

        StringBuilder sb = new();
        sb.AppendLine($"Full skill audit for {subject.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreSelf)}:");
        List<Difficulty> difficulties = Enum.GetValues<Difficulty>().ToList();
        foreach (IGrouping<string, ITrait> group in subject.TraitsOfType(TraitType.Skill).Where(x => !x.Hidden)
                                   .GroupBy(x => x.Definition.Group).OrderBy(x => x.Key))
        {
            sb.AppendLine();
            sb.AppendLine($"Category: {group.Key.TitleCase()}".GetLineWithTitle(actor.LineFormatLength,
                actor.Account.UseUnicode, Telnet.Green, Telnet.Cyan));
            sb.AppendLine();
            foreach (ITrait trait in group.OrderBy(x => x.Definition.Name))
            {
                if (trait.Definition is not ISkillDefinition skillDefinition)
                {
                    continue;
                }

                if (trait is TheoreticalSkill theoretical)
                {
                    sb.AppendLine($"\t{skillDefinition.Name.ColourName()} has practical {theoretical.PracticalValue.ToString("0.##", actor)} and theoretical {theoretical.TheoreticalValue.ToString("0.##", actor)} training.");
                }

                Difficulty? minDifficultyPractical = null;
                Difficulty? minDifficultyTheory = null;
                foreach (Difficulty difficulty in difficulties)
                {
                    if (difficulty == Difficulty.Impossible)
                    {
                        break;
                    }

                    if (skillDefinition.Improver.CanImprove(subject, trait, difficulty, TraitUseType.Practical,
                            true))
                    {
                        minDifficultyPractical = difficulty;
                        break;
                    }
                }

                foreach (Difficulty difficulty in difficulties)
                {
                    if (difficulty == Difficulty.Impossible)
                    {
                        break;
                    }

                    if (skillDefinition.Improver.CanImprove(subject, trait, difficulty, TraitUseType.Theoretical,
                            true))
                    {
                        minDifficultyTheory = difficulty;
                        break;
                    }
                }

                if (minDifficultyPractical is null)
                {
                    if (minDifficultyTheory is null)
                    {
                        sb.AppendLine($"\t{skillDefinition.Name.ColourName()} cannot be improved any further.");
                        continue;
                    }

                    sb.AppendLine(
                        $"\t{skillDefinition.Name.ColourName()} can only be improved in theoretical ability at minimum difficulty {minDifficultyTheory.DescribeEnum(true).ColourValue()}.");
                    continue;
                }

                if (minDifficultyTheory is null)
                {
                    sb.AppendLine(
                        $"\t{skillDefinition.Name.ColourName()} can only be improved in practical ability at minimum difficulty {minDifficultyPractical.DescribeEnum(true).ColourValue()}.");
                    continue;
                }

                if (minDifficultyTheory == minDifficultyPractical)
                {
                    sb.AppendLine(
                        $"\t{skillDefinition.Name.ColourName()} can only be improved at minimum difficulty {minDifficultyTheory.DescribeEnum(true).ColourValue()}.");
                    continue;
                }

                sb.AppendLine(
                    $"\t{skillDefinition.Name.ColourName()} can only be improved at a difficulty of {minDifficultyPractical.DescribeEnum(true).ColourValue()} for practical and {minDifficultyTheory.DescribeEnum(true).ColourValue()} for theory.");
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Knowledges", "knowledges")]
    [HelpInfo("knowledges", @"The knowledges command is used to view what knowledges your character has.

There are a few different ways to interact with this command:

	#3knowledges#0 - this shows all of your knowledges
	#3knowledges <category>#0 - this shows only knowledges you know from that category
	#3knowledges <category> <subcategory>#0 - this shows only knowledges you know from that category and subcategory

Additionally, admins can use these forms:

	#3knowledges *<who>#0 - this shows all of your target's knowledges
	#3knowledges *<who> <category>#0 - this shows only knowledges your target knows from that category
	#3knowledges *<who> <category> <subcategory>#0 - this shows only knowledges  your target knows from that category and subcategory", AutoHelp.HelpArg)]
    protected static void Knowledges(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ICharacter target = actor;
        if (!ss.IsFinished && actor.IsAdministrator() && ss.Peek()[0] == '*')
        {
            string targetText = ss.PopSpeech().RemoveFirstCharacter();
            target = long.TryParse(targetText, out long value)
                ? actor.Gameworld.TryGetCharacter(value, true)
                : actor.TargetActor(targetText);

            if (target == null)
            {
                actor.OutputHandler.Send("There is no such character to view knowledges of.");
                return;
            }
        }

        IEnumerable<ICharacterKnowledge> knowledges = target.CharacterKnowledges;

        if (!ss.IsFinished)
        {
            string type = ss.PopSpeech();
            knowledges =
                knowledges.Where(
                    x =>
                        x.Knowledge.KnowledgeType.StartsWith(type,
                            StringComparison.InvariantCultureIgnoreCase));
        }

        if (!ss.IsFinished)
        {
            string subtype = ss.PopSpeech();
            knowledges =
                knowledges.Where(
                    x =>
                        x.Knowledge.KnowledgeSubtype.StartsWith(subtype,
                            StringComparison.InvariantCultureIgnoreCase));
        }

        actor.OutputHandler.Send($@"{target.HowSeen(actor, true)} {(actor == target ? "know" : "knows")} the following knowledges:

{StringUtilities.GetTextTable(
                                     from knowledge in knowledges
                                     select new[]
                                     {
                                         knowledge.Knowledge.Name.Proper(),
                                         knowledge.Knowledge.Description.Proper(),
                                         knowledge.TimesTaught.ToString("N0", actor)
                                     },
                                     new[]
                                     {
                                         "Name",
                                         "Description",
                                         "Times Taught"
                                     },
                                     actor.LineFormatLength,
                                     colour: Telnet.Green,
                                     truncatableColumnIndex: 1,
                                     unicodeTable: actor.Account.UseUnicode
                                 )}

See {"help knowledges".Colour(Telnet.Yellow)} for more information.");
    }

    [PlayerCommand("Quirks", "merits", "flaws", "quirks")]
    [HelpInfo("quirks", @"The #3quirks#0 command lists your merits and flaws, including whether each conditional quirk currently applies. #3merits#0 and #3flaws#0 are aliases.

The syntax is:

	#3quirks#0", AutoHelp.HelpArg,
        @"The quirks command allows you to view yours or another's quirks (merits and flaws). It will also show you the status of those quirks and whether they currently apply or not, if they are conditional. 

The syntax is as follows:

	#3quirks#0 - see your own quirks
	#3quirks <target>#0 - see the quirks of a target")]
    protected static void Merits(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());

        ICharacter target = actor;
        if (!ss.IsFinished && actor.IsAdministrator())
        {
            target = actor.TargetActor(ss.PopSpeech());
            if (target == null)
            {
                actor.Send("You do not see anyone like that whose quirks you can view.");
                return;
            }
        }

        actor.OutputHandler.Send($@"Quirks for {target.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreSelf)}:

{target.Merits
                  .OfType<ICharacterMerit>()
                  .Where(x => x.DisplayInCharacterMeritsCommand(actor))
                  .Select(x =>
                      $"{x.Name.TitleCase()} ({(x.Applies(target) ? "In Effect".Colour(Telnet.Green) : "Inactive".Colour(Telnet.Red))})")
                  .ListToString(separator: "\n", conjunction: "", twoItemJoiner: "\n")}"
            );
    }

    [PlayerCommand("Score", "score", "sc", "sco", "scor")]
    [HelpInfo("score",
        @"The score command is a catch-all command used to show key information about your character and their status, like their hunger and thirst levels, languages, attributes, current name, currency etc.

The syntax is simply #3score#0.",
        AutoHelp.HelpArg,
        @"The score command is a catch-all command used to show key information about your character and their status, like their hunger and thirst levels, languages, attributes, current name, currency etc.

For admins, the syntax is simply #3score#0 to see your own score or #3score <target>#0 to see someone else's score."
        )]
    protected static void Score(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (actor.IsAdministrator() && !ss.IsFinished)
        {
            ICharacter targetActor = actor.TargetActor(ss.SafeRemainingArgument);
            if (targetActor == null)
            {
                actor.Send("You don't see anybody like that to view the score of.");
                return;
            }

            actor.OutputHandler.Send(targetActor.ShowScore(actor), nopage: true);
            return;
        }

        actor.OutputHandler.Send(actor.ShowScore(actor), nopage: true);
    }

    [PlayerCommand("Attributes", "attributes", "attr")]
    [HelpInfo("attributes",
        @"The attributes command is used to view your characters attributes. See the skills command for separate information on your character's skills.

The syntax is simply #3attributes#0.",
        AutoHelp.HelpArg,
        @"The attributes command is used to view your characters attributes. See the skills command for separate information on your character's skills.

The syntax is simply #3attributes#0 or #3attributes <target>#0 to see someone else's attributes.")]
    protected static void Attributes(ICharacter actor, string input)
    {
        ICharacter who = actor;
        StringStack ss = new(input.RemoveFirstWord());
        if (!ss.IsFinished && actor.IsAdministrator())
        {
            who = actor.TargetActorOrCorpse(ss.SafeRemainingArgument);
            if (who == null)
            {
                actor.OutputHandler.Send("You don't see anyone like that here.");
                return;
            }
        }

        StringBuilder sb = new();
        sb.AppendLine($"{(who == actor ? "You have" : $"{who.HowSeen(actor, true)} has")} the following attributes:");
        sb.AppendLine();
        foreach (IAttribute attribute in who.Body.Traits.OfType<IAttribute>().OrderBy(x => x.AttributeDefinition.DisplayOrder))
        {
            if (attribute.Hidden && !actor.IsAdministrator())
            {
                continue;
            }

            if (!attribute.AttributeDefinition.ShowInAttributeCommand)
            {
                continue;
            }

            if (attribute.AttributeDefinition.DisplayAsSubAttribute)
            {
                sb.AppendLine(
                    $"\t{(actor.Account.UseUnicode ? "→ " : "-> ")}{attribute.Definition.Name.TitleCase().ColourName()} ({attribute.AttributeDefinition.Alias.Proper()}): {attribute.Definition.Decorator.Decorate(attribute)}");
            }
            else
            {
                sb.AppendLine(
                    $"\t{attribute.Definition.Name.TitleCase().ColourValue()} ({attribute.AttributeDefinition.Alias.Proper()}): {attribute.Definition.Decorator.Decorate(attribute)}");
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    internal abstract class TestType
    {
        protected static Difficulty[] AllDifficulties =
        {
            Difficulty.Automatic,
            Difficulty.Trivial,
            Difficulty.ExtremelyEasy,
            Difficulty.VeryEasy,
            Difficulty.Easy,
            Difficulty.Normal,
            Difficulty.Hard,
            Difficulty.VeryHard,
            Difficulty.ExtremelyHard,
            Difficulty.Insane,
            Difficulty.Impossible
        };

        public IFuturemud Gameworld { get; init; }
        public abstract CheckOutcome TestAgainst(ICharacter actor, Difficulty difficulty);

        public abstract IReadOnlyDictionary<Difficulty, CheckOutcome> TestAgainstAllDifficulties(
            ICharacter actor, Difficulty difficulty);

        public abstract string DescribeTest();

        protected Outcome GetOutcome(int successes)
        {
            switch (successes)
            {
                case -3:
                    return Outcome.MajorFail;
                case -2:
                    return Outcome.Fail;
                case -1:
                    return Outcome.MinorFail;
                case 1:
                    return Outcome.MinorPass;
                case 2:
                    return Outcome.Pass;
                case 3:
                    return Outcome.MajorPass;
                default:
                    return Outcome.NotTested;
            }
        }
    }

    internal class SkillTest : TestType
    {
        public ITraitDefinition Trait { get; init; }

        #region Overrides of TestType

        public override CheckOutcome TestAgainst(ICharacter actor, Difficulty difficulty)
        {
            return Gameworld.GetCheck(CheckType.GenericSkillCheck).Check(actor, difficulty, Trait);
        }

        public override IReadOnlyDictionary<Difficulty, CheckOutcome> TestAgainstAllDifficulties(ICharacter actor,
            Difficulty difficulty)
        {
            return Gameworld.GetCheck(CheckType.GenericSkillCheck)
                            .CheckAgainstAllDifficulties(actor, difficulty, Trait);
        }

        public override string DescribeTest()
        {
            return $"{Trait.Name.ToLowerInvariant().Colour(Telnet.Cyan)} skill";
        }

        #endregion
    }

    internal class AttributeTest : TestType
    {
        public ITraitDefinition Trait { get; init; }

        #region Overrides of TestType

        public override CheckOutcome TestAgainst(ICharacter actor, Difficulty difficulty)
        {
            return Gameworld.GetCheck(CheckType.GenericAttributeCheck).Check(actor, difficulty, Trait);
        }

        public override IReadOnlyDictionary<Difficulty, CheckOutcome> TestAgainstAllDifficulties(ICharacter actor,
            Difficulty difficulty)
        {
            return Gameworld.GetCheck(CheckType.GenericAttributeCheck)
                            .CheckAgainstAllDifficulties(actor, difficulty, Trait);
        }

        public override string DescribeTest()
        {
            return $"{Trait.Name.ToLowerInvariant().Colour(Telnet.Cyan)} attribute";
        }

        #endregion
    }

    internal class HeightTest : TestType
    {
        private static Expression _testChance;

        public Expression TestChance =>
            _testChance ??= new Expression(Gameworld.GetStaticConfiguration("HeightTestChanceExpression"));

        #region Overrides of TestType

        public override CheckOutcome TestAgainst(ICharacter actor, Difficulty difficulty)
        {
            double origTN = TestChance.EvaluateDoubleWith(("difficulty", (int)Difficulty.Normal),
                ("height", actor.Height));
            double targetNumber = TestChance.EvaluateDoubleWith(("difficulty", (int)difficulty),
                ("height", actor.Height));
            Outcome outcome = GetOutcome(RandomUtilities.ConsecutiveRoll(100, targetNumber, 3, out List<double> rolls));

            CheckOutcome result = new()
            {
                Outcome = outcome,
                CheckType = CheckType.None,
                Rolls = rolls,
                FinalDifficulty = difficulty,
                OriginalDifficulty = difficulty,
                FinalDifficultyModifier = targetNumber - origTN,
                OriginalDifficultyModifier = targetNumber - origTN,
                TargetNumber = targetNumber
            };

            return result;
        }

        public override IReadOnlyDictionary<Difficulty, CheckOutcome> TestAgainstAllDifficulties(ICharacter actor,
            Difficulty difficulty)
        {
            Dictionary<Difficulty, CheckOutcome> results = new();
            foreach (Difficulty thisDifficulty in AllDifficulties)
            {
                results[thisDifficulty] = TestAgainst(actor, thisDifficulty);
            }

            return results;
        }

        public override string DescribeTest()
        {
            return "height";
        }

        #endregion
    }

    internal class WeightTest : TestType
    {
        private static Expression _testChance;

        public Expression TestChance =>
            _testChance ??= new Expression(Gameworld.GetStaticConfiguration("WeightTestChanceExpression"));

        #region Overrides of TestType

        public override CheckOutcome TestAgainst(ICharacter actor, Difficulty difficulty)
        {
            double origTN = TestChance.EvaluateDoubleWith(("weight", actor.Weight),
                ("difficulty", (int)Difficulty.Normal));
            double targetNumber = TestChance.EvaluateDoubleWith(("weight", actor.Weight),
                ("difficulty", (int)difficulty));
            Outcome outcome = GetOutcome(RandomUtilities.ConsecutiveRoll(100, targetNumber, 3, out List<double> rolls));

            CheckOutcome result = new()
            {
                Outcome = outcome,
                CheckType = CheckType.None,
                Rolls = rolls,
                FinalDifficulty = difficulty,
                OriginalDifficulty = difficulty,
                FinalDifficultyModifier = targetNumber - origTN,
                OriginalDifficultyModifier = targetNumber - origTN,
                TargetNumber = targetNumber
            };

            return result;
        }

        public override IReadOnlyDictionary<Difficulty, CheckOutcome> TestAgainstAllDifficulties(ICharacter actor,
            Difficulty difficulty)
        {
            Dictionary<Difficulty, CheckOutcome> results = new();
            foreach (Difficulty thisDifficulty in AllDifficulties)
            {
                results[thisDifficulty] = TestAgainst(actor, thisDifficulty);
            }

            return results;
        }

        public override string DescribeTest()
        {
            return "weight";
        }

        #endregion
    }

    [PlayerCommand("Test", "test", "silenttest")]
    [HelpInfo("test", @"The test command is used to roll a test against a skill, attribute, or other factors like height or weight. This can be private (only you see that you have tested it and the outcomes) or public (everyone sees it).

This command is used to supplement roleplay by having a way to introduce a little risk. Success or failure has no mechanical effect.

You can use this command in one of two following ways:

	#3test <attribute>|<skill>|height|weight [<difficulty>]#0 - tests something against the supplied difficulty
	#3test <attribute>|<skill>|height|weight#0 - tests something against a difficulty of #2normal#0.
	#3silenttest <attribute>|<skill>|height|weight [<difficulty>]#0 - tests something against the supplied difficulty but does not echo
	#3silenttest <attribute>|<skill>|height|weight#0 - tests something against a difficulty of #2normal#0 but does not echo.

See #6show difficulties#0 for a list of valid difficulties.

You can also use this command to test against someone else. This always echoes.

	#3test <attribute>|<skill>|height|weight vs <target> <attribute>|<skill>|height|weight [<difficulty>]#0 - tests something against someone else at the supplied difficulty
	#3test <attribute>|<skill>|height|weight#0 - tests something against someone else at a difficulty of #2normal#0.",
        AutoHelp.HelpArgOrNoArg)]
    protected static void Test(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string topLevelCommand = ss.PopSpeech();
        bool echo = "silentcommand".StartsWith(topLevelCommand, StringComparison.InvariantCultureIgnoreCase);

        bool experimental = false;
        if (ss.PeekSpeech().EqualTo("experimental"))
        {
            experimental = true;
            ss.PopSpeech();
        }

        string cmd = ss.PopSpeech();

        TestType playerTest;
        if (cmd.EqualTo("height"))
        {
            playerTest = new HeightTest { Gameworld = actor.Gameworld };
        }
        else if (cmd.EqualTo("weight"))
        {
            playerTest = new WeightTest { Gameworld = actor.Gameworld };
        }
        else
        {
            ITraitDefinition trait =
                actor.Gameworld.Traits.FirstOrDefault(x =>
                    x.Name.ToLowerInvariant().StartsWith(cmd.ToLowerInvariant(), StringComparison.Ordinal));
            if (trait == null)
            {
                actor.OutputHandler.Send("There is no such attribute or skill to test against.");
                return;
            }

            if (trait.TraitType == TraitType.Attribute)
            {
                playerTest = new AttributeTest { Gameworld = actor.Gameworld, Trait = trait };
            }
            else
            {
                playerTest = new SkillTest { Gameworld = actor.Gameworld, Trait = trait };
            }
        }

        Difficulty diff;
        cmd = ss.PopSpeech();
        if (cmd.EqualToAny("vs", "versus", "against"))
        {
            echo = true;
            cmd = ss.PopSpeech();
            if (cmd.Length == 0)
            {
                actor.OutputHandler.Send("Who do you wish to test your traits against?");
                return;
            }

            ICharacter target = actor.TargetActor(cmd);
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anyone like that to test your traits against.");
                return;
            }

            cmd = ss.PopSpeech();
            if (cmd.Length == 0)
            {
                actor.OutputHandler.Send($"What trait of {target.HowSeen(actor, type: DescriptionType.Possessive)} do you want to test against?");
                return;
            }

            TestType targetTest;
            if (cmd.EqualTo("height"))
            {
                targetTest = new HeightTest { Gameworld = actor.Gameworld };
            }
            else if (cmd.EqualTo("weight"))
            {
                targetTest = new WeightTest { Gameworld = actor.Gameworld };
            }
            else
            {
                ITraitDefinition trait =
                    actor.Gameworld.Traits.FirstOrDefault(x =>
                        x.Name.ToLowerInvariant().StartsWith(cmd.ToLowerInvariant(), StringComparison.Ordinal));
                if (trait == null)
                {
                    actor.OutputHandler.Send("There is no such attribute or skill to test against.");
                    return;
                }

                if (trait.TraitType == TraitType.Attribute)
                {
                    targetTest = new AttributeTest { Gameworld = actor.Gameworld, Trait = trait };
                }
                else
                {
                    targetTest = new SkillTest { Gameworld = actor.Gameworld, Trait = trait };
                }
            }

            cmd = ss.PopSpeech();
            if (cmd.Length > 0)
            {
                if (!CheckExtensions.GetDifficulty(cmd, out diff))
                {
                    actor.OutputHandler.Send($"That is not a valid difficulty.\nThe valid difficulties are {(Enum.GetValues<Difficulty>().Select(x => x.DescribeColoured())).ListToString()}.");
                    return;
                }
            }
            else
            {
                diff = Difficulty.Normal;
            }

            string vsOutput =
                $"$0 test|tests &0's {playerTest.DescribeTest()} against $1=0's {targetTest.DescribeTest()} at {diff.Describe().ToLowerInvariant().Colour(Telnet.Yellow)} difficulty.";
            ICharacter vsWinner = null;
            IReadOnlyDictionary<Difficulty, CheckOutcome> playerOutcomes = new Dictionary<Difficulty, CheckOutcome>();
            IReadOnlyDictionary<Difficulty, CheckOutcome> targetOutcomes = new Dictionary<Difficulty, CheckOutcome>();
            playerOutcomes = playerTest.TestAgainstAllDifficulties(actor, diff);
            targetOutcomes = targetTest.TestAgainstAllDifficulties(target, diff);
            OpposedOutcome outcome = new(playerOutcomes, targetOutcomes, diff, diff);
            CheckOutcome playerOutcome = playerOutcomes[outcome.ProponentDifficulty];
            CheckOutcome targetOutcome = targetOutcomes[outcome.OpponentDifficulty];
            OpposedOutcome nonExperimentalOutcome = new(playerOutcomes[diff], targetOutcomes[diff]);

            if (!outcome.IsEquivalent(nonExperimentalOutcome))
            {
                vsOutput = vsOutput.Append($"\n\tThe initial result was a tie, but with tie-breaking rules the result is a {outcome.Degree.DescribeColour().ToLowerInvariant()} success to $2.");
                switch (outcome.Outcome)
                {
                    case OpposedOutcomeDirection.Proponent:
                        vsWinner = actor;
                        break;
                    case OpposedOutcomeDirection.Opponent:
                        vsWinner = target;
                        break;
                }
            }
            else
            {
                switch (nonExperimentalOutcome.Outcome)
                {
                    case OpposedOutcomeDirection.Proponent:
                        vsOutput = vsOutput.Append(
                            $"\n\tThe result is a {nonExperimentalOutcome.Degree.DescribeColour().ToLowerInvariant()} success to $0.");
                        break;
                    case OpposedOutcomeDirection.Opponent:
                        vsOutput = vsOutput.Append(
                            $"\n\tThe result is a {nonExperimentalOutcome.Degree.DescribeColour().ToLowerInvariant()} success to $1.");
                        break;
                }
            }

            //Now handle output, 'vs' always echo to everyone in the room
            foreach (ICharacter witness in actor.Location?.LayerCharacters(actor.RoomLayer).Where(x => !x.IsAdministrator()) ??
                                    Enumerable.Empty<ICharacter>())
            {
                witness.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            vsOutput, actor, actor, target, vsWinner)), OutputRange.Personal);
            }

            //Generate admin output
            StringBuilder vsAdminOutput = new();
            vsAdminOutput.Append(vsOutput);
            vsAdminOutput.Append($@"

 Data for $3:
	Final Outcome: {playerOutcome.Outcome.DescribeColour()} at {playerOutcome.FinalDifficulty.DescribeColoured()}[{playerOutcome.FinalDifficultyModifier.ToBonusString(actor)}]
	Rolls vs {Math.Round(playerOutcome.TargetNumber, 2).ToString().Colour(Telnet.BoldYellow)}: {playerOutcome.Rolls.Select(x => Math.Round(x, 2).ToString()
                                                                     .Colour(x <= playerOutcome.TargetNumber
                                                                         ? Telnet.BoldGreen
                                                                         : Telnet.BoldRed))
                                              .ListToString()}");

            if (playerOutcome.ActiveBonuses?.Count() > 0)
            {
                vsAdminOutput.Append($"\n\tActive Bonuses: {playerOutcome.ActiveBonuses.Select(x => $"{x.Item1}({x.Item2.ToBonusString(actor)})")
                                                  .ListToString()}\n\tTotal Bonuses: {playerOutcome.FinalBonus.ToBonusString(actor)}");
            }

            vsAdminOutput.Append(@$"

 Data for $4:

	Final Outcome: {targetOutcome.Outcome.DescribeColour()} at {targetOutcome.FinalDifficulty.DescribeColoured()}[{playerOutcome.FinalDifficultyModifier.ToBonusString(actor)}]

	Rolls vs {Math.Round(targetOutcome.TargetNumber, 2).ToString().Colour(Telnet.BoldYellow)}: {targetOutcome.Rolls.Select(x => Math.Round(x, 2).ToString()
                                                                     .Colour(x <= targetOutcome.TargetNumber
                                                                         ? Telnet.BoldGreen
                                                                         : Telnet.BoldRed))
                                              .ListToString()}");

            if (targetOutcome.ActiveBonuses?.Count() > 0)
            {
                vsAdminOutput.Append($"\n\tActive Bonuses: {targetOutcome.ActiveBonuses.Select(x => $"{x.Item1}({x.Item2.ToBonusString(actor)})")
                                                  .ListToString()}\n\tTotal Bonuses: {targetOutcome.FinalBonus.ToBonusString(actor)}");
            }

            //Now send it to any observing admin
            foreach (ICharacter admin in actor.Location?.LayerCharacters(actor.RoomLayer).Where(x => x.IsAdministrator()) ??
                                  Enumerable.Empty<ICharacter>())
            {
                admin.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            vsAdminOutput.ToString(), actor, actor, target, vsWinner, actor, target)),
                    OutputRange.Personal);
            }
        }
        else
        {
            if (cmd.Length > 0)
            {
                if (!CheckExtensions.GetDifficulty(cmd, out diff))
                {
                    actor.OutputHandler.Send($"That is not a valid difficulty.\nThe valid difficulties are {(Enum.GetValues<Difficulty>().Select(x => x.DescribeColoured())).ListToString()}.");
                    return;
                }
            }
            else
            {
                diff = Difficulty.Normal;
            }

            cmd = ss.PopSpeech();

            CheckOutcome outcome;
            IReadOnlyDictionary<Difficulty, CheckOutcome> allOutcomes = new Dictionary<Difficulty, CheckOutcome>();
            if (experimental)
            {
                allOutcomes = playerTest.TestAgainstAllDifficulties(actor, diff);
                outcome = allOutcomes[diff];
            }
            else
            {
                outcome = playerTest.TestAgainst(actor, diff);
            }

            string outputStr =
                $"@ test|tests against &0's {playerTest.DescribeTest()} at {diff.DescribeColoured()} difficulty.";
            outputStr = outputStr.Append($"\n\tThe result is a {outcome.Outcome.DescribeColour().ToLowerInvariant()}.");

            //Private echo or echo everyone in the room, admin see either way
            if (!echo && !actor.IsAdministrator())
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(outputStr, actor, actor)), OutputRange.Personal);
            }
            else
            {
                foreach (ICharacter witness in actor.Location?.LayerCharacters(actor.RoomLayer)
                                             .Where(x => !x.IsAdministrator()) ?? Enumerable.Empty<ICharacter>())
                {
                    witness.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                outputStr, actor, actor)), OutputRange.Personal);
                }
            }

            //Generate admin output
            List<IPerceivable> perceivables = new() { actor };
            int perceivable = 1;
            int bonusPerDifficulty = Futuremud.Games.First().GetStaticInt("CheckBonusPerDifficultyLevel");
            int bonusAdjustment = (int)(outcome.FinalBonus / bonusPerDifficulty);
            StringBuilder adminOutput = new();
            adminOutput.Append(
                $"@ test|tests against &0's {playerTest.DescribeTest()} at {diff.DescribeColoured()} [{outcome.OriginalDifficultyModifier.ToBonusString(actor)}] difficulty");
            if (outcome.FinalDifficulty != outcome.OriginalDifficulty)
            {
                adminOutput.Append($" which got adjusted to {outcome.FinalDifficulty.DescribeColoured()} [{outcome.FinalDifficultyModifier.ToBonusString(actor)}]");
            }

            if (echo)
            {
                adminOutput.Append(" #C(ECHOED)#0".SubstituteANSIColour());
            }

            adminOutput.AppendLine($"\n\tThe result is a {outcome.Outcome.DescribeColour().ToLowerInvariant()}.");

            adminOutput.Append($"\tRolls vs {Math.Round(outcome.TargetNumber, 2).ToString("N2", actor).Colour(Telnet.BoldYellow)}: {outcome.Rolls.Select(x => Math.Round(x, 2).ToString()
                                                             .Colour(x <= outcome.TargetNumber
                                                                 ? Telnet.BoldGreen
                                                                 : Telnet.BoldRed))
                                      .ListToString()}");

            if (outcome.ActiveBonuses?.Count() > 0)
            {
                adminOutput.Append("\n\tActive Bonuses: ");
                foreach (Tuple<string, double> item in outcome.ActiveBonuses)
                {
                    perceivables.Add(new DummyPerceivable($"{item.Item1.Colour(Telnet.Cyan)} ({item.Item2.ToBonusString(actor)})", customColour: Telnet.White));
                    adminOutput.Append($"{(perceivable > 1 ? "," : "")} ${perceivable++}");
                }

                adminOutput.AppendLine($"\n\tTotal Bonuses: {outcome.FinalBonus.ToBonusString(actor)}");
            }

            foreach (ICharacter admin in actor.Location?.LayerCharacters(actor.RoomLayer).Where(x => x.IsAdministrator()) ??
                                  Enumerable.Empty<ICharacter>())
            {
                admin.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            adminOutput.ToString(), actor, perceivables.ToArray())), OutputRange.Personal);
            }
        }
    }

	[PlayerCommand("Plan", "plan")]
	[HelpInfo("plan", @"The #3plan#0 command lets you record short- and long-term roleplay plans for your character. With no arguments it shows both plans. Giving #3short#0 or #3long#0 without text clears that plan; administrators may also view an online character's plans.

	The syntax is:

	#3plan#0
	#3plan short [<plan text>]#0
	#3plan long [<plan text>]#0
	#3plan <online character>#0", AutoHelp.HelpArg)]
	protected static void Plan(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            string planText =
                $"Your short term plan: {actor.ShortTermPlan?.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}\nYour long term plan: {actor.LongTermPlan?.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}"
                    .Wrap(actor.InnerLineFormatLength);
            actor.Send(planText);
            return;
        }

        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "short":
            case "shortterm":
                if (ss.IsFinished)
                {
                    actor.Send("You clear your short term plan.");
                    actor.ShortTermPlan = null;
                    actor.RemoveAllEffects<RecentlyUpdatedPlan>();
                    return;
                }

                if (ss.SafeRemainingArgument.Length > actor.Gameworld.GetStaticInt("MaximumShortTermPlanLength"))
                {
                    actor.Send($"Your short term plan may be a maximum of {actor.Gameworld.GetStaticInt("MaximumShortTermPlanLength").ToString("N0", actor).ColourValue()} characters in length.");
                    return;
                }

                actor.ShortTermPlan = ss.SafeRemainingArgument.Trim().ProperSentences();
                actor.Send("You set your short term plan to:\n\n{0}", actor.ShortTermPlan.Wrap(actor.InnerLineFormatLength, "\t").Colour(Telnet.Green));
                actor.RemoveAllEffects<RecentlyUpdatedPlan>();
                actor.AddEffect(new RecentlyUpdatedPlan(actor), TimeSpan.FromDays(14));
                return;
            case "long":
            case "longterm":
                if (ss.IsFinished)
                {
                    actor.Send("You clear your long term plan.");
                    actor.LongTermPlan = null;
                    actor.RemoveAllEffects<RecentlyUpdatedPlan>();
                    return;
                }

                if (ss.SafeRemainingArgument.Length > actor.Gameworld.GetStaticInt("MaximumLongTermPlanLength"))
                {
                    actor.Send($"Your long term plan may be a maximum of {actor.Gameworld.GetStaticInt("MaximumLongTermPlanLength").ToString("N0", actor).ColourValue()} characters in length.");
                    return;
                }

                actor.LongTermPlan = ss.SafeRemainingArgument.Trim().ProperSentences();
                actor.Send("You set your long term plan to:\n\n{0}", actor.LongTermPlan.Wrap(actor.InnerLineFormatLength, "\t").Colour(Telnet.Green));
                actor.RemoveAllEffects<RecentlyUpdatedPlan>();
                actor.AddEffect(new RecentlyUpdatedPlan(actor), TimeSpan.FromDays(14));
                return;
            default:
                if (!actor.IsAdministrator())
                {
                    actor.Send("You may either set your short term plan (short), or your long term plan (long).");
                    return;
                }

                ICharacter target = actor.Gameworld.Characters.GetByPersonalName(ss.Last);
                if (target == null)
                {
                    actor.Send("There is nobody like that online for you to view the plans of.");
                    return;
                }

                string planText =
                    $"{target.HowSeen(actor, true, DescriptionType.Possessive)} plans:\nShort term plan: {target.ShortTermPlan?.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}\nLong term plan: {target.LongTermPlan?.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}"
                        .Wrap(actor.InnerLineFormatLength);
                actor.Send(planText);
                return;
        }
    }

	[PlayerCommand("Dmote", "dmote")]
	[HelpInfo("dmote", @"The #3dmote#0 command sets a personal description addition that other characters can see in your description. It is suitable for a temporary visible detail, not an action. Use #3dmote clear#0 to remove it.

	The syntax is:

	#3dmote <description text>#0
	#3dmote clear#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Dmote(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What do you want to set your dmote to? Use {0} to clear your current dmote.",
                "dmote clear".Colour(Telnet.Yellow));
            return;
        }

        if (ss.PeekSpeech().Equals("clear", StringComparison.InvariantCultureIgnoreCase))
        {
            actor.RemoveAllEffects(x => x.GetSubtype<IDescriptionAdditionEffect>()?.PlayerSet ?? false);
            actor.Send("You clear your current dmote.");
            return;
        }

        if (ss.SafeRemainingArgument.Length > 300)
        {
            actor.Send("Your dmote may be a maximum of 300 characters in length.");
            return;
        }

        actor.RemoveAllEffects(x => x.GetSubtype<IDescriptionAdditionEffect>()?.PlayerSet ?? false);
        actor.AddEffect(new DescriptionAddition(actor, ss.SafeRemainingArgument.ProperSentences().Trim(), true, null));
        actor.Send("You set your dmote to: {0}", ss.SafeRemainingArgument.Colour(Telnet.Cyan));
    }

	[PlayerCommand("Undub", "undub")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("undub", @"The #3undub#0 command removes one of your private dubs. Removing a character dub also removes that character's ally status, if any.

	The syntax is:

	#3undub <dub>#0

	Use #3dubs#0 to review your existing dubs.", AutoHelp.HelpArgOrNoArg)]
	protected static void UnDub(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("Who or what do you want to Undub?");
            return;
        }

        IDub targetDub = actor.Dubs.GetFromItemListByKeyword(ss.PopSpeech(), actor);
        if (targetDub == null)
        {
            actor.Send("You don't have any dubs like that to remove.");
            return;
        }

        actor.Dubs.Remove(targetDub);
        if (targetDub.TargetType == "Character")
        {
            actor.RemoveAlly(targetDub.TargetId);
        }

        using (new FMDB())
        {
            actor.Gameworld.SaveManager.Abort(targetDub);
            actor.Gameworld.SaveManager.Flush();
            Models.Dub dbitem = FMDB.Context.Dubs.Find(targetDub.Id);
            if (dbitem != null)
            {
                FMDB.Context.Dubs.Remove(dbitem);
                FMDB.Context.SaveChanges();
            }
        }

        actor.Send("You will no longer have any dub for {0}.", targetDub.LastDescription);
    }

    [PlayerCommand("Dub", "dub")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("dub",
        @"The dub command lets you assign private keywords to people and things that you can see.

For characters, ordinary dubs follow the person's known identity. Body/form dubs follow the visible physical body instead, which is useful for disguises, projections, copies, and clones.

Syntax:

	#3dub <target> <keyword>#0 - dub a thing, or a character identity
	#3dub identity <target> <keyword>#0 - explicitly dub a character identity
	#3dub body <target> <keyword>#0 - dub this physical body/form
	#3dub form <target> <keyword>#0 - alias for #3dub body#0",
        AutoHelp.HelpArgOrNoArg)]
    protected static void Dub(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to dub?");
            return;
        }

        var recognitionScope = CharacterRecognitionScope.Identity;
        if (ss.PeekSpeech().EqualToAny("identity", "person", "character"))
        {
            ss.PopSpeech();
        }
        else if (ss.PeekSpeech().EqualToAny("body", "form", "appearance", "physical"))
        {
            recognitionScope = CharacterRecognitionScope.PhysicalBody;
            ss.PopSpeech();
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to dub?");
            return;
        }

        string targetText = ss.PopSpeech();

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What keyword do you wish to dub them?");
            return;
        }

        string keywordText = ss.PopSpeech();
        if (keywordText.Equals("me", StringComparison.InvariantCultureIgnoreCase) ||
            keywordText.Equals("self", StringComparison.InvariantCultureIgnoreCase))
        {
            actor.Send("That is not a valid dub to give to anybody.");
            return;
        }

        IPerceivable target = actor.Target(targetText);
        if (target == null)
        {
            actor.OutputHandler.Send("You do not see that person or thing here to dub.");
            return;
        }

        if (target == actor || target is ICharacter targetCharacter &&
            CharacterInstanceIdentityComparer.SameIdentity(actor, targetCharacter))
        {
            actor.OutputHandler.Send("You cannot dub yourself.");
            return;
        }

        if (recognitionScope == CharacterRecognitionScope.PhysicalBody &&
            target is not ICharacter &&
            target is not IBody)
        {
            actor.OutputHandler.Send("You can only use body or form dubs for characters and physical bodies.");
            return;
        }

        var targetKey = CharacterInstanceIdentityComparer.RecognitionKeyFor(target, recognitionScope);
        if (targetKey.TargetId <= 0)
        {
            actor.OutputHandler.Send("That target does not have a valid identity or body for a dub.");
            return;
        }

        IDub targetDub =
            actor.Dubs.FirstOrDefault(x => x.TargetId == targetKey.TargetId && x.TargetType == targetKey.TargetType);
		var identityConcealed = recognitionScope != CharacterRecognitionScope.Identity ||
			target is not ICharacter recognisedCharacter || CharacterRecognitionAuthority.IsObscured(recognisedCharacter, actor);
        if (targetDub != null)
        {
			if (!identityConcealed) targetDub.WasIdentityConcealed = false;
            if (targetDub.Keywords.Any(x => x.Equals(keywordText, StringComparison.InvariantCultureIgnoreCase)))
            {
                actor.Send("You have already dubbed {0} with that keyword.", target.HowSeen(actor));
                return;
            }

            targetDub.Keywords.Add(keywordText.ToLowerInvariant());
            targetDub.Changed = true;
        }
        else
        {
            using (new FMDB())
            {
                Models.Dub dbdub = new();
                FMDB.Context.Dubs.Add(dbdub);
                dbdub.CharacterId = CharacterInstanceIdentityComparer.IdentityId(actor);
                dbdub.LastDescription = target.HowSeen(actor, colour: false, flags: PerceiveIgnoreFlags.IgnoreNamesSetting);
                dbdub.LastUsage = DateTime.UtcNow;
                dbdub.Keywords = keywordText;
                dbdub.TargetId = targetKey.TargetId;
                dbdub.TargetType = targetKey.TargetType;
				dbdub.WasIdentityConcealed = identityConcealed;
                FMDB.Context.SaveChanges();
                actor.Dubs.Add(new Dub(dbdub, actor, actor.Gameworld));
            }
        }

        actor.Send("You dub {0} \"{1}\"{2}.", target.HowSeen(actor), keywordText,
            recognitionScope == CharacterRecognitionScope.PhysicalBody ? " for this body or form" : "");
    }

    [PlayerCommand("DubName", "dubname")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("dubname", @"The #3dubname#0 command records the name by which a character has introduced themself to you. You must already have an identity dub for that character; this changes the introduced-name field of that dub, not its targeting keywords.

The syntax is:

	#3dubname <person> <introduced name>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void DubName(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anyone like that to give a dub name to.");
            return;
        }

        var targetIdentityId = CharacterInstanceIdentityComparer.IdentityId(target);
        IDub dub = actor.Dubs.FirstOrDefault(x =>
            x.TargetId == targetIdentityId && x.TargetType == target.FrameworkItemType);
        if (dub == null)
        {
            actor.Send("You must first dub someone before you can set a dub name for them.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"What name do you want to set for {target.HowSeen(actor)}?");
            return;
        }

        dub.IntroducedName = ss.SafeRemainingArgument;
        actor.OutputHandler.Send(
            $"You update your dub name for {target.HowSeen(actor)} to {dub.IntroducedName.ColourName()}.");
    }

	[PlayerCommand("Dubs", "dubs")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("dubs", @"The #3dubs#0 command lists your private recognition keywords, the last description recorded for each target, any introduced name, and character ally status. Optional words filter the list by a dub keyword or remembered description.

	The syntax is:

	#3dubs [<filter> ...]#0", AutoHelp.HelpArg)]
	protected static void Dubs(ICharacter actor, string command)
    {
        if (!actor.Dubs.Any())
        {
            actor.OutputHandler.Send("You do not have any dubs.");
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        IEnumerable<IDub> dubs = actor.Dubs;
        while (!ss.IsFinished)
        {
            string filterText = ss.PopSpeech();
            dubs =
                dubs.Where(
                    x => x.Keywords.Any(y => y.Equals(filterText, StringComparison.InvariantCultureIgnoreCase)) ||
                         x.LastDescription.IndexOf(filterText, StringComparison.InvariantCultureIgnoreCase) >= 0);
        }

        if (!dubs.Any())
        {
            actor.OutputHandler.Send("You do not have any dubs that match the specified criteria.");
            return;
        }

        actor.OutputHandler.Send(
            StringUtilities.GetTextTable(
                from dub in dubs
                select
                    new[]
                    {
                        dub.Keywords.ListToString(conjunction: "", twoItemJoiner: ", "),
                        dub.LastDescription,
						//dub.LastUsage.GetLocalDateString(actor),
						dub.IntroducedName ?? "None",
                        dub.TargetType == "Character"
                            ? actor.AllyIDs.Contains(dub.TargetId)
                                ? actor.TrustedAllyIDs.Contains(dub.TargetId) ? "Trusted" : "Yes"
                                : "No"
                            : "N/A"
                    },
                new[] { "Keywords", "Last Description", "Introduced Name", "Ally?" },
                actor.Account.LineFormatLength,
                truncatableColumnIndex: 1,
                colour: Telnet.Green,
                unicodeTable: actor.Account.UseUnicode
            )
        );
    }

	[PlayerCommand("Allies", "allies")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("allies", @"The #3allies#0 command lists the characters whom you have marked as allies. An ally must first be someone you have dubbed. The list shows whether each ally is trusted; trusted allies may be allowed to perform much more invasive actions on your character.

	The syntax is:

	#3allies#0", AutoHelp.HelpArg)]
	protected static void Allies(ICharacter actor, string input)
    {
        if (!actor.AllyIDs.Any())
        {
            actor.Send("You have no allies.");
            return;
        }

        actor.Send(
            StringUtilities.GetTextTable(
                from ally in actor.AllyIDs
                let dub = actor.Dubs.FirstOrDefault(x => x.TargetId == ally && x.TargetType == "Character")
                where dub != null
                select new[]
                {
                    dub.Keywords.ListToString(conjunction: "", separator: " "),
                    dub.LastDescription,
                    actor.TrustedAllyIDs.Contains(ally) ? "Yes" : "No"
                },
                new[] { "Dub", "Last Description", "Trusted?" },
                actor.LineFormatLength, unicodeTable: actor.Account.UseUnicode, colour: Telnet.Green)
        );
    }

	[PlayerCommand("Ally", "ally")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("ally", @"The #3ally#0 command marks a visible character whom you have already dubbed as an ally. Add #3trusted#0 only when you intend to let that person bypass many ordinary resistance checks; it is a deliberately high-trust setting.

	The syntax is:

	#3ally <target> [trusted]#0

	Use #3unally#0 to remove the status and #3allies#0 to review it.", AutoHelp.HelpArg)]
	protected static void Ally(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("help") || ss.Peek().EqualTo("?"))
        {
            actor.Send(
                $"Use this command to mark someone as an ally. Syntax is {"ally <target> [TRUSTED]".Colour(Telnet.Yellow)}. See also the UNALLY command.");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anyone like that to declare your ally.");
            return;
        }

        var targetIdentityId = CharacterInstanceIdentityComparer.IdentityId(target);
        if (actor.Dubs.All(x => x.TargetId != targetIdentityId || x.TargetType != "Character"))
        {
            actor.Send("You must know someone well enough to have given them a dub in order to make them your ally.");
            return;
        }

        bool trusted = ss.Peek().EqualTo("trusted");
        if (actor.AllyIDs.Contains(targetIdentityId))
        {
            if (trusted && actor.TrustedAllyIDs.Contains(targetIdentityId))
            {
                actor.Send("{0} is already a trusted ally.", target.HowSeen(actor));
                return;
            }

            actor.SetTrusted(targetIdentityId, true);
            actor.Send("{0} is now a trusted ally.", target.HowSeen(actor));
            actor.Send(
                "Warning: this means you will let them do nearly anything to you without resisting. Be very, very careful with this setting."
                    .Colour(Telnet.BoldRed));
            return;
        }

        actor.SetAlly(targetIdentityId);
        actor.SetTrusted(targetIdentityId, trusted);
        actor.Send($"{{0}} is now {(trusted ? "a trusted ally" : "an ally")}.", target.HowSeen(actor));
        if (trusted)
        {
            actor.Send(
                "Warning: this means you will let them do nearly anything to you without resisting. Be very, very careful with this setting."
                    .Colour(Telnet.BoldRed));
        }
    }

	[PlayerCommand("Unally", "unally")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("unally", @"The #3unally#0 command removes ally status from a character. You can target a visible character, or prefix one of your existing character dubs with #3*#0 when the person is not present.

	The syntax is:

	#3unally <target>#0
	#3unally *<dub>#0", AutoHelp.HelpArg)]
	protected static void Unally(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("help") || ss.Peek().EqualTo("?"))
        {
            actor.Send(
                $"Use this command to remove the ally status of someone who was already an ally. Syntax is {"unally <target>".Colour(Telnet.Yellow)} or {"unally *<dub>".Colour(Telnet.Yellow)}");
            return;
        }

        IDub targetDub;
        if (ss.Peek()[0] == '*')
        {
            targetDub = actor.Dubs.GetFromItemListByKeyword(ss.PopSpeech().RemoveFirstCharacter(), actor);
            if (targetDub == null)
            {
                actor.Send("You don't have anyone dubbed like that to unally.");
                return;
            }
        }
        else
        {
            IPerceivable target = actor.Target(ss.PopSpeech());
            if (target == null)
            {
                actor.Send("You don't see anyone here like that who you can unally.");
                return;
            }

            var targetIdentityId = target is ICharacter targetCharacter
                ? CharacterInstanceIdentityComparer.IdentityId(targetCharacter)
                : target.Id;
            targetDub = actor.Dubs.FirstOrDefault(x => x.TargetId == targetIdentityId && x.TargetType == "Character");
            if (targetDub == null || !actor.AllyIDs.Contains(targetDub.TargetId))
            {
                actor.Send("{0} is not someone that you have allied.", target.HowSeen(actor));
                return;
            }
        }

        actor.RemoveAlly(targetDub.TargetId);
        actor.Send("You are no longer allied with {0}", targetDub.LastDescription.ColourCharacter());
    }

    [PlayerCommand("Body", "body")]
    [HelpInfo("body",
        @"This command allows you to see the bodyparts that your body has. Admins can also optionally target someone else to see their bodyparts.

You can use the following options with this command:

	#3body#0 - show all your bodyparts
	#3body limbs#0 - show which limbs you have
	#3body <limb>#0 - shows only bodyparts on the specified limb
	#3body <target>#0 - for admins only, shows another person's bodyparts

Implementors can also use:

	#3body addform <character> <race> [<ethnicity>] [<gender>]#0 - adds a dormant alternate form
	#3body delform <character> <form> confirm#0 - permanently deletes a dormant alternate form and its body
	#3body formset <character> <form> alias <alias>#0 - changes a form alias
	#3body formset <character> <form> trauma <auto|transfer|stash>#0 - sets how health state behaves on switch
	#3body formset <character> <form> echo <text>|default|none#0 - sets, defaults or suppresses the transformation echo
	#3body formset <character> <form> allow [true|false]#0 - toggles or sets voluntary switching
	#3body formset <character> <form> canprog <prog>|clear#0 - sets or clears the voluntary-eligibility prog
	#3body formset <character> <form> whycantprog <prog>|clear#0 - sets or clears the denial-message prog
	#3body formset <character> <form> visibleprog <prog>|clear#0 - sets or clears the owner-visibility prog
	#3body formset <character> <form> sdescpattern <pattern>|random|clear#0 - sets, randomises or clears the short description pattern
	#3body formset <character> <form> fdescpattern <pattern>|random|clear#0 - sets, randomises or clears the full description pattern
	#3body switch <character> <form>#0 - forcibly switches the character into that form", AutoHelp.HelpArg)]
    protected static void Body(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (!ss.IsFinished && actor.IsAdministrator(PermissionLevel.Founder))
        {
            switch (ss.PeekSpeech().ToLowerInvariant())
            {
                case "addform":
                    ss.PopSpeech();
                    BodyAddForm(actor, ss);
                    return;
                case "delform":
                case "deleteform":
                case "removeform":
                    ss.PopSpeech();
                    BodyDeleteForm(actor, ss);
                    return;
                case "formset":
                    ss.PopSpeech();
                    BodyFormSet(actor, ss);
                    return;
                case "switch":
                    ss.PopSpeech();
                    BodySwitch(actor, ss);
                    return;
            }
        }

        ICharacter target = actor;
        ILimb limb = null;
        StringBuilder sb = new();
        if (!ss.IsFinished)
        {
            if (ss.SafeRemainingArgument.EqualTo("limbs"))
            {
                sb.AppendLine($"Your body has the following limbs:\n");
                foreach (ILimb thelimb in actor.Body.Limbs.OrderBy(x => x.LimbType.LimbOrder()))
                {
                    sb.AppendLine($"\t{thelimb.Name.ColourName()}");
                }

                actor.OutputHandler.Send(sb.ToString());
                return;
            }

            limb = actor.Body.Limbs.GetByNameOrAbbreviation(ss.SafeRemainingArgument);
            if (limb is null)
            {
                if (actor.IsAdministrator())
                {
                    target = actor.TargetActorOrCorpse(ss.PopSpeech());
                    if (target == null)
                    {
                        actor.OutputHandler.Send("You don't see anyone like that.");
                        return;
                    }
                }
                else
                {
                    actor.OutputHandler.Send("You don't have any limbs by that name.");
                    return;
                }
            }
        }


        sb.AppendLine(
            $"{(target == actor ? "Your" : target.HowSeen(actor, true, DescriptionType.Possessive))} {(limb is null ? "body" : limb.Name.ToLowerInvariant())} has the following bodyparts:");
        var limbParts = limb is null ? null : target.Body.Prototype.PartsForLimb(limb);
        List<IBodypart> parts =
            limb is null
                ? target.Body.Bodyparts.ToList()
                : target.Body.Bodyparts.Where(limbParts.Contains).ToList();

        IBodypart root =
            limb is null
                ? parts.FirstOrDefault(x => x.UpstreamConnection == null)
                : parts.FirstOrDefault(x => limb.RootBodypart == x);

        if (root == null)
        {
            actor.Send(
                "It seems there is something wrong with the way your body is configured...the admins should probably hear about this.");
            return;
        }

        sb.AppendLine();

        void DescribeLevel(IBodypart proto, int level)
        {
            sb.AppendLine(
                $"{new string('\t', level)}{proto.FullDescription().ColourValue()} [{proto.Name.ColourName()}]");
            foreach (IBodypart branch in parts.Where(x => x.UpstreamConnection?.CountsAs(proto) == true).ToList())
            {
                DescribeLevel(branch, level + 1);
            }
        }

        DescribeLevel(root, 0);
        IBone[] bones = (limb is null
            ? target.Body.Bones
            : target.Body.Bones.Where(x =>
                limbParts.Any(y => y.BoneInfo.Any(z => z.Key == x && z.Value.IsPrimaryInternalLocation)))).ToArray();
        if ((actor.IsAdministrator() ||
            actor.Knowledges.Any(x => actor.Gameworld.SurgicalProcedures.Any(y => y.KnowledgeRequired == x))))
        {
            if (bones.Any())
            {
                sb.AppendLine();
                if (target == actor)
                {
                    sb.AppendLine(
                        $"{(limb is null ? "You" : $"Your {limb.Name.ToLowerInvariant()}")} also {(limb is null ? "have" : "has")} these bones:\n");
                }
                else
                {
                    sb.AppendLine($"{target.ApparentGender(actor).Subjective(true)} also has these bones:\n");
                }



                foreach (IBone bone in bones)
                {
                    sb.AppendLine($"\t{bone.FullDescription().ColourValue()} [{bone.Name.ColourName()}]");
                }
            }

            IOrganProto[] organs = (limb is null
                ? target.Body.Organs
                : target.Body.Organs.Where(x =>
                    limbParts.Any(y => y.OrganInfo.Any(z => z.Key == x && z.Value.IsPrimaryInternalLocation)))).ToArray();
            if (organs.Any())
            {
                sb.AppendLine();
                if (target == actor)
                {
                    sb.AppendLine(
                        $"{(limb is null ? "You" : $"Your {limb.Name.ToLowerInvariant()}")} also {(limb is null ? "have" : "has")} these organs:\n");
                }
                else
                {
                    sb.AppendLine($"{target.ApparentGender(actor).Subjective(true)} also has these organs:\n");
                }

                foreach (IOrganProto organ in organs)
                {
                    sb.AppendLine($"\t{organ.FullDescription().ColourValue()} [{organ.Name.ColourName()}]");
                }
            }
        }

        actor.Send(sb.ToString());
    }

    private const string FormCommandHelp = @"This command shows your available forms and allows voluntary switching between them.

You can use the following options with this command:

	#3form#0 - lists all of your forms
	#3form <alias|id>#0 - attempts to switch to the selected form";

    [PlayerCommand("Form", "form")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("form", FormCommandHelp, AutoHelp.HelpArg)]
    protected static void Form(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            ShowForms(actor, actor);
            return;
        }

		ICharacterForm form = ResolveVisibleForm(actor, ss.SafeRemainingArgument);
		if (form is null)
		{
			actor.OutputHandler.Send("You do not have any form identified by that alias or id.");
            return;
        }

        if (!actor.CanSwitchBody(form.Body, BodySwitchIntent.Voluntary, out var whyNot))
        {
            actor.OutputHandler.Send(whyNot);
            return;
        }

        if (!actor.SwitchToBody(form.Body, BodySwitchIntent.Voluntary))
        {
            actor.OutputHandler.Send("You were not able to switch forms.");
            return;
        }
    }

	private static void ShowForms(ICharacter actor, ICharacter target)
	{
		var rows = new List<List<string>>();
		foreach (var form in target.Forms
		                           .Where(x => x.Body == target.CurrentBody || x.CanSee(actor))
		                           .OrderBy(x => x.SortOrder)
		                           .ThenBy(x => x.Alias))
		{
			string availability;
            if (form.Body == target.CurrentBody)
            {
                availability = "Current".ColourName();
            }
            else if (target.CanSwitchBody(form.Body, BodySwitchIntent.Voluntary, out _))
            {
                availability = "Yes".Colour(Telnet.Green);
            }
            else
            {
                availability = "No".Colour(Telnet.Red);
            }

            rows.Add(
            [
                form.Body == target.CurrentBody ? "*" : "",
                form.Body.Id.ToString("N0", actor),
                form.Alias.ColourName(),
                form.Body.Race.Name.ColourValue(),
                form.Body.Ethnicity.Name.ColourValue(),
                form.Body.Gender.Name.ColourValue(),
                form.TraumaMode.DescribeEnum().ColourValue(),
                form.AllowVoluntarySwitch.ToColouredString(),
                availability
            ]);
        }

        actor.OutputHandler.Send(
            $"{(target == actor ? "Your" : target.HowSeen(actor, true, DescriptionType.Possessive))} forms:\n\n" +
            StringUtilities.GetTextTable(
                rows,
                new[] { "", "Id", "Alias", "Race", "Ethnicity", "Gender", "Trauma", "Voluntary", "Available" },
                actor
            ));
    }

	private static ICharacterForm ResolveVisibleForm(ICharacter character, string text)
	{
		if (character is MudSharp.Character.Character concreteCharacter)
		{
			return concreteCharacter.ResolveVisibleForm(character, text);
		}

		var visibleForms = character.Forms.Where(x => x.Body == character.CurrentBody || x.CanSee(character));
		if (long.TryParse(text, out var value))
		{
			return visibleForms.FirstOrDefault(x => x.Body.Id == value);
		}

		return visibleForms.FirstOrDefault(x => x.Alias.EqualTo(text));
	}

	private static ICharacterForm ResolveForm(ICharacter character, string text)
	{
		if (long.TryParse(text, out var value))
		{
			return character.Forms.FirstOrDefault(x => x.Body.Id == value);
		}

		return character.Forms.FirstOrDefault(x => x.Alias.EqualTo(text));
	}

    private static bool TryParseBooleanChoice(string text, out bool value)
    {
        switch (text.ToLowerInvariant())
        {
            case "true":
            case "yes":
            case "on":
            case "allow":
            case "enabled":
                value = true;
                return true;
            case "false":
            case "no":
            case "off":
            case "deny":
            case "disabled":
                value = false;
                return true;
            default:
                value = false;
                return false;
        }
    }

    private static bool TryParseTraumaModeChoice(string text, out BodySwitchTraumaMode mode)
    {
        switch (text.ToLowerInvariant())
        {
            case "auto":
            case "automatic":
                mode = BodySwitchTraumaMode.Automatic;
                return true;
            case "transfer":
                mode = BodySwitchTraumaMode.Transfer;
                return true;
            case "stash":
            case "stasis":
                mode = BodySwitchTraumaMode.Stash;
                return true;
            default:
                mode = BodySwitchTraumaMode.Automatic;
                return false;
        }
    }

    private static string DescribePattern(IEntityDescriptionPattern pattern)
    {
        return pattern is null
            ? "None".ColourError()
            : $"#{pattern.Id.ToString("N0")} {pattern.Pattern.ColourCommand()}";
    }

	private static string CommandArgument(string text)
	{
		return text.Any(char.IsWhiteSpace)
			? $"\"{text}\""
			: text;
	}

    private static void BodyAddForm(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which character do you want to add a form to?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target is not MudSharp.Character.Character concreteTarget)
        {
            actor.OutputHandler.Send("You do not see any such character.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which race do you want to use for the new form?");
            return;
        }

        IRace race = actor.Gameworld.Races.GetByIdOrName(ss.PopSpeech());
        if (race is null)
        {
            actor.OutputHandler.Send("There is no such race.");
            return;
        }

        IEthnicity ethnicity = null;
        Gender? gender = null;
        if (!ss.IsFinished)
        {
            var text = ss.PopSpeech();
            if (text.TryParseEnum<Gender>(out Gender parsedGender))
            {
                gender = parsedGender;
            }
            else
            {
                ethnicity = actor.Gameworld.Ethnicities.GetByIdOrName(text);
                if (ethnicity is null)
                {
                    actor.OutputHandler.Send("There is no such ethnicity.");
                    return;
                }

                if (!ss.IsFinished)
                {
                    if (!ss.PopSpeech().TryParseEnum<Gender>(out parsedGender))
                    {
                        actor.OutputHandler.Send("That is not a valid gender.");
                        return;
                    }

                    gender = parsedGender;
                }
            }
        }

        if (!concreteTarget.TryAddForm(race, ethnicity, gender, out var form, out var whyNot))
        {
            actor.OutputHandler.Send(whyNot);
            return;
        }

        actor.OutputHandler.Send(
            $"You add the {form.Alias.ColourName()} form to {concreteTarget.HowSeen(actor, true)}.");
    }

	private static void BodyDeleteForm(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which character do you want to delete a form from?");
			return;
		}

		var targetText = ss.PopSpeech();
		ICharacter target = actor.TargetActor(targetText);
		if (target is not MudSharp.Character.Character concreteTarget)
		{
			actor.OutputHandler.Send("You do not see any such character.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which form do you want to delete?");
			return;
		}

		var formText = ss.PopSpeech();
		ICharacterForm form = ResolveForm(concreteTarget, formText);
		if (form is null)
		{
			actor.OutputHandler.Send("They do not have any such form.");
			return;
		}

		if (ss.IsFinished || !ss.SafeRemainingArgument.EqualTo("confirm"))
		{
			actor.OutputHandler.Send(
				$"You are about to permanently delete the {form.Alias.ColourName()} form for {concreteTarget.HowSeen(actor, true)}.\n\n" +
				$"This will delete dormant body #{form.Body.Id.ToString("N0", actor).ColourValue()} ({form.Body.Race.Name.ColourName()}, {form.Body.Ethnicity.Name.ColourName()}, {form.Body.Gender.Name.ColourValue()}), its form metadata, any source mappings for that body, and any items currently on that dormant body.\n\n" +
				$"This cannot be undone. Type {"body delform".ColourCommand()} {CommandArgument(targetText).ColourCommand()} {CommandArgument(formText).ColourCommand()} {"confirm".ColourCommand()} to proceed.");
			return;
		}

		var alias = form.Alias;
		var bodyId = form.Body.Id;
		if (!concreteTarget.TryDeleteForm(form, out var whyNot))
		{
			actor.OutputHandler.Send(whyNot);
			return;
		}

		actor.OutputHandler.Send(
			$"You delete the {alias.ColourName()} form and dormant body #{bodyId.ToString("N0", actor).ColourValue()} from {concreteTarget.HowSeen(actor, true)}.");
	}

    private static void BodyFormSet(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which character's form do you want to edit?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target is not MudSharp.Character.Character concreteTarget)
        {
            actor.OutputHandler.Send("You do not see any such character.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which form do you want to edit?");
            return;
        }

        ICharacterForm form = ResolveForm(concreteTarget, ss.PopSpeech());
        if (form is null)
        {
            actor.OutputHandler.Send("They do not have any such form.");
            return;
        }

        if (ss.IsFinished)
        {
            ShowAdminForm(actor, concreteTarget, form);
            return;
        }

        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "alias":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("What alias do you want to set for that form?");
                    return;
                }

                if (!concreteTarget.TrySetFormAlias(form, ss.SafeRemainingArgument, out var aliasWhyNot))
                {
                    actor.OutputHandler.Send(aliasWhyNot);
                    return;
                }

                actor.OutputHandler.Send($"That form is now known as {form.Alias.ColourName()}.");
                return;

            case "trauma":
            case "traumamode":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("You must specify auto, transfer or stash.");
                    return;
                }

                if (!TryParseTraumaModeChoice(ss.SafeRemainingArgument, out var traumaMode))
                {
                    actor.OutputHandler.Send("You must specify auto, transfer or stash.");
                    return;
                }

                if (!concreteTarget.TrySetFormTraumaMode(form, traumaMode, out var traumaWhyNot))
                {
                    actor.OutputHandler.Send(traumaWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form will now use {form.TraumaMode.DescribeEnum().ColourValue()} trauma handling when switching.");
                return;

            case "echo":
            case "transformecho":
            case "transformationecho":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("What transformation echo should that form use, or should it be defaulted or suppressed?");
                    return;
                }

                var echoText = ss.SafeRemainingArgument;
                string? transformationEcho = echoText.EqualToAny("clear", "default")
                    ? null
                    : echoText.EqualToAny("none", "suppress", "blank")
                        ? string.Empty
                        : echoText;
                if (!concreteTarget.TrySetFormTransformationEcho(form, transformationEcho, out var echoWhyNot))
                {
                    actor.OutputHandler.Send(echoWhyNot);
                    return;
                }

                actor.OutputHandler.Send(form.TransformationEcho switch
                {
                    null => "That form will now use the default transformation echo.",
                    "" => "That form will no longer emit a transformation echo.",
                    _ => $"That form will now echo {form.TransformationEcho.ColourCommand()} when it transforms."
                });
                return;

            case "allow":
                bool allow = !form.AllowVoluntarySwitch;
                if (!ss.IsFinished && !TryParseBooleanChoice(ss.SafeRemainingArgument, out allow))
                {
                    actor.OutputHandler.Send("You must specify true or false if you provide an explicit value.");
                    return;
                }

                if (!concreteTarget.TrySetFormAllowVoluntary(form, allow, out var allowWhyNot))
                {
                    actor.OutputHandler.Send(allowWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form will {form.AllowVoluntarySwitch.NowNoLonger()} permit voluntary switching.");
                return;

            case "canprog":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("Which prog should control whether that form can be voluntarily used?");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("clear", "none"))
                {
                    if (!concreteTarget.TryClearFormCanSwitchProg(form, out var clearCanWhyNot))
                    {
                        actor.OutputHandler.Send(clearCanWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send("That form no longer has a voluntary-switch eligibility prog.");
                    return;
                }

                IFutureProg canProg = new ProgLookupFromBuilderInput(actor, ss.SafeRemainingArgument,
                    ProgVariableTypes.Boolean, [ProgVariableTypes.Character]).LookupProg();
                if (canProg is null)
                {
                    return;
                }

                if (!concreteTarget.TrySetFormCanSwitchProg(form, canProg, out var canWhyNot))
                {
                    actor.OutputHandler.Send(canWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form will now use the {canProg.MXPClickableFunctionName()} prog to decide whether voluntary switching is allowed.");
                return;

            case "whycantprog":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("Which prog should supply the denial message for voluntary switching?");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("clear", "none"))
                {
                    if (!concreteTarget.TryClearFormWhyCantProg(form, out var clearWhyCantWhyNot))
                    {
                        actor.OutputHandler.Send(clearWhyCantWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send("That form no longer has a denial-message prog.");
                    return;
                }

                IFutureProg whyCantProg = new ProgLookupFromBuilderInput(actor, ss.SafeRemainingArgument,
                    ProgVariableTypes.Text, [ProgVariableTypes.Character]).LookupProg();
                if (whyCantProg is null)
                {
                    return;
                }

                if (!concreteTarget.TrySetFormWhyCantProg(form, whyCantProg, out var whyCantWhyNot))
                {
                    actor.OutputHandler.Send(whyCantWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form will now use the {whyCantProg.MXPClickableFunctionName()} prog for voluntary-switch denial messages.");
                return;

            case "visibleprog":
            case "visibilityprog":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("Which prog should control whether the owner can see that form?");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("clear", "none"))
                {
                    if (!concreteTarget.TryClearFormVisibilityProg(form, out var clearVisibleWhyNot))
                    {
                        actor.OutputHandler.Send(clearVisibleWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send("That form no longer has a visibility prog.");
                    return;
                }

                IFutureProg visibleProg = new ProgLookupFromBuilderInput(actor, ss.SafeRemainingArgument,
                    ProgVariableTypes.Boolean, [ProgVariableTypes.Character]).LookupProg();
                if (visibleProg is null)
                {
                    return;
                }

                if (!concreteTarget.TrySetFormVisibilityProg(form, visibleProg, out var visibleWhyNot))
                {
                    actor.OutputHandler.Send(visibleWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form will now use the {visibleProg.MXPClickableFunctionName()} prog to decide whether its owner can see it.");
                return;

            case "sdescpattern":
            case "shortdescpattern":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("Which short description pattern should that form use, or should it be randomised or cleared?");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("random", "auto"))
                {
                    if (!concreteTarget.TryRandomiseFormDescriptionPattern(form, EntityDescriptionType.ShortDescription,
                            out var randomSdescWhyNot))
                    {
                        actor.OutputHandler.Send(randomSdescWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send(
                        $"That form now uses the short description pattern {DescribePattern(form.Body.ShortDescriptionPattern)}.");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("clear", "none"))
                {
                    if (!concreteTarget.TryClearFormDescriptionPattern(form, EntityDescriptionType.ShortDescription,
                            out var clearSdescWhyNot))
                    {
                        actor.OutputHandler.Send(clearSdescWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send("That form no longer uses a short description pattern.");
                    return;
                }

                var shortPattern = actor.Gameworld.EntityDescriptionPatterns.GetByIdOrName(ss.SafeRemainingArgument);
                if (shortPattern is null || shortPattern.Type != EntityDescriptionType.ShortDescription)
                {
                    actor.OutputHandler.Send("There is no such short description pattern.");
                    return;
                }

                if (!concreteTarget.TrySetFormDescriptionPattern(form, shortPattern, out var sdescWhyNot))
                {
                    actor.OutputHandler.Send(sdescWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form now uses the short description pattern {DescribePattern(form.Body.ShortDescriptionPattern)}.");
                return;

            case "fdescpattern":
            case "descpattern":
            case "fulldescpattern":
                if (ss.IsFinished)
                {
                    actor.OutputHandler.Send("Which full description pattern should that form use, or should it be randomised or cleared?");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("random", "auto"))
                {
                    if (!concreteTarget.TryRandomiseFormDescriptionPattern(form, EntityDescriptionType.FullDescription,
                            out var randomFdescWhyNot))
                    {
                        actor.OutputHandler.Send(randomFdescWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send(
                        $"That form now uses the full description pattern {DescribePattern(form.Body.FullDescriptionPattern)}.");
                    return;
                }

                if (ss.SafeRemainingArgument.EqualToAny("clear", "none"))
                {
                    if (!concreteTarget.TryClearFormDescriptionPattern(form, EntityDescriptionType.FullDescription,
                            out var clearFdescWhyNot))
                    {
                        actor.OutputHandler.Send(clearFdescWhyNot);
                        return;
                    }

                    actor.OutputHandler.Send("That form no longer uses a full description pattern.");
                    return;
                }

                var fullPattern = actor.Gameworld.EntityDescriptionPatterns.GetByIdOrName(ss.SafeRemainingArgument);
                if (fullPattern is null || fullPattern.Type != EntityDescriptionType.FullDescription)
                {
                    actor.OutputHandler.Send("There is no such full description pattern.");
                    return;
                }

                if (!concreteTarget.TrySetFormDescriptionPattern(form, fullPattern, out var fdescWhyNot))
                {
                    actor.OutputHandler.Send(fdescWhyNot);
                    return;
                }

                actor.OutputHandler.Send(
                    $"That form now uses the full description pattern {DescribePattern(form.Body.FullDescriptionPattern)}.");
                return;
        }

        actor.OutputHandler.Send("You must specify alias, trauma, echo, allow, canprog, whycantprog, visibleprog, sdescpattern or fdescpattern.");
    }

    private static void ShowAdminForm(ICharacter actor, ICharacter target, ICharacterForm form)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Form {form.Alias.ColourName()} for {target.HowSeen(actor, true)}");
        sb.AppendLine();
        sb.AppendLine($"Body Id: {form.Body.Id.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Race: {form.Body.Race.Name.ColourName()}");
        sb.AppendLine($"Ethnicity: {form.Body.Ethnicity.Name.ColourName()}");
        sb.AppendLine($"Gender: {form.Body.Gender.Name.ColourValue()}");
        sb.AppendLine($"Sort Order: {form.SortOrder.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Trauma Mode: {form.TraumaMode.DescribeEnum().ColourValue()}");
        sb.AppendLine($"Transformation Echo: {form.TransformationEcho switch
        {
            null => $"Default ({actor.Gameworld.GetStaticString("DefaultFormTransformationEcho").ColourCommand()})",
            "" => "Suppressed".ColourError(),
            _ => form.TransformationEcho.ColourCommand()
        }}");
        sb.AppendLine($"Allow Voluntary Switch: {form.AllowVoluntarySwitch.ToColouredString()}");
        sb.AppendLine($"Can Switch Prog: {form.CanVoluntarilySwitchProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Why-Cant Prog: {form.WhyCannotVoluntarilySwitchProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Visibility Prog: {form.CanSeeFormProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Short Description Pattern: {DescribePattern(form.Body.ShortDescriptionPattern)}");
        sb.AppendLine($"Full Description Pattern: {DescribePattern(form.Body.FullDescriptionPattern)}");
        actor.OutputHandler.Send(sb.ToString());
    }

    private static void BodySwitch(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which character do you want to force into another form?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target is not MudSharp.Character.Character concreteTarget)
        {
            actor.OutputHandler.Send("You do not see any such character.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which form do you want them to switch into?");
            return;
        }

        ICharacterForm form = ResolveForm(concreteTarget, ss.SafeRemainingArgument);
        if (form is null)
        {
            actor.OutputHandler.Send("They do not have any such form.");
            return;
        }

        if (!concreteTarget.CanSwitchBody(form.Body, BodySwitchIntent.Forced, out var whyNot))
        {
            actor.OutputHandler.Send(whyNot);
            return;
        }

        if (!concreteTarget.SwitchToBody(form.Body, BodySwitchIntent.Forced))
        {
            actor.OutputHandler.Send("The form switch failed.");
            return;
        }

        actor.OutputHandler.Send(
            $"You force {concreteTarget.HowSeen(actor, true)} into the {form.Alias.ColourName()} form.");
    }

    [PlayerCommand("Uncovered", "uncovered")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("uncovered", @"The #3uncovered#0 command shows which body parts on a visible character are currently uncovered by opaque worn items. It is useful when choosing locations for clothing, tattoos, scars, examinations or other body-targeted actions.

The syntax is:

	#3uncovered <target>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Uncovered(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anyone like that from whom to view the uncovered bodyparts.");
            return;
        }

        List<IBodypart> bodyparts = target.Body.Bodyparts.ToList();
        List<(IGameItem Item, IWear Wearloc, IWearlocProfile Profile)> coverInfo = target.Body.WornItemsFullInfo.ToList();
        List<IBodypart> uncoveredParts = new();
        Dictionary<IBodypart, bool> transparentDictionary = new();

        foreach (IBodypart part in bodyparts)
        {
            if (coverInfo.Any(x => x.Wearloc == part && !x.Profile.Transparent))
            {
                continue;
            }

            uncoveredParts.Add(part);
            transparentDictionary[part] = coverInfo.Where(x => x.Wearloc == part).Any();
        }

        if (!uncoveredParts.Any())
        {
            actor.OutputHandler.Send(new EmoteOutput(
                new Emote("@ are|is completely covered up, not even a single bodypart is visible.", target)));
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"The following bodyparts are visible for {target.HowSeen(actor)}:");
        foreach (IBodypartWithInventoryDisplayOrder part in uncoveredParts.OfType<IBodypartWithInventoryDisplayOrder>().OrderBy(x => x.DisplayOrder))
        {
            sb.AppendLine(
                $"\t{part.FullDescription()}{(transparentDictionary[part] ? " (covered by transparent items)" : "")}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Evaluate", "evaluate")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("Evaluate", @"This command is used to get detailed information about an item's functionality, beyond what you see in other perception commands like LOOK. Evaluate is used when you really want to understand the details of how something works.

The syntax for this command is simply #3evaluate <target>#0.", AutoHelp.HelpArgOrNoArg)]
    protected static void Evaluate(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());

        IGameItem item = actor.TargetItem(ss.SafeRemainingArgument);
        if (item == null)
        {
            actor.Send("You don't see anything like that.");
            return;
        }

        actor.Send(item.Evaluate(actor));
    }
}
