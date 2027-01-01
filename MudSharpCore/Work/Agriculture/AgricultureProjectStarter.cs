#nullable enable

using MudSharp.Models;
using MudSharp.Work.Projects.ConcreteTypes;

namespace MudSharp.Work.Agriculture;

internal static class AgricultureProjectStarter
{
	public static bool TryStart(ICharacter? actor, IAgricultureField? field, IAgricultureOperation? operation,
		IFrameworkItem? target, out string reason) => TryStart(actor, field, operation, target, out reason, out _);

	internal static bool TryStart(ICharacter? actor, IAgricultureField? field, IAgricultureOperation? operation,
		IFrameworkItem? target, out string reason, out ActiveLocalProject? active)
	{
		active = null;
		if (actor is null || field is null || operation is null)
		{
			reason = "A character, field and agriculture operation are required.";
			return false;
		}

		if (actor.Location != field.Room)
		{
			reason = "You must be at the field to start work there.";
			return false;
		}

		if (!field.CanBeginOperation(actor, operation, target, out reason))
		{
			return false;
		}

		var project = operation.Project;
		if (project is null)
		{
			reason = "That agriculture operation has no project template configured.";
			return false;
		}

		if (!project.CanInitiateProject(actor, hasFieldContext: true))
		{
			reason = project.WhyCannotInitiateProject(actor, hasFieldContext: true);
			return false;
		}

		if (!AgricultureProjectSizing.TryCreate(AgriculturePlot.For(field.Profile), operation, target,
			    out var definition, out reason)) return false;

		var context = new AgricultureProjectContext
		{
			AgricultureFieldId = field.Id,
			OperationId = operation.Id,
			TargetType = (int)operation.TargetType,
			TargetId = target?.Id,
			TargetText = target?.Name ?? string.Empty,
			ActorId = CharacterInstanceIdentityComparer.IdentityId(actor),
			Definition = definition
		};
		active = ActiveLocalProject.TryCreate(project, actor, context, out reason);
		if (active is null) return false;
		actor.Gameworld.SaveManager.Flush();
		reason = string.Empty;
		return true;
	}
}
