#nullable enable
using MudSharp.RPG.Influences;
using MudSharp.Work.Projects;
using MudSharp.Work.Crafts;
using MudSharp.Work.Agriculture;
using MudSharp.Construction;

namespace MudSharp.Work;

internal static class InfluenceWorkChecks
{
	public static InfluenceCheck Craft(ICraft craft, ICharacter actor, bool starting, long? boundRoomId)
	{
		return actor.Gameworld?.Influences?.CheckWork(new InfluenceWork(InfluenceWorkKind.Craft,
			craft.Id, actor.Location, actor, starting, craft.Interruptable, boundRoomId)) ?? InfluenceCheck.Pass;
	}

	public static InfluenceCheck Local(IProject project, IRoom? site, ICharacter? actor, bool starting,
		long? activeId = null)
	{
		return project.Gameworld?.Influences?.CheckWork(new InfluenceWork(InfluenceWorkKind.LocalProject,
			project.Id, site, actor, starting, ActiveProjectId: activeId)) ?? InfluenceCheck.Pass;
	}

	public static InfluenceCheck Agriculture(IAgricultureOperation operation, IAgricultureField field,
		ICharacter? actor, bool starting, long? activeId = null)
	{
		return field.Gameworld?.Influences?.CheckWork(new InfluenceWork(InfluenceWorkKind.Agriculture,
			(long)operation.OperationType, field.Room, actor, starting, ActiveProjectId: activeId)) ?? InfluenceCheck.Pass;
	}
}
