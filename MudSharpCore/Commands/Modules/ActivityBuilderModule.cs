using MudSharp.Accounts;
using MudSharp.Commands.Helpers;
using MudSharp.Economy;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.Work.Butchering;

namespace MudSharp.Commands.Modules;

internal partial class ActivityBuilderModule : BaseBuilderModule
{
    private ActivityBuilderModule()
        : base("ActivityBuilder")
    {
        IsNecessary = true;
    }

    public static ActivityBuilderModule Instance { get; } = new();

    #region Butchering

    public const string ButcheringHelp = @"This command is used to view and edit race butchery profiles. 

These butchery profiles can be attached to races to show what happens when you use the #3skin#0, #3butcher#0 or #3salvage#0 commands on them. They control what items can be gained and how it all breaks down.

You must also separately make #6butchery products#0 with the #3butcheryproduct#0 command. See that command's helpfile for more information about how to use them.

You can use the following options with this command:

	#3butchery list [+key, -key]#0 - shows all the butchery profiles
	#3butchery show <which>#0 - shows a butchery profile
	#3butchery edit <which>#0 - opens a butchery profile for editing
	#3butchery edit new <name>#0 - creates a new butchery profile
	#3butchery edit#0 - an alias for #3butchery show#0 on an opened butchery profile
	#3butchery clone <which> <name>#0 - clones a butchery profile to a new one
	#3butchery shallowclone <which> <name>#0 - clones a butchery profile to a new one (excluding products)
	#3butchery close#0 - closes the currently edited butchery profile
	#3butchery set name <name>#0 - renames this profile
	#3butchery set verb butcher|salvage#0 - changes the verb used for interacting with these corpses
	#3butchery set tool <tag>|none#0 - sets or clears the tag of tools required to interact with this
	#3butchery set skindiff <difficulty>#0 - sets the difficulty of the skinning check
	#3butchery set can <prog>#0 - sets a prog to control whether someone can butcher this
	#3butchery set why <prog>#0 - sets a prog for a custom error message on can butcher failure
	#3butchery set product <which>#0 - toggles a #6butchery product#0 being included in this profile

For all of the below phase emote echoes, you can use #6$0#0 for the actor, #6$1#0 for the corpse, and #6$2#0 for the tool item.

#FSkin Phases#0

	#3butchery set skinemote add <seconds> <emotetext>#0 - adds a new skinning phase with specified length and emote
	#3butchery set skinemote remove <##>#0 - removes the specified skin phase
	#3butchery set skinemote swap <##1> <##2>#0 - swaps the order of two skin phases
	#3butchery set skinemote edit <##> <new text>#0 - changes the echo for a skin emote
	#3butchery set skinemote delay <##> <seconds>#0 - changes the delay for a skin emote phase

#FButcher Phases#0

	#3butchery set emote add <seconds> <emotetext>#0 - adds a new phase with specified length and emote
	#3butchery set emote remove <##>#0 - removes the specified phase
	#3butchery set emote swap <##1> <##2>#0 - swaps the order of two phases
	#3butchery set emote edit <##> <new text>#0 - changes the echo for an emote
	#3butchery set emote delay <##> <seconds>#0 - changes the delay for an emote phase

#FSub-Component Butcher Phases#0

	#3butchery set subemote <which> add <seconds> <emotetext>#0 - adds a new phase with specified length and emote
	#3butchery set subemote <which> remove <##>#0 - removes the specified phase
	#3butchery set subemote <which> swap <##1> <##2>#0 - swaps the order of two phases
	#3butchery set subemote <which> edit <##> <new text>#0 - changes the echo for an emote
	#3butchery set subemote <which> delay <##> <seconds>#0 - changes the delay for an emote phase";

    [PlayerCommand("Butchering", "butchering", "butchery")]
    [CommandPermission(PermissionLevel.Admin)]
    [HelpInfo("butchering", ButcheringHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void Butchering(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "list":
                ButcheringList(actor, ss);
                return;
            case "edit":
                ButcheringEdit(actor, ss);
                return;
            case "show":
                ButcheringShow(actor, ss);
                return;
            case "close":
                ButcheringClose(actor);
                return;
            case "set":
                ButcheringSet(actor, ss);
                return;
            case "clone":
                ButcheringClone(actor, ss, true);
                return;
            case "shallowclone":
                ButcheringClone(actor, ss, false);
                return;
            default:
                actor.OutputHandler.Send(ButcheringHelp.SubstituteANSIColour());
                return;
        }
    }

    protected static void ButcheringList(ICharacter actor, StringStack ss)
    {
        IEnumerable<IRaceButcheryProfile> items = actor.Gameworld.RaceButcheryProfiles;
        List<string> filters = new();
        while (!ss.IsFinished)
        {
            string filter = ss.PopSpeech();
            if (string.IsNullOrWhiteSpace(filter))
            {
                continue;
            }

            string text = filter.Length > 1 ? filter[1..] : string.Empty;
            switch (filter[0])
            {
                case '+':
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        actor.OutputHandler.Send($"The text {filter.ColourCommand()} is not a valid filter.");
                        return;
                    }

                    items = items.Where(x => x.Name.Contains(text, StringComparison.InvariantCultureIgnoreCase));
                    filters.Add($"including {text.ColourCommand()}");
                    continue;
                case '-':
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        actor.OutputHandler.Send($"The text {filter.ColourCommand()} is not a valid filter.");
                        return;
                    }

                    items = items.Where(x => !x.Name.Contains(text, StringComparison.InvariantCultureIgnoreCase));
                    filters.Add($"excluding {text.ColourCommand()}");
                    continue;
                default:
                    actor.OutputHandler.Send($"The text {filter.ColourCommand()} is not a valid filter.");
                    return;
            }
        }

        List<IRaceButcheryProfile> itemList = items.ToList();
        actor.OutputHandler.Send($"Butchery Profiles{(filters.Any() ? $" ({filters.ListToString()})" : "")}:\n" + StringUtilities.GetTextTable(
            from item in itemList
            select new List<string>
            {
                item.Id.ToString("N0", actor),
                item.Name,
                item.Verb.Describe(),
                item.DifficultySkin.DescribeColoured(),
                item.RequiredToolTag?.FullName.ColourName() ?? "",
                item.CanButcherProg?.MXPClickableFunctionName() ?? "",
                item.WhyCannotButcherProg?.MXPClickableFunctionName() ?? "",
                item.Products.Count().ToString("N0", actor)
            },
            new List<string>
            {
                "Id",
                "Name",
                "Verb",
                "Skin",
                "Tool Tag",
                "Can Prog",
                "Why Can't Prog",
                "# Products"
            },
            actor,
            Telnet.Red
        ));
    }

    private static void ButcheringClone(ICharacter actor, StringStack ss, bool copyproducts)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which butchery profile do you want to clone?");
            return;
        }

        IRaceButcheryProfile profile = long.TryParse(ss.PopSpeech(), out long value)
            ? actor.Gameworld.RaceButcheryProfiles.Get(value)
            : actor.Gameworld.RaceButcheryProfiles.GetByName(ss.Last);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such butchery profile.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to the newly cloned butchery profile?");
            return;
        }

        string name = ss.SafeRemainingArgument.ToLowerInvariant().TitleCase();
        if (actor.Gameworld.RaceButcheryProfiles.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send("There is already butchery profile with that name. Names must be unique.");
            return;
        }

        IRaceButcheryProfile newprofile = profile.Clone(name, copyproducts);
        actor.Gameworld.Add(newprofile);
        actor.RemoveAllEffects<BuilderEditingEffect<IRaceButcheryProfile>>();
        actor.AddEffect(new BuilderEditingEffect<IRaceButcheryProfile>(actor) { EditingItem = newprofile });
        actor.OutputHandler.Send(
            $"You clone butchery profile {profile.Name.ColourName()} as {name.ColourName()} (Id #{newprofile.Id.ToString("N0", actor)}), which you are now editing.");
    }

    private static void ButcheringEdit(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            BuilderEditingEffect<IRaceButcheryProfile> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IRaceButcheryProfile>>()
                               .FirstOrDefault();
            if (editing == null)
            {
                actor.OutputHandler.Send("Which butchery profile do you want to edit?");
                return;
            }

            actor.OutputHandler.Send(editing.EditingItem.Show(actor));
            return;
        }

        string cmd = ss.PopSpeech();
        if (cmd.EqualTo("new"))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to your new butchery profile?");
                return;
            }

            string name = ss.SafeRemainingArgument.ToLowerInvariant().TitleCase();
            if (actor.Gameworld.RaceButcheryProfiles.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send("There is already a butchery profile with that name. Names must be unique.");
                return;
            }

            RaceButcheryProfile newprofile = new(actor.Gameworld, name);
            actor.Gameworld.Add(newprofile);
            actor.RemoveAllEffects<BuilderEditingEffect<IRaceButcheryProfile>>();
            actor.AddEffect(new BuilderEditingEffect<IRaceButcheryProfile>(actor) { EditingItem = newprofile });
            actor.OutputHandler.Send(
                $"You create a new butchery profile called {name.ColourName()} (Id #{newprofile.Id.ToString("N0", actor)}), which you are now editing.");
            return;
        }

        IRaceButcheryProfile profile = long.TryParse(cmd, out long value)
            ? actor.Gameworld.RaceButcheryProfiles.Get(value)
            : actor.Gameworld.RaceButcheryProfiles.GetByName(cmd);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such butchery profile.");
            return;
        }

        actor.RemoveAllEffects<BuilderEditingEffect<IRaceButcheryProfile>>();
        actor.AddEffect(new BuilderEditingEffect<IRaceButcheryProfile>(actor) { EditingItem = profile });
        actor.OutputHandler.Send(
            $"You are now editing butchery profile #{profile.Id.ToString("N0", actor)} ({profile.Name.ColourName()}).");
    }

    private static void ButcheringShow(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            BuilderEditingEffect<IRaceButcheryProfile> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IRaceButcheryProfile>>()
                               .FirstOrDefault();
            if (editing == null)
            {
                actor.OutputHandler.Send("Which butchery profile do you want to show?");
                return;
            }

            actor.OutputHandler.Send(editing.EditingItem.Show(actor));
            return;
        }

        IRaceButcheryProfile profile = long.TryParse(ss.SafeRemainingArgument, out long value)
            ? actor.Gameworld.RaceButcheryProfiles.Get(value)
            : actor.Gameworld.RaceButcheryProfiles.GetByName(ss.SafeRemainingArgument);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such butchery profile.");
            return;
        }

        actor.OutputHandler.Send(profile.Show(actor));
    }

    private static void ButcheringSet(ICharacter actor, StringStack ss)
    {
        BuilderEditingEffect<IRaceButcheryProfile> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IRaceButcheryProfile>>()
                           .FirstOrDefault();
        if (editing == null)
        {
            actor.OutputHandler.Send("You are not editing any butchery profiles.");
            return;
        }

        editing.EditingItem.BuildingCommand(actor, ss);
    }

    private static void ButcheringClose(ICharacter actor)
    {
        BuilderEditingEffect<IRaceButcheryProfile> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IRaceButcheryProfile>>()
                           .FirstOrDefault();
        if (editing == null)
        {
            actor.OutputHandler.Send("You are not editing any butchery profiles.");
            return;
        }

        actor.RemoveEffect(editing);
        actor.OutputHandler.Send(
            $"You are no longer editing the {editing.EditingItem.Name.ColourName()} butchery profile.");
    }

    public const string ButcheringProductHelp = @"This command is used to view and edit butchering products, which are produced by race butchery profiles (see #6help butchering#0). 

Butchery products are essentially an item or group of items that is produced from butchering, skinning or salvaging when a nominated bodypart is present. They control what is loaded, how damaged bodyparts impact the final product, and the categories in which the product appears for subsystem breakdowns.

You can use the following options with this command:

	#3butcheringproduct list [+key, -key]#0 - shows all the butchering products
	#3butcheringproduct show <which>#0 - shows a butchering product
	#3butcheringproduct edit <which>#0 - opens a butchering product for editing
	#3butcheringproduct edit new <name> <body> <bodypart> <item prototype> [quantity]#0 - creates a new butchering product; quantity defaults to 1
	#3butcheringproduct edit#0 - an alias for #3butcheringproduct show#0 on an opened butchering product
	#3butcheringproduct clone <which> <name>#0 - clones a butchering products to a new one
	#3butcheringproduct close#0 - closes the currently edited butchering product
	#3butcheringproduct set name <name>#0 - renames this product
	#3butcheringproduct set category <category>#0 - changes the category of this product
	#3butcheringproduct set pelt#0 - toggles whether this is a pelt (i.e. from SKIN) or not (i.e. BUTCHER/SALVAGE)
	#3butcheringproduct set body <which> [<parts ...>]#0 - changes which body type this profile targets
	#3butcheringproduct set part <which>#0 - toggles requiring the corpse to have this bodypart
	#3butcheringproduct set prog <which>#0 - sets the prog that controls whether the item is produced
	#3butcheringproduct set item add <number> <proto> [<number> <damaged> <damage%>]#0 - adds a new item product
	#3butcheringproduct set item delete <id|##>#0 - deletes an item product
	#3butcheringproduct set item <id|##> quantity <number>#0 - changes the quantity of items produced
	#3butcheringproduct set item <id|##> proto <id>#0 - changes the proto produced
	#3butcheringproduct set item <id|##> threshold <%>#0 - changes the damage percentage for normal/damaged items
	#3butcheringproduct set item <id|##> damaged <quantity> <proto>#0 - changes the damaged proto
	#3butcheringproduct set item <id|##> nodamaged#0 - clears the damaged proto";

    [PlayerCommand("ButcheryProduct", "butcheringproduct", "butcheryproduct")]
    [CommandPermission(PermissionLevel.Admin)]
    [HelpInfo("butcheringproduct", ButcheringProductHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void ButcheryProduct(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopForSwitch())
        {
            case "list":
                ButcheryProductList(actor, ss);
                return;
            case "edit":
                ButcheryProductEdit(actor, ss);
                return;
            case "close":
                ButcheryProductClose(actor);
                return;
            case "clone":
                ButcheryProductClone(actor, ss);
                return;
            case "show":
            case "view":
                ButcheryProductShow(actor, ss);
                return;
            case "set":
                ButcheryProductSet(actor, ss);
                return;
            default:
                actor.OutputHandler.Send(ButcheringProductHelp.SubstituteANSIColour());
                return;
        }
    }

    protected static void ButcheryProductList(ICharacter actor, StringStack ss)
    {
        IEnumerable<IButcheryProduct> items = actor.Gameworld.ButcheryProducts;
        List<string> filters = new();
        while (!ss.IsFinished)
        {
            string filter = ss.PopSpeech();
            if (string.IsNullOrWhiteSpace(filter))
            {
                continue;
            }

            string text = filter.Length > 1 ? filter[1..] : string.Empty;
            switch (filter[0])
            {
                case '+':
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        actor.OutputHandler.Send($"The text {filter.ColourCommand()} is not a valid filter.");
                        return;
                    }

                    items = items.Where(x =>
                        x.Name.Contains(text, StringComparison.InvariantCultureIgnoreCase) ||
                        (x.Subcategory?.Contains(text, StringComparison.InvariantCultureIgnoreCase) ?? false));
                    filters.Add($"including {text.ColourCommand()}");
                    continue;
                case '-':
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        actor.OutputHandler.Send($"The text {filter.ColourCommand()} is not a valid filter.");
                        return;
                    }

                    items = items.Where(x =>
                        !x.Name.Contains(text, StringComparison.InvariantCultureIgnoreCase) &&
                        !(x.Subcategory?.Contains(text, StringComparison.InvariantCultureIgnoreCase) ?? false));
                    filters.Add($"excluding {text.ColourCommand()}");
                    continue;
                default:
                    actor.OutputHandler.Send($"The text {filter.ColourCommand()} is not a valid filter.");
                    return;
            }
        }

        List<IButcheryProduct> itemList = items.ToList();
        actor.OutputHandler.Send($"Butchery Products{(filters.Any() ? $" ({filters.ListToString()})" : "")}:\n" + StringUtilities.GetTextTable(
            from item in itemList
            select new List<string>
            {
                item.Id.ToString("N0", actor),
                item.Name ?? "",
                item.Subcategory ?? "",
                item.IsPelt.ToColouredString(),
                item.TargetBody?.Name ?? "",
                item.RequiredBodyparts.Select(x => x.Name).ListToCommaSeparatedValues(", "),
                item.CanProduceProg?.MXPClickableFunctionName() ?? "",
                item.ProductItems.Count().ToString("N0", actor)
            },
            new List<string>
            {
                "Id",
                "Name",
                "Category",
                "Pelt?",
                "Body",
                "Parts",
                "Prog",
                "# Items"
            },
            actor,
            Telnet.Red
        ));
    }

    private static void ButcheryProductClone(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which butchery product do you want to clone?");
            return;
        }

        IButcheryProduct profile = long.TryParse(ss.PopSpeech(), out long value)
            ? actor.Gameworld.ButcheryProducts.Get(value)
            : actor.Gameworld.ButcheryProducts.GetByName(ss.Last);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such butchery product.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to the newly cloned butchery product?");
            return;
        }

        string name = ss.SafeRemainingArgument.ToLowerInvariant().TitleCase();
        if (actor.Gameworld.ButcheryProducts.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send("There is already butchery product with that name. Names must be unique.");
            return;
        }

        IButcheryProduct newprofile = profile.Clone(name);
        actor.Gameworld.Add(newprofile);
        actor.RemoveAllEffects<BuilderEditingEffect<IButcheryProduct>>();
        actor.AddEffect(new BuilderEditingEffect<IButcheryProduct>(actor) { EditingItem = newprofile });
        actor.OutputHandler.Send(
            $"You clone butchery product {profile.Name.ColourName()} as {name.ColourName()} (Id #{newprofile.Id.ToString("N0", actor)}), which you are now editing.");
    }

    private static void ButcheryProductEdit(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            BuilderEditingEffect<IButcheryProduct> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IButcheryProduct>>()
                               .FirstOrDefault();
            if (editing == null)
            {
                actor.OutputHandler.Send("Which butchery product do you want to edit?");
                return;
            }

            actor.OutputHandler.Send(editing.EditingItem.Show(actor));
            return;
        }

        string cmd = ss.PopSpeech();
        if (cmd.EqualTo("new"))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to your new butchery product?");
                return;
            }

            string name = ss.PopSpeech().ToLowerInvariant().TitleCase();
            if (actor.Gameworld.ButcheryProducts.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send("There is already a butchery product with that name. Names must be unique.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which body type should this butchery product apply to?");
                return;
            }

            Body.IBodyPrototype body = actor.Gameworld.BodyPrototypes.GetByIdOrName(ss.PopSpeech());
            if (body is null)
            {
                actor.OutputHandler.Send("There is no such body prototype.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send(
                    "Which bodypart from that body must be present for this butchery product to apply?");
                return;
            }

            Body.IBodypart part = body.AllBodyparts.GetByIdOrName(ss.PopSpeech());
            if (part is null)
            {
                actor.OutputHandler.Send($"The {body.Name.ColourName()} body does not have any such bodypart.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What item should this butchery product produce?");
                return;
            }

            GameItems.IGameItemProto proto = actor.Gameworld.ItemProtos.GetByIdOrName(ss.PopSpeech());
            if (proto is null)
            {
                actor.OutputHandler.Send("There is no such item prototype.");
                return;
            }

            int quantity = 1;
            if (!ss.IsFinished)
            {
                if (!int.TryParse(ss.SafeRemainingArgument, out quantity) || quantity < 1)
                {
                    actor.OutputHandler.Send("You must enter a valid number 1 or greater for the quantity.");
                    return;
                }
            }

            ButcheryProduct newprofile = new(name, body, part, proto, quantity);
            actor.Gameworld.Add(newprofile);
            actor.RemoveAllEffects<BuilderEditingEffect<IButcheryProduct>>();
            actor.AddEffect(new BuilderEditingEffect<IButcheryProduct>(actor) { EditingItem = newprofile });
            actor.OutputHandler.Send(
                $"You create a new butchery product called {name.ColourName()} (Id #{newprofile.Id.ToString("N0", actor)}), which you are now editing.");
            return;
        }

        IButcheryProduct profile = long.TryParse(cmd, out long value)
            ? actor.Gameworld.ButcheryProducts.Get(value)
            : actor.Gameworld.ButcheryProducts.GetByName(cmd);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such butchery product.");
            return;
        }

        actor.RemoveAllEffects<BuilderEditingEffect<IButcheryProduct>>();
        actor.AddEffect(new BuilderEditingEffect<IButcheryProduct>(actor) { EditingItem = profile });
        actor.OutputHandler.Send(
            $"You are now editing butchery product #{profile.Id.ToString("N0", actor)} ({profile.Name.ColourName()}).");
    }

    private static void ButcheryProductShow(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            BuilderEditingEffect<IButcheryProduct> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IButcheryProduct>>()
                               .FirstOrDefault();
            if (editing == null)
            {
                actor.OutputHandler.Send("Which butchery product do you want to show?");
                return;
            }

            actor.OutputHandler.Send(editing.EditingItem.Show(actor));
            return;
        }

        IButcheryProduct profile = long.TryParse(ss.SafeRemainingArgument, out long value)
            ? actor.Gameworld.ButcheryProducts.Get(value)
            : actor.Gameworld.ButcheryProducts.GetByName(ss.SafeRemainingArgument);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such butchery product.");
            return;
        }

        actor.OutputHandler.Send(profile.Show(actor));
    }

    private static void ButcheryProductSet(ICharacter actor, StringStack ss)
    {
        BuilderEditingEffect<IButcheryProduct> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IButcheryProduct>>()
                           .FirstOrDefault();
        if (editing == null)
        {
            actor.OutputHandler.Send("You are not editing any butchery products.");
            return;
        }

        editing.EditingItem.BuildingCommand(actor, ss);
    }

    private static void ButcheryProductClose(ICharacter actor)
    {
        BuilderEditingEffect<IButcheryProduct> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IButcheryProduct>>()
                           .FirstOrDefault();
        if (editing == null)
        {
            actor.OutputHandler.Send("You are not editing any butchery products.");
            return;
        }

        actor.RemoveEffect(editing);
        actor.OutputHandler.Send(
            $"You are no longer editing the {editing.EditingItem.Name.ColourName()} butchery product.");
    }

    #endregion

    #region Economic Zones

    public const string EconomicZoneHelp =
        @"This command allows you to view, create and edit economic zones, which are the backbones of all economic activity on your MUD.

The syntax for this command is as follows:

	#3ez list#0 - lists all of the economic zones
	#3ez edit <which>#0 - begins editing an economic zone
	#3ez edit new <zone> <name>#0 - generates a new economic zone using a real zone as a reference location
	#3ez clone <old> <new name>#0 - clones an existing economic zone to a new one
	#3ez close#0 - stops editing an economic zone
	#3ez show <which>#0 - views information about an economic zone
	#3ez show#0 - views information about your currently editing economic zone
	#3ez set name <name>#0 - renames this economic zone
	#3ez set currency <currency> <multiplier>#0 - changes currency and converts outstanding zone balances
	#3ez set calendar <calendar>#0 - changes the calendar used in this zone
	#3ez set interval <recurrence>#0 - closes the current period and sets the recurrence, e.g. every month on day 1
	#3ez set time <time>#0 - sets the reference time for financial periods
	#3ez set zone <zone>#0 - takes the reference calendar, clock and local time from this physical zone
	#3ez set previous <amount>#0 - sets the number of previous financial periods to keep records for
	#3ez set permitloss#0 - toggles permitting taxable losses
	#3ez set clan <clan>#0 - assigns a new clan to custody of this economic zone
	#3ez set clan none#0 - clears clan control of this economic zone
	#3ez set salestax add <name> <type>#0 - adds a new sales tax
	#3ez set salestax remove <name>#0 - removes a sales tax
	#3ez set salestax <which> <...>#0 - edit properties of a particular tax
	#3ez set profittax add <name> <type>#0 - adds a new profit tax
	#3ez set profittax remove <name>#0 - removes a profit tax
	#3ez set profittax <which> <...>#0 - edit properties of a particular tax
	#3ez set hoteltax add <name> <type>#0 - adds a new hotel tax
	#3ez set hoteltax remove <name>#0 - removes a hotel tax
	#3ez set hoteltax <which> <...>#0 - edits a hotel tax
	#3ez set realty#0 - toggles your current location as a conveyancing/realty location
	#3ez set jobs#0 - toggles your current location as a job listing and finding location
	#3ez set forgive <shop> <amount>#0 - forgives a certain amount of owing tax for a shop (excess gives credits)
	#3ez set forgive <shop> all#0 - forgives all owing taxes for a shop
	#3ez set shops#0 - lists all shops in this economic zone
	#3ez set shop <which>#0 - shows tax information about a shop in the zone
	#3ez set taxinfo#0 - shows you information about tax revenues in this zone";

    [PlayerCommand("EconomicZone", "economiczone", "ez")]
    [CommandPermission(PermissionLevel.JuniorAdmin)]
    [HelpInfo("economiczone", EconomicZoneHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void EconomicZone(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "list":
                EconomicZoneList(actor, ss);
                return;
            case "edit":
                EconomicZoneEdit(actor, ss);
                return;
            case "close":
                EconomicZoneClose(actor, ss);
                return;
            case "show":
            case "view":
                EconomicZoneShow(actor, ss);
                return;
            case "set":
                EconomicZoneSet(actor, ss);
                return;
            case "clone":
                EconomicZoneClone(actor, ss);
                return;
            default:
                actor.OutputHandler.Send(EconomicZoneHelp.SubstituteANSIColour());
                return;
        }
    }

    private static void EconomicZoneClone(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which economic zone do you want to clone?");
            return;
        }

        IEconomicZone zone = long.TryParse(command.PopSpeech(), out long value)
            ? actor.Gameworld.EconomicZones.Get(value)
            : actor.Gameworld.EconomicZones.GetByName(command.Last);
        if (zone == null)
        {
            actor.OutputHandler.Send("There is no such economic zone.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to your newly cloned zone?");
            return;
        }

        string name = command.SafeRemainingArgument;
        if (actor.Gameworld.EconomicZones.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send("There is already an economic zone with that name. Names must be unique.");
            return;
        }

        IEconomicZone clone = zone.Clone(name);
        actor.Gameworld.Add(clone);
        actor.OutputHandler.Send(
            $"You clone the {zone.Name.ColourName()} economic zone into a new zone called {clone.Name.ColourName()}, which you are now editing.");
        actor.RemoveAllEffects<BuilderEditingEffect<IEconomicZone>>();
        actor.AddEffect(new BuilderEditingEffect<IEconomicZone>(actor) { EditingItem = clone });
    }

    private static void EconomicZoneClose(ICharacter actor, StringStack command)
    {
        BuilderEditingEffect<IEconomicZone> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IEconomicZone>>().FirstOrDefault();
        if (editing == null)
        {
            actor.OutputHandler.Send("You are not editing any economic zones.");
            return;
        }

        actor.RemoveEffect(editing);
        actor.OutputHandler.Send(
            $"You are no longer editing the {editing.EditingItem.Name.ColourName()} economic zone.");
    }

    private static void EconomicZoneShow(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            BuilderEditingEffect<IEconomicZone> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IEconomicZone>>().FirstOrDefault();
            if (editing != null)
            {
                actor.OutputHandler.Send(editing.EditingItem.Show(actor));
                return;
            }

            actor.OutputHandler.Send("Which economic zone do you want to show?");
            return;
        }

        IEconomicZone target = long.TryParse(command.SafeRemainingArgument, out long id)
            ? actor.Gameworld.EconomicZones.Get(id)
            : actor.Gameworld.EconomicZones.GetByName(command.SafeRemainingArgument);
        if (target == null)
        {
            actor.OutputHandler.Send("There is no such economic zone.");
            return;
        }

        actor.OutputHandler.Send(target.Show(actor));
    }

    private static void EconomicZoneSet(ICharacter actor, StringStack command)
    {
        BuilderEditingEffect<IEconomicZone> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IEconomicZone>>().FirstOrDefault();
        if (editing == null)
        {
            actor.OutputHandler.Send("You are not editing an economic zone.");
            return;
        }

        editing.EditingItem.BuildingCommand(actor, command);
    }

    private static void EconomicZoneEdit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            BuilderEditingEffect<IEconomicZone> editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IEconomicZone>>().FirstOrDefault();
            if (editing != null)
            {
                actor.OutputHandler.Send(editing.EditingItem.Show(actor));
                return;
            }

            actor.OutputHandler.Send("Which economic zone do you want to edit?");
            return;
        }

        if (command.PeekSpeech().EqualTo("new"))
        {
            command.PopSpeech();
            if (command.IsFinished)
            {
                actor.OutputHandler.Send(
                    "Which zone do you want to use as a reference zone for time for this economic zone?");
                return;
            }

            Construction.IZone zone = long.TryParse(command.PopSpeech(), out long value)
                ? actor.Gameworld.Zones.Get(value)
                : actor.Gameworld.Zones.GetByName(command.Last);
            if (zone == null)
            {
                actor.OutputHandler.Send("There is no such zone.");
                return;
            }

            if (command.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to the new economic zone?");
                return;
            }

            string name = command.SafeRemainingArgument.ToLowerInvariant().TitleCase();
            if (actor.Gameworld.EconomicZones.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send("There is already an economic zone with that name. Names must be unique.");
                return;
            }

            EconomicZone economicZone = new(actor.Gameworld, zone, name);
            actor.Gameworld.Add(economicZone);
            actor.RemoveAllEffects(x => x.IsEffectType<BuilderEditingEffect<IEconomicZone>>());
            actor.AddEffect(new BuilderEditingEffect<IEconomicZone>(actor) { EditingItem = economicZone });
            actor.OutputHandler.Send(
                $"You create a new economic zone called {name.ColourName()} based around the {zone.Name.ColourName()} zone.");
            return;
        }

        IEconomicZone target = long.TryParse(command.SafeRemainingArgument, out long id)
            ? actor.Gameworld.EconomicZones.Get(id)
            : actor.Gameworld.EconomicZones.GetByName(command.SafeRemainingArgument);
        if (target == null)
        {
            actor.OutputHandler.Send("There is no such economic zone to edit.");
            return;
        }

        actor.RemoveAllEffects(x => x.IsEffectType<BuilderEditingEffect<IEconomicZone>>());
        actor.AddEffect(new BuilderEditingEffect<IEconomicZone>(actor) { EditingItem = target });
        actor.OutputHandler.Send($"You are now editing the {target.Name.ColourName()} economic zone.");
    }

    private static void EconomicZoneList(ICharacter actor, StringStack command)
    {
        List<IEconomicZone> zones = actor.Gameworld.EconomicZones.ToList();
        actor.OutputHandler.Send("Economic Zones:\n" + StringUtilities.GetTextTable(
            from zone in zones
            select new List<string>
            {
                zone.Id.ToString("N0", actor),
                zone.Name,
                zone.Currency.Name,
                actor.Gameworld.Shops.Count(x => x.EconomicZone == zone).ToString("N0", actor)
            },
            new List<string>
            {
                "Id",
                "Name",
                "Currency",
                "# Shops"
            },
            actor.LineFormatLength,
            colour: Telnet.Green,
            unicodeTable: actor.Account.UseUnicode
        ));
    }

    #endregion

    #region Foragables

    private const string ForagableHelpText =
        @$"This command is used to view and edit foragables. Foragables are records of item or commodity results that can be loaded by the #3forage#0 command. Item outputs need an item prototype; commodity outputs need a material, optional tag, and weight expression. The foragable must be linked to a foragable profile before players can find it. A single foragable can be shared between multiple profiles.

The #3types#0 on a foragable must match the #3yield#0 names on the profile where you link it. For example, a foragable with type #6wood#0 can be found by #3forage wood#0 anywhere that profile has a #6wood#0 yield.

You can use the following options with this command:

	#3foragable list [+key, -key]#0 - shows all the foragables
	#3foragable show <which>#0 - shows a foragable
	#3foragable edit <which>#0 - opens a revision of a foragable
	#3foragable edit new#0 - creates a new foragable
	#3foragable edit#0 - an alias for foragable show on an opened foragable
	#3foragable edit close#0 - closes the currently edited foragable
	#3foragable edit submit#0 - submits the foragable for review
	#3foragable edit delete#0 - deletes a non-approved revision
	#3foragable edit obsolete#0 - marks a foragable as obsolete
	#3foragable review all|mine|<which>#0 - opens a foragable for review
	#3foragable review list#0 - shows all the foragables due to review
	#3foragable review history <which>#0 - shows the history of a foragable
	#3foragable rename <match regex> <replacement text>#0 - safely bulk renames active foragables after validating the complete final name set
		Quote arguments containing spaces; use #6(?i)#0 for case-insensitive matching. The complete draft is shown and nothing changes on a clash.
	#3foragable set name <name>#0 - renames this foragable
	#3foragable set proto <which>#0 - sets the proto for this foragable to load and clears commodity output
	#3foragable set commodity material <material> [tag <tag>|notag] weight <weight>#0 - switches this foragable to commodity output
	#3foragable set commodity clear#0 - clears commodity output
	#3foragable set material <which>#0 - sets the commodity material and clears item prototype output
	#3foragable set tag <which>#0 - sets the commodity tag
	#3foragable set tag none#0 - clears the commodity tag
	#3foragable set weight <weight>#0 - sets a fixed commodity weight
	#3foragable set weight variable <expression>#0 - sets a variable commodity weight expression with #6outcome#0 available
	#3foragable set chance <#>#0 - the relative weight of this option being found
	#3foragable set quantity <# or dice>#0 - a number or dice expression for the item quantity found
	#3foragable set difficulty <difficulty>#0 - the difficulty that the result is evaluated against for this output
	#3foragable set outcome <min> [<max>]#0 - accepts exactly one outcome, or an inclusive range
	#3foragable set types <type1> [<type2>] ... [<typen>]#0 - sets the yield types that this foragable appears against
	#3foragable set canforage <prog>#0 - sets a prog that controls whether this foragable can be found
	#3foragable set canforage clear#0 - clears the can-forage prog
	#3foragable set onforage <prog>#0 - sets a prog that will run when this item is foraged
	#3foragable set onforage clear#0 - clears the on-forage prog

{GenericReviewableSearchList}";

    [PlayerCommand("Foragable", "foragable")]
    [CommandPermission(PermissionLevel.Admin)]
    [HelpInfo("foragable", ForagableHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Foragable(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "review":
                GenericReview(actor, ss, EditableRevisableItemHelper.ForagableHelper);
                break;
            case "edit":
                GenericRevisableEdit(actor, ss, EditableRevisableItemHelper.ForagableHelper);
                break;
            case "set":
                GenericRevisableSet(actor, ss, EditableRevisableItemHelper.ForagableHelper);
                break;
            case "list":
                GenericRevisableList(actor, ss, EditableRevisableItemHelper.ForagableHelper);
                break;
            case "show":
                GenericRevisableShow(actor, ss, EditableRevisableItemHelper.ForagableHelper);
                break;
            case "rename":
                GenericRevisableRename(actor, ss, EditableRevisableItemHelper.ForagableHelper);
                break;
            default:
                actor.OutputHandler.Send(ForagableHelpText.SubstituteANSIColour());
                break;
        }
    }

    #endregion

    #region Foragable Profiles

    private const string ForagableProfileHelpText =
        @$"This command is used to view and edit foragable profiles. 

Foragable profiles control the yield pools and the item or commodity results available to players. A room override takes precedence over a zone profile, then the room's terrain default. Each room has its own stock.

The individual foraged outputs are built using the #Bforagable#0 command. These foragables can be shared between multiple foragable profiles. A profile yield without matching linked foragables can still support grazing/eating systems, but players will not gather items from it with #3forage#0 until you link matching foragables.

See #6terrain set forage <id|name>#0 to set a default foragable profile for a terrain type
See #6zone set <which> forage <id|name>#0 to set a foragable profile for a zone
See #6room set forage <id|name>#0 to set a foragable profile at a room level.

You can use the following options with this command:

	#3fp list [+key, -key]#0 - shows all the foragable profiles
	#3fp show <which>#0 - shows a foragable profile
	#3fp stock [<yield>]#0 - reports the effective room profile, stock, capacity and configured recovery
	#3fp preview <profile|here|editing> <yield> <outcome> [<trials>]#0 - reports weighted selection at an assumed outcome
	#3fp preview <profile|here|editing> <yield> character <target> [<trials>]#0 - simulates forage with the character's current skill, default 1,000 attempts. Use me, a room target or an active character ID.
	#3fp edit <which>#0 - opens a revision of a foragable profile
	#3fp edit new#0 - creates a new foragable profile
	#3fp edit#0 - an alias for fp show on an opened foragable profile
	#3fp edit close#0 - closes the currently edited foragable profile
	#3fp edit submit#0 - submits the foragable profile for review
	#3fp edit delete#0 - deletes a non-approved revision
	#3fp edit obsolete#0 - marks a foragable profile as obsolete
	#3fp review all|mine|<which>#0 - opens a foragable profile for review
	#3fp review list#0 - shows all the foragable profiles due to review
	#3fp review history <which>#0 - shows the history of a foragable profile
	#3fp rename <match regex> <replacement text>#0 - safely bulk renames active profiles after validating the complete final name set
		Quote arguments containing spaces; use #6(?i)#0 for case-insensitive matching. The complete draft is shown and nothing changes on a clash.
	#3fp set name <name>#0 - renames this foragable profile
	#3fp set yield <which> <max> <hourly regain>#0 - sets or updates a yield for this profile
	#3fp set yield <which> 0#0 - removes a yield from this profile
	#3fp set yield <which> clear#0 - removes a yield from this profile
	#3fp set foragable <which>#0 - toggles a foragable belonging to this profile

{GenericReviewableSearchList}";

    [PlayerCommand("ForagableProfile", "foragableprofile", "fp")]
    [CommandPermission(PermissionLevel.Admin)]
    [HelpInfo("foragableprofile", ForagableProfileHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void ForagableProfile(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "stock":
                ForageStock(actor, ss);
                break;
            case "preview":
                ForagePreview(actor, ss);
                break;
            case "review":
                GenericReview(actor, ss, EditableRevisableItemHelper.ForagableProfileHelper);
                break;
            case "edit":
                GenericRevisableEdit(actor, ss, EditableRevisableItemHelper.ForagableProfileHelper);
                break;
            case "set":
                GenericRevisableSet(actor, ss, EditableRevisableItemHelper.ForagableProfileHelper);
                break;
            case "list":
                GenericRevisableList(actor, ss, EditableRevisableItemHelper.ForagableProfileHelper);
                break;
            case "show":
                GenericRevisableShow(actor, ss, EditableRevisableItemHelper.ForagableProfileHelper);
                break;
            case "rename":
                GenericRevisableRename(actor, ss, EditableRevisableItemHelper.ForagableProfileHelper);
                break;
            case "load":
                Item_Load(actor, ss);
                break;
            default:
                actor.OutputHandler.Send(ForagableProfileHelpText.SubstituteANSIColour());
                break;
        }
    }

    public const string TrapTemplateHelpText = @"This command creates reusable templates for mechanical, magical, and natural traps. A template contains one or more triggers and payloads. A deployed trap pins the approved template revision that it was created from.

Use the following options:

	#3traptemplate list [+keyword, -keyword]#0 - lists trap templates
	#3traptemplate show <which>#0 - shows a template
	#3traptemplate edit <which>|new#0 - edits a revision or creates a template
	#3traptemplate edit submit|close|delete|obsolete#0 - manages the edited revision
	#3traptemplate review all|mine|<which>#0 - reviews a template
	#3traptemplate rename <match regex> <replacement text>#0 - safely bulk renames active templates after validating the complete final name set
		Quote arguments containing spaces; use #6(?i)#0 for case-insensitive matching. The complete draft is shown and nothing changes on a clash.
	#3traptemplate set name <name>#0 - renames this template
	#3traptemplate set domain mechanical|magical|natural#0 - selects its source domain
	#3traptemplate set trigger add <type>#0 - adds an OR trigger; use #3trigger remove <number>#0 or #3trigger <number> parameter <name> <value>#0 to configure it
	#3traptemplate set payload add <type>#0 - adds an ordered payload; use #3payload <number>#0 to see every valid setting, parameter, current value, and guidance
	#3traptemplate set component add <trigger|payload|both> <tag> [spent recovery %] [quality weight]#0 - adds a tagged physical requirement to a mechanical trap
	#3traptemplate set component remove <number>#0 - removes a physical requirement
	#3traptemplate set charges <number>#0 - sets uses before the trap is spent
	#3traptemplate set cooldown <timespan>#0 - sets reset time between successful triggers
	#3traptemplate set setuptime <timespan>#0 - sets non-admin mechanical laying time
	#3traptemplate set disarmtime <timespan>#0 - sets non-admin disarming time
	#3traptemplate set recoverytime <timespan>#0 - sets non-admin recovery time
	#3traptemplate set knowprog <prog|none>#0 - controls which characters know the template
	#3traptemplate set disarm impossible|safe|risky|dispellable#0 - sets disarm policy
	#3traptemplate set lifecycle indefinite|fixedexpiry <timespan>|unstable <timespan>#0 - sets lifecycle policy
	#3traptemplate set validate#0 - reports readiness errors

Use #3traptemplate set trigger <number>#0 or #3traptemplate set payload <number>#0 to see the supported settings and parameters with their current values. The same commands also show contextual help when an argument is invalid.";

    [PlayerCommand("TrapTemplate", "traptemplate", "trapt", "tt")]
    [CommandPermission(PermissionLevel.Admin)]
    [HelpInfo("traptemplate", TrapTemplateHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void TrapTemplate(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopForSwitch())
        {
            case "review":
                GenericReview(actor, ss, EditableRevisableItemHelper.TrapTemplateHelper);
                break;
            case "edit":
                GenericRevisableEdit(actor, ss, EditableRevisableItemHelper.TrapTemplateHelper);
                break;
            case "set":
                GenericRevisableSet(actor, ss, EditableRevisableItemHelper.TrapTemplateHelper);
                break;
            case "list":
                GenericRevisableList(actor, ss, EditableRevisableItemHelper.TrapTemplateHelper);
                break;
            case "show":
                GenericRevisableShow(actor, ss, EditableRevisableItemHelper.TrapTemplateHelper);
                break;
            case "rename":
                GenericRevisableRename(actor, ss, EditableRevisableItemHelper.TrapTemplateHelper);
                break;
            default:
                actor.OutputHandler.Send(TrapTemplateHelpText.SubstituteANSIColour());
                break;
        }
    }

    #endregion
}
