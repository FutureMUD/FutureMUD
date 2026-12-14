#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;

namespace MudSharp.Commands.Modules;

internal partial class PlayerOnlyModule
{
	private const string NpcPrivacyHelp = """
		Some NPCs use an external model to decide what to say or do. The game may send what they can perceive, including speech, names, objects, actions, earlier encounters and remembered facts. The game can save memories and plans across restarts.

		#3npcprivacy#0 shows the setting for your current body.
		#3npcprivacy on#0 pauses external NPC decisions in your room while this body is there.
		#3npcprivacy off#0 withdraws your request to pause. Another person's request still applies.

		This applies to AI Controlled NPCs. It does not undo an earlier submission, erase prior memories, stop native activities, or govern other services such as AI Storytellers. Speak to staff about stored information or a scene that needs a human to continue.
		""";

	[PlayerCommand("NpcPrivacy", "npcprivacy")]
	[HelpInfo("npcprivacy", NpcPrivacyHelp, AutoHelp.HelpArg)]
	[CustomModuleName("Game")]
	protected static void NpcPrivacy(ICharacter actor, string input)
	{
		var command = new StringStack(input.RemoveFirstWord());
		if (!actor.IsPlayerCharacter)
		{
			actor.OutputHandler.Send("Use this command on your player character.");
			return;
		}
		if (command.IsFinished)
		{
			actor.OutputHandler.Send(NpcPrivacyHelp.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength) +
				$"\n\nPrivacy on for this body: {actor.AffectedBy<NpcScenePrivacy>().ToColouredString()}");
			return;
		}
		var setting = command.PopForSwitch();
		if (!command.IsFinished || setting is not ("on" or "off"))
		{
			actor.OutputHandler.Send("Use npcprivacy on or npcprivacy off.");
			return;
		}
		NpcAgentRuntime.SetScenePrivacy(actor, setting == "on");
		actor.OutputHandler.Send(setting == "on"
			? "You have asked to pause external NPC decisions while you are in the room. Existing memories and earlier submissions are unchanged."
			: "You withdraw your request to pause external NPC decisions in your room.");
	}
}
