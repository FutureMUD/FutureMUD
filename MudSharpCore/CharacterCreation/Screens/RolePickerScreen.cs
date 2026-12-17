using MudSharp.CharacterCreation.Resources;
using MudSharp.CharacterCreation.Roles;
using MudSharp.Editor;
using System.Reflection;
using System.Reflection.Metadata;

namespace MudSharp.CharacterCreation.Screens;

public class RolePickerScreenStoryboard : ChargenScreenStoryboard
{
    private RolePickerScreenStoryboard()
    {
    }

    public RolePickerScreenStoryboard(IFuturemud gameworld, Models.ChargenScreenStoryboard dbitem)
        : base(dbitem, gameworld)
    {
        XElement definition = XElement.Parse(dbitem.StageDefinition);
        XElement element = definition.Element("IntroductionBlurb");
        if (element != null)
        {
            IntroductionBlurb = element.Value;
        }

        TypeBlurbs = new Dictionary<ChargenRoleType, string>();
        CanSelectNone = new Dictionary<ChargenRoleType, bool>();
        TypeNames = new Dictionary<ChargenRoleType, string>();

        element = definition.Element("RoleTypes");
        if (element != null)
        {
            foreach (XElement sub in element.Elements("RoleType"))
            {
                ChargenRoleType type = int.TryParse(sub.Attribute("Type").Value, out int value)
                    ? (ChargenRoleType)value
                    : (ChargenRoleType)Enum.Parse(typeof(ChargenRoleType), sub.Attribute("Type").Value, true);
                TypeNames[type] = sub.Attribute("Name").Value;
                CanSelectNone[type] = bool.Parse(sub.Attribute("CanSelectNone").Value);
                TypeBlurbs[type] = sub.Value;
            }
        }

        element = definition.Element("RoleOrder");
        if (element != null)
        {
            foreach (XElement sub in element.Elements("Role"))
            {
                TypeOrder.Add((ChargenRoleType)int.Parse(sub.Value));
            }
        }
        else
        {
            TypeOrder.AddRange([
                ChargenRoleType.Class,
                ChargenRoleType.Subclass,
                ChargenRoleType.Profession,
                ChargenRoleType.Family,
                ChargenRoleType.Story,
                ChargenRoleType.Childhood,
                ChargenRoleType.Education,
                ChargenRoleType.ImmediatePast
            ]);
        }

        foreach (ChargenRoleType type in Enum.GetValues<ChargenRoleType>().Except(ChargenRoleType.StartingLocation))
        {
            if (TypeNames.ContainsKey(type))
            {
                continue;
            }

            TypeNames[type] = type.DescribeEnum(true);
            switch (type)
            {
                case ChargenRoleType.Class:
                    TypeBlurbs[type] =
                        @"Your class determines the broad capabilities of your character. It influences the skills that you have available at character creation as well as throughout your career and may also give you other special abilities.";
                    CanSelectNone[type] = false;
                    break;
                case ChargenRoleType.Subclass:
                    TypeBlurbs[type] =
                        @"Your subclass is a further refinement of your chosen class that helps round out your character, representing secondary capabilities that you have acquired.";
                    CanSelectNone[type] = false;
                    break;
                case ChargenRoleType.Profession:
                    TypeBlurbs[type] =
                        @"Your profession represents a job, employment, or vocation that your character has coming into the game. It might be used to give you additional starting skills, a starting clan, starting money, or something of that nature.";
                    CanSelectNone[type] = false;
                    break;
                case ChargenRoleType.Family:
                    TypeBlurbs[type] =
                        @"Family roles are designed to represent things related to the family origins of the character, whether they be a noble character selecting a great house to which they belong, or even just a player-sponsored role to make an in-character family relation. Typically a family role would be more likely to give you clan membership and possibly gear or money than skill boosts, for example.";
                    CanSelectNone[type] = true;
                    break;
                case ChargenRoleType.Story:
                    TypeBlurbs[type] =
                        @"Story roles represent unique opportunities for the character, or plot-driven back-stories. If you choose to take one of these roles, you have some unique role in the story and metaplot.";
                    CanSelectNone[type] = true;
                    break;
                case ChargenRoleType.Childhood:
                    TypeBlurbs[type] =
                        @"A childhood role is all about what your childhood was like. Your childhood is an important formative time for your later years, and the circumstances of your childhood may end up controlling some of your trajectory later in life.";
                    CanSelectNone[type] = false;
                    break;
                case ChargenRoleType.Education:
                    TypeBlurbs[type] =
                        @"An education role determines what kind of formal schooling your character had. This may control what other opportunities are available to you.";
                    CanSelectNone[type] = false;
                    break;
                case ChargenRoleType.ImmediatePast:
                    TypeBlurbs[type] =
                        @"Immediate Past roles are all about what happened immediately before you entered into the game. They are your reason for suddenly appearing in the game world.";
                    CanSelectNone[type] = false;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    protected override string StoryboardName => "RolePicker";

    public string IntroductionBlurb { get; protected set; }
    public Dictionary<ChargenRoleType, string> TypeBlurbs { get; protected set; }
    public Dictionary<ChargenRoleType, bool> CanSelectNone { get; protected set; }
    public Dictionary<ChargenRoleType, string> TypeNames { get; protected set; }
    public List<ChargenRoleType> TypeOrder { get; } = new();

    public override ChargenStage Stage => ChargenStage.SelectRole;

    #region Overrides of ChargenScreenStoryboard

    /// <inheritdoc />
    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("IntroductionBlurb", new XCData(IntroductionBlurb)),
            new XElement("RoleTypes",
                from role in TypeBlurbs.Keys
                select new XElement("RoleType",
                    new XAttribute("Type", (int)role),
                    new XAttribute("Name", TypeNames[role]),
                    new XAttribute("CanSelectNone", CanSelectNone[role]),
                    new XCData(TypeBlurbs[role])
                )
            ),
            new XElement("RoleOrder",
                from item in TypeOrder
                select new XElement("Role", (int)item)
            )
        ).ToString();
    }

    #endregion

    public override IChargenScreen GetScreen(IChargen chargen)
    {
        return new RolePickerScreen(chargen, this);
    }

    public override IEnumerable<string> GetDiscordOptions(IChargen chargen)
    {
		foreach (var type in TypeOrder)
		{
			if (chargen.SelectedRoles.Any(x => x.RoleType == type))
			{
				continue;
			}

			var roles = Gameworld.Roles.Where(x => x.RoleType == type && x.ChargenAvailable(chargen))
				.OrderBy(x => x.Name).Select(x => $"{TypeNames[type]}: {x.Name}").Take(100).ToList();
			if (roles.Count > 0)
			{
				return roles;
			}
		}

		return [];
    }

    public override string Show(ICharacter voyeur)
    {
        StringBuilder sb = new();
        sb.Append(ShowHeader(voyeur));
        sb.AppendLine();
        sb.AppendLine(
            "This screen is where people choose class/subclass (if your MUD has those) as well as other character creation roles. It will always skip screens that have no choices, so if there is a type that has no choices available they will not see the blurb screen or selection screen for that type."
                .Wrap(voyeur.InnerLineFormatLength).ColourCommand());
        sb.AppendLine();
        sb.AppendLine("Introduction Blurb".GetLineWithTitle(voyeur, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine(IntroductionBlurb.Wrap(voyeur.InnerLineFormatLength).SubstituteANSIColour());

        int i = 1;
        foreach (ChargenRoleType type in TypeOrder)
        {
            sb.AppendLine();
            sb.AppendLine(type.DescribeEnum(true).GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
            sb.AppendLine();
            sb.AppendLine($"Order: {i++.ToStringN0Colour(voyeur)}");
            sb.AppendLine($"Choice Name: {TypeNames[type].ColourValue()}");
            sb.AppendLine($"Can Choose None: {CanSelectNone[type].ToColouredString()}");
            sb.AppendLine(
                $"# Roles Available: {Gameworld.Roles.Count(x => x.RoleType == type && !x.Expired).ToString("N0", voyeur).ColourValue()}");
            sb.AppendLine();
            sb.AppendLine(TypeBlurbs[type].Wrap(voyeur.InnerLineFormatLength).SubstituteANSIColour());
        }

        return sb.ToString();
    }

    public static void RegisterFactory()
    {
        ChargenStoryboard.RegisterFactory(ChargenStage.SelectRole,
            new ChargenScreenStoryboardFactory("RolePicker",
                (game, dbitem) => new RolePickerScreenStoryboard(game, dbitem)),
            "RolePicker",
            "Select roles from each category",
            ((ChargenScreenStoryboard)Activator.CreateInstance(MethodBase.GetCurrentMethod().DeclaringType, true))
            .HelpText);
    }

    public override IEnumerable<(IChargenResource Resource, int Cost)> ChargenCosts(IChargen chargen)
    {
        foreach (IChargenResource resource in Gameworld.ChargenResources)
        {
            int sum = 0;
            foreach (IChargenRole role in chargen.SelectedRoles)
            {
                if (!chargen.Grants(ChargenBenefitType.Role, role.Id)) sum += role.ResourceCost(resource);
            }

            yield return (resource, sum);
        }
    }

    internal bool NeedsSelection(IChargen chargen, ChargenRoleType type) =>
        TypeOrder.Contains(type) && !CanSelectNone[type] && chargen.SelectedRoles.All(x => x.RoleType != type) &&
        Gameworld.Roles.Any(x => x.RoleType == type && !x.Expired && x.ChargenAvailable(chargen));

    internal class RolePickerScreen : ChargenScreen
    {
        private readonly RolePickerScreenStoryboard Storyboard;
        private List<IChargenRole> _roles;
        private IChargenRole _selectedRole;
        private ChargenRoleType CurrentStage;
        private bool ShownIntroduction;
        private bool _retainSelections;

        public RolePickerScreen(IChargen chargen, RolePickerScreenStoryboard storyboard)
            : base(chargen, storyboard)
        {
            Storyboard = storyboard;
            DoInitialSetup();
        }

        public override ChargenStage AssociatedStage => ChargenStage.SelectRole;

        protected void DoInitialSetup()
        {
            InitialStage(Chargen is CharacterCreation.Chargen app && app.Progress.Reviews.Contains(ChargenStage.SelectRole));
            if (Enum.GetValues<ChargenRoleType>().Except(ChargenRoleType.StartingLocation)
                    .All(x => GetRoles(x).Count == 0))
            {
                State = ChargenScreenState.Complete;
            }
        }

        private List<IChargenRole> GetRoles(ChargenRoleType type)
        {
            if (Chargen.SelectedRoles.Any(x => x.RoleType == type && (_retainSelections || Chargen.Grants(ChargenBenefitType.Role, x.Id)))) return [];
            return
                Chargen.Gameworld.Roles.OrderBy(x => x.Name)
                       .Where(x => x.RoleType == type)
                       .Where(x => x.ChargenAvailable(Chargen))
                       .ToList();
        }

        public override string Display()
        {
            if (!ShownIntroduction)
            {
                return
                    $"{"Role Selection".Colour(Telnet.Cyan)}\n\n{Storyboard.IntroductionBlurb.SubstituteANSIColour().Wrap(Chargen.Account.InnerLineFormatLength)}\n\nPlease type {"continue".Colour(Telnet.Yellow)} to begin. At any time, you may type {"reset".Colour(Telnet.Yellow)} to return to the beginning.";
            }

            if (!ShownChargenAdvice && HasChargenAdvice())
            {
                return DisplayChargenAdvice();
            }

            if (_selectedRole == null)
            {
                int index = 1;
                int longestName = _roles.Max(x => x.Name.Length);
                int columns = Math.Min(Chargen.Account.LineFormatLength / longestName, 3);
                return
                    $"{$"{Storyboard.TypeNames[CurrentStage]} Selection".Colour(Telnet.Cyan)}\n\n{Storyboard.TypeBlurbs[CurrentStage].SubstituteANSIColour().Wrap(Chargen.Account.InnerLineFormatLength)}\n\n{_roles.Select(x => $"{index++}: {x.Name.TitleCase()}").ArrangeStringsOntoLines((uint)columns, (uint)Chargen.Account.LineFormatLength)}\n\nType the name or number of your desired {Storyboard.TypeNames[CurrentStage]}{(Storyboard.CanSelectNone[CurrentStage] ? ", or 0 to select none" : "")}.";
            }

            return
                $@"{_selectedRole.Name.TitleCase().GetLineWithTitleInner(Chargen, Telnet.Cyan, Telnet.BoldWhite)}

{_selectedRole.ChargenBlurb.SubstituteANSIColour().Wrap(Chargen.Account.InnerLineFormatLength)}

{(Storyboard.Gameworld.ChargenResources.Any(x => _selectedRole.ResourceCost(x) > 0) ? $"This selection costs {Storyboard.Gameworld.ChargenResources.Where(x => _selectedRole.ResourceCost(x) > 0).Select(x => Tuple.Create(x, _selectedRole.ResourceCost(x))).Select(x => CommonStringUtilities.CultureFormat($"{x.Item2} {(x.Item2 == 1 ? x.Item1.Name.TitleCase() : x.Item1.PluralName.TitleCase())}", Account).Colour(Telnet.Green)).ListToString()}\n\n" : "")}Do you want to select this {Storyboard.TypeNames[CurrentStage]}? Type {"yes".Colour(Telnet.Yellow)} or {"no".Colour(Telnet.Yellow)}.";
        }

        private void InitialStage(bool retainSelections = false)
        {
            _retainSelections = retainSelections;
            Chargen.SelectedRoles.RemoveAll(x => x.RoleType != ChargenRoleType.StartingLocation &&
                !Chargen.Grants(ChargenBenefitType.Role, x.Id) &&
                (!retainSelections || x.Expired || !x.ChargenAvailable(Chargen)));
            ShownIntroduction = false;
            _selectedRole = null;
            CurrentStage = Storyboard.TypeOrder.First();
        }

        private bool AdvanceStage()
        {
            _selectedRole = null;
            ChargenRoleType nextStage;
            if (CurrentStage == Storyboard.TypeOrder[^1])
            {
                _roles = null;
                return false;
            }

            nextStage = Storyboard.TypeOrder.SkipWhile(x => x != CurrentStage).Skip(1).First();
            CurrentStage = nextStage;
            _roles = GetRoles(CurrentStage);
            return _roles.Any() || AdvanceStage();
        }

        public override string HandleCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return Display();
            }

            if ("reset".Equals(command, StringComparison.InvariantCultureIgnoreCase))
            {
                InitialStage();
                return Display();
            }

            if (!ShownIntroduction)
            {
                if ("continue".StartsWith(command, StringComparison.InvariantCultureIgnoreCase))
                {
                    ShownIntroduction = true;
                    _roles = GetRoles(CurrentStage);
                    if (!_roles.Any())
                    {
                        if (!AdvanceStage())
                        {
                            State = ChargenScreenState.Complete;
                            return "You do not have any roles from which to select.";
                        }
                    }
                }

                return Display();
            }

            if (!ShownChargenAdvice && HasChargenAdvice())
            {
                return HandleCommandChargenAdvice(command);
            }

            if (_selectedRole == null)
            {
                if (int.TryParse(command, out int value))
                {
                    if (value == 0 && Storyboard.CanSelectNone[CurrentStage])
                    {
                        string currentStage = Storyboard.TypeNames[CurrentStage];
                        if (AdvanceStage())
                        {
                            return $"You decline to select {currentStage.A_An()}.\n{Display()}";
                        }

                        State = ChargenScreenState.Complete;
                        return
                            $"You decline to select {currentStage.A_An()}.\nYou have finished selecting roles.\n";
                    }

                    _selectedRole = _roles.ElementAtOrDefault(value - 1);
                }
                else
                {
                    _selectedRole =
                        _roles.FirstOrDefault(
                            x => x.Name.StartsWith(command, StringComparison.InvariantCultureIgnoreCase));
                }

                return _selectedRole == null ? "That is not a valid selection." : Display();
            }

            if ("yes".StartsWith(command, StringComparison.InvariantCultureIgnoreCase))
            {
                Chargen.SelectedRoles.Add(_selectedRole);
                if (AdvanceStage())
                {
                    return Display();
                }

                State = ChargenScreenState.Complete;
                return "You have finished selecting roles.\n";
            }

            _selectedRole = null;
            return Display();
        }
    }

    #region Building Commands

    public override string HelpText => $@"{BaseHelpText}
	#3blurb#0 - drops you into an editor to change the introduction blurb
	#3<type> canskip#0 - toggles being able to skip choosing this type
	#3<type> name <name>#0 - renames the choice of this type
	#3<type> blurb#0 - drops you into an editor to change the blurb for this type
	#3swap <type1> <type2>#0 - swaps the order of type1 and type2 in selection

The valid types are:

	#6class#0, #6subclass#0, #6family#0, #6childhood#0, #6education#0, #6profession#0, #6immediatepast#0 and #6story#0.";

    /// <inheritdoc />
    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "blurb":
                return BuildingCommandBlurb(actor, command);
            case "swap":
                return BuildingCommandSwap(actor, command);
        }

        if (command.Last.TryParseEnum<ChargenRoleType>(out ChargenRoleType roleType))
        {
            return BuildingCommandRoleType(actor, command, roleType);
        }

        return BuildingCommandFallback(actor, command.GetUndo());
    }

    private bool BuildingCommandSwap(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the first role type that you want to swap?");
            return false;
        }

        if (!command.PopSpeech().TryParseEnum<ChargenRoleType>(out ChargenRoleType type1))
        {
            actor.OutputHandler.Send($"The text {command.Last.ColourCommand()} is not a valid chargen role type.\nThe valid choices are {Enum.GetValues<ChargenRoleType>().ListToColouredString()}.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the second role type that you want to swap?");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<ChargenRoleType>(out ChargenRoleType type2))
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid chargen role type.\nThe valid choices are {Enum.GetValues<ChargenRoleType>().ListToColouredString()}.");
            return false;
        }

        if (type1 == type2)
        {
            actor.OutputHandler.Send("You cannot swap the order of a type with itself.");
            return false;
        }

        if (type1 == ChargenRoleType.StartingLocation || type2 == ChargenRoleType.StartingLocation)
        {
            actor.OutputHandler.Send($"Starting location roles are handled by a different screen than this one.");
            return false;
        }

        TypeOrder.Swap(type1, type2);
        Changed = true;
        actor.OutputHandler.Send($"You swap the order of the {type1.DescribeEnum().ColourName()} and {type2.DescribeEnum().ColourName()} role selections.");
        return true;
    }

    private bool BuildingCommandRoleType(ICharacter actor, StringStack command, ChargenRoleType roleType)
    {
        switch (command.PopForSwitch())
        {
            case "canskip":
            case "skip":
                return BuildingCommandRoleSkip(actor, roleType);
            case "name":
            case "rename":
                return BuildingCommandRoleName(actor, roleType, command);
            case "blurb":
                return BuildingCommandRoleBlurb(actor, roleType);

            default:
                actor.OutputHandler.Send(
                    "You can use the options #3canskip#0, #3name#0 or #3blurb#0 with this role type."
                        .SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandRoleBlurb(ICharacter actor, ChargenRoleType roleType)
    {
        actor.OutputHandler.Send(
            $"Replacing the following text:\n\n{TypeBlurbs[roleType].SubstituteANSIColour().Wrap(actor.InnerLineFormatLength)}\n\nEnter your new blurb below:\n");
        actor.EditorMode(PostRoleBlurb, CancelRoleBlurb, 1.0, TypeBlurbs[roleType], EditorOptions.None, new object[]
        {
            actor.InnerLineFormatLength,
            roleType
        });
        return true;
    }

    private void CancelRoleBlurb(IOutputHandler handler, object[] args)
    {
        ChargenRoleType roleType = (ChargenRoleType)args[1];
        handler.Send($"You decide not to change the blurb for the {roleType.DescribeEnum().ColourName()} role type.");
    }

    private void PostRoleBlurb(string text, IOutputHandler handler, object[] args)
    {
        ChargenRoleType roleType = (ChargenRoleType)args[1];
        TypeBlurbs[roleType] = text;
        Changed = true;
        handler.Send(
            $"You set the {roleType.DescribeEnum().ColourName()} blurb to the following:\n\n{text.Wrap((int)args[0]).SubstituteANSIColour()}");
    }

    private bool BuildingCommandRoleName(ICharacter actor, ChargenRoleType roleType, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What new name would you like to give the {roleType.DescribeEnum().ColourName()} role selection screen?");
            return false;
        }

        TypeNames[roleType] = command.SafeRemainingArgument.TitleCase();
        Changed = true;
        actor.OutputHandler.Send(
            $"The {roleType.DescribeEnum().ColourName()} role selection screen is now entitled {command.SafeRemainingArgument.TitleCase().ColourName()}.");
        return true;
    }

    private bool BuildingCommandRoleSkip(ICharacter actor, ChargenRoleType roleType)
    {
        CanSelectNone[roleType] = !CanSelectNone[roleType];
        Changed = true;
        actor.OutputHandler.Send(
            $"It is {(CanSelectNone[roleType] ? "now" : "no longer")} possible to select no options and skip the {roleType.DescribeEnum().ColourName()} role selection screen.");
        return true;
    }

    private bool BuildingCommandBlurb(ICharacter actor, StringStack command)
    {
        actor.OutputHandler.Send(
            $"Replacing the following text:\n\n{IntroductionBlurb.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength)}\n\nEnter your new blurb below:\n");
        actor.EditorMode(PostBlurb, CancelBlurb, 1.0, IntroductionBlurb, EditorOptions.None,
            new object[] { actor.Account.InnerLineFormatLength });
        return true;
    }

    private void CancelBlurb(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to change the blurb for this chargen screen.");
    }

    private void PostBlurb(string text, IOutputHandler handler, object[] args)
    {
        IntroductionBlurb = text;
        Changed = true;
        handler.Send($"You set the blurb to the following:\n\n{text.Wrap((int)args[0]).SubstituteANSIColour()}");
    }

    #endregion
}
