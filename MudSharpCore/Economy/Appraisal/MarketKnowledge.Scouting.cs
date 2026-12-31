#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;
using MudSharp.Work.Projects.Impacts;
using MudSharp.Work.Projects.LabourRequirements;

namespace MudSharp.Economy.Appraisal;

internal static partial class MarketKnowledge
{
	internal static string StartScouting(ICharacter actor, IMarket market)
	{
		var world = actor.Gameworld;
		var coverage = MarketKnowledgeRules.For(world).Get(market);
		if (!Enabled(world) || !coverage.Enabled || !coverage.Local(actor, market))
		{
			return $"You must be in the scouting zone for {market.Name.ColourName()} to begin.";
		}

		if (!CheckFor(actor, true, out _, out _, out var error))
		{
			return error;
		}

		if (!MarketClock.TryGet(market, actor, out _))
		{
			return "This market has no usable clock or decay setting. Please notify staff.";
		}

		var templateId = world.GetStaticLong("MarketScoutingProjectId");
		var worker = CharacterInstanceIdentityComparer.PhysicalInstanceKey(actor);
		var active = actor.PersonalProjects.FirstOrDefault(x => x.ProjectDefinition.Id == templateId);
		var assignment = Memory(actor)?.Scouting;
		if (actor.CurrentProject.Project is { } occupied)
		{
			if (occupied == active && assignment?.MarketId == market.Id && assignment.WorkerId == worker)
			{
				return ScoutingStatus(actor, market, assignment);
			}

			return $"You are already working on {occupied.Name.ColourName()}. Use {"project quit ".ColourCommand()}{occupied.Id.ToString(actor).ColourCommand()} before scouting. Leaving a scouting project discards unfinished ticks.";
		}

		if (active?.ActiveLabour.Any() == true ||
		    assignment is not null && assignment.WorkerId != worker &&
		    world.ActiveProjects.Get(assignment.ProjectId)?.ActiveLabour.Any() == true)
		{
			return "You already have an active scouting assignment.";
		}

		if (templateId <= 0 || (active?.ProjectDefinition ?? world.Projects.Get(templateId)) is not PersonalProject template)
		{
			return "The market scouting project is unavailable. Please notify staff.";
		}

		var phase = active?.CurrentPhase ?? template.Phases.FirstOrDefault();
		var role = phase?.LabourRequirements.FirstOrDefault(x => x is EndlessProjectLabour &&
			x.IsMandatoryForProjectCompletion && x.LabourImpacts.OfType<MarketScoutingImpact>().Any());
		if (role is null || worker <= 0)
		{
			return "The scouting project needs a mandatory endless scouting role. Please notify staff.";
		}

		if (!role.CharacterIsQualified(actor))
		{
			return "You do not qualify for this scouting role.";
		}

		if (active is null)
		{
			if (!template.CanInitiateProject(actor))
			{
				return template.WhyCannotInitiateProject(actor);
			}

			active = (IPersonalProject)template.InitiateProject(actor);
		}

		if (!active.TryJoinLabour(actor, role, false, out _))
		{
			return "You cannot take up that scouting assignment right now.";
		}

		var binding = new ScoutingAssignment(market.Id, active.Id, worker);
		Remember(actor).Assign(binding);
		return ScoutingStatus(actor, market, binding);
	}

	internal static string ScoutingStatus(ICharacter actor, IMarket market, ScoutingAssignment assignment)
	{
		var coverage = MarketKnowledgeRules.For(actor.Gameworld).Get(market);
		var zone = coverage.Zone(market);
		var atWork = assignment.WorkerId == CharacterInstanceIdentityComparer.PhysicalInstanceKey(actor) &&
		             actor.CurrentProject.Project?.Id == assignment.ProjectId;
		var state = !atWork ? "Assigned elsewhere" :
			!coverage.Local(actor, market) ? $"Paused outside {zone?.Name.ColourName() ?? "the scouting zone"}" :
			!CheckFor(actor, true, out _, out _, out _) ? "Paused until qualified" :
			$"Scouting {market.Name.ColourName()} in {zone!.Name.ColourName()}";
		var needed = Math.Max(1, market.MarketScoutingTicksPerProgress);
		var count = Math.Min(assignment.Ticks, needed - 1);
		var minutes = actor.Gameworld.GetStaticDouble("ProjectTickMinutes");
		return $"{state} · {count.ToString("N0", actor)} of {needed.ToString("N0", actor)} ticks towards the next improvement or refresh " +
		       $"({minutes.ToString("0.##", actor)} real minutes per project tick). This uses your work slot, including offline. " +
		       $"Stop with {$"project quit {assignment.ProjectId}".ColourCommand()}.";
	}

	internal static void LeaveScouting(ICharacter worker, IActiveProject project)
	{
		var memory = Memory(worker);
		if (memory?.Scouting is { } assignment && assignment.ProjectId == project.Id &&
		    assignment.WorkerId == CharacterInstanceIdentityComparer.PhysicalInstanceKey(worker))
		{
			memory.Assign(null);
		}
	}

	internal static void ScoutingTick(ICharacter worker, IActiveProject project, IProjectLabourRequirement labour)
	{
		var world = worker.Gameworld;
		if (project is not IPersonalProject || worker.CurrentProject.Project != project ||
		    worker.CurrentProject.Labour != labour || !CharacterInstanceIdentityComparer.SameIdentity(worker, project.CharacterOwner) ||
		    Memory(worker) is not { Scouting: { } assignment } memory || assignment.ProjectId != project.Id ||
		    assignment.WorkerId != CharacterInstanceIdentityComparer.PhysicalInstanceKey(worker))
		{
			return;
		}

		if (!Enabled(world) || project.ProjectDefinition.Id != world.GetStaticLong("MarketScoutingProjectId") ||
		    world.Markets.Get(assignment.MarketId) is not { } market ||
		    MarketKnowledgeRules.For(world).Get(market) is not { Enabled: true } coverage ||
		    !coverage.Local(worker, market) || !CheckFor(worker, true, out _, out _, out _) ||
		    !labour.CharacterIsQualified(worker) || !MarketClock.TryGet(market, worker, out var clock))
		{
			assignment.Pause();
			return;
		}

		var current = clock.Base(memory.Get(market.Id)?.Survey);
		var earned = assignment.Advance(market.MarketScoutingTicksPerProgress, current);
		memory.Changed = true;
		if (earned is { } stage)
		{
			memory.Record(clock.Stamp(stage), SurveySource.Scouted);
		}
	}
}
