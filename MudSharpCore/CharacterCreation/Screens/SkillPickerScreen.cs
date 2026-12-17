using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.CharacterCreation.Resources;
using MudSharp.Editor;
using MudSharp.Help;
using System.Reflection;

namespace MudSharp.CharacterCreation.Screens;

public class SkillPickerScreenStoryboard : ChargenScreenStoryboard
{
    private SkillPickerScreenStoryboard()
    {
    }

    public SkillPickerScreenStoryboard(IFuturemud gameworld, Models.ChargenScreenStoryboard dbitem)
        : base(dbitem, gameworld)
    {
        XElement definition = XElement.Parse(dbitem.StageDefinition);
        Blurb = definition.Element("Blurb").Value;
        NumberOfSkillPicksProg = long.TryParse(definition.Element("NumberOfSkillPicksProg").Value, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.FirstOrDefault(
                x =>
                    x.FunctionName.Equals(definition.Element("NumberOfSkillPicksProg").Value,
                        StringComparison.InvariantCultureIgnoreCase));
        FreeSkillsProg = long.TryParse(definition.Element("FreeSkillsProg").Value, out value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.FirstOrDefault(
                x =>
                    x.FunctionName.Equals(definition.Element("FreeSkillsProg").Value,
                        StringComparison.InvariantCultureIgnoreCase));
        XElement suggestedSkillsProg = definition.Element("SuggestedSkillsProg");
        if (suggestedSkillsProg is not null &&
            !string.IsNullOrWhiteSpace(suggestedSkillsProg.Value) &&
            !suggestedSkillsProg.Value.EqualTo("none"))
        {
            SuggestedSkillsProg = long.TryParse(suggestedSkillsProg.Value, out value)
                ? Gameworld.FutureProgs.Get(value)
                : Gameworld.FutureProgs.FirstOrDefault(
                    x => x.FunctionName.Equals(suggestedSkillsProg.Value,
                        StringComparison.InvariantCultureIgnoreCase));
        }
    }

    protected SkillPickerScreenStoryboard(IFuturemud gameworld, IChargenScreenStoryboard storyboard) : base(gameworld,
        storyboard)
    {
        switch (storyboard)
        {
            case SkillSkipperScreenStoryboard skip:
                FreeSkillsProg = skip.FreeSkillsProg;
                NumberOfSkillPicksProg = Gameworld.FutureProgs.FirstOrDefault(x => x.FunctionName.EqualTo("AlwaysOne"));
                Blurb =
                    "You may now select the skills that your character begins the game with. You can also learn new skills in game.";
                break;
            case SkillCostPickerScreenStoryboard cost:
                FreeSkillsProg = cost.FreeSkillsProg;
                Blurb = cost.SkillPickerBlurb;
                NumberOfSkillPicksProg = cost.NumberOfFreeSkillPicksProg;
                break;
            case SkillBoostSkipperScreenStoryboard boost:
                FreeSkillsProg = boost.FreeSkillsProg;
                NumberOfSkillPicksProg = Gameworld.FutureProgs.FirstOrDefault(x => x.FunctionName.EqualTo("AlwaysOne"));
                Blurb =
                    "You may now select the skills that your character begins the game with. You can also learn new skills in game.";
                break;
        }

        SaveAfterTypeChange();
    }

    protected override string StoryboardName => "SkillPicker";

    public IFutureProg NumberOfSkillPicksProg { get; protected set; }
    public IFutureProg FreeSkillsProg { get; protected set; }
    public IFutureProg SuggestedSkillsProg { get; protected set; }

    public string Blurb { get; protected set; }

    public override ChargenStage Stage => ChargenStage.SelectSkills;

    #region Overrides of ChargenScreenStoryboard

    /// <inheritdoc />
    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("Blurb", new XCData(Blurb)),
            new XElement("NumberOfSkillPicksProg", NumberOfSkillPicksProg?.Id ?? 0),
            new XElement("FreeSkillsProg", FreeSkillsProg?.Id ?? 0),
            new XElement("SuggestedSkillsProg", SuggestedSkillsProg?.Id ?? 0)
        ).ToString();
    }

    #endregion

    public override string Show(ICharacter voyeur)
    {
        StringBuilder sb = new();
        sb.Append(ShowHeader(voyeur));
        sb.AppendLine();
        sb.AppendLine(
            "This screen allows a player to select a number of skills to start with, with no extras permitted and no boosts screen."
                .Wrap(voyeur.InnerLineFormatLength).ColourCommand());
        sb.AppendLine();
        sb.AppendLine($"Free Skills Prog: {FreeSkillsProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Suggested Skills Prog: {SuggestedSkillsProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"# Picks Prog: {NumberOfSkillPicksProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine();
        sb.AppendLine("Skill Blurb".GetLineWithTitle(voyeur, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine(Blurb.Wrap(voyeur.InnerLineFormatLength).SubstituteANSIColour());
        return sb.ToString();
    }

    public static void RegisterFactory()
    {
        ChargenStoryboard.RegisterFactory(ChargenStage.SelectSkills,
            new ChargenScreenStoryboardFactory("SkillPicker",
                (game, dbitem) => new SkillPickerScreenStoryboard(game, dbitem),
                (game, other) => new SkillPickerScreenStoryboard(game, other)),
            "SkillPicker",
            "Pick a # of skills and boosts",
            ((ChargenScreenStoryboard)Activator.CreateInstance(MethodBase.GetCurrentMethod().DeclaringType, true))
            .HelpText);
    }

    public override IChargenScreen GetScreen(IChargen chargen)
    {
        return SkillGroupScreen.Wrap(chargen, FreeSkillsProg, () => new SkillPickerScreen(chargen, this));
    }

    public override IEnumerable<(IChargenResource Resource, int Cost)> ChargenCosts(IChargen chargen)
    {
        foreach (IChargenResource resource in Gameworld.ChargenResources)
        {
            int sum = 0;
            foreach (ITraitDefinition skill in chargen.SelectedSkills)
            {
                if (!chargen.Grants(ChargenBenefitType.Skill, skill.Id)) sum += skill.ResourceCost(resource);
            }

            yield return (resource, sum);
        }
    }

    internal class SkillPickerScreen : ChargenScreen
    {
        protected List<ITraitDefinition> CurrentSelectables = new();
        protected IEnumerable<ITraitDefinition> FreeSkills;
        protected IEnumerable<ITraitDefinition> RoleSkills;
        protected List<ITraitDefinition> LastCurrentSelectables;
        protected SkillPickerScreenStoryboard Storyboard;

        internal SkillPickerScreen(IChargen chargen, SkillPickerScreenStoryboard storyboard)
            : base(chargen, storyboard)
        {
            Storyboard = storyboard;
            if (Chargen.SkillClaims?.Initialised != true) Chargen.SelectedSkills.Clear();
            FreeSkills = SkillGroupResolver.MandatorySkills(chargen, storyboard.FreeSkillsProg);
            FreeSkills = SkillGroupResolver.FreeSkills(chargen, FreeSkills).ToList();
            RoleSkills = chargen.SelectedRoles
                                .SelectMany(x => x.TraitAdjustments.Where(y => y.Value.giveIfMissing && y.Key is ISkillDefinition)).Select(x => x.Key)
                                .Distinct()
                                .Where(x => !FreeSkills.Contains(x))
                                .Where(x => !x.Hidden)
                                .ToList();
            Chargen.SelectedSkills = Chargen.SelectedSkills.Union(FreeSkills).ToList();
            SetCurrentSelectables();
            foreach (ITraitDefinition skill in (chargen.SkillClaims?.SuggestionsApplied == true ? [] : storyboard.SuggestedSkillsProg?.ExecuteCollection<ITraitDefinition>(SkillGroupResolver.SelectionContext(chargen)) ?? []))
            {
                if (!CanSelectSuggestedSkill(skill, FreeSkills, CurrentSelectables, Chargen.SelectedSkills,
                        () => Convert.ToDouble(storyboard.NumberOfSkillPicksProg.Execute(SkillGroupResolver.SelectionContext(chargen)))))
                {
                    continue;
                }

                Chargen.SelectedSkills.Add(skill);
                SetCurrentSelectables();
            }

            if (chargen.SkillClaims?.Initialised == true) chargen.SkillClaims.SuggestionsApplied = true;
            LastCurrentSelectables = CurrentSelectables;
        }

        internal static bool CanSelectSuggestedSkill(ITraitDefinition skill,
            IEnumerable<ITraitDefinition> freeSkills, IEnumerable<ITraitDefinition> currentSelectables,
            IEnumerable<ITraitDefinition> selectedSkills, Func<double> maximumSkillPicks)
        {
            return skill is not null &&
                   skill.TraitType == TraitType.Skill &&
                   !skill.Hidden &&
                   !freeSkills.Contains(skill) &&
                   currentSelectables.Contains(skill) &&
                   !selectedSkills.Contains(skill) &&
                   selectedSkills.Except(freeSkills).Count() < maximumSkillPicks();
        }

        internal static bool DoesNotExceedSkillPickLimit(IEnumerable<ITraitDefinition> freeSkills,
            IEnumerable<ITraitDefinition> selectedSkills, double maximumSkillPicks)
        {
            return selectedSkills.Except(freeSkills).Count() <= maximumSkillPicks;
        }

        public override ChargenStage AssociatedStage => ChargenStage.SelectSkills;

        public override string Display()
        {
            if (!ShownChargenAdvice && HasChargenAdvice())
            {
                return DisplayChargenAdvice();
            }

            List<ITraitDefinition> selectedSkills = Chargen.SelectedSkills.Except(FreeSkills).ToList();
            List<ITraitDefinition> languages = CurrentSelectables.Where(x => x.Group.EqualTo("language")).ToList();
            List<ITraitDefinition> nonLanguages = CurrentSelectables.Where(x => !languages.Contains(x)).ToList();
            if (languages.Any())
            {
                return DisplayLanguages(selectedSkills, languages, nonLanguages);
            }

            return
                $@"{"Skill Selection".Colour(Telnet.Cyan)}

{Storyboard.Blurb.SubstituteANSIColour().Wrap(Chargen.Account.InnerLineFormatLength)}

You get the following skills for free:

{FreeSkills.Where(x => !x.Hidden).Select(x => x.Name.Colour(Telnet.Green)).DefaultIfEmpty("None".Colour(Telnet.Yellow)).ListToString().Wrap(Chargen.Account.InnerLineFormatLength)}{(RoleSkills.Any() ? $@"

You are also potentially getting the following skills from roles, but may get a higher value from selecting them here too:

{RoleSkills.Where(x => !x.Hidden).Select(x => x.Name.Colour(Telnet.Green)).DefaultIfEmpty("None".Colour(Telnet.Yellow)).ListToString().Wrap(Chargen.Account.InnerLineFormatLength)}" : "")}

You can select from the following skills:

{CurrentSelectables.Select(x => x.Name.Colour(Chargen.SelectedSkills.Contains(x) ? Telnet.Green : Telnet.White).Parentheses(Chargen.SelectedSkills.Contains(x)).FluentTagMXP(LastCurrentSelectables.Contains(x) ? null : "B").FluentTagMXP(LastCurrentSelectables.Contains(x) ? null : "I")).ArrangeStringsOntoLines((uint)Account.LineFormatLength / 30, (uint)Account.LineFormatLength)}

You have selected {selectedSkills.Count} of a possible {Convert.ToDouble(Storyboard.NumberOfSkillPicksProg.Execute(SkillGroupResolver.SelectionContext(Chargen)))} skills{(Storyboard.Gameworld.ChargenResources.Any(x => selectedSkills.Any(y => y.ResourceCost(x) > 0)) ? $", costing {Storyboard.Gameworld.ChargenResources.Where(x => selectedSkills.Sum(y => y.ResourceCost(x)) > 0).Select(x => $"{selectedSkills.Sum(y => y.ResourceCost(x))} {x.Alias}".Colour(Telnet.Green)).ListToString()}" : "")}.
Type the name of the skill you would like to select, or type {"done".Colour(Telnet.Yellow)} to finish.";
        }

        private string DisplayLanguages(List<ITraitDefinition> selectedSkills, List<ITraitDefinition> languages,
            List<ITraitDefinition> nonLanguages)
        {
            return
                $@"{"Skill Selection".Colour(Telnet.Cyan)}

{Storyboard.Blurb.SubstituteANSIColour().Wrap(Chargen.Account.InnerLineFormatLength)}

You get the following skills for free:

{FreeSkills.Where(x => !x.Hidden).Select(x => x.Name.Colour(Telnet.Green)).DefaultIfEmpty("None".Colour(Telnet.Yellow)).ListToString().Wrap(Chargen.Account.InnerLineFormatLength)}{(RoleSkills.Any() ? $@"

You are also potentially getting the following skills from roles, but may get a higher value from selecting them here too:

{RoleSkills.Where(x => !x.Hidden).Select(x => x.Name.Colour(Telnet.Green)).DefaultIfEmpty("None".Colour(Telnet.Yellow)).ListToString().Wrap(Chargen.Account.InnerLineFormatLength)}" : "")}

You can select from the following skills:

{nonLanguages.Select(x => x.Name.Colour(Chargen.SelectedSkills.Contains(x) ? Telnet.Green : Telnet.White).Parentheses(Chargen.SelectedSkills.Contains(x)).FluentTagMXP(LastCurrentSelectables.Contains(x) ? null : "B").FluentTagMXP(LastCurrentSelectables.Contains(x) ? null : "I")).ArrangeStringsOntoLines((uint)Account.LineFormatLength / 30, (uint)Account.LineFormatLength)}

You also have the following languages available:

{languages.Select(x => x.Name.Colour(Chargen.SelectedSkills.Contains(x) ? Telnet.Green : Telnet.White).Parentheses(Chargen.SelectedSkills.Contains(x)).FluentTagMXP(LastCurrentSelectables.Contains(x) ? null : "B").FluentTagMXP(LastCurrentSelectables.Contains(x) ? null : "I")).ArrangeStringsOntoLines((uint)Account.LineFormatLength / 30, (uint)Account.LineFormatLength)}

You have selected {selectedSkills.Count} of a possible {Convert.ToDouble(Storyboard.NumberOfSkillPicksProg.Execute(SkillGroupResolver.SelectionContext(Chargen)))} skills{(Storyboard.Gameworld.ChargenResources.Any(x => selectedSkills.Any(y => y.ResourceCost(x) > 0)) ? $", costing {Storyboard.Gameworld.ChargenResources.Where(x => selectedSkills.Sum(y => y.ResourceCost(x)) > 0).Select(x => $"{selectedSkills.Sum(y => y.ResourceCost(x))} {x.Alias}".Colour(Telnet.Green)).ListToString()}" : "")}.
Type the name of the skill you would like to select, or type {"done".Colour(Telnet.Yellow)} to finish.";
        }

        private void SetCurrentSelectables()
        {
            LastCurrentSelectables = CurrentSelectables;
            var context = SkillGroupResolver.SelectionContext(Chargen);
            CurrentSelectables =
                Storyboard.Gameworld.Traits
                          .Where(x => x.TraitType == TraitType.Skill && (x.ChargenAvailable(context) || (Chargen.SkillClaims?.Initialised == true && Chargen.SelectedSkills.Contains(x))))
                          .Where(x => !FreeSkills.Contains(x))
                          .OrderBy(x => x.Name).ToList();
        }

        private bool CanProgress()
        {
            if (SkillGroupResolver.UnavailableOrdinarySkills(Chargen).Any()) return false;
            return DoesNotExceedSkillPickLimit(
                       FreeSkills,
                       Chargen.SelectedSkills,
                       Convert.ToDouble(Storyboard.NumberOfSkillPicksProg.Execute(SkillGroupResolver.SelectionContext(Chargen)))) &&
                   !Chargen.SelectedSkills.All(x => Chargen.Gameworld.Languages.All(y => y.LinkedTrait != x));

            // TODO - other reasons why skill selection couldn't continue
        }

        private string WhyCannotProgress()
        {
            var unavailable = SkillGroupResolver.UnavailableOrdinarySkills(Chargen).ToList();
            if (unavailable.Count > 0) return $"These ordinary choices are no longer available: {unavailable.Select(x => x.Name).ListToString()}. Type their names to remove them before continuing.";
            if (!DoesNotExceedSkillPickLimit(
                    FreeSkills,
                    Chargen.SelectedSkills,
                    Convert.ToDouble(Storyboard.NumberOfSkillPicksProg.Execute(SkillGroupResolver.SelectionContext(Chargen)))))
            {
                return "You have selected more skills than your current skill-pick allowance. Remove a skill before continuing.";
            }

            if (Chargen.SelectedSkills.All(x => Chargen.Gameworld.Languages.All(y => y.LinkedTrait != x)))
            {
                return
                    "You must select at least one language before you can advance past skill selection, and you have not selected any.";
            }

            return "You cannot advance past skill selection yet because one or more chargen requirements have not been satisfied.";
        }

        public override string HandleCommand(string command)
        {
            if (string.IsNullOrEmpty(command))
            {
                return Display();
            }

            if (!ShownChargenAdvice && HasChargenAdvice())
            {
                return HandleCommandChargenAdvice(command);
            }

            string lcommand = command.ToLowerInvariant();
            if (lcommand == "done")
            {
                if (!CanProgress())
                {
                    return WhyCannotProgress();
                }

                Chargen.SelectedSkills = Chargen.SelectedSkills.Distinct().ToList();
                // TODO - why is this necessary?
                State = ChargenScreenState.Complete;
                return "";
            }

            if (lcommand.Equals("help", StringComparison.InvariantCultureIgnoreCase) ||
                lcommand.StartsWith("help ", StringComparison.InvariantCultureIgnoreCase))
            {
                StringStack ss = new(lcommand.RemoveFirstWord());
                if (ss.IsFinished)
                {
                    return "What skill do you want to see help for?";
                }

                string argument = ss.SafeRemainingArgument;
                ITraitDefinition hskill =
                    CurrentSelectables.FirstOrDefault(
                        x => x.Name.StartsWith(argument, StringComparison.InvariantCultureIgnoreCase));
                if (hskill == null)
                {
                    return "That is not a valid skill to see help for.";
                }

                IHelpfile helpfile =
                    Chargen.Gameworld.Helpfiles.FirstOrDefault(
                        x => x.Name.Equals(hskill.Name, StringComparison.InvariantCultureIgnoreCase));
                return helpfile == null
                    ? $"There is no helpfile for the {hskill.Name.Proper()} skill. Sorry!"
                    : helpfile.DisplayHelpFile(Chargen);
            }

            ITraitDefinition skill =
                CurrentSelectables.FirstOrDefault(
                    x => x.Name.StartsWith(lcommand, StringComparison.InvariantCultureIgnoreCase));
            if (skill == null)
            {
                return "That is not a valid skill.";
            }

            if (FreeSkills.Contains(skill))
            {
                return "You receive that skill automatically, and cannot select or unselect it.";
            }

            if (Chargen.SelectedSkills.Contains(skill))
            {
                Chargen.SelectedSkills.Remove(skill);
                if (Chargen.SkillClaims?.Initialised != true) Chargen.SelectedSkills.RemoveAll(x => !FreeSkills.Contains(x) && !x.ChargenAvailable(Chargen));
                SetCurrentSelectables();
            }
            else
            {
                if (Chargen.SelectedSkills.Except(FreeSkills).Count() >=
                    Convert.ToDouble(Storyboard.NumberOfSkillPicksProg.Execute(SkillGroupResolver.SelectionContext(Chargen))))
                {
                    return "You cannot pick any more skills. Type " + "done".Colour(Telnet.Yellow) +
                           " if you are done.";
                }

                Chargen.SelectedSkills.Add(skill);
                SetCurrentSelectables();
            }

			SkillGroupResolver.CaptureOrdinaryClaims(Chargen);
            Chargen.RecalculateCurrentCosts();
            return Display();
        }
    }

    #region Building Commands

    public override string HelpText => $@"{BaseHelpText}
	#3blurb#0 - drops you into an editor to change the blurb
	#3freeskills <prog>#0 - sets the free skills prog
	#3suggestedskills <prog|none>#0 - sets or clears the suggested skills prog
	#3picks <prog>#0 - sets a prog for how many skill picks the player gets";

    /// <inheritdoc />
    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "blurb":
                return BuildingCommandBlurb(actor, command);
            case "picks":
                return BuildingCommandPicks(actor, command);
            case "freeskills":
            case "freeskillsprog":
            case "freeskill":
            case "freeskillprog":
            case "skillsprog":
            case "skillprog":
                return BuildingCommandFreeSkills(actor, command);
            case "suggestedskills":
            case "suggestedskillsprog":
            case "suggestedskill":
            case "suggestedskillprog":
                return BuildingCommandSuggestedSkills(actor, command);
        }

        return BuildingCommandFallback(actor, command.GetUndo());
    }

    private bool BuildingCommandPicks(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog should control the number of skill picks available to players?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Number, new List<ProgVariableTypes>
            {
                ProgVariableTypes.Chargen
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        NumberOfSkillPicksProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"The prog {prog.MXPClickableFunctionName()} will now control the number of skill picks available to players.");
        return true;
    }

    private bool BuildingCommandFreeSkills(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to use to control which skills a character gets for free?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Collection | ProgVariableTypes.Trait, new List<ProgVariableTypes>
            {
                ProgVariableTypes.Chargen
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        FreeSkillsProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"The prog {prog.MXPClickableFunctionName()} will now be used to control which skills characters get for free.");
        return true;
    }

    private bool BuildingCommandSuggestedSkills(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog should suggest initially selected skills? Use #3none#0 to clear."
                    .SubstituteANSIColour());
            return false;
        }

        if (command.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
        {
            SuggestedSkillsProg = null;
            Changed = true;
            actor.OutputHandler.Send("Characters will no longer have skills suggested on this screen.");
            return true;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Collection | ProgVariableTypes.Trait, new List<ProgVariableTypes>
            {
                ProgVariableTypes.Chargen
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        SuggestedSkillsProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"The prog {prog.MXPClickableFunctionName()} will now suggest initially selected skills.");
        return true;
    }

    private bool BuildingCommandBlurb(ICharacter actor, StringStack command)
    {
        actor.OutputHandler.Send(
            $"Replacing the following text:\n\n{Blurb.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength)}\n\nEnter your new blurb below:\n");
        actor.EditorMode(PostBlurb, CancelBlurb, 1.0, Blurb, EditorOptions.None,
            new object[] { actor.Account.InnerLineFormatLength });
        return true;
    }

    private void CancelBlurb(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to change the blurb for this chargen screen.");
    }

    private void PostBlurb(string text, IOutputHandler handler, object[] args)
    {
        Blurb = text;
        Changed = true;
        handler.Send($"You set the blurb to the following:\n\n{text.Wrap((int)args[0]).SubstituteANSIColour()}");
    }

    #endregion
}
