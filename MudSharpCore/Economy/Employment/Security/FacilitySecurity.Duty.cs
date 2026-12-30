#nullable enable

using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.GameItems.Cards;
using MudSharp.Models;
using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.Economy.Employment;

internal sealed partial class FacilitySecurity
{
	internal sealed class Watch(SecurityPost post, ICharacter worker, IRoom station, long window,
		IEmploymentActiveTask? task) : IFacilityDuty
	{
		public long PostId => Post.Id;
		public ICharacter Worker { get; } = worker;
		public FacilityDuty Duty => (FacilityDuty)Post.Duty;
		public IRoom Station { get; } = station;
		internal bool Present => Free(Worker) && Response is null &&
			(Worker.Location == Station || Duty == FacilityDuty.Patrol && Route(Post).Contains(Worker.Location.Id));
		public bool OnStation => Present && (Duty != FacilityDuty.Door || !Site.InvitationOnly && !Route(Post).Any() ||
			Guard is not null && Worker.EffectsOfType<GuardingExit>().Contains(Guard));
		internal SecuritySite Site => Post.Site;
		internal SecurityPost Post { get; } = post;
		internal long Window { get; } = window;
		internal IEmploymentActiveTask? Task { get; } = task;
		internal Intervention? Response { get; set; }
		internal DateTime NextPatrol { get; set; } = RuntimeClock.UtcNow.AddSeconds(30);
		internal int Waypoint { get; set; }
		internal GuardingExit? Guard { get; set; }
	}

	private readonly Dictionary<long, Watch> _workers = [];
	private readonly HashSet<IEmploymentHost> _hosts = [];
	internal Watch? DutyOf(ICharacter person) => _workers.GetValueOrDefault(Id(person));
	internal string Vacancy(SecurityPost post)
	{
		if (_watch.TryGetValue(post.Id, out var watch))
		{
			if (watch.Response is not null) return "answering a call";
			if (!Valid(watch)) return "worker unavailable";
			if (watch.Worker.Combat is not null) return "in combat";
			if (watch.Present && !watch.OnStation) return "inward passage unguarded";
			return "off station";
		}

		if (!post.AcceptWorkers || Employer(post.Site) is not { } host) return "vacant";
		var key = new WatchInstruction(post.Id, post.Site.Version, Shift(post.Site).Window).Key;
		var task = host.TaskBoard.ActiveTasks.FirstOrDefault(x => x.IdempotencyKey == key);
		return task?.Status switch
		{
			EmploymentTaskStatus.Blocked => "task blocked",
			EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress => "awaiting arrival",
			EmploymentTaskStatus.Cancelled => "shift cancelled",
			_ => "awaiting a worker"
		};
	}
	private static bool Active(IEmploymentActiveTask task) =>
		task.Status is EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress;
	private static bool IsWatch(IEmploymentActiveTask task) => task.ActionPlan.Steps is [StandWatchActionStep];

	internal static bool ReturnUnavailableWatch(IEmploymentActiveTask task, bool mayClaim)
	{
		if (task.AssignedEmployee is null || !IsWatch(task) ||
		    task is not EmploymentActiveTask active || !active.CanResume(out _)) return false;
		// The worker may have ticked between a roster change and our heartbeat. Only recover
		// this step's temporary eligibility failure, never a pathing, custody or approval hold.
		if (task.Status == EmploymentTaskStatus.Blocked)
		{
			if (task.BlockedReason != StandWatchActionStep.Ineligible) return false;
		}
		else if (!Active(task) || mayClaim) return false;
		return task.Employer.TaskBoard.RequeueActiveTask(task, null, "This worker is unavailable for the watch.");
	}
	private static bool WorkerAvailable(ICharacter actor) => Able(actor) &&
		!actor.EffectsOfType<IPauseAIEffect>().Any() && !actor.EffectsOfType<PerformanceClaimEffect>().Any();

	internal static bool Capable(ICharacter actor) => actor is INPC npc &&
		npc.AIs.OfType<EmploymentWorkerAI>().Any(x => x.TaskingEnabled &&
			x.Capabilities.Contains(EmploymentAICapability.CanStandWatch));

	internal static bool ConflictingTask(ICharacter actor, IEmploymentActiveTask task)
	{
		if (actor.Gameworld is not { } game || !Worlds.TryGetValue(game, out var service) ||
		    service._sites.Count == 0) return false;
		if (service.DutyOf(actor) is { } watch && watch.Task?.Id != task.Id) return true;
		var assigningWatch = IsWatch(task);
		var hosts = assigningWatch
			? EmploymentHostDiscovery.LoadedHosts(game).Where(h => !h.HasUnloadedEmployment)
			: service._hosts;
		return hosts.Any(h => h.TaskBoard.ActiveTasks.Any(x => x.Id != task.Id && x.AssignedEmployee == actor &&
			(Active(x) || x.Status == EmploymentTaskStatus.Blocked) && (assigningWatch || IsWatch(x))));
	}

	internal bool HasWork(IEmploymentHost host, ICharacter actor) =>
		_hosts.Contains(host) && host.TaskBoard.ActiveTasks.Any(x => IsWatch(x) &&
			(x.AssignedEmployee == actor && Active(x) || x.Status == EmploymentTaskStatus.Pending &&
			 MayClaim(host, actor, ((StandWatchActionStep)x.ActionPlan.Steps[0]).Instruction)));

	private bool Current(WatchInstruction instruction, out SecurityPost post)
	{
		post = Post(instruction.PostId)!;
		// Switching an assignment off suspends claims, not the shift itself. The same task can
		// be returned to the board later without reviving a manager-cancelled task.
		return post is not null && post.Site.Version == instruction.SiteVersion &&
		       Shift(post.Site) is { Open: true } shift && shift.Window == instruction.Window && Controls(post.Site);
	}

	internal bool MayClaim(IEmploymentHost host, ICharacter actor, WatchInstruction instruction) =>
		Current(instruction, out var post) && CanWork(post, actor, host) && WorkerAvailable(actor) && Capable(actor) &&
		(!_watch.TryGetValue(post.Id, out var occupied) || occupied.Worker == actor) &&
		(DutyOf(actor) is not { } other || other.PostId == post.Id);

	internal bool Resume(ICharacter worker, IEmploymentActiveTask task, WatchInstruction instruction)
	{
		if (task.AssignedEmployee != worker || !Active(task) || task.IdempotencyKey != instruction.Key ||
		    !MayClaim(task.Employer, worker, instruction) || Post(instruction.PostId) is not { } post) return false;
		if (_watch.TryGetValue(post.Id, out var occupied)) return occupied.Task?.Id == task.Id;
		if (!At(worker, post.RoomId) || !Free(worker)) return false;
		return Start(post, worker, task);
	}

	private bool Valid(Watch watch) =>
		Post(watch.PostId) is { } post && post.Site.Version == watch.Site.Version &&
		Shift(post.Site) is { Open: true } shift && shift.Window == watch.Window &&
		WorkerAvailable(watch.Worker) && Controls(post.Site) && Eligible(post, watch.Worker) &&
		(watch.Task is not { } task || Active(task) && task.AssignedEmployee == watch.Worker && Capable(watch.Worker));

	internal bool Start(SecurityPost post, ICharacter person, IEmploymentActiveTask? task = null, bool relieve = false)
	{
		if (!At(person, post.RoomId) || !Free(person) || !Eligible(post, person) ||
		    !Controls(post.Site) || Shift(post.Site) is not { Open: true } shift ||
		    DutyOf(person) is not null || task is null && !person.IsPlayerCharacter ||
		    Playing(person) || GamingWork.Active(person) is not null ||
		    Is(post, FacilityDuty.Door) && person.EffectsOfType<GuardingExit>().Any()) return false;

		if (_watch.TryGetValue(post.Id, out var old))
		{
			if (!relieve || !old.OnStation || old.Worker.Location != person.Location ||
			    old.Worker.IsPlayerCharacter && !CanManage(post.Site, person)) return false;
			Release(old, "Your relief has arrived.");
		}

		var watch = new Watch(post, person, person.Location, shift.Window, task);
		_watch.Add(post.Id, watch);
		_workers.Add(Id(person), watch);
		GuardDoor(watch);
		Record(post.Site, person, null, "OnDuty", post.Name);
		return true;
	}

	internal void Release(Watch watch, string reason)
	{
		if (_watch.GetValueOrDefault(watch.PostId) != watch) return;
		StandDown(watch);
		ClearDoor(watch);
		_watch.Remove(watch.PostId);
		_workers.Remove(Id(watch.Worker));
		if (watch.Task is { } task)
		{
			watch.Worker.RemoveAllEffects<EmploymentWorkerTaskContextEffect>(x => x.Matches(task.Employer, task), true);
			if (Active(task) && task.AssignedEmployee == watch.Worker)
			{
				task.Employer.TaskBoard.RequeueActiveTask(task, null, reason);
			}
		}

		if (watch.Worker.IsPlayerCharacter) watch.Worker.OutputHandler.Send(reason);
		Record(watch.Site, watch.Worker, null, "OffDuty", $"{watch.Post.Name}. {reason}");
	}

	private static void Retire(IEmploymentHost host, IEmploymentActiveTask task)
	{
		task.AssignedEmployee?.RemoveAllEffects<EmploymentWorkerTaskContextEffect>(x => x.Matches(host, task), true);
		if (task.Status == EmploymentTaskStatus.InProgress && task is EmploymentActiveTask active)
		{
			active.MarkStep(0, EmploymentActionStepStatus.Completed);
		}
		else
		{
			host.TaskBoard.CancelActiveTask(task, null, "This watch is no longer scheduled.");
		}
	}

	// Reuse the board's claim, pathing, approval evidence and persistence. Only the calendar boundary
	// and a changed assignment require a write. A cancelled post stays cancelled for this shift.
	private void Reconcile()
	{
		foreach (var host in _hosts.ToArray())
		{
			if (!EmploymentHostDiscovery.IsLoaded(world, host))
			{
				_hosts.Remove(host);
				continue;
			}
			var board = host.TaskBoard;
			foreach (var task in board.ActiveTasks.Where(IsWatch).Where(x => Active(x) ||
				         x.Status is EmploymentTaskStatus.Pending or EmploymentTaskStatus.Blocked).ToArray())
			{
				var instruction = ((StandWatchActionStep)task.ActionPlan.Steps[0]).Instruction;
				if (!Current(instruction, out var post) || post.Site.HostId != host.Id ||
				    post.Site.HostType != (int)host.EmploymentHostType || task.IdempotencyKey != instruction.Key)
				{
					Retire(host, task);
					continue;
				}
				if (task.AssignedEmployee is { } worker &&
				    ReturnUnavailableWatch(task, MayClaim(host, worker, instruction)))
				{
					worker.RemoveAllEffects<EmploymentWorkerTaskContextEffect>(x => x.Matches(host, task), true);
				}
			}
			if (!_sites.Values.Any(s => s.HostId == host.Id && s.HostType == (int)host.EmploymentHostType))
				_hosts.Remove(host);
		}

		foreach (var site in _sites.Values)
		{
			if (Shift(site) is not { Open: true } shift || !Controls(site) || Employer(site) is not { } host) continue;
			foreach (var post in site.Posts.Where(p => p.AcceptWorkers && p.RoomId is > 0))
			{
				var instruction = new WatchInstruction(post.Id, site.Version, shift.Window);
				if (host.TaskBoard.ActiveTasks.Any(x => x.IdempotencyKey == instruction.Key) ||
				    _watch.ContainsKey(post.Id)) continue;
				host.TaskBoard.CreateActiveTask($"Stand watch at {post.Name}",
					new EmploymentActionPlan([new StandWatchActionStep(instruction)]), null,
					idempotencyKey: instruction.Key, priority: 50);
			}
		}
	}

	private void Heartbeat()
	{
		FinishWithdrawals();
		Reconcile();
		foreach (var watch in _watch.Values.ToArray())
		{
			if (!Valid(watch))
			{
				Release(watch, "Your watch has ended.");
				continue;
			}
			GuardDoor(watch);
			Attend(watch);
		}
		ReviewIncidents();
		if (_sites.Count == 0 && _hosts.Count == 0 && _withdrawals.Count == 0)
			world.HeartbeatManager.FuzzyFiveSecondHeartbeat -= Heartbeat;
	}
}
