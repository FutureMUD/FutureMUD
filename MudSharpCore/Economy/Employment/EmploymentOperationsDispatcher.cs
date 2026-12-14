#nullable enable

using System.Runtime.CompilerServices;
using System.Text;
using MudSharp.Framework.Scheduling;

namespace MudSharp.Economy.Employment;

/// <summary>World-thread work queue. A yield point never splits a task spawn or a payroll commit.</summary>
internal sealed class EmploymentOperationsDispatcher(IFuturemud world, TimeProvider clock,
	Func<IEmploymentHost, DateTimeOffset>? currentInstant = null)
{
	private enum Operation { Rules, Goals, Payroll }
	private sealed record Job(IEmploymentHost Host, Operation Kind, IEnumerator<int> Steps);
	private sealed class HostState
	{
		internal readonly HashSet<Operation> Pending = [];
		internal readonly Dictionary<Operation, ManagerGoalTime> LastWorkerRequest = [];
	}

	internal const int MaximumSteps = 32;
	internal static readonly TimeSpan SliceBudget = TimeSpan.FromMilliseconds(20);
	private static readonly ConditionalWeakTable<IFuturemud, EmploymentOperationsDispatcher> Dispatchers = new();
	private readonly ConditionalWeakTable<IEmploymentHost, HostState> _states = new();
	private readonly Queue<Job> _jobs = new();
	private bool _running;
	private long _continuations;
	private long _coalesced;
	private long _failures;
	private long _tasks;
	private long _payables;

	internal static EmploymentOperationsDispatcher For(IFuturemud world) =>
		Dispatchers.GetValue(world, static w => new EmploymentOperationsDispatcher(w, TimeProvider.System));

	internal static void AppendReport(IFuturemud world, StringBuilder sb)
	{
		if (!Dispatchers.TryGetValue(world, out var dispatcher)) return;
		sb.AppendLine($"\tEmployment operations pending: {dispatcher._jobs.Count:N0}. Since startup: " +
		              $"{dispatcher._continuations:N0} continuations, {dispatcher._coalesced:N0} coalesced, " +
		              $"{dispatcher._tasks:N0} tasks, {dispatcher._payables:N0} accrued wages, {dispatcher._failures:N0} failures.");
	}

	internal void Tick()
	{
		foreach (var host in EmploymentScheduledRuleEvaluationService.ScheduledHosts(world))
		{
			Enqueue(host, Operation.Rules, Rules(host));
		}

		Dispatch();
	}

	internal void RequestPayroll(IEmploymentHost host, DateTimeOffset now)
	{
		Enqueue(host, Operation.Payroll, Payroll(host, now), now);
		Dispatch();
	}

	internal void RequestWork(IEmploymentHost host, DateTimeOffset now, Func<bool>? managerEligible)
	{
		Enqueue(host, Operation.Rules, Rules(host), now);
		if (managerEligible is not null)
		{
			Enqueue(host, Operation.Goals, Goals(host, managerEligible), now);
		}

		Dispatch();
	}

	private void Enqueue(IEmploymentHost host, Operation kind, IEnumerable<int> steps, DateTimeOffset? workerTime = null)
	{
		var state = _states.GetOrCreateValue(host);
		// Only manager requests use native calendar time. Keep the original rule
		// and payroll time basis.
		var request = kind == Operation.Goals && workerTime is { } now
			? ManagerGoalTime.Capture(host, now)
			: new ManagerGoalTime(workerTime.GetValueOrDefault(), null);
		if (workerTime.HasValue && state.LastWorkerRequest.TryGetValue(kind, out var last) &&
		    !request.IsDue(last, TimeSpan.FromMinutes(1)))
		{
			return;
		}

		if (!state.Pending.Add(kind))
		{
			_coalesced++;
			return;
		}

		if (workerTime.HasValue) state.LastWorkerRequest[kind] = request;
		_jobs.Enqueue(new Job(host, kind, steps.GetEnumerator()));
	}

	private void Dispatch()
	{
		if (_running || _jobs.Count == 0) return;
		_running = true;
		RunSlice();
	}

	private void RunSlice()
	{
		var started = clock.GetTimestamp();
		for (var i = 0; i < MaximumSteps && _jobs.TryDequeue(out var job); i++)
		{
			var more = false;
			try
			{
				if (EmploymentHostDiscovery.IsLoaded(world, job.Host) && job.Steps.MoveNext())
				{
					more = true;
					if (job.Kind == Operation.Payroll) _payables += job.Steps.Current;
					else _tasks += job.Steps.Current;
					_jobs.Enqueue(job);
				}
			}
			catch (Exception ex) when (ex is not OutOfMemoryException)
			{
				_failures++;
				world.DebugMessage($"Employment {job.Kind} stopped for {job.Host.EmploymentHostType} #{job.Host.Id}. " +
				                   $"{ex.GetType().Name}: {ex.Message}");
			}
			finally
			{
				if (!more)
				{
					job.Steps.Dispose();
					_states.GetOrCreateValue(job.Host).Pending.Remove(job.Kind);
				}
			}

			if (clock.GetElapsedTime(started) >= SliceBudget) break;
		}

		if (_jobs.Count == 0)
		{
			_running = false;
			return;
		}

		_continuations++;
		world.Scheduler.AddSchedule(new Schedule(RunSlice, ScheduleType.System, TimeSpan.Zero,
			"Continue employment rules, manager goals and payroll"));
	}

	private static IEnumerable<int> Payroll(IEmploymentHost host, DateTimeOffset now)
	{
		if (host.Payroll is EmploymentPayroll payroll)
		{
			foreach (var batch in payroll.AccrueBatches(now)) yield return batch.Count;
			yield break;
		}

		yield return host.Payroll.EvaluatePayroll(now).Count;
	}

	// Payroll predicates must not drain an entire backlog inside a single rule/goal.
	private IEnumerable<int> PreparePayroll(EmploymentTaskContext context, DateTimeOffset now)
	{
		foreach (var count in Payroll(context.Employer, now))
		{
			_payables += count;
			yield return 0;
		}

		context.PayrollEvaluatedAt = now;
	}

	private static bool NeedsPayroll(EmploymentConditionExpression? expression,
		IReadOnlyCollection<IEmploymentTaskCondition>? conditions, IEmploymentTaskBoard board)
	{
		if (expression is null) return conditions?.Any(x => x is PayrollLiabilityCondition) == true;

		// The authority walk includes named predicates, with cycle detection.
		return EmploymentConditionExpressionEvaluator.RequiredAuthority(expression, conditions?.ToList() ?? [], board)
			.Contains(EmploymentAuthority.ManagePayroll);
	}

	private IEnumerable<int> Rules(IEmploymentHost host)
	{
		var board = host.TaskBoard;
		var rules = board.ScheduledRules.ToArray();
		board.AuditActiveTaskAssignments();
		if (rules.Length == 0) yield break;

		var context = new EmploymentTaskContext(host, usePhysicalItemMovement: true);
		foreach (var rule in rules)
		{
			if (!ReferenceEquals(host.TaskBoard, board)) yield break;
			var now = (currentInstant ?? EmploymentClock.CurrentInstant)(host);
			if (rule.Status == EmploymentScheduledRuleStatus.Active && board.ScheduledRules.Contains(rule) &&
			    (rule.LastSpawnedAt is not { } last || now - last >= rule.Cooldown) &&
			    NeedsPayroll(rule.ConditionExpression, rule.Conditions, board))
			{
				foreach (var step in PreparePayroll(context, now)) yield return step;
				if (!ReferenceEquals(host.TaskBoard, board)) yield break;
			}

			// The board checks membership, pause, cooldown, conditions and idempotency at use.
			var created = 0;
			try
			{
				created = board.EvaluateScheduledRule(rule, context, now).Count;
			}
			catch (Exception ex) when (ex is not OutOfMemoryException)
			{
				// One rejected spawn must not starve every later rule on this host.
				_failures++;
				world.DebugMessage($"Employment rule {rule.Id} failed for {host.EmploymentHostType} #{host.Id}. " +
				                   $"{ex.GetType().Name}: {ex.Message}");
			}

			yield return created;
		}
	}

	private IEnumerable<int> Goals(IEmploymentHost host, Func<bool> eligible)
	{
		var board = host.ManagerGoalBoard;
		var goals = board.Goals
			.Where(x => x.Status is ManagerGoalStatus.Active or ManagerGoalStatus.Satisfied)
			.OrderByDescending(x => x.Priority)
			.ThenBy(x => x.Id)
			.ToArray();
		var context = new EmploymentTaskContext(host, usePhysicalItemMovement: true);
		foreach (var goal in goals)
		{
			if (!eligible() || !ReferenceEquals(host.ManagerGoalBoard, board)) yield break;
			var now = (currentInstant ?? EmploymentClock.CurrentInstant)(host);
			var time = ManagerGoalTime.Capture(host, now);
			if (goal.Status is ManagerGoalStatus.Active or ManagerGoalStatus.Satisfied && board.Goals.Contains(goal) &&
			    time.IsDue(goal) &&
			    NeedsPayroll(goal.Configuration.ConditionExpression, goal.Configuration.Conditions, host.TaskBoard))
			{
				foreach (var step in PreparePayroll(context, now))
				{
					yield return step;
					if (!eligible() || !ReferenceEquals(host.ManagerGoalBoard, board)) yield break;
				}
			}

			if (!board.Goals.Contains(goal))
			{
				yield return 0;
				continue;
			}

			yield return board is ManagerGoalBoard concrete
				? concrete.EvaluateGoal(goal, context, time).Count
				: board.EvaluateGoal(goal, context, now).Count;
		}
	}
}
