using MudSharp.Accounts;
using MudSharp.Commands.Helpers;

namespace MudSharp.Commands.Modules;

internal class AIStorytellerModule : BaseBuilderModule
{
    private AIStorytellerModule()
        : base("AIStoryteller")
    {
        IsNecessary = true;
    }

    public static AIStorytellerModule Instance { get; } = new();

    public const string AIStorytellerHelp = @"The #3AIStoryteller#0 command is used to create, edit and inspect AI storytellers.

You can use the following syntax:

	#3ais usage [<id|name>]#0 - shows since-startup usage for one or all storytellers
	#3ais list#0 - lists all AI storytellers
	#3ais edit <id|name>#0 - opens a storyteller for editing
	#3ais edit new <name>#0 - creates a new storyteller
	#3ais edit#0 - shows the currently edited storyteller
	#3ais close#0 - closes the currently edited storyteller
	#3ais show <id|name>#0 - shows a storyteller
	#3ais set ...#0 - applies one of the storyteller building commands";

    [PlayerCommand("AIStoryteller", "aistoryteller", "ais")]
    [CommandPermission(PermissionLevel.SeniorAdmin)]
    [HelpInfo("aistoryteller", AIStorytellerHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void AIStoryteller(ICharacter actor, string command)
    {
        var arguments = new StringStack(command.RemoveFirstWord());
        if (arguments.PeekSpeech().EqualTo("usage"))
        {
            arguments.PopSpeech();
            var query = arguments.SafeRemainingArgument;
            var targets = actor.Gameworld.AIStorytellers.Where(x => string.IsNullOrWhiteSpace(query) || x.Name.EqualTo(query) || x.Id.ToString() == query).ToList();
            actor.OutputHandler.Send(targets.Count == 0 ? "No matching storyteller." : string.Join("\n", targets.Select(x => x.ShowUsage(actor))));
            return;
        }
        GenericBuildingCommand(actor, arguments, EditableItemHelper.AIStorytellerHelper);
    }

    public const string AIStorytellerReferenceHelp =
        @"The #3AIStorytellerReference#0 command is used to create, edit and inspect storyteller reference documents.

You can use the following syntax:

	#3aisr list#0 - lists all reference documents
	#3aisr edit <id|name>#0 - opens a document for editing
	#3aisr edit new <name>#0 - creates a new document
	#3aisr edit#0 - shows the currently edited document
	#3aisr close#0 - closes the currently edited document
	#3aisr show <id|name>#0 - shows a document
	#3aisr set ...#0 - applies one of the document building commands
	#3aisr set npc allow|revoke <AI>#0 - grants or revokes a document for one AI-controlled NPC
	#3aisr set npc list#0 - lists NPC definitions that can read the document";

    [PlayerCommand("AIStorytellerReference", "aistorytellerreference", "aisr")]
    [CommandPermission(PermissionLevel.SeniorAdmin)]
    [HelpInfo("aistorytellerreference", AIStorytellerReferenceHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void AIStorytellerReference(ICharacter actor, string command)
    {
        GenericBuildingCommand(actor, new StringStack(command.RemoveFirstWord()),
            EditableItemHelper.AIStorytellerReferenceDocumentHelper);
    }
}
