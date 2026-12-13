#nullable enable

using MudSharp.Framework.Scheduling;

namespace MudSharp.Work.Projects;

internal sealed class ProjectTickDispatcher(IFuturemud world, TimeProvider clock)
{
	internal const int MaximumProjects = 32;
	private static readonly TimeSpan SliceBudget = TimeSpan.FromMilliseconds(20);
	private (IActiveProject Project, IProjectPhase Phase)[] _projects = [];
	private int _next;
	private bool _tickPending;

	public void Tick()
	{
		if (_next < _projects.Length)
		{
			// An overloaded world gets one follow-up sweep, never competing cursors.
			_tickPending = true;
			return;
		}

		_projects = world.ActiveProjects.Select(x => (x, x.CurrentPhase)).ToArray();
		_next = 0;
		RunSlice();
	}

	private void RunSlice()
	{
		var start = clock.GetTimestamp();
		var end = Math.Min(_next + MaximumProjects, _projects.Length);
		while (_next < end)
		{
			var (project, phase) = _projects[_next++];
			if (phase is not null && ReferenceEquals(project.CurrentPhase, phase) &&
			    ReferenceEquals(world.ActiveProjects.Get(project.Id), project))
			{
				project.DoProjectsTick();
			}

			if (clock.GetElapsedTime(start) >= SliceBudget) break;
		}

		if (_next < _projects.Length)
		{
			world.Scheduler.AddSchedule(new Schedule(RunSlice, ScheduleType.System, TimeSpan.Zero,
				"Active projects continuation"));
			return;
		}

		_projects = [];
		_next = 0;
		if (_tickPending)
		{
			_tickPending = false;
			world.Scheduler.AddSchedule(new Schedule(Tick, ScheduleType.System, TimeSpan.Zero,
				"Active projects deferred tick"));
		}
	}
}
