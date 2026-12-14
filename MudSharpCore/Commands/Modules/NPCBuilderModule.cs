using MudSharp.Accounts;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character.Name;
using MudSharp.Commands.Helpers;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework.Revision;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.Templates;

namespace MudSharp.Commands.Modules
{
    internal class NPCBuilderModule : BaseBuilderModule
    {
        private NPCBuilderModule()
        : base("NPCBuilder")
        {
            IsNecessary = true;
        }

        public static NPCBuilderModule Instance { get; } = new();

		public const string NPCSkillPackageHelp = @"NPC skill packages are reusable groups of skill distributions that can be copied into NPC templates or characters.

	#3npcskillpackage list [<keyword>]#0
	#3npcskillpackage new <name>#0
	#3npcskillpackage edit <id|name>#0
	#3npcskillpackage clone <id|name> <new name>#0
	#3npcskillpackage show [<id|name>]#0
	#3npcskillpackage set name <name>#0
	#3npcskillpackage set skill <skill> <chance%> <mean> <standard deviation> [<skewness>]#0
	#3npcskillpackage set skill <skill> 0%#0
	#3npcskillpackage close#0
	#3npcskillpackage delete <id|name>#0";

		[PlayerCommand("NPCSkillPackage", "npcskillpackage", "npcskillpack")]
		[HelpInfo("NPCSkillPackage", NPCSkillPackageHelp, AutoHelp.HelpArgOrNoArg)]
		[CommandPermission(PermissionLevel.Admin)]
		protected static void NPCSkillPackageBuilding(ICharacter actor, string input)
		{
			GenericBuildingCommand(actor, new StringStack(input.RemoveFirstWord()),
				EditableItemHelper.NPCSkillPackageHelper);
		}

        #region NPCs

        internal static bool TryResolveNpcLoadSpatialLocation(
            ICharacter character,
            out SpatialLocation location,
            out string error)
        {
            return CharacterInstanceService.TryGetSourceAwareSpawnLocation(character, out location, out error);
        }

        private static void NPCLoad(ICharacter character, StringStack command)
        {
            if (command.IsFinished)
            {
                character.OutputHandler.Send("Which NPC Template would you like to load?");
                return;
            }

            INPCTemplate template = character.Gameworld.NpcTemplates.GetByIdOrUniqueNameOrName(command.SafeRemainingArgument);
            if (template == null)
            {
                character.OutputHandler.Send("There is no such NPC Template to load.");
                return;
            }

            if (template.Status != RevisionStatus.Current)
            {
                character.OutputHandler.Send(
                    $"NPC Template #{template.Id.ToString("N0", character)}r{template.RevisionNumber.ToString("N0", character)} is in status {template.Status.DescribeColour()}, and so can't be loaded.");
                return;
            }

            if (!TryResolveNpcLoadSpatialLocation(character, out var spawnLocation, out var spatialError))
            {
                character.OutputHandler.Send($"You do not have a valid NPC load location: {spatialError}");
                return;
            }

            ICharacter newCharacter = template.CreateNewCharacter(spawnLocation);
            character.Gameworld.Add(newCharacter, true);
            var warnings = template.ApplyTemplateLoadAdditions(newCharacter, false).ToList();
            if (warnings.Any())
            {
                character.OutputHandler.Send(
                    $"NPC template load warnings:\n{warnings.Select(x => $"\t{x.ColourError()}").ListToLines()}");
            }

            template.OnLoadProg?.Execute(newCharacter);

            if (newCharacter.Location.IsSwimmingLayer(newCharacter.RoomLayer) && newCharacter.Race.CanSwim)
            {
                newCharacter.PositionState = PositionSwimming.Instance;
            }
            else if (newCharacter.RoomLayer.IsHigherThan(RoomLayer.GroundLevel) && newCharacter.CanFly().Truth)
            {
                newCharacter.PositionState = PositionFlying.Instance;
            }

            character.Location.Login(newCharacter);
            newCharacter.HandleEvent(EventType.NPCOnGameLoadFinished, newCharacter);
        }

        internal static void NPCClone(ICharacter actor, StringStack command)
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which NPC Template would you like to clone?");
                return;
            }

            var sourceText = command.SafeRemainingArgument;
            INPCTemplate template = actor.Gameworld.NpcTemplates.GetByIdOrName(sourceText);
            var requestedName = string.Empty;
            if (template is null)
            {
                template = actor.Gameworld.NpcTemplates.GetByIdOrName(command.PopSpeech());
                requestedName = command.SafeRemainingArgument;
            }

            if (template is null)
            {
                actor.OutputHandler.Send("There is no such NPC Template.");
                return;
            }

            if (!TryGetNpcCloneName(actor, template, requestedName, out var name))
            {
                return;
            }

            INPCTemplate newTemplate = template switch
            {
                SimpleNPCTemplate simple => simple.CloneWithName(actor, name),
                VariableNPCTemplate variable => variable.CloneWithName(actor, name),
                _ => null
            };
            if (newTemplate is null)
            {
                actor.OutputHandler.Send("That NPC template does not support a validated clone name.");
                return;
            }

            actor.Gameworld.Add(newTemplate);
            actor.RemoveAllEffects<BuilderEditingEffect<INPCTemplate>>();
            actor.AddEffect(new BuilderEditingEffect<INPCTemplate>(actor) { EditingItem = newTemplate });
            actor.OutputHandler.Send($"You clone {template.EditHeader().ColourName()} into {newTemplate.EditHeader().ColourName()}, which you are now editing.");
        }

        private static bool TryGetNpcCloneName(ICharacter actor, INPCTemplate template, string requestedName,
            out string name)
        {
            name = string.Empty;
            var helper = EditableRevisableItemHelper.NpcTemplateHelper;
            if (!string.IsNullOrWhiteSpace(requestedName))
            {
                var validation = helper.TryNormaliseNameForBulkRename(template, requestedName);
                if (!validation.IsValid || validation.Name is null)
                {
                    actor.Send((validation.Error ?? "That is not a valid NPC template name.").ColourError());
                    return false;
                }

                if (HasNpcCloneNameConflict(actor, validation.Name))
                {
                    actor.Send($"The name {validation.Name.ColourCommand()} is already used by an active NPC template.");
                    return false;
                }

                name = validation.Name;
                return true;
            }

            if (template is VariableNPCTemplate)
            {
                var rootName = $"{template.Name} copy";
                for (var suffix = 1; suffix <= 1000; suffix++)
                {
                    var candidate = suffix == 1 ? rootName : $"{rootName} {suffix}";
                    var validation = helper.TryNormaliseNameForBulkRename(template, candidate);
                    if (validation.IsValid && validation.Name is not null && !HasNpcCloneNameConflict(actor, validation.Name))
                    {
                        name = validation.Name;
                        return true;
                    }
                }

                actor.Send("Unable to generate a unique name for the cloned NPC template. Specify a new name explicitly.");
                return false;
            }

            if (template is not SimpleNPCTemplate simple)
            {
                actor.Send("That NPC template does not support a validated clone name.");
                return false;
            }

            var nameCulture = simple.SelectedEthnicity?.NameCultureForGender(simple.SelectedGender) ??
                              simple.SelectedCulture?.NameCultureForGender(simple.SelectedGender);
            var profiles = nameCulture?.RandomNameProfiles
                .Where(x => x.IsReady).Where(x => x.IsCompatibleGender(simple.SelectedGender))
                .ToList();
            if (profiles is null || profiles.Count == 0)
            {
                actor.Send("This NPC template has no compatible random name profile. Specify a new name explicitly.");
                return false;
            }

            for (var attempt = 0; attempt < 100; attempt++)
            {
                var candidate = profiles.GetRandomElement()?.GetRandomPersonalName(true)
                    ?.GetName(NameStyle.FullWithNickname);
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                var validation = helper.TryNormaliseNameForBulkRename(template, candidate);
                if (validation.IsValid && validation.Name is not null && !HasNpcCloneNameConflict(actor, validation.Name))
                {
                    name = validation.Name;
                    return true;
                }
            }

            actor.Send("Unable to generate a unique valid name for the cloned NPC template. Specify a new name explicitly.");
            return false;
        }

        private static bool HasNpcCloneNameConflict(ICharacter actor, string name)
        {
            return EditableRevisableItemHelper.NpcTemplateHelper.GetAllEditableItems(actor)
                .Where(x => x.Status is RevisionStatus.Current or RevisionStatus.PendingRevision or RevisionStatus.UnderDesign)
                .Any(x => string.Equals(x.Name, name, StringComparison.InvariantCultureIgnoreCase));
        }

        private static void NPCMake(ICharacter character, StringStack command)
        {
            if (command.IsFinished)
            {
                character.Send(
                    "You must either specify an ID number of a character to make into a template, or supply a target for someone who is there now.");
                return;
            }

            if (long.TryParse(command.PopSpeech(), out long value))
            {
                ICharacter target = character.Gameworld.TryGetCharacter(value, true);
                if (target == null)
                {
                    character.OutputHandler.Send("There is no character with that ID number.");
                    return;
                }

                if (command.IsFinished)
                {
                    character.OutputHandler.Send("What name do you want to give the template that you create?");
                    return;
                }

                SimpleNPCTemplate template = new(character.Gameworld, character.Account,
                    target.GetCharacterTemplate(), command.PopSpeech());
                character.Gameworld.Add(template);
                character.RemoveAllEffects<BuilderEditingEffect<INPCTemplate>>();
                character.AddEffect(new BuilderEditingEffect<INPCTemplate>(character) { EditingItem = template });
                character.OutputHandler.Send(
                    $"You create a new NPC Template called {template.Name.Colour(Telnet.Cyan)} (#{template.Id}) from character {target.PersonalName.GetName(NameStyle.FullWithNickname).Colour(Telnet.Green)}.");
                return;
            }

            ICharacter tch = character.TargetActorOrCorpse(command.Last);
            if (tch == null)
            {
                character.OutputHandler.Send("You don't see any such character.");
                return;
            }

            if (command.IsFinished)
            {
                character.OutputHandler.Send("What name do you want to give the template that you create?");
                return;
            }

            SimpleNPCTemplate ctemplate = new(character.Gameworld, character.Account, tch.GetCharacterTemplate(),
                command.PopSpeech());
            character.Gameworld.Add(ctemplate);
            character.RemoveAllEffects<BuilderEditingEffect<INPCTemplate>>();
            character.AddEffect(new BuilderEditingEffect<INPCTemplate>(character) { EditingItem = ctemplate });
            character.OutputHandler.Send(
                $"You create a new NPC Template called {ctemplate.Name.Colour(Telnet.Cyan)} (#{ctemplate.Id}) from character {tch.PersonalName.GetName(NameStyle.FullWithNickname).Colour(Telnet.Green)}.");
        }

        public const string NPCHelp =
            @"The NPC command is used to create, edit and load NPC Templates. NPC stands for #6Non-Player Characters#0. The templates are used to generate characters in the world, which once created are as fully-featured as player characters.

The core syntax to use this command is as follows:

	#3npc edit new simple|variable#0 - creates a new NPC prototype
	#3npc edit <id|unique name>#0 - opens prototype for editing
	#3npc edit#0 - shows the currently open NPC. Equivalent to doing NPC SHOW <ID> on it.
	#3npc edit submit#0 - submits the open NPC for review
	#3npc edit close#0 - closes the open NPC
	#3npc edit delete#0 - deletes the open NPC prototype (only if not yet approved)
	#3npc edit obsolete#0 - marks the NPC as obsolete, and no longer loadable
	#3npc show <id|unique name>#0 - shows info about prototype
	#3npc review all|mine|<admin name>|<id>#0 - opens the specified NPC prototypes for review and approval
	#3npc clone <id|unique name> [<new name>]#0 - clones an existing prototype to a new one (also opens for editing)
	#3npc rename <match regex> <replacement text>#0 - bulk renames active NPC prototype names using case-sensitive .NET regex replacement syntax
		Quote regexes containing spaces. Replacement text may use numbered groups such as #6$1#0 or named groups such as #6${name}#0.
		The command previews every matched Current, Pending Revision and Under Design revision, validates the final name set, and changes nothing if any name conflicts or is invalid.
		Example: #3npc rename ""^old_(?<name>.+)$"" ""new_${name}""#0
	#3npc renameunique <match regex> <replacement text>#0 - bulk renames active NPC prototype unique lookup names
		Use this command for stable builder and script references. It preserves the existing unique-name validation rules.
		Example: #3npc renameunique ""^antiquity_(?<name>.+)$"" ""historic_${name}""#0
	#3npc set <parameters>#0 - makes a specific edit to an NPC. See NPC SET HELP for more info
	#3npc make <id>|<target>#0 - clones a PC into a simple NPC Template (also opens for editing)
	#3npc load <id|unique name>#0 - creates a new NPC character from the specified template at your exact current location
	#3npc instances <template>#0 - lists all NPCs that have the specified template
	#3npc list [<filters>]#0 - lists all NPC prototypes. See below for filters:

		#6all#0 - includes obsolete and non-current revisions
		#6mine#0 - only shows NPCs you personally created
		#6by <account>#0 - only shows NPCs the nominated account created
		#6reviewed <account>#0 - only shows NPCs the nominated account has approved
		#6+<keyword>#0 - only shows NPCs with that keyword in their name, unique name or builder comment
		#6-<keyword>#0 - only shows NPCs without that keyword in their name, unique name or builder comment
		#6comment:<text>#0 - only shows NPCs with that text in their builder comment
		#6&<ai>#0 - only shows NPCs with that AI attached";

        [PlayerCommand("NPC", "npc")]
        [CommandPermission(PermissionLevel.JuniorAdmin)]
        [HelpInfo("NPC", NPCHelp, AutoHelp.HelpArgOrNoArg)]
        protected static void NPC(ICharacter character, string command)
        {
            StringStack ss = new(command.RemoveFirstWord());
            switch (ss.PopSpeech().ToLowerInvariant())
            {
                case "capabilities":
                case "validate":
                case "diff":
                case "undo":
                    BaseBuilderModule.GenericRevisableBuildingCommand(character, ss.GetUndo(), EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "list":
                    GenericRevisableList(character, ss, EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "view":
                case "show":
                    GenericRevisableShow(character, ss, EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "edit":
                    GenericRevisableEdit(character, ss, EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "set":
                    GenericRevisableSet(character, ss, EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "review":
                    GenericReview(character, ss, EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "make":
                    NPCMake(character, ss);
                    break;
                case "load":
                    NPCLoad(character, ss);
                    break;
                case "clone":
                    NPCClone(character, ss);
                    break;
                case "instances":
                    NPCInstances(character, ss);
                    break;
                case "rename":
                    GenericRevisableRename(character, ss, EditableRevisableItemHelper.NpcTemplateHelper);
                    break;
                case "renameunique":
                    NPCRename(character, ss);
                    break;
                default:
                    character.OutputHandler.Send(NPCHelp.SubstituteANSIColour());
                    break;
            }
        }

        private static void NPCRename(ICharacter actor, StringStack command)
        {
            PrototypeUniqueNameBulkRenameCommand.Execute(
                actor,
                command,
                actor.Gameworld.NpcTemplates.Cast<IEditableUniqueName>(),
                "npc renameunique",
                "NPC prototype",
                "NPC prototype revisions",
                NPCTemplateLookupExtensions.NormaliseUniqueName,
                NPCTemplateLookupExtensions.IsValidUniqueName);
        }

        private static void NPCInstances(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which template do you want to show NPCs for?");
                return;
            }

            INPCTemplate template = actor.Gameworld.NpcTemplates.GetByIdOrName(ss.SafeRemainingArgument);
            if (template is null)
            {
                actor.OutputHandler.Send("There is no such NPC Template.");
                return;
            }

            List<INPC> npcs = actor.Gameworld.NPCs.OfType<INPC>().Where(x => x.Template.Id == template.Id).ToList();
            StringBuilder sb = new();
            sb.AppendLine($"List of NPCs from NPC Template #{template.Id.ToString("N0", actor)}:");
            sb.AppendLine();
            sb.AppendLine(StringUtilities.GetTextTable(
                from npc in npcs
                select new List<string>
                {
                    npc.Id.ToString("N0", actor),
                    npc.PersonalName.GetName(NameStyle.FullName),
                    npc.HowSeen(npc, flags: PerceiveIgnoreFlags.IgnoreObscured | PerceiveIgnoreFlags.IgnoreSelf | PerceiveIgnoreFlags.IgnoreCanSee),
                    npc.Location.GetFriendlyReference(actor),
                    $"{npc.Template.Id.ToString("N0", actor)}r{npc.Template.RevisionNumber.ToString("N0", actor)} ({npc.Name.ColourName()})"
                },
                new List<string>
                {
                    "Id",
                    "Name",
                    "SDesc",
                    "Location",
                    "Template"
                },
                actor,
                Telnet.Orange
            ));
            actor.OutputHandler.Send(sb.ToString());
        }

        #endregion

        #region Group AI

        protected const string GroupAITemplateHelpText =
            $@"The GroupAITemplate command (which can be abbreviated as GAIT) allows you to edit templates for group AIs, which are AIs that control an entire group of NPCs at once. Unlike some other kinds of building commands, these do not use revisions so any changes are immediate. 

You should also see the related #6group#0 command to create groups using these templates.

You can use the following options:

	#3gait list#0 - lists all group AI templates
	#3gait edit new#0 - creates a new group AI Template
	#3gait edit <id>#0 - opens a specified group AI for editing
	#3gait close#0 - closes the currently open template
	#3gait show#0 - shows the currently open group AI Template
	#3gait show <id>#0 - shows the specified group AI Template
	#3gait clone <which> <newname>#0 - clones an existing group AI Template
	#3gait set name <name>#0 - renames this template
	#3gait set avoid <prog>#0 - sets the avoid prog
	#3gait set threat <prog>#0 - sets the threat prog
	#3gait set avoid none#0 - clears the avoid prog
	#3gait set type <newtype>#0 - changes the type of this ai
	#3gait set type wildlife <gender> <kind> <tactic> <activity>#0 - creates a configurable wildlife herd, pack, family, pride, flock, school, pod, colony, swarm or managed group
	#3gait set kind|tactic|scope|preferred|shelter|range|wander|activity ...#0 - configures the currently selected wildlife group type
	#3gait set emote add <text>#0 - adds a new emote. $0 is emoter, $1 is target
	#3gait set emote remove <#>#0 - removes a particular emote
	#3gait set emote <#> text <new text>#0 - changes an emote
	#3gait set emote <#> age <age>|none#0 - sets or clears an age requirement for an emote
	#3gait set emote <#> role <role>|none#0 - sets of clears a role requirement
	#3gait set emote <#> target <role>|none#0 - sets or clears a target role required
	#3gait set emote <#> gender <gender>|none#0 - sets or clears a required gender
	#3gait set emote <#> minalert <alertness>#0 - sets minimum group alertness
	#3gait set emote <#> maxalert <alertness>#0 - sets maximum group alertness";

        [PlayerCommand("GroupAITemplate", "groupaitemplate", "gait")]
        [CommandPermission(PermissionLevel.SeniorAdmin)]
        [HelpInfo("GroupAITemplate", GroupAITemplateHelpText, AutoHelp.HelpArgOrNoArg)]
        protected static void GroupAITemplate(ICharacter actor, string command)
        {
            StringStack ss = new(command.RemoveFirstWord());
            switch (ss.PopSpeech().ToLowerInvariant())
            {
                case "list":
                    GroupAITemplateList(actor, ss);
                    return;
                case "edit":
                    GroupAITemplateEdit(actor, ss);
                    return;
                case "clone":
                    GroupAITemplateClone(actor, ss);
                    return;
                case "close":
                    GroupAITemplateClose(actor, ss);
                    return;
                case "set":
                    GroupAITemplateSet(actor, ss);
                    return;
                case "show":
                case "view":
                    GroupAITemplateView(actor, ss);
                    return;
                default:
                    actor.OutputHandler.Send(GroupAITemplateHelpText.SubstituteANSIColour());
                    return;
            }
        }

        private static void GroupAITemplateView(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                IGroupAITemplate editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IGroupAITemplate>>().FirstOrDefault()
                                   ?.EditingItem;
                if (editing == null)
                {
                    actor.OutputHandler.Send("Which Group AI Template do you want to view?");
                    return;
                }

                actor.OutputHandler.Send(editing.Show(actor), nopage: true);
                return;
            }

            IGroupAITemplate item = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAITemplates.Get(value)
                : actor.Gameworld.GroupAITemplates.GetByName(ss.Last);
            if (item == null)
            {
                actor.OutputHandler.Send("There is no such Group AI Template.");
                return;
            }

            actor.OutputHandler.Send(item.Show(actor), nopage: true);
        }

        private static void GroupAITemplateSet(ICharacter actor, StringStack ss)
        {
            IGroupAITemplate editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IGroupAITemplate>>().FirstOrDefault()
                               ?.EditingItem;
            if (editing == null)
            {
                actor.OutputHandler.Send(
                    "You must first open a Group AI Template with the EDIT command before you can do that.");
                return;
            }

            editing.BuildingCommand(actor, ss);
        }

        private static void GroupAITemplateClose(ICharacter actor, StringStack ss)
        {
            IGroupAITemplate editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IGroupAITemplate>>().FirstOrDefault()
                               ?.EditingItem;
            if (editing == null)
            {
                actor.OutputHandler.Send("You are not editing a Group AI Template.");
                return;
            }

            actor.RemoveAllEffects<BuilderEditingEffect<IGroupAITemplate>>();
            actor.OutputHandler.Send("You are no longer editing any Group AI Templates.");
        }

        private static void GroupAITemplateClone(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which Group AI Template do you want to clone?");
                return;
            }

            IGroupAITemplate original = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAITemplates.Get(value)
                : actor.Gameworld.GroupAITemplates.GetByName(ss.Last);
            if (original == null)
            {
                actor.OutputHandler.Send("There is no such Group AI Template to clone.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to your cloned template?");
                return;
            }

            string nameText = ss.PopSpeech().TitleCase();
            if (actor.Gameworld.GroupAITemplates.Any(x => x.Name.EqualTo(nameText)))
            {
                actor.OutputHandler.Send("There is already a Group AI Template with that name. Names must be unique.");
                return;
            }

            GroupAITemplate newItem = new((GroupAITemplate)original, nameText);
            actor.RemoveAllEffects<BuilderEditingEffect<IGroupAITemplate>>();
            actor.AddEffect(new BuilderEditingEffect<IGroupAITemplate>(actor) { EditingItem = newItem });
            actor.OutputHandler.Send(
                $"You clone Group AI Template {original.Name.Colour(Telnet.Cyan)} into a new template called {nameText.Colour(Telnet.Cyan)}, which you are now editing.");
        }

        private static void GroupAITemplateEdit(ICharacter actor, StringStack ss)
        {
            IGroupAITemplate editing = actor.CombinedEffectsOfType<BuilderEditingEffect<IGroupAITemplate>>().FirstOrDefault()
                               ?.EditingItem;
            if (ss.IsFinished)
            {
                if (editing != null)
                {
                    GroupAITemplateView(actor, ss);
                    return;
                }

                actor.OutputHandler.Send("Which Group AI Template do you want to open for editing?");
                return;
            }

            if (ss.PeekSpeech().EqualTo("new"))
            {
                ss.PopSpeech();
                GroupAITemplateNew(actor, ss);
                return;
            }

            IGroupAITemplate template = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAITemplates.Get(value)
                : actor.Gameworld.GroupAITemplates.GetByName(ss.Last);
            if (template == null)
            {
                actor.OutputHandler.Send("There is no such Group AI Template.");
                return;
            }

            actor.RemoveAllEffects<BuilderEditingEffect<IGroupAITemplate>>();
            actor.AddEffect(new BuilderEditingEffect<IGroupAITemplate>(actor) { EditingItem = template });
            actor.OutputHandler.Send($"You open Group AI Template {template.Name.Colour(Telnet.Cyan)} for editing.");
        }

        private static void GroupAITemplateNew(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to your new Group AI Template?");
                return;
            }

            string nameText = ss.PopSpeech().TitleCase();
            if (actor.Gameworld.GroupAITemplates.Any(x => x.Name.EqualTo(nameText)))
            {
                actor.OutputHandler.Send("There is already a Group AI Template with that name. Names must be unique.");
                return;
            }

            GroupAITemplate template = new(actor.Gameworld, nameText);
            actor.RemoveAllEffects<BuilderEditingEffect<IGroupAITemplate>>();
            actor.AddEffect(new BuilderEditingEffect<IGroupAITemplate>(actor) { EditingItem = template });
            actor.OutputHandler.Send(
                $"You create a new Group AI Template called {nameText.Colour(Telnet.Cyan)}, which you are now editing.");
        }

        private static void GroupAITemplateList(ICharacter actor, StringStack ss)
        {
            actor.OutputHandler.Send(
                StringUtilities.GetTextTable(
                    from template in actor.Gameworld.GroupAITemplates
                    select new[]
                    {
                    template.Id.ToString("N0", actor),
                    template.Name,
                    template.GroupAIType.Name,
                    actor.Gameworld.GroupAIs.Count(x => x.Template == template).ToString("N0", actor),
                    template.GroupEmotes.Count().ToString("N0", actor)
                    },
                    new[] { "Id", "Name", "Type", "Active Groups", "Emote Count" },
                    actor.LineFormatLength,
                    colour: Telnet.Green,
                    unicodeTable: actor.Account.UseUnicode
                )
            );
        }

        #endregion

        #region Groups

        [PlayerCommand("Groups", "groups")]
        [CommandPermission(PermissionLevel.JuniorAdmin)]
        [HelpInfo("Groups", @"The #6Groups#0 command is used to view all of the AI groups that are currently in game. 

See the #6group#0 command for editing these groups, and #6gait#0 for editing the templates.

The syntax is simply:

	#3groups [<filter template>]#0 - show all of the groups (or those belonging to a template)", AutoHelp.HelpArg)]
        protected static void Groups(ICharacter actor, string input)
        {
            StringStack ss = new(input.RemoveFirstWord());
            List<IGroupAI> groups;
            if (ss.IsFinished)
            {
                groups = actor.Gameworld.GroupAIs.ToList();
                actor.OutputHandler.Send($"All Group AIs:");
            }
            else
            {
                IGroupAITemplate template = long.TryParse(ss.PopSpeech(), out long value)
                    ? actor.Gameworld.GroupAITemplates.Get(value)
                    : actor.Gameworld.GroupAITemplates.GetByName(ss.Last);
                if (template == null)
                {
                    actor.OutputHandler.Send("There is no such Group AI Template for you to filter groups by.");
                    return;
                }

                groups = actor.Gameworld.GroupAIs.Where(x => x.Template == template).ToList();
                actor.OutputHandler.Send($"Groups for the {template.Name.Colour(Telnet.Cyan)} Group AI Template:");
            }

            actor.OutputHandler.Send(
                StringUtilities.GetTextTable(
                    from item in groups
                    select new[]
                    {
                    item.Id.ToString("N0", actor),
                    item.Name.TitleCase(),
                    item.GroupMembers.Count().ToString("N0", actor),
                    item.CurrentAction.DescribeEnum(),
                    item.Alertness.DescribeEnum(),
                    item.GroupRoles.Values.Distinct().Select(x =>
                            $"{item.GroupRoles.Count(y => y.Value == x).ToString("N0", actor)}{x.DescribeEnum()[0]}")
                        .ListToString(),
                    item.GroupRoles.FirstOrDefault(x => x.Value == GroupRole.Leader).Key?.Location?.Id
                        .ToString("N0", actor) ?? "N/A",
                    item.Template.Name
                    },
                    new[] { "Id", "Name", "Members", "Priority", "Alertness", "Breakdown", "Leader Location", "Template" },
                    actor.LineFormatLength,
                    colour: Telnet.Green,
                    truncatableColumnIndex: 5,
                    unicodeTable: actor.Account.UseUnicode
                )
            );
        }

        private const string GroupCommandHelp =
            $@"This command is used to create and manage AI groups, which are special types of AI that control entire groups of NPCs at once. 

These groups use templates which are managed with the #6gait#0 command. See that command for editing the templates. Also see the #6groups#0 command for a list of groups in the game.

You can use the following sub-commands:

	#3group new <template> <name>#0 - creates a new group AI from the specified template
	#3group delete <which>#0 - deletes a group AI
	#3group show <which>#0 - shows a group AI's current status
	#3group addmember <which> <who>#0 - adds the specified NPC to the specified group AI (an NPC may belong to one live group)
	#3group removemember <which> <who>#0 - removes the specified NPC from the specified group AI
	#3group setaction <which> <action>#0 - overrides the current action priority of a group
	#3group setalertness <which> <alertness>#0 - overrides the alertness level of a group";

        [PlayerCommand("Group", "group")]
        [CommandPermission(PermissionLevel.JuniorAdmin)]
        [HelpInfo("Group", GroupCommandHelp, AutoHelp.HelpArgOrNoArg)]
        protected static void Group(ICharacter actor, string input)
        {
            StringStack ss = new(input.RemoveFirstWord());
            switch (ss.PopSpeech().ToLowerInvariant())
            {
                case "new":
                    GroupNew(actor, ss);
                    return;
                case "delete":
                    GroupDelete(actor, ss);
                    return;
                case "show":
                    GroupShow(actor, ss);
                    return;
                case "addmember":
                    GroupAddMember(actor, ss);
                    return;
                case "removemember":
                    GroupRemoveMember(actor, ss);
                    return;
                case "setaction":
                    GroupSetAction(actor, ss);
                    return;
                case "setalertness":
                    GroupSetAlertness(actor, ss);
                    return;
                default:
                    actor.OutputHandler.Send(GroupCommandHelp.SubstituteANSIColour());
                    return;
            }
        }

        private static void GroupSetAlertness(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("You must specify the ID or name of a Group AI.");
                return;
            }

            IGroupAI group = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAIs.Get(value)
                : actor.Gameworld.GroupAIs.GetByName(ss.Last);

            if (group == null)
            {
                actor.OutputHandler.Send("There is no such Group AI.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"What alertness level do you want to set for this group? The valid options are: {Enum.GetValues(typeof(GroupAlertness)).OfType<GroupAlertness>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}.");
                return;
            }

            if (!ss.PopSpeech().TryParseEnum<GroupAlertness>(out GroupAlertness alertness))
            {
                actor.OutputHandler.Send(
                    $"That is not a valid alertness level. The valid options are: {Enum.GetValues(typeof(GroupAlertness)).OfType<GroupAlertness>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}.");
                return;
            }

            group.Alertness = alertness;
            actor.OutputHandler.Send(
                $"You set the alertness level for group #{group.Id.ToString("N0", actor)} ({group.Name}) to {alertness.DescribeEnum().ColourValue()}.");
        }

        private static void GroupSetAction(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("You must specify the ID or name of a Group AI.");
                return;
            }

            IGroupAI group = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAIs.Get(value)
                : actor.Gameworld.GroupAIs.GetByName(ss.Last);

            if (group == null)
            {
                actor.OutputHandler.Send("There is no such Group AI.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"What current action do you want to set for this group? The valid options are: {Enum.GetValues(typeof(GroupAction)).OfType<GroupAction>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}.");
                return;
            }

            if (!ss.PopSpeech().TryParseEnum<GroupAction>(out GroupAction action))
            {
                actor.OutputHandler.Send(
                    $"That is not a valid action. The valid options are: {Enum.GetValues(typeof(GroupAction)).OfType<GroupAction>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}.");
                return;
            }

            group.CurrentAction = action;
            actor.OutputHandler.Send(
                $"You set the current action for group #{group.Id.ToString("N0", actor)} ({group.Name}) to {action.DescribeEnum().ColourValue()}.");
        }

        private static void GroupRemoveMember(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("You must specify the ID or name of a Group AI.");
                return;
            }

            IGroupAI group = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAIs.Get(value)
                : actor.Gameworld.GroupAIs.GetByName(ss.Last);

            if (group == null)
            {
                actor.OutputHandler.Send("There is no such Group AI.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which NPC did you want to remove from the group?");
                return;
            }

            ICharacter target = null;
            if (long.TryParse(ss.PopSpeech(), out value))
            {
                target = group.GroupMembers.FirstOrDefault(x => x.Id == value);
            }
            else
            {
                target = actor.TargetActor(ss.Last) as INPC;
            }

            if (target == null)
            {
                actor.OutputHandler.Send("There isn't any NPC with that ID or an NPC with that keyword locally.");
                return;
            }

            group.RemoveFromGroup(target);
            actor.OutputHandler.Send(
                $"You remove {target.HowSeen(actor)} from the Group AI {group.Name.Colour(Telnet.Cyan)}.");
        }

        private static void GroupAddMember(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("You must specify the ID or name of a Group AI.");
                return;
            }

            IGroupAI group = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAIs.Get(value)
                : actor.Gameworld.GroupAIs.GetByName(ss.Last);

            if (group == null)
            {
                actor.OutputHandler.Send("There is no such Group AI.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which NPC did you want to add to the group?");
                return;
            }

            ICharacter target = null;
            if (long.TryParse(ss.PopSpeech(), out value))
            {
                target = actor.Gameworld.NPCs.Get(value);
            }
            else
            {
                target = actor.TargetActor(ss.Last) as INPC;
            }

            if (target == null)
            {
                actor.OutputHandler.Send("There isn't any NPC with that ID or an NPC with that keyword locally.");
                return;
            }

            if (MudSharp.NPC.AI.Groups.GroupAI.AdmissionError(group, (INPC)target) is { } reason)
            {
                actor.OutputHandler.Send(reason);
                return;
            }
            group.AddToGroup(target);
            actor.OutputHandler.Send($"You add {target.HowSeen(actor)} to the Group AI {group.Name.Colour(Telnet.Cyan)}.");
        }

        private static void GroupShow(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("You must specify the ID or name of a Group AI.");
                return;
            }

            IGroupAI group = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAIs.Get(value)
                : actor.Gameworld.GroupAIs.GetByName(ss.Last);

            if (group == null)
            {
                actor.OutputHandler.Send("There is no such Group AI.");
                return;
            }

            actor.OutputHandler.Send(group.Show(actor));
        }

        private static void GroupDelete(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("You must specify the ID or name of a Group AI.");
                return;
            }

            IGroupAI group = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAIs.Get(value)
                : actor.Gameworld.GroupAIs.GetByName(ss.Last);

            if (group == null)
            {
                actor.OutputHandler.Send("There is no such Group AI.");
                return;
            }

            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                AcceptAction = text =>
                {
                    actor.OutputHandler.Send($"You delete Group AI {group.Name.Colour(Telnet.Cyan)}.");
                    group.Delete();
                },
                RejectAction = text =>
                {
                    actor.OutputHandler.Send($"You decide not to delete Group AI {group.Name.Colour(Telnet.Cyan)}.");
                },
                ExpireAction = () =>
                {
                    actor.OutputHandler.Send($"You decide not to delete Group AI {group.Name.Colour(Telnet.Cyan)}.");
                },
                Keywords = new List<string> { "delete", "group", "ai" },
                DescriptionString = $"Deleting Group AI {group.Name}"
            }), TimeSpan.FromSeconds(120));
            actor.OutputHandler.Send(
                $"Are you sure you want to delete the Group AI {group.Name.Colour(Telnet.Cyan)}? This is an irreversible action.\n{Accept.StandardAcceptPhrasing}");
        }

        private static void GroupNew(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which Group AI Template did you want to base your new Group AI on?");
                return;
            }

            IGroupAITemplate template = long.TryParse(ss.PopSpeech(), out long value)
                ? actor.Gameworld.GroupAITemplates.Get(value)
                : actor.Gameworld.GroupAITemplates.GetByName(ss.Last);
            if (template == null)
            {
                actor.OutputHandler.Send("There is no such Group AI Template.");
                return;
            }

            (bool success, string error) = template.IsValidForCreatingGroups;
            if (!success)
            {
                actor.OutputHandler.Send(error);
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What name did you want to give to your new Group AI?");
                return;
            }

            string name = ss.PopSpeech().TitleCase();
            if (actor.Gameworld.GroupAIs.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send("There is already a Group AI with that name. Names must be unique.");
                return;
            }

            GroupAI group = new(template, name);
            actor.OutputHandler.Send(
                $"You create a new Group AI called {name.Colour(Telnet.Cyan)}, with ID #{group.Id.ToString("N0", actor)}.");
        }

        #endregion

        #region NPC Spawners

        public const string NPCSpawnerHelp =
            $@"The NPCSpawner command is used to view, create and edit NPC Spawners. NPC Spawners replenish zone populations or maintain the roster of one live Group AI.
	#3npcspawner preview [<id|name>]#0 - explains the selected group spawner’s next refill

The following options are available:

	#3npcspawner list [<id>|+key|-key]#0 - lists NPC Spawners, optionally filtered by ID or name
	#3npcspawner edit <id|name>#0 - opens the specified NPC Spawner for editing
	#3npcspawner edit new <name>#0 - creates a new NPC Spawner for editing
	#3npcspawner edit#0 - equivalent of doing SHOW on your currently editing NPC Spawner
	#3npcspawner clone <id|name> <new name>#0 - creates a carbon copy of a NPC Spawner for editing
	#3npcspawner show <id|name>#0 - shows a particular NPC Spawner.
	#3npcspawner set <subcommand>#0 - changes something about the NPC Spawner. See its help for more info.
	#3npcspawner close#0 - stops editing the selected spawner

NPC Spawners are live editable records. Successful settings take effect immediately and are saved normally; there is no submit/review lifecycle. Closing an editor does not undo changes.";

        [PlayerCommand("NPCSpawner", "npcspawner", "spawner")]
        [CommandPermission(PermissionLevel.Admin)]
        [HelpInfo("NPCSpawner", NPCSpawnerHelp, AutoHelp.HelpArgOrNoArg)]
        protected static void NPCSpawner(ICharacter actor, string command)
        {
            var args = new StringStack(command.RemoveFirstWord());
            if (args.PeekSpeech().EqualTo("preview"))
            {
                args.PopSpeech();
                var spawner = args.IsFinished
                    ? EditableItemHelper.NPCSpawnerHelper.GetEditableItemFunc(actor) as MudSharp.NPC.NPCSpawner
                    : actor.Gameworld.NPCSpawners.GetByIdOrName(args.SafeRemainingArgument) as MudSharp.NPC.NPCSpawner;
                actor.OutputHandler.Send(spawner?.SpawnStrategy == SpawnStrategy.Group
                    ? spawner.GroupReport(actor, true) : "Select a Group spawner to preview.");
                return;
            }
            GenericBuildingCommand(actor, args, EditableItemHelper.NPCSpawnerHelper);
        }

        #endregion

        #region AI

        public const string AIHelp = @"This command is used to work with and edit artificial intelligences.

The core syntax is as follows:

	#3ai list#0 - shows all AIs
	#3ai edit new <type> <name>#0 - creates a new AI
	#3ai clone <old> <new>#0 - clones an existing AI
	#3ai edit <which>#0 - begins editing a AI
	#3ai close#0 - closes an editing AI
	#3ai show <which>#0 - shows builder information about a resource
	#3ai show#0 - shows builder information about the currently edited resource
	#3ai edit#0 - an alias for AI show (with no args)
	#3ai set ...#0 - edits the properties of a AI. See #3AI set ?#0 for more info.
	#3ai add <ai> <npc>#0 - adds an AI routine to an NPC in the gameworld
	#3ai remove <ai> <npc>#0 - removes an AI routine from an NPC in the gameworld
	#3ai npclist <which>#0 - shows all NPCs who have the AI in question running
	#3ai types#0 - shows a list of AI types
	#3ai typehelp <type>#0 - shows type help for a specific AI type
	#3ai agent help [topic]#0 - syntax, examples, and permission requirements for AI-controlled NPC commands
	#3ai agent mood|messages|plan|trace|recall <npc>#0 - inspect a live NPC's thoughts, conversation and recent decisions
	#3ai agent policy|thinking|check|preview|usage|status|memory ...#0 - configure world policy or inspect AI-controlled NPCs (Admin; policy changes require Implementor authority)

The following options are available as filters with the #3list#0 subcommand:

	#6+<keyword>#0 - only show AIs with the keyword in the name
	#6-<keyword>#0 - only show AIs without the keyword in the name";

        [PlayerCommand("AI", "ai")]
        [CommandPermission(PermissionLevel.Admin)]
        [HelpInfo("ai", AIHelp, AutoHelp.HelpArgOrNoArg)]
        protected static void AI(ICharacter actor, string input)
        {
            StringStack ss = new(input.RemoveFirstWord());
            switch (ss.PopForSwitch())
            {
                case "add":
                case "attach":
                    AIAdd(actor, ss);
                    return;
                case "remove":
                case "rem":
                case "detatch":
                case "detach":
                    AIRemove(actor, ss);
                    return;
                case "npclist":
                case "instances":
                    AINPCList(actor, ss);
                    return;
                case "types":
                    AITypes(actor);
                    return;
                case "typehelp":
                    AITypeHelp(actor, ss);
                    return;
                case "agent":
                    AIControlledBuilderCommands.Handle(actor, ss);
                    return;
            }

            GenericBuildingCommand(actor, ss.GetUndo(), EditableItemHelper.AIHelper);
        }

        private static void AITypeHelp(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which AI Type are you trying to see the help file for?");
                return;
            }

            string type = ss.SafeRemainingArgument.ToLowerInvariant();
            (bool success, string text) = ArtificialIntelligenceBase.GetTypeHelp(type);
            if (!success)
            {
                actor.OutputHandler.Send("There is no AI type like that.");
                return;
            }

            StringBuilder sb = new();
            sb.AppendLine($"Type Help for Type \"{type}\"".GetLineWithTitle(actor, Telnet.Magenta, Telnet.BoldWhite));
            sb.AppendLine();
            sb.AppendLine(text.SubstituteANSIColour());
            actor.OutputHandler.Send(sb.ToString());
        }

        private static void AITypes(ICharacter actor)
        {
            StringBuilder sb = new();
            sb.AppendLine("There are the following AI Types:\n");
            foreach (string type in ArtificialIntelligenceBase.AITypes)
            {
                sb.AppendLine($"\t{type.ColourName()}");
            }

            actor.OutputHandler.Send(sb.ToString());
        }

        private static void AINPCList(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which AI do you want to show NPCs for?");
                return;
            }

            IArtificialIntelligence ai = actor.Gameworld.AIs.GetByIdOrName(ss.SafeRemainingArgument);
            if (ai is null)
            {
                actor.OutputHandler.Send("There is no such AI.");
                return;
            }

            List<IArtificialIntelligenceControlledCharacter> npcs = LoadedAiControlledCharacters(actor)
                .Where(x => x.AIs.Contains(ai))
                .ToList();
            StringBuilder sb = new();
            sb.AppendLine($"List of AI-controlled characters with the {ai.Name.ColourName()} AI attached:");
            sb.AppendLine();
            sb.AppendLine(StringUtilities.GetTextTable(
                from npc in npcs
                select new List<string>
                {
                    npc.Id.ToString("N0", actor),
                    npc.PersonalName.GetName(NameStyle.FullName),
                    npc.HowSeen(npc, flags: PerceiveIgnoreFlags.IgnoreObscured | PerceiveIgnoreFlags.IgnoreSelf | PerceiveIgnoreFlags.IgnoreCanSee),
                    npc.Location?.GetFriendlyReference(actor) ?? "Nowhere",
                    npc is INPC templateNpc
                        ? $"{templateNpc.Template.Id.ToString("N0", actor)}r{templateNpc.Template.RevisionNumber.ToString("N0", actor)} ({templateNpc.Name.ColourName()})"
                        : $"Instance #{npc.InstanceId.ToString("N0", actor)} ({npc.InstanceKind.DescribeEnum().ColourName()})"
                },
                new List<string>
                {
                    "Id",
                    "Name",
                    "SDesc",
                    "Location",
                    "Template"
                },
                actor,
                Telnet.Orange
            ));
            actor.OutputHandler.Send(sb.ToString());
        }

        private static IEnumerable<IArtificialIntelligenceControlledCharacter> LoadedAiControlledCharacters(ICharacter actor)
        {
            return actor.Gameworld.NPCs
                        .OfType<IArtificialIntelligenceControlledCharacter>()
                        .Concat(actor.Gameworld.Actors.SelectMany(x => x.Identity.Instances)
                                     .OfType<IArtificialIntelligenceControlledCharacter>())
                        .Concat(actor.Gameworld.Characters.SelectMany(x => x.Identity.Instances)
                                     .OfType<IArtificialIntelligenceControlledCharacter>())
                        .Distinct();
        }

        private static ICharacter ResolveLocalAiTarget(ICharacter actor, string text)
        {
            return actor.TargetActor(text) ??
                   actor.Location?.Characters
                        .OfType<ICharacter>()
                        .GetFromItemListByKeywordIncludingNames(text, actor);
        }

        private static void AIRemove(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which AI did you want to remove from an NPC?");
                return;
            }

            IArtificialIntelligence ai = actor.Gameworld.AIs.GetByIdOrName(ss.PopSpeech());
            if (ai is null)
            {
                actor.OutputHandler.Send("There is no such AI.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send($"Which local AI-controlled character do you want to remove the {ai.Name.ColourName()} from?");
                return;
            }

            ICharacter target = ResolveLocalAiTarget(actor, ss.SafeRemainingArgument);
            if (target is null)
            {
                actor.OutputHandler.Send("There is nobody like that here.");
                return;
            }

            if (target is not IArtificialIntelligenceControlledCharacter npc)
            {
                actor.OutputHandler.Send($"Unfortunately {target.HowSeen(actor)} is not an AI-controlled character, and cannot have AI routines.");
                return;
            }

            if (!npc.AIs.Contains(ai))
            {
                actor.OutputHandler.Send($"The NPC {target.HowSeen(actor)} does not have the {ai.Name.ColourName()} AI routine.");
                return;
            }

            npc.RemoveAI(ai);
            actor.OutputHandler.Send($"You remove the {ai.Name.ColourName()} AI from {target.HowSeen(actor)}.");
        }

        private static void AIAdd(ICharacter actor, StringStack ss)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which AI did you want to add to an NPC?");
                return;
            }

            IArtificialIntelligence ai = actor.Gameworld.AIs.GetByIdOrName(ss.PopSpeech());
            if (ai is null)
            {
                actor.OutputHandler.Send("There is no such AI.");
                return;
            }

            if (!ai.IsReadyToBeUsed)
            {
                actor.OutputHandler.Send(ai is AIControlledAI
                    ? $"Check {ai.Name.ColourName()} with {($"ai agent check {ai.Id}").ColourCommand()} before attaching it."
                    : "That AI has building issues and is not ready to be used.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send($"Which local AI-controlled character do you want to add the {ai.Name.ColourName()} to?");
                return;
            }

            ICharacter target = ResolveLocalAiTarget(actor, ss.SafeRemainingArgument);
            if (target is null)
            {
                actor.OutputHandler.Send("There is nobody like that here.");
                return;
            }

            if (target is not IArtificialIntelligenceControlledCharacter npc)
            {
                actor.OutputHandler.Send($"Unfortunately {target.HowSeen(actor)} is not an AI-controlled character, and cannot have AI routines.");
                return;
            }

            if (npc.AIs.Contains(ai))
            {
                actor.OutputHandler.Send($"The NPC {target.HowSeen(actor)} already has the {ai.Name.ColourName()} AI routine.");
                return;
            }

			if (MudSharp.NPC.AI.MonsterAI.AttachmentError(npc.AIs, ai) is { } conflict)
			{
				actor.OutputHandler.Send(conflict);
				return;
			}
			if (AIControlledAI.AttachmentError(npc.AIs, ai, target is INPC { GroupAI: not null }) is { } agentConflict)
			{
				actor.OutputHandler.Send($"Cannot add {ai.Name.ColourName()} to {target.HowSeen(actor)}. {agentConflict.ColourError()}");
				return;
			}
			if (ai is MudSharp.NPC.AI.MonsterAI && npc is INPC grouped &&
			    grouped.GroupAI?.GroupAIType is MudSharp.NPC.AI.Groups.GroupTypes.WildlifeGroupAIType)
			{
				actor.OutputHandler.Send("Remove this NPC from its Wildlife group before attaching Monster AI.");
				return;
			}
            npc.AddAI(ai);
            actor.OutputHandler.Send($"You add the {ai.Name.ColourName()} AI to {target.HowSeen(actor)}.");
        }
        #endregion
    }
}
