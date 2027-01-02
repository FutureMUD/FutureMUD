using Humanizer;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Commands.Helpers;
using MudSharp.Economy;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Work.Butchering;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Products;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;

namespace MudSharp.Commands.Modules;

internal partial class CraftModule : Module<ICharacter>
{
    private CraftModule() : base("Craft")
    {
        IsNecessary = true;
    }

    public static CraftModule Instance { get; } = new();

    [PlayerCommand("Crafts", "crafts")]
    [HelpInfo("crafts", @"The #3crafts#0 command lists the crafts your character can perform. Supply category prefixes to narrow the list, #3+text#0 to require text in the craft name, or #3-text#0 to exclude it. You can combine filters.

The syntax is:

	#3crafts [<category>] [+<name text>] [-<name text>]#0", AutoHelp.HelpArg)]
    protected static void Crafts(ICharacter actor, string input)
    {
        List<ICraft> crafts = (actor.IsAdministrator()
                         ? actor.Gameworld.Crafts
                         : actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)))
                     .Where(x => x.Status == RevisionStatus.Current)
                     .ToList();
        StringStack ss = new(input.RemoveFirstWord());
        bool parameters = false;
        while (!ss.IsFinished)
        {
            parameters = true;
            string arg = ss.PopSpeech();
            if (string.IsNullOrEmpty(arg))
            {
                continue;
            }

            if (arg[0] == '+')
            {
                crafts = crafts
                         .Where(x => x.Name.Contains(arg[1..], StringComparison.InvariantCultureIgnoreCase))
                         .ToList();
                continue;
            }

            if (arg[0] == '-')
            {
                crafts = crafts.Where(x =>
                    !x.Name.Contains(arg[1..], StringComparison.InvariantCultureIgnoreCase)).ToList();
                continue;
            }

            crafts = crafts.Where(x => x.Category.StartsWith(arg, StringComparison.InvariantCultureIgnoreCase))
                           .ToList();
        }

        if (!crafts.Any())
        {
            actor.Send($"You do not know any crafts{(parameters ? " with those parameters" : "")}.");
            return;
        }

        actor.Send(StringUtilities.GetTextTable(
            crafts.OrderBy(x => x.Category).ThenBy(x => x.Name).Select(x => new[]
            {
                x.Name,
                x.Blurb,
                x.Category,
                x.CheckTrait is ISkillDefinition sd
                    ? sd.Improver.CanImprove(actor, actor.GetTrait(x.CheckTrait), x.CheckDifficulty,
                        x.IsPracticalCheck ? TraitUseType.Practical : TraitUseType.Theoretical, true).ToColouredString()
                    : "N/A"
            }),
            new[] { "Name", "Blurb", "Category", "Can Skill Up?" },
            actor.LineFormatLength, colour: Telnet.Green, truncatableColumnIndex: 1,
            unicodeTable: actor.Account.UseUnicode));
    }

    private static void CraftBegin(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which craft do you want to begin? See CRAFTS for a list of crafts that you can do.");
            return;
        }

        if (!actor.State.IsAble())
        {
            actor.OutputHandler.Send($"You cannot perform any crafts while you are {actor.State.DescribeEnum(true, Telnet.Red)}.");
            return;
        }

        if (actor.Effects.Any(x => x.IsBlockingEffect("general")))
        {
            actor.OutputHandler.Send(
                $"You must first stop {actor.Effects.Where(x => x.IsBlockingEffect("general")).Select(x => x.BlockingDescription("general", actor)).ListToString()}");
            return;
        }

        List<ICraft> crafts = actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)).ToList();
        string craftName = ss.SafeRemainingArgument.Trim();
		ICraft craft = CraftArgumentService.Resolve(actor, crafts, ss.RemainingArgument, out var arguments, out var argumentError);
		if (!string.IsNullOrEmpty(argumentError)) { actor.Send(argumentError); return; }
		if (craft is null && craftName.LastIndexOf(" at ", StringComparison.OrdinalIgnoreCase) is var at && at >= 0)
		{
			var targetedCraft = crafts.GetByNameOrAbbreviation(craftName[..at].Trim());
			var target = new StringStack(craftName[(at + 4)..].Trim());
			if (targetedCraft is not MudSharp.Work.Crafts.Craft concrete || !concrete.Inputs.Any(x => x is GraveInput) ||
			    target.IsFinished)
			{
				actor.Send("That craft does not accept a grave target.");
				return;
			}
			var reference = target.PopSpeech();
			var illicit = false;
			if (!target.IsFinished)
			{
				illicit = target.PopForSwitch() == "illicit" && target.IsFinished;
				if (!illicit) { actor.Send("Use craft begin <craft> at <grave> [illicit]."); return; }
			}
			var plot = BurialService.Find(actor, reference);
			if (plot is null) { actor.Send("There is no such grave here."); return; }
			concrete.BeginGraveCraft(actor, plot.ItemId, illicit);
			return;
		}

        if (craft == null)
        {
            actor.Send("You don't know any such craft. See CRAFTS for a list of crafts that you can do.");
            return;
        }

		if (craft is MudSharp.Work.Crafts.Craft concreteCraft)
		{
			concreteCraft.BeginCraft(actor, null, arguments: arguments);
			return;
		}
		if (arguments.Count != 0) { actor.Send("That craft cannot accept arguments."); return; }
		craft.BeginCraft(actor);
    }

    private static void CraftResume(ICharacter actor, StringStack ss, bool discard = false)
    {
		if (discard && (!ss.PopSpeech().EqualTo("confirm") || ss.IsFinished))
		{
			actor.Send("Use CRAFT DISCARD CONFIRM <workpiece> to abandon your paused batch. You lose the ingredients. Any reserved vessel is returned.");
			return;
		}
        if (ss.IsFinished)
        {
            actor.Send("Which in-progress craft did you want to resume? Target the craft-progress item itself.");
            return;
        }

        if (!actor.State.IsAble())
        {
            actor.OutputHandler.Send($"You cannot perform any crafts while you are {actor.State.DescribeEnum(true, Telnet.Red)}.");
            return;
        }

        if (actor.Effects.Any(x => x.IsBlockingEffect("general")))
        {
            actor.OutputHandler.Send(
                $"You must first stop {actor.Effects.Where(x => x.IsBlockingEffect("general")).Select(x => x.BlockingDescription("general", actor)).ListToString()}");
            return;
        }

        IGameItem target = actor.TargetItem(ss.SafeRemainingArgument);
        if (target == null)
        {
            actor.Send("You don't see anything like that.");
            return;
        }

        if (!(target.GetItemType<ActiveCraftGameItemComponent>() is { } active))
        {
            actor.Send($"{target.HowSeen(actor, true)} is not a craft progress item.");
            return;
        }

        (bool success, string error) = actor.CanManipulateItem(target);
        if (!success)
        {
            actor.OutputHandler.Send(error);
            return;
        }

		if (discard)
		{
			if (active.ReservedById != actor.Id || active.EmploymentTaskId.HasValue || active.HasFinished ||
			    active.BoundRoomId is { } room && room != actor.Location?.Id || !actor.CanReachItem(target).Truth)
			{
				actor.Send("You can only discard your own paused batch at an accessible work site. Resolve employment work through the original task.");
				return;
			}

			active.Craft.CancelCraft(actor, active);
			actor.Send("You discard the unfinished batch and recover any reserved vessel.");
			return;
		}

        (success, error) = active.Craft.CanResumeCraft(actor, active);
        if (!success)
        {
            actor.Send(error);
            return;
        }

        active.Craft.ResumeCraft(actor, active);
    }

    private static void CraftShow(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which craft do you want to show? See CRAFTS for a list of crafts that you can do.");
            return;
        }


        List<ICraft> crafts = actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)).ToList();
        string craftName = ss.SafeRemainingArgument.Trim();
        ICraft craft = crafts.GetByIdOrName(craftName);

        if (craft == null)
        {
            actor.Send("You don't know any such craft. See CRAFTS for a list of crafts that you can do.");
            return;
        }

        actor.OutputHandler.Send(craft.DisplayCraft(actor));
    }

    private static void CraftPreview(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which craft do you want to preview? See CRAFTS for a list of crafts that you can do.");
            return;
        }

        List<ICraft> crafts = actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)).ToList();
		ICraft craft = CraftArgumentService.Resolve(actor, crafts, ss.RemainingArgument, out var arguments, out var error);
		if (!string.IsNullOrEmpty(error)) { actor.Send(error); return; }
		if (craft == null)
        {
            actor.Send("You don't know any such craft. See CRAFTS for a list of crafts that you can do.");
            return;
        }

		if (!CraftArgumentService.Prepare(craft, actor, arguments, true, out var prepared, out error))
		{
			actor.Send(error);
			return;
		}
		actor.OutputHandler.Send(craft is MudSharp.Work.Crafts.Craft concrete
			? concrete.GetMaterialPreview(actor, prepared) : craft.GetMaterialPreview(actor));
    }

    private const string CraftHelpPlayer = @"The craft command can be used to start, resume, view or preview a craft.

The syntax to use crafts is a follows:

	#3craft begin <craft name> [arguments]#0 - begins a new craft. Some crafts require named arguments, such as #3for <market>#0.
	#3craft resume <targetitem>#0 - resumes an in-progress craft by targeting the item.
	#3craft discard confirm <targetitem>#0 - abandons your paused batch with a reserved vessel or inspected ingredients. Ingredients are lost and the vessel is returned.
	#3craft view <craft name>#0 - shows you information about a craft.
	#3craft preview <craft name> [arguments]#0 - shows the tools and materials you would consume.
	#3craft categories#0 - shows you the categories of crafts that you know
	#3craft find <item>#0 - shows you what crafts you can do that use or produce the specified item

See the #3crafts#0 command for a list of crafts that you can do.";

    private const string CraftHelpAdmin = @"This command allows you to create, view and edit crafts.

The syntax for building crafts is as follows:

	#3craft list [<category>]|all|mine#0 - shows crafts in game
	#3craft show <craft>#0 - shows a craft
	#3craft show#0 - shows the currently editing craft
	#3craft edit <craft>#0 - opens a craft for editing
	#3craft edit close#0 - closes the open craft
	#3craft edit submit#0 - submits the open craft for review
	#3craft review <id>|all|mine#0 - reviews specified crafts
	#3craft edit new#0 - creates a new craft
	#3craft clone <craft> <newName>#0 - clones a craft
	#3craft rename <match regex> <replacement text>#0 - safely bulk renames active crafts after validating the complete final name set
		Quote arguments containing spaces; use #6(?i)#0 for case-insensitive matching. The complete draft is shown and nothing changes on a clash.
	#3craft categories#0 - lists all the existing categories of crafts
	#3craft set <...>#0 - sets properties of the craft. See CRAFT SET HELP for more detailed help.

The full list of filters for craft list is below:

	#6+<keyword>#0 - include crafts with the keyword in the name or blurb
	#6-<keyword>#0 - exclude crafts with the keyword in the name or blurb
	#6<category>#0 - include crafts with the listed category
	#6*<id>#0 - include crafts that use or produce the specified item proto
	#6&<tag>#0 - include crafts that use or produce items with the specified tag
	#6^<liquid>#0 - include crafts that use or produce items that count as the specified liquid

#3Note: In order to see the player version of this help, turn mortal mode on.#0";

    [PlayerCommand("Craft", "craft")]
    [HelpInfo("craft", CraftHelpPlayer, AutoHelp.HelpArgOrNoArg, CraftHelpAdmin)]
    protected static void Craft(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "capabilities":
            case "validate":
            case "diff":
            case "undo":
                if (!actor.IsAdministrator()) { actor.OutputHandler.Send("You must be an administrator to use builder diagnostics."); return; }
                BaseBuilderModule.GenericRevisableBuildingCommand(actor, ss.GetUndo(), EditableRevisableItemHelper.CraftHelper);
                return;
            case "begin":
            case "start":
                CraftBegin(actor, ss);
                return;
            case "resume":
            case "restart":
                CraftResume(actor, ss);
                return;
			case "discard":
				CraftResume(actor, ss, discard: true);
				return;
            case "view":
                CraftShow(actor, ss);
                return;
            case "preview":
            case "materials":
                CraftPreview(actor, ss);
                return;
            case "find":
                CraftFind(actor, ss);
                return;
            case "list":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                BaseBuilderModule.GenericRevisableList(actor, ss, EditableRevisableItemHelper.CraftHelper);
                return;
            case "show":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                BaseBuilderModule.GenericRevisableShow(actor, ss, EditableRevisableItemHelper.CraftHelper);
                return;
            case "edit":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                BaseBuilderModule.GenericRevisableEdit(actor, ss, EditableRevisableItemHelper.CraftHelper);
                return;
            case "set":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                BaseBuilderModule.GenericRevisableSet(actor, ss, EditableRevisableItemHelper.CraftHelper);
                return;
            case "review":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                BaseBuilderModule.GenericReview(actor, ss, EditableRevisableItemHelper.CraftHelper);
                return;
            case "rename":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                BaseBuilderModule.GenericRevisableRename(actor, ss, EditableRevisableItemHelper.CraftHelper);
                return;
            case "categories":
                CraftCategories(actor);
                return;
            case "clone":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }
                CraftClone(actor, ss);
                return;
            default:
                actor.OutputHandler.Send((actor.IsAdministrator() ? CraftHelpAdmin : CraftHelpPlayer)
                    .SubstituteANSIColour());
                return;
        }
    }

    private static void CraftFind(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What item do you want to lookup crafts for?");
            return;
        }

        IGameItem item = actor.TargetItem(ss.SafeRemainingArgument);
        if (item is null)
        {
            actor.OutputHandler.Send("You don't see any items like that.");
            return;
        }

        List<ICraft> crafts = (actor.IsAdministrator()
                         ? actor.Gameworld.Crafts
                         : actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)))
                     .Where(x => x.Status == RevisionStatus.Current)
                     .Where(x =>
                         x.Inputs.Any(y => y.IsInputForActor(item, actor)) ||
                         x.Products.Any(y => y.IsItem(item)) ||
                         x.FailProducts.Any(y => y.IsItem(item)) ||
                         x.Tools.Any(y => y.IsTool(item))
                     )
                     .OrderBy(x => x.Category)
                     .ThenBy(x => x.Name)
                     .ToList();
        if (!crafts.Any())
        {
            actor.OutputHandler.Send($"You don't know any crafts that could use or produce {item.HowSeen(actor)}.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"You know the following crafts that can use or produce {item.HowSeen(actor)}:");
        sb.AppendLine();
        foreach (ICraft craft in crafts)
        {
            sb.AppendLine($"\t{craft.Name.ColourName()} {craft.Category.SquareBrackets().ColourValue()}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    internal static void CraftClone(ICharacter actor, StringStack ss)
    {
        if (!actor.IsAdministrator())
        {
            actor.OutputHandler.Send("You are not authorised to use the craft command in that way.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which craft do you want to clone?");
            return;
        }

        ICraft craft = actor.Gameworld.Crafts.GetByIdOrName(ss.PopSpeech());
        if (craft == null)
        {
            actor.OutputHandler.Send("There is no such craft.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to your cloned craft?");
            return;
        }

        string newName = ss.SafeRemainingArgument.ToLowerInvariant();
        if (actor.Gameworld.Crafts.Any(x =>
                x.Status.In(RevisionStatus.Current, RevisionStatus.PendingRevision, RevisionStatus.UnderDesign) &&
                x.Name.EqualTo(newName)))
        {
            actor.OutputHandler.Send(
                "There is already an approved or in-design craft with that name. Names must be unique.");
            return;
        }

        ICraft newCraft = craft.Clone(actor.Account, newName);
        actor.Gameworld.Add(newCraft);
        actor.OutputHandler.Send(
            $"You clone craft #{craft.Id} ({craft.Name}) to a new craft with id #{newCraft.Id} ({newCraft.Name}), which you are now editing.");
        actor.RemoveAllEffects<BuilderEditingEffect<ICraft>>();
        actor.AddEffect(new BuilderEditingEffect<ICraft>(actor) { EditingItem = newCraft });
    }

    private static void CraftCategories(ICharacter actor)
    {
        if (actor.IsAdministrator())
        {


            actor.OutputHandler.Send(
                $"There are the following categories of crafts: {actor.Gameworld.Crafts.Where(x => x.Status == RevisionStatus.Current).Select(x => x.Category).Distinct().Select(x => x.ColourValue()).ListToString()}.");
            return;
        }

        List<ICraft> knownCrafts = actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)).ToList();
        List<string> categories = knownCrafts
                                      .Where(x => x.Status == RevisionStatus.Current)
                                      .Select(x => x.Category.TitleCase())
                                      .Distinct()
                                      .OrderBy(x => x)
                                      .ToList();
        if (categories.Count == 0)
        {
            actor.OutputHandler.Send("You don't know any crafts.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"You know crafts in the following categories:");
        sb.AppendLine();
        foreach (string item in categories)
        {
            int kccc = knownCrafts.Count(x => x.Category.EqualTo(item));
            sb.AppendLine($"\t{item.ColourName()} ({kccc.ToString("N0", actor)} {"craft".Pluralise(kccc != 1)})");
        }
        actor.OutputHandler.Send(sb.ToString());

    }

    [PlayerCommand("Materials", "materials")]
    [HelpInfo("materials", @"The #3materials#0 command previews the tools and materials that would be consumed if you began a craft now. It is equivalent to the craft-preview option and does not begin the craft.

The syntax is:

	#3materials <craft>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Materials(ICharacter actor, string input)
    {
        CraftPreview(actor, new StringStack(input.RemoveFirstWord()));
    }

    private const string CookHelp = @"The cook command is a cooking-focused facade over crafts that produce prepared food.

You can use the following syntax:

	#3cook list [filters]#0 - lists cooking recipes you know
	#3cook <recipe>#0 - begins cooking the specified recipe
	#3cook begin <recipe>#0 - begins cooking the specified recipe
	#3cook resume <targetitem>#0 - resumes an in-progress cooking craft
	#3cook view <recipe>#0 - shows information about a recipe
	#3cook preview <recipe>#0 - shows tools and materials consumed by a recipe";

    [PlayerCommand("Cook", "cook")]
    [HelpInfo("cook", CookHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void Cook(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        var command = ss.PopSpeech().ToLowerInvariant();
        switch (command)
        {
            case "":
            case "list":
            case "recipes":
                CookList(actor, ss);
                return;
            case "begin":
            case "start":
                CookBegin(actor, ss);
                return;
            case "resume":
            case "restart":
                CraftResume(actor, ss);
                return;
            case "view":
            case "show":
                CookShow(actor, ss);
                return;
            case "preview":
            case "materials":
                CookPreview(actor, ss);
                return;
            default:
                ss = new StringStack(command + " " + ss.SafeRemainingArgument);
                CookBegin(actor, ss);
                return;
        }
    }

    private static List<ICraft> VisibleCookingCrafts(ICharacter actor)
    {
        return (actor.IsAdministrator()
                   ? actor.Gameworld.Crafts
                   : actor.Gameworld.Crafts.Where(x => x.AppearInCraftsList(actor)))
               .Where(x => x.Status == RevisionStatus.Current)
               .Where(IsCookingCraft)
               .ToList();
    }

    private static bool IsCookingCraft(ICraft craft)
    {
        return craft.Products.Concat(craft.FailProducts)
                    .Any(x => x is CookedFoodProduct || x.ProductType.EqualTo("CookedFoodProduct"));
    }

    private static void CookList(ICharacter actor, StringStack ss)
    {
        var crafts = VisibleCookingCrafts(actor);
        var parameters = false;
        while (!ss.IsFinished)
        {
            parameters = true;
            var arg = ss.PopSpeech();
            if (string.IsNullOrEmpty(arg))
            {
                continue;
            }

            if (arg[0] == '+')
            {
                crafts = crafts
                         .Where(x => x.Name.Contains(arg[1..], StringComparison.InvariantCultureIgnoreCase))
                         .ToList();
                continue;
            }

            if (arg[0] == '-')
            {
                crafts = crafts.Where(x =>
                    !x.Name.Contains(arg[1..], StringComparison.InvariantCultureIgnoreCase)).ToList();
                continue;
            }

            crafts = crafts.Where(x => x.Category.StartsWith(arg, StringComparison.InvariantCultureIgnoreCase))
                           .ToList();
        }

        if (!crafts.Any())
        {
            actor.Send($"You do not know any cooking recipes{(parameters ? " with those parameters" : "")}.");
            return;
        }

        actor.Send(StringUtilities.GetTextTable(
            crafts.OrderBy(x => x.Category).ThenBy(x => x.Name).Select(x => new[]
            {
                x.Name,
                x.Blurb,
                x.Category,
                x.CheckTrait is ISkillDefinition sd
                    ? sd.Improver.CanImprove(actor, actor.GetTrait(x.CheckTrait), x.CheckDifficulty,
                        x.IsPracticalCheck ? TraitUseType.Practical : TraitUseType.Theoretical, true).ToColouredString()
                    : "N/A"
            }),
            new[] { "Recipe", "Blurb", "Category", "Can Skill Up?" },
            actor.LineFormatLength, colour: Telnet.Green, truncatableColumnIndex: 1,
            unicodeTable: actor.Account.UseUnicode));
    }

    private static void CookBegin(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which recipe do you want to cook? See COOK LIST for a list of cooking recipes that you can do.");
            return;
        }

        if (!actor.State.IsAble())
        {
            actor.OutputHandler.Send($"You cannot cook while you are {actor.State.DescribeEnum(true, Telnet.Red)}.");
            return;
        }

        if (actor.Effects.Any(x => x.IsBlockingEffect("general")))
        {
            actor.OutputHandler.Send(
                $"You must first stop {actor.Effects.Where(x => x.IsBlockingEffect("general")).Select(x => x.BlockingDescription("general", actor)).ListToString()}");
            return;
        }

        var craft = VisibleCookingCrafts(actor).GetByNameOrAbbreviation(ss.SafeRemainingArgument.Trim());
        if (craft is null)
        {
            actor.Send("You don't know any such cooking recipe. See COOK LIST for a list of cooking recipes that you can do.");
            return;
        }

        var (success, error) = craft.CanDoCraft(actor, null, true, false);
        if (!success)
        {
            actor.Send(error);
            return;
        }

        craft.BeginCraft(actor);
    }

    private static void CookShow(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which recipe do you want to show? See COOK LIST for a list of recipes that you can do.");
            return;
        }

        var craft = VisibleCookingCrafts(actor).GetByIdOrName(ss.SafeRemainingArgument.Trim());
        if (craft is null)
        {
            actor.Send("You don't know any such cooking recipe. See COOK LIST for a list of recipes that you can do.");
            return;
        }

        actor.OutputHandler.Send(craft.DisplayCraft(actor));
    }

    private static void CookPreview(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.Send("Which recipe do you want to preview? See COOK LIST for a list of recipes that you can do.");
            return;
        }

        var craft = VisibleCookingCrafts(actor).GetByNameOrAbbreviation(ss.SafeRemainingArgument);
        if (craft is null)
        {
            actor.Send("You don't know any such cooking recipe. See COOK LIST for a list of recipes that you can do.");
            return;
        }

        actor.OutputHandler.Send(craft.GetMaterialPreview(actor));
    }

    [PlayerCommand("Projects", "projects")]
    [HelpInfo("projects", @"The #3projects#0 command lists projects you are working on and projects active in your local area. Use #3project#0 for detailed project actions such as starting, joining, supplying and claiming.

The syntax is:

	#3projects#0", AutoHelp.HelpArg)]
    protected static void Projects(ICharacter actor, string input)
    {
        StringBuilder sb = new();
        if (actor.PersonalProjects.Any())
        {
            sb.AppendLine("You have the following personal projects in progress:");
            foreach (IPersonalProject project in actor.PersonalProjects)
            {
                sb.AppendLine($"\t{project.ProjectsCommandOutput(actor)}");
            }
        }
        else
        {
            sb.AppendLine("You do not currently have any personal projects in progress.");
        }

        sb.AppendLine();
		var localProjects = actor.Location.LocalProjects
			.Where(x => x.IsAtProjectSite(actor))
			.ToList();
		if (localProjects.Any())
        {
            sb.AppendLine("There are the following projects in progress locally:");
			foreach (ILocalProject project in localProjects)
            {
                sb.AppendLine($"\t{project.ProjectsCommandOutput(actor)}");
            }
        }
        else
        {
            sb.AppendLine("There are currently no local projects in progress.");
        }

        sb.AppendLine();
        if (actor.CurrentProject.Project == null)
        {
            sb.AppendLine("You are not currently working on any projects.");
        }
        else
        {
            sb.AppendLine(
                $"You are currently working on {actor.CurrentProject.Labour.Name.ColourValue()} from the {actor.CurrentProject.Project.Name.Colour(Telnet.Cyan)} project [#{actor.CurrentProject.Project.Id.ToString("N0", actor)}].");
            sb.AppendLine(
                $"Continuity: labour {actor.CurrentProjectHours.ToString("N2", actor).ColourValue()} hours, project {actor.CurrentProjectProjectHours.ToString("N2", actor).ColourValue()} hours.");
            List<(ILabourImpact x, double)> impacts = actor.CurrentProject.Labour.LabourImpacts.Select(x =>
            {
                var currentHours = x.HoursReference == ProjectImpactHoursReference.Project
                    ? actor.CurrentProjectProjectHours
                    : actor.CurrentProjectHours;
                return (
                    x,
                    x.Applies(actor)
                        ? 0.0
                        : Math.Max(0.0, x.MinimumHoursForImpactToKickIn - currentHours)
                );
            }).ToList();
            if (impacts.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Your project work is having the following affects on you:");
                sb.AppendLine();
                foreach ((ILabourImpact impact, double hours) in impacts.OrderBy(x => x.Item2))
                {
                    if (hours > 0.0)
                    {
                        sb.AppendLine(
                            $"\t{impact.DescriptionForProjectsCommand.SubstituteANSIColour()} {$"[{impact.HoursReference.DescribeEnum()} continuity, {hours.ToString("N2", actor)}hrs remaining]".ColourError()}");
                        continue;
                    }

                    sb.AppendLine($"\t{impact.DescriptionForProjectsCommand.SubstituteANSIColour()}");
                }
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private const string ProjectAdminHelp = @"This command allows you to view, start and join projects. Projects are on-going efforts that come in two flavours.

1) Personal projects are specific to you. Only you can see your personal projects or work on them.
2) Local projects are tied to a room and multiple people can often work on them.

You can only work on one project at a time, but you're always working on it, even when you're offline. In this manner, it differs from crafts in that it represents what you're doing ""off screen"". 

Some projects, particularly personal projects, have ""impacts"" that have some effect on you. Depending on the impact, the minimum-hours gate may be based on your current labour role or your continuity on the overall active project.

You can use the following player options with this command:

	#3catalog#0 - shows all the projects you know about
	#3view <name>#0 - shows you detailed information about a catalog project
	#3start <name>#0 - starts a new project
	#3join <project>#0 - joins an active project
	#3quit <project>#0 - quits an active project you are working on
	#3queue#0 - shows your queued project labour assignments
	#3queue <project> [<labour>]#0 - compatibility alias for #3queue join <project> [<labour>] once#0
	#3queue join <project> [<labour>] [once|for <hours>|until phase|until completion]#0 - queues an active project
	#3queue start <template> [<labour>] [once|for <hours>|until phase|until completion]#0 - queues a new project launch
	#3queue mode <index> once|for <hours>|until phase|until completion#0 - changes when an entry advances
	#3queue labour <index> <labour|automatic>#0 - changes a queued labour preference
	#3queue move <index> <new-index>#0 - reorders an assignment
	#3queue loop#0 - toggles repeating the queue (all entries must use a repeatable mode)
	#3queue remove <index>#0 - removes a queued assignment
	#3queue clear#0 - clears your queued assignments
	#3cancel <project>#0 - cancels an active project
	#3fund <project> <amount>#0 - deposits cash into an active project's payment reserve
	#3withdraw <project> <amount>#0 - withdraws unused cash from a project you own
	#3pay <project>#0 - shows project payment settings
	#3pay <project> currency <currency>#0 - sets the currency used for project payments
	#3pay <project> labour <labour> <amount|none>#0 - sets hourly labour pay
	#3pay <project> material <req> <amount|none>#0 - sets immediate material pay per contribution unit
	#3claim [account]#0 - claims owed project payments in cash, or deposits them to one of your bank accounts
	#3supply <project> <req>#0 - supplies material for a particular material requirement
	#3preview <project> <req>#0 - shows you what material you would submit if you did #3project supply#0
	#3details <project>#0 - shows you details about an active project.

Lowering or clearing a labour pay rate while people are already working that labour requires confirmation and removes those workers from the project.

Queued labour preferences can be at most 100 characters long. Longer preferences are rejected without changing the queue.

You can use the following admin options with this command:

	#3list#0 - lists all current projects
	#3list all#0 - lists all projects including old revisions
	#3show <project>#0 - shows builder info about a project
	#3edit <project>#0 - begins editing a project
	#3edit new <type>#0 - begins editing a new project of the specified type
	#3edit submit#0 - submits a project for review
	#3review all#0 - reviews all submitted projects
	#3review mine#0 - reviews all your own projects
	#3recovery list#0 - lists projects with interrupted completion
	#3recovery show <id>#0 - inspects a held project and its next step
	#3recovery retry <id>#0 - resumes from a confirmed boundary
	#3recovery acknowledge <id> <reason>#0 - records a reviewed uncertain step and continues without replay
	#3project rename <match regex> <replacement text>#0 - safely bulk renames active project templates after validating the complete final name set
		Quote arguments containing spaces; use #6(?i)#0 for case-insensitive matching. The complete draft is shown and nothing changes on a clash.
	#3set ...#0 - sets some property about the project. See that command for more help.

Note: See the closely related #3projects#0 command for information about your current projects.";

    private const string ProjectPlayerHelp =
        @"This command allows you to view, start and join projects. Projects are on-going efforts that come in two flavours.

1) Personal projects are specific to you. Only you can see your personal projects or work on them.
2) Local projects are tied to a room and multiple people can often work on them.

You can only work on one project at a time, but you're always working on it, even when you're offline. In this manner, it differs from crafts in that it represents what you're doing ""off screen"". 

Some projects, particularly personal projects, have ""impacts"" that have some effect on you. Depending on the impact, the minimum-hours gate may be based on your current labour role or your continuity on the overall active project.

You can use the following options with this command:

	#3catalog#0 - shows all the projects you know about
	#3view <name>#0 - shows you detailed information about a catalog project
	#3start <name>#0 - starts a new project
	#3join <project>#0 - joins an active project
	#3quit <project>#0 - quits an active project you are working on
	#3queue#0 - shows your queued project labour assignments
	#3queue <project> [<labour>]#0 - queues a project labour assignment for when you are next idle
	#3queue remove <index>#0 - removes a queued assignment
	#3queue clear#0 - clears your queued assignments
	#3cancel <project>#0 - cancels an active project
	#3supply <project> <req>#0 - supplies material for a particular material requirement
	#3preview <project> <req>#0 - shows you what material you would submit if you did #3project supply#0
	#3details <project>#0 - shows you details about an active project.

Note: See the closely related #3projects#0 command for information about your current projects.";

    [PlayerCommand("Project", "project")]
    [HelpInfo("project", ProjectPlayerHelp, AutoHelp.HelpArgOrNoArg, ProjectAdminHelp)]
    protected static void Project(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string text = ss.PopSpeech().ToLowerInvariant();
        if (actor.IsAdministrator())
        {
            switch (text)
            {
                case "capabilities":
                case "validate":
                case "diff":
                case "undo":
                    if (!actor.IsAdministrator()) { actor.OutputHandler.Send("You must be an administrator to use builder diagnostics."); return; }
                    BaseBuilderModule.GenericRevisableBuildingCommand(actor, ss.GetUndo(), EditableRevisableItemHelper.ProjectHelper);
                    return;
				case "recovery":
					ProjectRecovery(actor, ss);
					return;
                case "list":
                    BaseBuilderModule.GenericRevisableList(actor, ss, EditableRevisableItemHelper.ProjectHelper);
                    return;
                case "show":
                    BaseBuilderModule.GenericRevisableShow(actor, ss, EditableRevisableItemHelper.ProjectHelper);
                    return;
                case "edit":
                    BaseBuilderModule.GenericRevisableEdit(actor, ss, EditableRevisableItemHelper.ProjectHelper);
                    return;
                case "set":
                    BaseBuilderModule.GenericRevisableSet(actor, ss, EditableRevisableItemHelper.ProjectHelper);
                    return;
                case "review":
                    BaseBuilderModule.GenericReview(actor, ss, EditableRevisableItemHelper.ProjectHelper);
                    return;
                case "rename":
                    BaseBuilderModule.GenericRevisableRename(actor, ss, EditableRevisableItemHelper.ProjectHelper);
                    return;
                case "help":
                case "?":
                    actor.OutputHandler.Send(ProjectAdminHelp.SubstituteANSIColour());
                    return;
            }
        }

        switch (text)
        {
            case "start":
            case "begin":
                ProjectStart(actor, ss);
                return;
            case "join":
                ProjectJoin(actor, ss);
                return;
            case "leave":
            case "quit":
                ProjectLeave(actor, ss);
                return;
            case "queue":
                ProjectQueue(actor, ss);
                return;
            case "view":
                ProjectView(actor, ss);
                return;
            case "details":
                ProjectDetails(actor, ss);
                return;
            case "fund":
            case "deposit":
                ProjectFund(actor, ss);
                return;
            case "withdraw":
                ProjectWithdraw(actor, ss);
                return;
            case "pay":
            case "payment":
                ProjectPay(actor, ss);
                return;
            case "claim":
            case "collect":
                ProjectClaim(actor, ss);
                return;
            case "supply":
                ProjectSupply(actor, ss);
                return;
            case "preview":
            case "preview supply":
            case "previewsupply":
            case "preview_supply":
                ProjectPreviewSupply(actor, ss);
                return;
            case "catalogue":
            case "catalog":
                ProjectCatalogue(actor, ss);
                return;
            case "cancel":
                ProjectCancel(actor, ss);
                return;
            default:
                actor.OutputHandler.Send((actor.IsAdministrator() ? ProjectAdminHelp : ProjectPlayerHelp)
                    .SubstituteANSIColour());
                return;
        }
    }

    private static void ProjectDetails(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which active project do you want to see the details of?");
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor, includeCurrentAssignment: true);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

        actor.OutputHandler.Send(project.ShowToPlayer(actor));
    }

    private static List<IActiveProject> VisibleActiveProjects(ICharacter actor, bool includeCurrentAssignment = false)
    {
		var projects = actor.PersonalProjects
			.OfType<IActiveProject>()
			.Concat(actor.Location.LocalProjects.Where(x => x.IsAtProjectSite(actor)))
			.ToList();
		if (includeCurrentAssignment && actor.CurrentProject.Project is { } current && !projects.Contains(current))
		{
			projects.Add(current);
		}

		return projects;
    }

    private static bool CanManageProjectPayments(ICharacter actor, IActiveProject project)
    {
        return actor.IsAdministrator() ||
               CharacterInstanceIdentityComparer.IdentityId(project.CharacterOwner) ==
               CharacterInstanceIdentityComparer.IdentityId(actor);
    }

    private static IActiveProject GetVisibleProject(ICharacter actor, StringStack ss, string prompt)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(prompt);
            return null;
        }

        var project = VisibleActiveProjects(actor).GetByIdOrName(ss.PopSpeech());
        if (project is null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
        }

        return project;
    }

    private static bool TryParseProjectAmount(ICharacter actor, IActiveProject project, StringStack ss,
        out decimal amount)
    {
        amount = 0.0M;
        var currency = project.PaymentCurrency ?? actor.Currency;
        if (currency is null)
        {
            actor.OutputHandler.Send("There is no currency available for that project.");
            return false;
        }

        if (ss.IsFinished || !currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out amount) || amount <= 0.0M)
        {
            actor.OutputHandler.Send($"You must specify a positive amount in {currency.Name.ColourName()}.");
            return false;
        }

        return true;
    }

    private static void ProjectFund(ICharacter actor, StringStack ss)
    {
        var project = GetVisibleProject(actor, ss, "Which project do you want to fund?");
        if (project is null)
        {
            return;
        }

        if (!CanManageProjectPayments(actor, project))
        {
            actor.OutputHandler.Send("Only the project creator can fund that project's payment reserve.");
            return;
        }

        if (!TryParseProjectAmount(actor, project, ss, out var amount))
        {
            return;
        }

        if (!project.DepositFunds(actor, amount, out var error))
        {
            actor.OutputHandler.Send(error.ColourError());
            return;
        }

        actor.OutputHandler.Send(
            $"You deposit {project.PaymentCurrency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} into the payment reserve for {project.Name.ColourName()}.");
    }

    private static void ProjectWithdraw(ICharacter actor, StringStack ss)
    {
        var project = GetVisibleProject(actor, ss, "Which project do you want to withdraw funds from?");
        if (project is null)
        {
            return;
        }

        if (!CanManageProjectPayments(actor, project))
        {
            actor.OutputHandler.Send("Only the project creator can withdraw funds from that project's payment reserve.");
            return;
        }

        if (!TryParseProjectAmount(actor, project, ss, out var amount))
        {
            return;
        }

        if (!project.WithdrawFunds(actor, amount, out var error))
        {
            actor.OutputHandler.Send(error.ColourError());
            return;
        }

        actor.OutputHandler.Send(
            $"You withdraw {project.PaymentCurrency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} from the payment reserve for {project.Name.ColourName()}.");
    }

	private static void ProjectRecovery(ICharacter actor, StringStack command)
	{
		var operation = command.PopForSwitch();
		if (operation == "list")
		{
			var held = actor.Gameworld.ActiveProjects.OfType<ActiveProject>()
				.Where(x => x.Completion is not null)
				.OrderBy(x => x.Id)
				.Select(x => $"#{x.Id.ToStringN0(actor)} {x.Name.ColourName()} - {x.Completion.Step} ({(x.Completion.Pending ? "uncertain" : "retry")})")
				.ToList();
			actor.OutputHandler.Send(held.Count == 0 ? "No projects are awaiting recovery." : string.Join("\n", held));
			return;
		}

		if (operation is not ("show" or "retry" or "acknowledge") ||
		    !long.TryParse(command.PopSpeech(), System.Globalization.NumberStyles.Integer |
			    System.Globalization.NumberStyles.AllowThousands, actor, out var id) ||
		    operation != "acknowledge" && !command.IsFinished)
		{
			actor.OutputHandler.Send("Use project recovery list, show <id>, retry <id> or acknowledge <id> <reason>.");
			return;
		}

		if (actor.Gameworld.ActiveProjects.Get(id) is not ActiveProject project || project.Completion is not { } state)
		{
			actor.OutputHandler.Send("There is no project awaiting recovery with that active project ID.");
			return;
		}

		if (operation == "show")
		{
			var guidance = state.Pending
				? "This step may have run. Reconcile its effects before acknowledging. It will be skipped."
				: "Retry resumes at this boundary without repeating earlier steps.";
			actor.OutputHandler.Send($"Project #{id.ToStringN0(actor)} {project.Name.ColourName()}, phase #{state.PhaseId.ToStringN0(actor)}\n" +
				$"Owner #{project.OwnerId.ToStringN0(actor)}, template #{project.ProjectDefinition.Id.ToStringN0(actor)} revision {project.ProjectDefinition.RevisionNumber.ToStringN0(actor)}.\n" +
				$"Confirmed steps {state.Next.ToStringN0(actor)}/{state.Plan.Length.ToStringN0(actor)}. Next {state.Step.ColourName()}.\n" +
				$"Last checkpoint {state.UpdatedUtc.ToString("u", actor)}. {state.Failure}\n{guidance}");
			return;
		}

		actor.OutputHandler.Send(project.Recover(actor, operation == "acknowledge" ? command.SafeRemainingArgument : null));
	}

    private static void ProjectPay(ICharacter actor, StringStack ss)
    {
        var project = GetVisibleProject(actor, ss, "Which project do you want to inspect or configure payments for?");
        if (project is null)
        {
            return;
        }

        if (ss.IsFinished)
        {
            ShowProjectPay(actor, project);
            return;
        }

		if (project.CompletionInProgress)
		{
			actor.OutputHandler.Send("This project is already completing a phase.");
			return;
		}

        if (!CanManageProjectPayments(actor, project))
        {
            actor.OutputHandler.Send("Only the project creator can change that project's payment settings.");
            return;
        }

        switch (ss.PopForSwitch())
        {
            case "labour":
            case "labor":
                ProjectPayLabour(actor, project, ss);
                return;
            case "currency":
                ProjectPayCurrency(actor, project, ss);
                return;
            case "material":
            case "materials":
                ProjectPayMaterial(actor, project, ss);
                return;
            default:
                actor.OutputHandler.Send(
                    "Use PROJECT PAY <project>, PROJECT PAY <project> CURRENCY <currency>, PROJECT PAY <project> LABOUR <labour> <amount|none>, or PROJECT PAY <project> MATERIAL <requirement> <amount|none>.");
                return;
        }
    }

    private static void ShowProjectPay(ICharacter actor, IActiveProject project)
    {
        var currency = project.PaymentCurrency;
        var sb = new StringBuilder();
        sb.AppendLine($"Payment settings for {project.Name.ColourName()}:");
        sb.AppendLine();
        sb.AppendLine($"Currency: {currency?.Name.ColourName() ?? "None".ColourError()}");
        sb.AppendLine($"Reserve: {(currency is null ? "None".ColourError() : currency.Describe(project.CashBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue())}");
        sb.AppendLine();
        sb.AppendLine("Labour Pay:");
        foreach (var labour in project.CurrentPhase.LabourRequirements)
        {
            var rate = project.LabourPaymentRateFor(labour);
            sb.AppendLine(
                $"\t{labour.Name.ColourName()}: {(rate <= 0.0M || currency is null ? "none".ColourError() : $"{currency.Describe(rate, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per hour")}");
        }

        sb.AppendLine();
        sb.AppendLine("Material Pay:");
        foreach (var material in project.CurrentPhase.MaterialRequirements)
        {
            var rate = project.MaterialPaymentRateFor(material);
            sb.AppendLine(
                $"\t{material.Name.ColourName()}: {(rate <= 0.0M || currency is null ? "none".ColourError() : $"{currency.Describe(rate, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per unit")}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private static void ProjectPayCurrency(ICharacter actor, IActiveProject project, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"Which currency should this project use for payments? The valid currencies are {actor.Gameworld.Currencies.Select(x => x.Name.ColourName()).ListToString()}.");
            return;
        }

        var currency = actor.Gameworld.Currencies.GetByIdOrName(ss.SafeRemainingArgument);
        if (currency is null)
        {
            actor.OutputHandler.Send("There is no such currency.");
            return;
        }

        if (project.PaymentCurrency?.Id != currency.Id && project.CashBalance > 0.0M)
        {
            actor.OutputHandler.Send("You must withdraw the current payment reserve before changing this project's payment currency.");
            return;
        }

        project.SetPaymentCurrency(currency);
        actor.OutputHandler.Send($"This project will now use {currency.Name.ColourName()} for labour and material payments.");
    }

	private static void ProjectPayLabour(ICharacter actor, IActiveProject project, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which labour requirement do you want to set pay for?");
            return;
        }

        var text = ss.PopSpeech();
        var labour = project.CurrentPhase.LabourRequirements.FirstOrDefault(x => x.Name.EqualTo(text)) ??
                     project.CurrentPhase.LabourRequirements.FirstOrDefault(x =>
                         x.Name.StartsWith(text, StringComparison.InvariantCultureIgnoreCase));
        if (labour is null)
        {
            actor.OutputHandler.Send("That project does not have any such labour requirement in its current phase.");
            return;
        }

        if (!TryParsePaymentRate(actor, project, ss, out var amount))
		{
			return;
		}

		var oldRate = project.LabourPaymentRateFor(labour);
		if (amount >= oldRate || !ActiveWorkersForLabour(project, labour).Any())
		{
			ApplyLabourPaymentRate(actor, project, labour, amount);
			return;
		}

		ConfirmLabourPaymentDecrease(actor, project, labour, amount, oldRate);
	}

	private static void ConfirmLabourPaymentDecrease(ICharacter actor, IActiveProject project,
		IProjectLabourRequirement labour, decimal amount, decimal oldRate)
	{
		var workers = ActiveWorkersForLabour(project, labour);
		var oldRateText = project.PaymentCurrency.Describe(oldRate, CurrencyDescriptionPatternType.ShortDecimal)
		                         .ColourValue();
		var newRateText = amount <= 0.0M
			? "no pay".ColourError()
			: project.PaymentCurrency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
		var newRatePhrasing = amount <= 0.0M ? newRateText : $"{newRateText} per hour";
		actor.OutputHandler.Send(
			$"The {labour.Name.ColourName()} labour requirement currently has {workers.Count.ToString("N0", actor).ColourValue()} active {(workers.Count == 1 ? "worker" : "workers")} and pays {oldRateText} per hour.\nLowering it to {newRatePhrasing} will remove everyone currently working on that labour. You can type {"accept".ColourCommand()} to proceed or {"decline".ColourCommand()} to change your mind.");
		actor.AddEffect(new Accept(actor, new GenericProposal
		{
			AcceptAction = text =>
			{
				if (!actor.Gameworld.ActiveProjects.Has(project) || project.CompletionInProgress ||
				    !project.CurrentPhase.LabourRequirements.Contains(labour))
				{
					actor.OutputHandler.Send("That project is no longer active in the same phase.");
					return;
				}

				var currentRate = project.LabourPaymentRateFor(labour);
				var currentWorkers = ActiveWorkersForLabour(project, labour);
				if (amount < currentRate && currentWorkers.Any())
				{
					foreach (var worker in project.RemoveWorkersFromLabour(labour))
					{
						worker.OutputHandler.Send(
							$"You stop working on the {labour.Name.ColourName()} task of {project.Name.ColourName()} because its pay rate is being lowered.");
					}
				}

				ApplyLabourPaymentRate(actor, project, labour, amount);
			},
			RejectAction = text =>
			{
				actor.OutputHandler.Send(
					$"You decide not to change the pay rate for the {labour.Name.ColourName()} labour requirement.");
			},
			ExpireAction = () =>
			{
				actor.OutputHandler.Send(
					$"You decide not to change the pay rate for the {labour.Name.ColourName()} labour requirement.");
			},
			DescriptionString = $"changing {project.Name} {labour.Name} labour pay from {oldRate} to {amount}",
			Keywords = new List<string> { "project", "pay", "labour", labour.Name }
		}), TimeSpan.FromSeconds(120));
	}

	private static List<ICharacter> ActiveWorkersForLabour(IActiveProject project, IProjectLabourRequirement labour)
	{
		return project.ActiveLabour
		              .Where(x => x.Labour == labour)
		              .Select(x => x.Character)
		              .DistinctPhysicalInstances()
		              .ToList();
	}

	private static void ApplyLabourPaymentRate(ICharacter actor, IActiveProject project,
		IProjectLabourRequirement labour, decimal amount)
	{
		project.SetLabourPaymentRate(labour, amount);
		actor.OutputHandler.Send(amount <= 0.0M
			? $"The {labour.Name.ColourName()} labour requirement will no longer pay workers."
			: $"The {labour.Name.ColourName()} labour requirement will now pay {project.PaymentCurrency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per hour.");
	}

	private static void ProjectPayMaterial(ICharacter actor, IActiveProject project, StringStack ss)
	{
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which material requirement do you want to set pay for?");
            return;
        }

        var text = ss.PopSpeech();
        var material = project.CurrentPhase.MaterialRequirements.FirstOrDefault(x => x.Name.EqualTo(text)) ??
                       project.CurrentPhase.MaterialRequirements.FirstOrDefault(x =>
                           x.Name.StartsWith(text, StringComparison.InvariantCultureIgnoreCase));
        if (material is null)
        {
            actor.OutputHandler.Send("That project does not have any such material requirement in its current phase.");
            return;
        }

        if (!TryParsePaymentRate(actor, project, ss, out var amount))
        {
            return;
        }

        project.SetMaterialPaymentRate(material, amount);
        actor.OutputHandler.Send(amount <= 0.0M
            ? $"The {material.Name.ColourName()} material requirement will no longer pay contributors."
            : $"The {material.Name.ColourName()} material requirement will now pay {project.PaymentCurrency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per supplied unit.");
    }

    private static bool TryParsePaymentRate(ICharacter actor, IActiveProject project, StringStack ss,
        out decimal amount)
    {
        amount = 0.0M;
        var currency = project.PaymentCurrency ?? actor.Currency;
        if (currency is null)
        {
            actor.OutputHandler.Send("There is no currency available for that project.");
            return false;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"What rate should this project pay in {currency.Name.ColourName()}? Use none to clear it.");
            return false;
        }

        if (ss.SafeRemainingArgument.EqualToAny("none", "clear", "off", "0"))
        {
            amount = 0.0M;
            return true;
        }

        if (!currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out amount) || amount < 0.0M)
        {
            actor.OutputHandler.Send($"You must specify a non-negative amount in {currency.Name.ColourName()}, or none.");
            return false;
        }

        project.SetPaymentCurrency(currency);
        return true;
    }

    private static void ProjectClaim(ICharacter actor, StringStack ss)
    {
        IBankAccount bankAccount = null;
        if (!ss.IsFinished)
        {
            bankAccount = ResolveOwnedBankAccount(actor, ss.SafeRemainingArgument);
            if (bankAccount is null)
            {
                actor.OutputHandler.Send("You do not own any bank account matching that text.");
                return;
            }
        }

        if (!ProjectPaymentService.TryClaimOutstanding(actor, bankAccount, out var message))
        {
            actor.OutputHandler.Send(message.ColourError());
            return;
        }

        actor.OutputHandler.Send(message);
    }

    private static IBankAccount ResolveOwnedBankAccount(ICharacter actor, string selector)
    {
        var text = selector.Trim();
        var numeric = text.TrimStart('#');
        var accounts = actor.Gameworld.BankAccounts
                            .Where(x => x.IsAccountOwner(actor))
                            .ToList();
        return accounts.FirstOrDefault(x => x.AccountReference.EqualTo(text)) ??
               accounts.FirstOrDefault(x => x.Name.EqualTo(text)) ??
               accounts.FirstOrDefault(x => x.Name.StartsWith(text, StringComparison.InvariantCultureIgnoreCase)) ??
               (long.TryParse(numeric, out var id)
                   ? accounts.FirstOrDefault(x => x.Id == id || x.AccountNumber == id)
                   : null);
    }

    #region Project Subcommands

    private static void ProjectCatalogue(ICharacter actor, StringStack ss)
    {
        actor.OutputHandler.Send(
            StringUtilities.GetTextTable(
                actor.Gameworld.Projects.Where(x => x.AppearInProjectList(actor))
                     .Select(x => x.ProjectCatalogueColumns(actor)),
                new[]
                {
                    "Name",
                    "Description",
                    "Total Labour",
                    "Personal"
                },
                actor.LineFormatLength,
                colour: Telnet.Cyan,
                unicodeTable: actor.Account.UseUnicode)
        );
    }

    private static void ProjectCancel(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which project do you want to cancel?");
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

        var why = project.ProjectDefinition.WhyCannotCancelProject(actor, project);
        if (!string.IsNullOrEmpty(why))
        {
            actor.OutputHandler.Send(why);
            return;
        }

        actor.OutputHandler.Send(
            $"Do you want to cancel project #{project.Id.ToString("N0", actor)}?\nYou can type {"accept".ColourCommand()} to proceed or {"decline".ColourCommand()} to change your mind.");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            AcceptAction = text =>
            {
                var whyCannot = project.ProjectDefinition.WhyCannotCancelProject(actor, project);
                if (!string.IsNullOrEmpty(whyCannot))
                {
                    actor.OutputHandler.Send(whyCannot);
                    return;
                }

                project.Cancel(actor);
            },
            RejectAction = text => { actor.OutputHandler.Send("You decide not to cancel that project."); },
            ExpireAction = () => { actor.OutputHandler.Send("You decide not to cancel that project."); },
            DescriptionString = $"cancelling project {project.Id}",
            Keywords = new List<string> { "project", "cancel" }
        }), TimeSpan.FromSeconds(120));
    }

    private static void ProjectPreviewSupply(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which project do you want to preview supply?");
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

		if (project is ActiveLocalProject local && local.CheckPlotAccess(actor) is { Allowed: false } denied)
		{
			actor.OutputHandler.Send(denied.Reason.ColourError());
			return;
		}

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which material requirement of that project do you want to preview supply?");
            return;
        }

        string materialText = ss.PopSpeech();
        IProjectMaterialRequirement materialRequirement =
            project.CurrentPhase.MaterialRequirements.FirstOrDefault(x => x.Name.EqualTo(materialText)) ??
            project.CurrentPhase.MaterialRequirements.FirstOrDefault(x => x.Name.StartsWith(materialText));
        if (materialRequirement == null)
        {
            actor.OutputHandler.Send("That project does not have any such material requirement.");
            return;
        }

        if (project.MaterialProgress[materialRequirement] >= project.RequiredQuantity(materialRequirement))
        {
            actor.OutputHandler.Send(
                $"That project has already been fully supplied of its requirement for {materialRequirement.Name.ColourValue()}.");
            return;
        }

        IInventoryPlan plan = project.SupplyPlan(materialRequirement, actor);
        switch (plan.PlanIsFeasible())
        {
            case GameItems.Inventory.InventoryPlanFeasibility.NotFeasibleMissingItems:
                actor.OutputHandler.Send(
                    $"You do not have access to any materials that would satisfy the requirement for the supply of {materialRequirement.Name.ColourValue()}.");
                return;
        }

        IGameItem target = plan.ScoutAllTargets().First(x => x.OriginalReference?.ToString() == "target").PrimaryTarget;
        materialRequirement.PeekSupplyItem(actor, target, project);
        plan.FinalisePlanNoRestore();
    }

    private static void ProjectSupply(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which project do you want to supply?");
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

		if (project is ActiveLocalProject local && local.CheckPlotAccess(actor) is { Allowed: false } denied)
		{
			actor.OutputHandler.Send(denied.Reason.ColourError());
			return;
		}

        if (ss.IsFinished)
        {
            if (!project.CurrentPhase.MaterialRequirements.Any())
            {
                actor.OutputHandler.Send($"The {project.Name.ColourName()} project doesn't have any material supply requirements.");
                return;
            }
            StringBuilder sb = new();
            sb.AppendLine($"Material Supply Requirements for {project.Name.ColourName()}:");
            sb.AppendLine();
            sb.AppendLine(StringUtilities.GetTextTable(
                from item in project.CurrentPhase.MaterialRequirements
                select
                new List<string>
                {
                    item.Name,
                    project.PlantingStock(item)?.Describe(actor) ?? item.Description,
                    item.IsMandatoryForProjectCompletion.ToColouredString(),
                    (project.RequiredQuantity(item) > 0.0 ? project.MaterialProgress[item] / project.RequiredQuantity(item) : 1.0)
                        .ToString("P0", actor)
                },
                new List<string>
                {
                    "Name",
                    "Description",
                    "Mandatory",
                    "Progress"
                },
                actor,
                Telnet.Green
            ));
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        string materialText = ss.PopSpeech();
        IProjectMaterialRequirement materialRequirement =
            project.CurrentPhase.MaterialRequirements.FirstOrDefault(x => x.Name.EqualTo(materialText)) ??
            project.CurrentPhase.MaterialRequirements.FirstOrDefault(x => x.Name.StartsWith(materialText));
        if (materialRequirement == null)
        {
            actor.OutputHandler.Send("That project does not have any such material requirement.");
            return;
        }

        if (project.MaterialProgress[materialRequirement] >= project.RequiredQuantity(materialRequirement))
        {
            actor.OutputHandler.Send(
                $"That project has already been fully supplied of its requirement for {materialRequirement.Name.ColourValue()}.");
            return;
        }

        IInventoryPlan plan = project.SupplyPlan(materialRequirement, actor);
        switch (plan.PlanIsFeasible())
        {
            case GameItems.Inventory.InventoryPlanFeasibility.NotFeasibleMissingItems:
                actor.OutputHandler.Send(
                    $"You do not have access to any materials that would satisfy the requirement for the supply of {materialRequirement.Name.ColourValue()}.");
                return;
        }

        IGameItem target = plan.ScoutAllTargets().First(x => x.OriginalReference?.ToString() == "target").PrimaryTarget;
		if (!project.TrySupplyMaterial(actor, materialRequirement, target, out var reason))
		{
			actor.OutputHandler.Send(reason.ColourError());
			return;
		}

        plan.FinalisePlanNoRestore();
    }

    private static void ProjectView(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which potential project do you want to view?");
            return;
        }

        IProject project = actor.Gameworld.Projects.Where(x => x.AppearInProjectList(actor))
                           .GetFromItemListByKeyword(ss.PopSpeech(), actor);
        if (project == null)
        {
            actor.OutputHandler.Send(
                "You are not aware of any project you could potentially begin like that. See PROJECT CATALOGUE to see a list of all your possible options.");
            return;
        }

        actor.OutputHandler.Send(project.ShowToPlayer(actor));
    }

    private static void ProjectQueue(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            ShowProjectQueue(actor);
            return;
        }

        switch (ss.PeekSpeech().ToLowerInvariant())
        {
            case "show":
            case "list":
                ss.PopSpeech();
                ShowProjectQueue(actor);
                return;
            case "clear":
                ss.PopSpeech();
                ProjectQueueClear(actor);
                return;
			case "join":
				ss.PopSpeech();
				ProjectQueueAdd(actor, ss, false);
				return;
			case "start":
				ss.PopSpeech();
				ProjectQueueStart(actor, ss);
				return;
			case "mode":
				ss.PopSpeech();
				ProjectQueueMode(actor, ss);
				return;
			case "labour":
			case "labor":
				ss.PopSpeech();
				ProjectQueueLabour(actor, ss);
				return;
			case "move":
				ss.PopSpeech();
				ProjectQueueMove(actor, ss);
				return;
			case "loop":
				ss.PopSpeech();
				ProjectQueueLoop(actor);
				return;
            case "remove":
            case "delete":
            case "rem":
            case "del":
                ss.PopSpeech();
                ProjectQueueRemove(actor, ss);
                return;
            case "?":
            case "help":
                actor.OutputHandler.Send(
					"The syntax is PROJECT QUEUE [JOIN] <project> [<labour>] [once|for <hours>|until phase|until completion], PROJECT QUEUE START <template> ..., PROJECT QUEUE MODE, LABOUR, MOVE, REMOVE, CLEAR or LOOP.");
                return;
            default:
			ProjectQueueAdd(actor, ss, true);
                return;
        }
    }

    private static void ProjectJoin(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which project do you want to join?");
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

		if (project is ActiveLocalProject local && local.CheckPlotAccess(actor) is { Allowed: false } denied)
		{
			actor.OutputHandler.Send(denied.Reason.ColourError());
			return;
		}

        IProjectLabourRequirement labour = null;
        List<IProjectLabourRequirement> potentiallyJoinable = project.CurrentPhase.LabourRequirements
                                         .Where(x => project.CanJoinLabour(actor, x))
                                         .ToList();
        if (ss.IsFinished)
        {
            if (potentiallyJoinable.Count == 0)
            {
                if (project.CurrentPhase.LabourRequirements.Any(x => x.CharacterIsQualified(actor)))
                {
                    actor.OutputHandler.Send(
                        "The project cannot benefit from any more people working on the labour requirements you are qualified for.");
                    return;
                }

                actor.OutputHandler.Send(
                    "You are not qualified to be able to join any of the labour requirements for that project.");
                return;
            }

            if (potentiallyJoinable.Count > 1)
            {
                actor.OutputHandler.Send(
                    $"You are qualified and able to join more than one of the labour requirements for that project, so you must specify which one you want to join. Your options are {potentiallyJoinable.Select(x => x.Name.ColourValue()).ListToString()}.");
                return;
            }

            labour = potentiallyJoinable.Single();
        }
        else
        {
            string labourText = ss.PopSpeech();
            labour = project.CurrentPhase.LabourRequirements.FirstOrDefault(x => x.Name.EqualTo(labourText)) ??
                     project.CurrentPhase.LabourRequirements.FirstOrDefault(x =>
                         x.Name.StartsWith(labourText, StringComparison.InvariantCultureIgnoreCase));
            if (labour == null)
            {
                actor.OutputHandler.Send(
                    "The current phase of that project does not have any such labour requirement.");
                return;
            }

            if (!potentiallyJoinable.Contains(labour))
            {
                if (project.ActiveLabour.Any(x => x.Labour == labour &&
                                                 CharacterInstanceIdentityComparer.SamePhysicalInstance(x.Character,
                                                     actor)))
                {
                    actor.OutputHandler.Send(
                        $"You are already working on the {labour.Name.ColourValue()} labour requirement for that project.");
                    return;
                }

                if (labour.CharacterIsQualified(actor))
                {
                    actor.OutputHandler.Send(
                        $"The project cannot benefit from any more people working on {labour.Name.ColourValue()}.");
                    return;
                }

                actor.OutputHandler.Send(
                    $"You are not qualified to do the {labour.Name.ColourValue()} labour requirement for that project.");
                return;
            }
        }

        if (!project.TryJoinLabour(actor, labour, true, out _))
        {
            actor.OutputHandler.Send(
                $"The project cannot benefit from any more people working on {labour.Name.ColourValue()}.");
        }
    }

    private static void ProjectLeave(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which project do you want to leave?");
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor, includeCurrentAssignment: true);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

        if (project.ActiveLabour.All(x => x.Character != actor))
        {
            actor.OutputHandler.Send("You are not currently contributing any labour to that project.");
            return;
        }

        actor.CompleteQueuedProjectLabour(project);
        project.Leave(actor);
        actor.TryJoinQueuedProjectLabour();
    }

    private static void ShowProjectQueue(ICharacter actor)
    {
        var queue = actor.ProjectLabourQueue
            .OfType<ProjectLabourQueueEntry>()
            .OrderBy(x => x.QueueOrder)
            .ToList();
        if (!queue.Any())
        {
            actor.OutputHandler.Send("You do not currently have any queued project labour assignments.");
            return;
        }

        actor.OutputHandler.Send(
            StringUtilities.GetTextTable(
                queue.Select(x => new[]
                {
                    x.QueueOrder.ToString("N0", actor),
					x.EntryType.DescribeEnum(),
					x.Project?.Name ?? (x.ProjectDefinitionId.HasValue ? $"Template #{x.ProjectDefinitionId.Value.ToString("N0", actor)}" : "Unknown"),
					x.LabourPreference ?? "Automatic",
					x.CompletionMode == ProjectLabourQueueCompletionMode.Duration
						? $"for {x.ElapsedHours.ToString("N1", actor)}/{x.TargetHours.ToString("N1", actor)}h"
						: x.CompletionMode.DescribeEnum(),
					x.WatchedPhaseId?.ToString("N0", actor) ?? "-",
					x.ClaimingCharacterInstanceId?.ToString("N0", actor) ?? "-",
                    x.Status.DescribeEnum(),
                    x.QueuedAt.ToString("g", actor)
                }),
				new[] { "#", "Kind", "Project", "Labour", "Mode", "Phase", "Claim", "Status", "Queued" },
                actor.LineFormatLength,
                colour: Telnet.Green,
                unicodeTable: actor.Account.UseUnicode)
        );
    }

    private static void ProjectQueueClear(ICharacter actor)
    {
        if (!actor.ProjectLabourQueue.Any())
        {
            actor.OutputHandler.Send("You do not currently have any queued project labour assignments.");
            return;
        }

        actor.ClearProjectQueue();
        actor.OutputHandler.Send("You clear all your queued project labour assignments.");
    }

    private static void ProjectQueueRemove(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which queue position do you want to remove?");
            return;
        }

        if (!int.TryParse(ss.PopSpeech(), out var position) || position < 1)
        {
            actor.OutputHandler.Send("You must specify a valid positive queue position.");
            return;
        }

        if (!actor.RemoveProjectQueueEntry(position))
        {
            actor.OutputHandler.Send("There is no queued project labour assignment in that position.");
            return;
        }

        actor.OutputHandler.Send($"You remove queue entry #{position.ToString("N0", actor).ColourValue()}.");
    }

    private static void ProjectQueueAdd(ICharacter actor, StringStack ss)
	{
		ProjectQueueAdd(actor, ss, true);
	}

	private static void ProjectQueueAdd(ICharacter actor, StringStack ss, bool compatibilityAlias)
    {
        if (ss.IsFinished)
        {
            ShowProjectQueue(actor);
            return;
        }

        List<IActiveProject> projects = VisibleActiveProjects(actor);
        IActiveProject project = projects.GetByIdOrName(ss.PopSpeech());
        if (project == null)
        {
            actor.OutputHandler.Send("You are not aware of any such project.");
            return;
        }

		if (!TryParseQueueOptions(actor, ss, compatibilityAlias, out var labourPreference, out var mode, out var targetHours))
		{
			return;
		}

		var entry = actor.QueueProjectLabour(project, labourPreference, mode, targetHours);
		actor.OutputHandler.Send(
			$"You queue {(labourPreference ?? "automatic labour").ColourValue()} on {project.Name.ColourName()} at position #{entry.QueueOrder.ToString("N0", actor).ColourValue()}. It is currently {entry.Status.DescribeEnum().ColourValue()}.");
        if (actor.CurrentProject.Project == null)
        {
            actor.TryJoinQueuedProjectLabour();
        }
    }

	private static void ProjectQueueStart(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which visible project template do you want to queue to start?");
			return;
		}

		var project = actor.Gameworld.Projects.Where(x => x.AppearInProjectList(actor))
			.GetFromItemListByKeyword(ss.PopSpeech(), actor);
		if (project is null)
		{
			actor.OutputHandler.Send("You are not aware of any project template like that.");
			return;
		}

		if (!TryParseQueueOptions(actor, ss, false, out var labourPreference, out var mode, out var targetHours))
		{
			return;
		}

		var entry = actor.QueueProjectStart(project, labourPreference, mode, targetHours);
		actor.OutputHandler.Send($"You queue {project.Name.ColourName()} to start at position #{entry.QueueOrder.ToString("N0", actor).ColourValue()}. Eligibility will be checked when it reaches the queue.");
		if (actor.CurrentProject.Project is null)
		{
			actor.TryJoinQueuedProjectLabour();
		}
	}

	private static bool TryParseQueueOptions(ICharacter actor, StringStack ss, bool compatibilityAlias,
		out string labourPreference, out ProjectLabourQueueCompletionMode mode, out double targetHours)
	{
		labourPreference = null;
		mode = ProjectLabourQueueCompletionMode.JoinOnce;
		targetHours = 0.0;
		if (ss.IsFinished)
		{
			return true;
		}

		var first = ss.PopSpeech();
		if (!first.EqualToAny("once", "for", "until"))
		{
			labourPreference = first.EqualTo("automatic") ? null : first;
			if (!ProjectLabourQueueEntry.IsValidLabourPreference(labourPreference))
			{
				actor.OutputHandler.Send($"Labour preferences cannot be longer than {ProjectLabourQueueEntry.MaximumLabourPreferenceLength} characters.");
				return false;
			}

			if (ss.IsFinished)
			{
				return true;
			}

			first = ss.PopSpeech();
		}

		if (first.EqualTo("once"))
		{
			return ss.IsFinished;
		}

		if (first.EqualTo("for"))
		{
			if (ss.IsFinished || !double.TryParse(ss.PopSpeech(), actor, out targetHours) || targetHours <= 0.0 || !ss.IsFinished)
			{
				actor.OutputHandler.Send("You must specify a positive number of hours after FOR.");
				return false;
			}

			mode = ProjectLabourQueueCompletionMode.Duration;
			return true;
		}

		if (!first.EqualTo("until") || ss.IsFinished)
		{
			actor.OutputHandler.Send("Queue modes are ONCE, FOR <hours>, UNTIL PHASE, or UNTIL COMPLETION.");
			return false;
		}

		var until = ss.PopSpeech();
		if (!ss.IsFinished || !until.EqualToAny("phase", "completion"))
		{
			actor.OutputHandler.Send("Queue modes are UNTIL PHASE or UNTIL COMPLETION.");
			return false;
		}

		mode = until.EqualTo("phase")
			? ProjectLabourQueueCompletionMode.PhaseCompletion
			: ProjectLabourQueueCompletionMode.ProjectCompletion;
		return true;
	}

	private static void ProjectQueueMode(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out var position))
		{
			actor.OutputHandler.Send("Which queue position do you want to change?");
			return;
		}

		if (!TryParseQueueOptions(actor, ss, false, out _, out var mode, out var targetHours) ||
			!actor.SetProjectLabourQueueMode(position, mode, targetHours))
		{
			actor.OutputHandler.Send("There is no such queue entry, or the duration was invalid.");
			return;
		}

		actor.OutputHandler.Send($"You update the completion mode for queue entry #{position.ToString("N0", actor).ColourValue()}.");
	}

	private static void ProjectQueueLabour(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out var position) || ss.IsFinished)
		{
			actor.OutputHandler.Send("The syntax is PROJECT QUEUE LABOUR <index> <labour|automatic>.");
			return;
		}

		var labour = ss.SafeRemainingArgument;
		if (!ProjectLabourQueueEntry.IsValidLabourPreference(labour))
		{
			actor.OutputHandler.Send($"Labour preferences cannot be longer than {ProjectLabourQueueEntry.MaximumLabourPreferenceLength} characters.");
			return;
		}

		if (!actor.SetProjectLabourQueueLabour(position, labour.EqualTo("automatic") ? null : labour))
		{
			actor.OutputHandler.Send("There is no such queue entry.");
			return;
		}

		actor.OutputHandler.Send($"You update the labour preference for queue entry #{position.ToString("N0", actor).ColourValue()}.");
	}

	private static void ProjectQueueMove(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out var position) || ss.IsFinished ||
			!int.TryParse(ss.PopSpeech(), out var newPosition) || !actor.MoveProjectQueueEntry(position, newPosition))
		{
			actor.OutputHandler.Send("The syntax is PROJECT QUEUE MOVE <index> <new-index>, using existing positions.");
			return;
		}

		actor.OutputHandler.Send("You reorder your queued project labour assignments.");
	}

	private static void ProjectQueueLoop(ICharacter actor)
	{
		if (!actor.SetProjectLabourQueueLooping(!actor.ProjectLabourQueueLooping))
		{
			actor.OutputHandler.Send("Every entry must use FOR or UNTIL before you can enable looping.");
			return;
		}

		actor.OutputHandler.Send($"Your project queue will {(actor.ProjectLabourQueueLooping ? "now" : "no longer")} loop.");
	}

    private static void ProjectStart(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which project from the catalogue do you want to start?");
            return;
        }

        IProject project = actor.Gameworld.Projects.Where(x => x.AppearInProjectList(actor))
                           .GetFromItemListByKeyword(ss.PopSpeech(), actor);
        if (project == null)
        {
            actor.OutputHandler.Send(
                "You are not aware of any project you could potentially begin like that. See PROJECT CATALOGUE to see a list of all your possible options.");
            return;
        }

        if (!project.CanInitiateProject(actor))
        {
            actor.OutputHandler.Send(project.WhyCannotInitiateProject(actor));
            return;
        }

        project.InitiateProject(actor);
    }

    #endregion

    #region Butchering

    private static bool ButcheryEmotesNeedMissingTool(IRaceButcheryProfile profile,
        IEnumerable<(string Emote, double Delay)> emotes)
    {
        return profile.RequiredToolTag is null &&
               emotes.Any(x => x.Emote.Contains("$2", StringComparison.Ordinal));
    }

    private static IGameItem ButcheryToolFromPlanResults(IEnumerable<InventoryPlanActionResult> results)
    {
        return results.FirstOrDefault(x => x.ActionState == DesiredItemState.Held)?.PrimaryTarget;
    }

    [PlayerCommand("Butcher", "butcher")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoCombatCommand]
    [NoHideCommand]
    [NoMovementCommand]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("butcher", @"The #3butcher#0 command begins breaking down an organic corpse or body part into its configured products. Some creatures have product subcategories, which you can name to process only that portion. The required tools and the available products depend on the target's butchery profile.

The syntax is:

	#3butcher <corpse|body part> [<subcategory>]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Butcher(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualToAny("?", "help"))
        {
            actor.Send(
                $"This command is used to break down organic corpses into their component parts.\nThe syntax is {"butcher <corpse|part> [<subcategory>]".ColourCommand()}.");
            return;
        }

        IGameItem target = actor.TargetLocalItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to butcher.");
            return;
        }

        IButcherable targetAsButcherable = target.GetItemType<IButcherable>();
        if (targetAsButcherable?.OriginalRace?.ButcheryProfile == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be butchered.");
            return;
        }

        if (targetAsButcherable.Decay >= DecayState.Decaying)
        {
            actor.Send($"{target.HowSeen(actor, true)} is too heavily decayed to be butchered.");
            return;
        }

        IRaceButcheryProfile profile = targetAsButcherable.OriginalRace.ButcheryProfile;
        if (profile.Verb != ButcheryVerb.Butcher)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be butchered, but rather salvaged.");
            return;
        }

        if (!profile.CanButcher(actor, target))
        {
            actor.Send(profile.WhyCannotButcher(actor, target));
            return;
        }

        string subcategory = ss.PopSpeech().NormaliseButcherySubcategory();
        if (!string.IsNullOrEmpty(subcategory))
        {
            if (!profile.Products.Where(x => !x.IsPelt && x.AppliesTo(targetAsButcherable) && x.Subcategory.EqualTo(subcategory)).Any(x => x.CanProduce(actor, target)))
            {
                actor.Send(
                    $"{target.HowSeen(actor, true)} does not contain any such subcategory of things for you to butcher.");
                return;
            }

            if (targetAsButcherable.ButcheredSubcategories.Any(x => x.EqualTo(subcategory)))
            {
                actor.Send(
                    $"Someone has already butchered {target.HowSeen(actor, true)} for its {subcategory.Colour(Telnet.Green)} parts.");
                return;
            }
        }

        if (!profile.HasBreakdown(subcategory))
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} does not have a complete {(string.IsNullOrEmpty(subcategory) ? "main" : subcategory.ColourName())} butchery breakdown configured.");
            return;
        }

        var breakdownEmotes = profile.BreakdownEmotes(subcategory).ToList();
        if (ButcheryEmotesNeedMissingTool(profile, breakdownEmotes))
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} cannot be butchered because this butchery profile has no required tool but its breakdown emotes refer to a tool.");
            return;
        }

        IInventoryPlan plan = profile.ToolTemplate.CreatePlan(actor);
        IEnumerable<InventoryPlanActionResult> results = plan.ExecuteWholePlan();
        actor.AddEffect(
            new Butchering(actor, targetAsButcherable, subcategory,
                ButcheryToolFromPlanResults(results)), TimeSpan.FromSeconds(10));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to butcher $0.", actor, target)));
        plan.FinalisePlanNoRestore();
    }

    [PlayerCommand("Salvage", "salvage")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoCombatCommand]
    [NoHideCommand]
    [NoMovementCommand]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("salvage", @"The #3salvage#0 command begins dismantling an explicitly salvageable ordinary item or a non-organic corpse/body part into its configured products. Ordinary items do not have subcategories. Corpse/bodypart profiles may have product subcategories. The required tools and results depend on the target's salvage configuration.

The syntax is:

	#3salvage <item> [<corpse/bodypart subcategory>]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Salvage(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualToAny("?", "help"))
        {
            actor.Send(
                $"This command is used to take apart explicitly salvageable ordinary items or non-organic corpses/bodyparts.\nThe syntax is {"salvage <item> [<corpse/bodypart subcategory>]".ColourCommand()}.");
            return;
        }

        IGameItem target = actor.TargetLocalItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to salvage.");
            return;
        }

        var targetAsSalvageable = target.GetItemType<ISalvageable>();
        if (targetAsSalvageable is not null)
        {
            SalvageOrdinaryItem(actor, target, targetAsSalvageable, ss);
            return;
        }

        IButcherable targetAsButcherable = target.GetItemType<IButcherable>();
        if (targetAsButcherable?.OriginalRace?.ButcheryProfile == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be salvaged.");
            return;
        }

        if (targetAsButcherable.Decay >= DecayState.Decaying)
        {
            actor.Send($"{target.HowSeen(actor, true)} is too heavily damaged by the passage of time to be salvaged.");
            return;
        }

        IRaceButcheryProfile profile = targetAsButcherable.OriginalRace.ButcheryProfile;
        if (profile.Verb != ButcheryVerb.Salvage)
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} is not something that can be salvaged, but rather must be butchered.");
            return;
        }

        if (!profile.CanButcher(actor, target))
        {
            actor.Send(profile.WhyCannotButcher(actor, target));
            return;
        }

        string subcategory = ss.PopSpeech().NormaliseButcherySubcategory();
        if (!string.IsNullOrEmpty(subcategory))
        {
            if (!profile.Products.Where(x => !x.IsPelt && x.AppliesTo(targetAsButcherable) && x.Subcategory.EqualTo(subcategory)).Any(x => x.CanProduce(actor, target)))
            {
                actor.Send(
                    $"{target.HowSeen(actor, true)} does not contain any such subcategory of things for you to salvage.");
                return;
            }

            if (targetAsButcherable.ButcheredSubcategories.Any(x => x.EqualTo(subcategory)))
            {
                actor.Send(
                    $"Someone has already salvaged {target.HowSeen(actor, true)} for its {subcategory.Colour(Telnet.Green)} parts.");
                return;
            }
        }

        if (!profile.HasBreakdown(subcategory))
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} does not have a complete {(string.IsNullOrEmpty(subcategory) ? "main" : subcategory.ColourName())} salvage breakdown configured.");
            return;
        }

        var breakdownEmotes = profile.BreakdownEmotes(subcategory).ToList();
        if (ButcheryEmotesNeedMissingTool(profile, breakdownEmotes))
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} cannot be salvaged because this butchery profile has no required tool but its breakdown emotes refer to a tool.");
            return;
        }

        IInventoryPlan plan = profile.ToolTemplate.CreatePlan(actor);
        IEnumerable<InventoryPlanActionResult> results = plan.ExecuteWholePlan();
        actor.AddEffect(
            new Butchering(actor, targetAsButcherable, subcategory,
                ButcheryToolFromPlanResults(results)), TimeSpan.FromSeconds(10));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to salvage $0.", actor, target)));
        plan.FinalisePlanNoRestore();
    }

    private static void SalvageOrdinaryItem(ICharacter actor, IGameItem target, ISalvageable salvageable,
        StringStack command)
    {
        if (!command.IsFinished)
        {
            actor.Send("Ordinary-item salvage does not support subcategories.");
            return;
        }

        if (target.EffectsOfType<ItemSalvaging.BeingSalvaged>().Any())
        {
            actor.Send($"Someone is already salvaging {target.HowSeen(actor)}.");
            return;
        }

        if (!salvageable.CanSalvage(out var reason))
        {
            actor.Send($"{target.HowSeen(actor, true)} cannot be salvaged because {reason}.");
            return;
        }

        var stages = salvageable.Stages.ToList();
        if (stages.Any(x => x.Emote.Contains("$2", StringComparison.Ordinal)) &&
            salvageable.RequiredToolTag is null)
        {
            actor.Send($"{target.HowSeen(actor, true)} cannot be salvaged because its stage emotes require a tool but no held tool is configured.");
            return;
        }

        var plan = salvageable.ToolTemplate.CreatePlan(actor);
        switch (plan.PlanIsFeasible())
        {
            case InventoryPlanFeasibility.NotFeasibleMissingItems:
                actor.Send("You do not have the required salvage tool.");
                return;
            case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
            case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                actor.Send("You do not have enough free hands to ready the required salvage tool.");
                return;
        }

        var results = plan.ExecuteWholePlan().ToList();
        var tool = ButcheryToolFromPlanResults(results);
        actor.AddEffect(new ItemSalvaging(actor, salvageable, tool), TimeSpan.FromSeconds(stages[0].Delay));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to salvage $0.", actor, target)));
        plan.FinalisePlanNoRestore();
    }

    [PlayerCommand("Skin", "skin")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoCombatCommand]
    [NoHideCommand]
    [NoMovementCommand]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("skin", @"The #3skin#0 command removes an intact pelt, fur or skin from a whole corpse. The corpse must be suitable, not too decayed, not already skinned, and you must have any required tools.

The syntax is:

	#3skin <corpse>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Skin(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualToAny("?", "help"))
        {
            actor.Send(
                $"This command is used to remove the pelt, fur or skin from a corpse.\nThe syntax is {"skin <corpse>".ColourCommand()}.");
            return;
        }

        IGameItem target = actor.TargetLocalItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to skin.");
            return;
        }

        IButcherable targetAsButcherable = target.GetItemType<IButcherable>();
        if (targetAsButcherable?.OriginalRace?.ButcheryProfile == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be skinned.");
            return;
        }

        if (!target.IsItemType<ICorpse>())
        {
            actor.Send($"Skinning can only be done on a whole corpse, not bodyparts.");
            return;
        }

        if (targetAsButcherable.Decay >= DecayState.Decaying)
        {
            actor.Send($"{target.HowSeen(actor, true)} is too heavily decayed to be skinned.");
            return;
        }

        IRaceButcheryProfile profile = targetAsButcherable.OriginalRace.ButcheryProfile;
        if (!profile.Products.Where(x => x.IsPelt && x.AppliesTo(targetAsButcherable)).Any(x => x.CanProduce(actor, target)))
        {
            actor.Send($"{target.HowSeen(actor, true)} does not have a pelt that you can remove intact.");
            return;
        }

        if (!profile.CanButcher(actor, target))
        {
            actor.Send(profile.WhyCannotButcher(actor, target));
            return;
        }

        if (target.GetItemType<ICorpse>().Skinned)
        {
            actor.Send($"{target.HowSeen(actor, true)} has already been skinned.");
            return;
        }

        var skinEmotes = profile.SkinEmotes.ToList();
        if (!skinEmotes.Any())
        {
            actor.Send($"{target.HowSeen(actor, true)} does not have a complete skinning process configured.");
            return;
        }

        if (ButcheryEmotesNeedMissingTool(profile, skinEmotes))
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} cannot be skinned because this butchery profile has no required tool but its skinning emotes refer to a tool.");
            return;
        }

        IInventoryPlan plan = profile.ToolTemplate.CreatePlan(actor);
        IEnumerable<InventoryPlanActionResult> results = plan.ExecuteWholePlan();
        IGameItem tool = ButcheryToolFromPlanResults(results);
        actor.AddEffect(new Skinning(actor, targetAsButcherable, tool), TimeSpan.FromSeconds(10));
        actor.OutputHandler.Handle(tool is null
            ? new EmoteOutput(new Emote("@ begin|begins to skin $0.", actor, target))
            : new EmoteOutput(new Emote("@ begin|begins to skin $0 with $1.", actor, target, tool)));
        plan.FinalisePlanNoRestore();
    }

    #endregion
}
