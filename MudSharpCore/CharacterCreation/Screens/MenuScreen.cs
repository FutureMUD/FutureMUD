using MudSharp.CharacterCreation.Resources;
using System.Reflection;

namespace MudSharp.CharacterCreation.Screens;

public class MenuScreenStoryboard : ChargenScreenStoryboard
{
    private MenuScreenStoryboard()
    {
    }

    public MenuScreenStoryboard(IFuturemud gameworld, Models.ChargenScreenStoryboard dbitem)
        : base(dbitem, gameworld)
    {
    }

    protected override string StoryboardName => "Menu";

    public override ChargenStage Stage => ChargenStage.Menu;

    public override string HelpText => $@"The menu screen storyboard should not be edited";

    #region Overrides of ChargenScreenStoryboard

    /// <inheritdoc />
    protected override string SaveDefinition()
    {
        return new XElement("Definition").ToString();
    }

    #endregion

    public static void RegisterFactory()
    {
        ChargenStoryboard.RegisterFactory(ChargenStage.Menu,
            new ChargenScreenStoryboardFactory("Menu", (game, dbitem) => new MenuScreenStoryboard(game, dbitem)),
            "Menu",
            "The hard-coded default menu",
            ((ChargenScreenStoryboard)Activator.CreateInstance(MethodBase.GetCurrentMethod().DeclaringType, true))
            .HelpText);
    }

    public override string Show(ICharacter voyeur)
    {
        StringBuilder sb = new();
        sb.Append(ShowHeader(voyeur));
        sb.AppendLine();
        sb.AppendLine(
            "This is a hard-coded menu screen that allows people to jump to different stages, resume where they left off etc. There is no customisation possible."
                .Wrap(voyeur.InnerLineFormatLength).ColourCommand());
        return sb.ToString();
    }

    public override IChargenScreen GetScreen(IChargen chargen)
    {
        return new MenuScreen(chargen, this);
    }

    internal class MenuScreen : ChargenScreen
    {
        private readonly MenuScreenStoryboard Storyboard;

        internal MenuScreen(IChargen chargen, MenuScreenStoryboard storyboard)
            : base(chargen, storyboard)
        {
            Storyboard = storyboard;
        }

        public override ChargenStage AssociatedStage => ChargenStage.Menu;

        public override string Display()
        {
            Dictionary<IChargenResource, int> costs = Chargen.ApplicationCosts;
            return
                string.Format(
                    "Character Application Process".Colour(Telnet.Cyan) +
                    "\n\n{1}{0}\nSelect an option from the list above.",
                    Chargen is CharacterCreation.Chargen { HasQuestionnaires: true } application
                        ? QuestionnaireMenu(application)
                        : Storyboard.Gameworld.ChargenStoryboard.DefaultOrder.Select(
                        x =>
                            x.Describe()
                             .Colour(Chargen.CompletedStages.Contains(x)
                                 ? Telnet.Yellow
                                 : Storyboard.Gameworld.ChargenStoryboard.StageDependencies[x].Any(
                                     y => !Chargen.CompletedStages.Contains(y))
                                     ? Telnet.Red
                                     : Telnet.Green)).ArrangeStringsOntoLines(1),
                    costs.Any()
                        ? $"This application currently costs {costs.Select(x => string.Format(Chargen.Account, "{0:N0} {1}", x.Value, x.Value == 1 ? x.Key.Name.TitleCase() : x.Key.PluralName.TitleCase())).ListToString()}.\n\n"
                        : ""
                );
        }

        private static string QuestionnaireMenu(CharacterCreation.Chargen app)
        {
            var route = ChargenRoute.For(app.Gameworld);
            var lines = new List<string>();
            foreach (var step in route.Steps)
            {
                var name = step.QuestionnaireId == 0 ? route.Label(step) : $"questions {route.Label(step)}";
                var blocked = !app.CanOpen(route, step, out _) ||
                    step.QuestionnaireId == 0 && app.Gameworld.ChargenStoryboard.StageDependencies[step.Stage]
                        .Any(x => !app.CompletedStages.Contains(x));
                lines.Add(name.Colour(app.Done(step) ? Telnet.Yellow : blocked ? Telnet.Red : Telnet.Green));
            }
            if (route.Errors.Count > 0) lines.Add("The questionnaire route needs staff attention.".ColourError());
            if (app.Progress.Reviews.Count > 0)
                lines.Add($"Please review {app.Progress.Reviews.Select(x => x.Describe()).ListToString()} after changing your answers.".ColourCommand());
            if (app.SkillClaims.Ordinary.Overlaps(app.LateOnlySkills))
                lines.Add("A later answer covers a selected skill. You can review your choices in skills.".ColourValue());
            return string.Join("\n", lines) + "\n";
        }

        public override string HandleCommand(string command)
        {
            if (string.IsNullOrEmpty(command))
            {
                return Display();
            }

            if (Chargen is CharacterCreation.Chargen { HasQuestionnaires: true } app)
            {
                var args = new StringStack(command);
                if (args.PopSpeech().EqualToAny("questions", "questionnaire"))
                {
                    var name = args.SafeRemainingArgument;
                    var matches = ChargenRoute.For(app.Gameworld).OrderedBooks
                        .Where(x => x.Name.EqualTo(name) || x.Id.ToString() == name).ToList();
                    return matches.Count == 1 ? app.OpenBook(matches[0]) : "Specify the questionnaire name or ID.";
                }
            }

            ChargenStage desiredStage = ChargenStage.Menu;
            switch (command.ToLowerInvariant())
            {
                case "submit":
                    if (Chargen.CanSubmit)
                    {
                        Chargen.SetStage(ChargenStage.Submit);
                        return Chargen.CurrentScreen.Display();
                    }

                    return Chargen is CharacterCreation.Chargen current && current.QuestionnaireBlocker() is { Length: > 0 } reason
                        ? reason : "You cannot submit your application yet as it is incomplete.";
                case "welcome":
                    desiredStage = ChargenStage.Welcome;
                    break;
                case "special":
                case "specialapp":
                case "special app":
                case "special_app":
                    desiredStage = ChargenStage.SpecialApplication;
                    break;
                case "race":
                    desiredStage = ChargenStage.SelectRace;
                    break;

                case "culture":
                    desiredStage = ChargenStage.SelectCulture;
                    break;

                case "ethnicity":
                    desiredStage = ChargenStage.SelectEthnicity;
                    break;

                case "name":
                    desiredStage = ChargenStage.SelectName;
                    break;

                case "birthday":
                    desiredStage = ChargenStage.SelectBirthday;
                    break;

                case "attributes":
                    desiredStage = ChargenStage.SelectAttributes;
                    break;

                case "skills":
                    desiredStage = ChargenStage.SelectSkills;
                    break;

                case "characteristics":
                    desiredStage = ChargenStage.SelectCharacteristics;
                    break;

                case "gender":
                    desiredStage = ChargenStage.SelectGender;
                    break;

                case "height":
                    desiredStage = ChargenStage.SelectHeight;
                    break;

                case "weight":
                    desiredStage = ChargenStage.SelectWeight;
                    break;

                case "notes":
                    desiredStage = ChargenStage.SelectNotes;
                    break;

                case "description":
                    desiredStage = ChargenStage.SelectDescription;
                    break;

                case "accent":
                case "accents":
                    desiredStage = ChargenStage.SelectAccents;
                    break;
                case "startloc":
                case "location":
                    desiredStage = ChargenStage.SelectStartingLocation;
                    break;
                case "knowledge":
                case "knowledges":
                    desiredStage = ChargenStage.SelectKnowledges;
                    break;
                case "merits":
                case "flaws":
                case "merit":
                case "flaw":
                case "quirk":
                case "quirks":
                    desiredStage = ChargenStage.SelectMerits;
                    break;
                case "handedness":
                    desiredStage = ChargenStage.SelectHandedness;
                    break;
                case "disfigurements":
                    desiredStage = ChargenStage.SelectDisfigurements;
                    break;
                case "role":
                    desiredStage = ChargenStage.SelectRole;
                    break;
            }

            if (desiredStage != ChargenStage.Menu)
            {
                IEnumerable<ChargenStage> dependencies = Storyboard.Gameworld.ChargenStoryboard.StageDependencies[desiredStage];
                if (dependencies.Any(x => !Chargen.CompletedStages.Contains(x)))
                {
                    return "You cannot go to the " + desiredStage.Describe() +
                           " selection screen until you have completed " +
                           dependencies.Where(x => !Chargen.CompletedStages.Contains(x))
                                       .Select(x => x.Describe())
                                       .ListToString() + ".";
                }

                if (Chargen is CharacterCreation.Chargen { HasQuestionnaires: true } editing)
                {
                    if (!editing.CanOpen(ChargenRoute.For(editing.Gameworld), new(desiredStage), out var error))
                        return error;
                    // A late grant may itself be the reason to revisit this picker.
                    // Keep that grant active until the new choices can be rechecked.
                    if (editing.Progress.Reviews.Contains(desiredStage) ||
                        desiredStage == ChargenStage.SelectSkills && editing.SkillClaims.Ordinary.Overlaps(editing.LateOnlySkills))
                    {
                        Chargen.SetStage(desiredStage);
                        return Chargen.CurrentScreen.Display();
                    }
                    editing.InvalidateQuestions(desiredStage);
                }

                foreach (
                    KeyValuePair<ChargenStage, IEnumerable<ChargenStage>> stage in
                    Storyboard.Gameworld.ChargenStoryboard.StageDependencies.Where(
                        x => Chargen.CompletedStages.Contains(x.Key) && x.Value.Any(y => y == desiredStage)))
                {
                    Chargen.ResetStage(stage.Key);
                }

                Chargen.SetStage(desiredStage);
                return Chargen.CurrentScreen.Display();
            }

            return "That is not a valid selection.";
        }
    }
}