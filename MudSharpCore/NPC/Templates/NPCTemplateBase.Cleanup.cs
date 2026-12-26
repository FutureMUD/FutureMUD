#nullable enable

using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;

namespace MudSharp.NPC.Templates;

public abstract partial class NPCTemplateBase
{
	public NpcCleanupPolicy CleanupPolicy { get; protected set; }

	internal static NpcCleanupPolicy DefaultCleanupPolicy(string type) => type switch
	{
		"Simple" => NpcCleanupPolicy.Archive,
		"Variable" => NpcCleanupPolicy.Delete,
		_ => NpcCleanupPolicy.Keep
	};

	internal static NpcCleanupPolicy ReadCleanupPolicy(string type, XElement definition)
	{
		if (definition.Name != "Definition" || type is not ("Simple" or "Variable")) return NpcCleanupPolicy.Keep;
		var settings = definition.Elements()
			.Where(x => x.Name.LocalName.Equals("DeadNpcCleanup", StringComparison.OrdinalIgnoreCase))
			.Take(2).ToArray();
		if (settings.Length == 0) return DefaultCleanupPolicy(type);
		if (settings.Length != 1 || settings[0].Name != "DeadNpcCleanup" || settings[0].HasElements ||
		    settings[0].HasAttributes) return NpcCleanupPolicy.Keep;
		return settings[0].Value switch
		{
			nameof(NpcCleanupPolicy.Archive) => NpcCleanupPolicy.Archive,
			nameof(NpcCleanupPolicy.Delete) => NpcCleanupPolicy.Delete,
			_ => NpcCleanupPolicy.Keep
		};
	}

	private bool BuildingCommandCleanup(ICharacter actor, StringStack command)
	{
		// A newly cloned Simple template can be left open at Current even for an
		// administrator. NPCs refer to this exact revision for their original policy.
		if (Status != RevisionStatus.UnderDesign)
		{
			actor.OutputHandler.Send($"Only a draft can change its cleanup policy. Use {"npc edit <id>".ColourCommand()} to open a new revision of a published template.");
			return false;
		}

		var policy = command.PopForSwitch() switch
		{
			"keep" => NpcCleanupPolicy.Keep,
			"archive" => NpcCleanupPolicy.Archive,
			"delete" => NpcCleanupPolicy.Delete,
			_ => (NpcCleanupPolicy?)null
		};
		if (policy is null || !command.IsFinished)
		{
			actor.OutputHandler.Send($"Use {"cleanup keep|archive|delete".ColourCommand()} to set the policy for this revision.");
			return false;
		}

		CleanupPolicy = policy.Value;
		Changed = true;
		var description = CleanupPolicy switch
		{
			NpcCleanupPolicy.Keep => "Retain the body and identity for possible resurrection.",
			NpcCleanupPolicy.Archive => "Preserve identity and history, retiring the physical body permanently when safe.",
			_ => "Remove unreferenced identities only. Preserve identity when history exists. Either outcome prevents resurrection."
		};
		actor.OutputHandler.Send($"Dead NPC cleanup for this revision is now {CleanupPolicy.DescribeEnum().ColourName()}. {description}");
		return true;
	}
}
