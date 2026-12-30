#nullable enable

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Hospitals;
using Db = MudSharp.Models;

namespace MudSharp.Economy.Employment;

public sealed partial class EmploymentPersistenceStore
{
	private const string HospitalRequestKey = "HospitalRequestId";

	internal static IHospitalServiceRequest? HospitalStepRequest(IEmploymentActionStep step) => step switch
	{
		HospitalServiceActionStep service => service.Request,
		HospitalPatientPreparationActionStep prep => prep.Request,
		HospitalSupplyPreparationActionStep supplies => supplies.Request,
		_ => null
	};

	// Do not rewrite BoardText or add a field to the signed approval document. Old installations
	// only pay this bounded indexing cost when an operator asks to expire hospital history.
	internal static MaintenanceResult? IndexHospitalRequests(FuturemudDatabaseContext db, long cursor, bool apply)
	{
		const int limit = ServerMaintenanceJobs.BatchSize;
		var pending = db.EmploymentActionSteps
			.Where(x => EF.Property<long?>(x, HospitalRequestKey) == null &&
				(x.StepType == (int)EmploymentActionStepType.HospitalService ||
				 x.StepType == (int)EmploymentActionStepType.HospitalPatientPreparation ||
				 x.StepType == (int)EmploymentActionStepType.HospitalSupplyPreparation))
			.OrderBy(x => x.Id).Take(limit).ToArray();
		if (pending.Length == 0) return null;

		foreach (var row in pending)
		{
			if (ReadRequestLink(row.BoardText) is not { } link)
				return new($"Employment step #{row.Id} has an unreadable hospital reference. Retained all requests.", cursor, Retry: true);
			if (apply) db.Entry(row).Property<long?>(HospitalRequestKey).CurrentValue = link.RequestId;
		}

		if (apply) db.SaveChanges();
		return new($"{pending.Length:N0} legacy hospital action steps {(apply ? "indexed" : "need indexing")}. " +
			"No requests removed. Continue on the next pass.", cursor, MoreWork: true);
	}

	private static readonly JsonSerializerOptions HospitalLinkOptions = new()
	{
		RespectRequiredConstructorParameters = true,
		AllowDuplicateProperties = false,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
	};

	internal static (long HospitalId, long RequestId)? ReadRequestLink(string? json)
	{
		// The preparation and service forms share the same two ID fields.
		if (json is not { Length: > 0 and <= 2048 }) return null;
		try
		{
			var payload = JsonSerializer.Deserialize<HospitalServiceStepPayload>(json, HospitalLinkOptions);
			return payload is { HospitalId: > 0, RequestId: > 0 } ? (payload.HospitalId, payload.RequestId) : null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal static IQueryable<Db.EmploymentActionStepRecord> HospitalSteps(FuturemudDatabaseContext db, long[] ids) =>
		db.EmploymentActionSteps.Where(x => EF.Property<long?>(x, HospitalRequestKey) != null &&
			ids.Contains(EF.Property<long?>(x, HospitalRequestKey)!.Value));

	internal sealed record BookingWork(long TaskId, long PlanId, Guid PublicId, long? EmployeeId, EmploymentTaskBoard? Board);

	// A missing key means "hold". A null value means there is no task or plan claiming this
	// request. Only an exclusive, verified, completed native booking may take its work with it.
	internal static Dictionary<long, BookingWork?>? InspectHospitalWork(FuturemudDatabaseContext db,
		IReadOnlyCollection<Db.HospitalServiceRequest> requests,
		IReadOnlyDictionary<long, IHospitalServiceRequest> live,
		IReadOnlyDictionary<long, IEmploymentHostState?> loaded, HashSet<Guid> busy)
	{
		var ids = requests.Select(x => x.Id).ToArray();
		var taskKeys = requests.Select(x => x.EmploymentTaskId).OfType<string>().Distinct().ToArray();
		var links = HospitalSteps(db, ids)
			.GroupBy(x => EF.Property<long?>(x, HospitalRequestKey)!.Value)
			.Select(g => new { Request = g.Key, Count = g.Count() }).ToDictionary(x => x.Request, x => x.Count);
		var allowed = new Dictionary<long, BookingWork?>();
		var references = new HashSet<long>();
		var tasks = new Dictionary<Guid, EmploymentActiveTask>();
		const int maxReferences = 4096;
		var remaining = maxReferences;
		foreach (var state in loaded.Values.OfType<IEmploymentHostState>())
		{
			remaining -= state.Equipment.Items.Count + state.TaskBoard.ScheduledRules.Count +
			             state.TaskBoard.ScheduledRuleTemplates.Count + state.ManagerGoalBoard.Goals.Count;
			if (remaining < 0 || state.TaskBoard is not EmploymentTaskBoard) return null;
			foreach (var item in state.Equipment.Items)
				if (item.TaskId is { } assignment) busy.Add(assignment);
			foreach (var rule in state.TaskBoard.ScheduledRules) CheckPlan(rule.ActionPlan);
			foreach (var template in state.TaskBoard.ScheduledRuleTemplates) CheckPlan(template.ActionPlan);
			foreach (var goal in state.ManagerGoalBoard.Goals) CheckPlan(goal.Configuration.ActionPlan);
			if (remaining < 0) return null;
		}

		void CheckPlan(EmploymentActionPlan? plan)
		{
			if (plan is null || (remaining -= plan.Steps.Count) < 0) return;
			foreach (var step in plan.Steps)
			{
				if (step is ActiveTaskAdministrationActionStep admin) busy.Add(admin.TaskId);
				if (HospitalStepRequest(step) is { } request) references.Add(request.Id);
			}
		}

		foreach (var request in live.Values)
		{
			if (loaded.GetValueOrDefault(request.Hospital.Id)?.TaskBoard is not EmploymentTaskBoard board) continue;
			if (!board.MatchBooking(request, out var task)) references.Add(request.Id);
			else if (task is not null) tasks[task.Id] = task;
		}

		foreach (var row in requests.Where(x => x.EmploymentTaskId is null))
		{
			if (!links.ContainsKey(row.Id) && !references.Contains(row.Id)) allowed[row.Id] = null;
		}

		if (taskKeys.Length == 0) return allowed;
		var owners = db.HospitalServiceRequests.Where(x => taskKeys.Contains(x.EmploymentTaskId!))
			.GroupBy(x => x.EmploymentTaskId!)
			.Select(g => new { Key = g.Key, Count = g.Count() }).ToDictionary(x => x.Key, x => x.Count);
		var records = db.EmploymentActiveTasks.AsNoTracking()
			.Where(x => taskKeys.Contains(x.PublicId) && x.Status == (int)EmploymentTaskStatus.Completed &&
				x.EmploymentActionPlan.ActiveTasks.Count == 1 && !x.EmploymentActionPlan.ScheduledTaskRules.Any() &&
				!x.EmploymentActionPlan.ScheduledRuleTemplates.Any() && !x.EmploymentActionPlan.ManagerGoals.Any() &&
				x.EmploymentActionPlan.Steps.Count <= 3 && x.StepStates.Count <= 3)
			.Include(x => x.EmploymentHostState)
			.Include(x => x.EmploymentActionPlan).ThenInclude(x => x.Steps)
			.Include(x => x.StepStates)
			.AsSplitQuery()
			.ToDictionary(x => x.PublicId);
		if (records.Count == 0) return allowed;

		var hosts = records.Values.Select(x => x.EmploymentHostStateId).Distinct().ToArray();
		var unsafeHosts = new HashSet<long>();
		// Oversized or unfamiliar dependencies retain the page. Do not deserialize an
		// unbounded set of JSON documents in one pass on the game thread.
		remaining = maxReferences;
		foreach (var row in db.EmploymentEquipmentItems.Where(x => hosts.Contains(x.EmploymentHostStateId))
			         .Select(x => new { x.EmploymentHostStateId, x.GameItemId, x.RuleKey,
				         InspectionJson = x.InspectionJson.Length <= 8192 ? x.InspectionJson : null })
			         .Take(maxReferences + 1))
		{
			if (--remaining < 0) return null;
			var item = TryDeserializeActionPayload<RegisteredEquipment>(row.InspectionJson);
			if (item is null || item.ItemId != row.GameItemId || item.Key != row.RuleKey)
				unsafeHosts.Add(row.EmploymentHostStateId);
			else if (item.TaskId is { } assignment) busy.Add(assignment);
		}
		foreach (var admin in db.EmploymentActionSteps
			         .Where(x => EF.Property<long?>(x, HospitalRequestKey) == null &&
			                     x.StepType == (int)EmploymentActionStepType.ActiveTaskAdministration &&
			                     hosts.Contains(x.EmploymentActionPlan.EmploymentHostStateId))
			         .Select(x => new { BoardText = x.BoardText != null && x.BoardText.Length <= 8192 ? x.BoardText : null,
				         x.EmploymentActionPlan.EmploymentHostStateId }).Take(remaining + 1))
		{
			if (--remaining < 0) return null;
			var payload = TryDeserializeActionPayload<ActiveTaskAdministrationStepPayload>(admin.BoardText);
			if (Guid.TryParse(payload?.TaskId, out var target)) busy.Add(target);
			else unsafeHosts.Add(admin.EmploymentHostStateId);
		}

		foreach (var row in requests)
		{
			if (row.EmploymentTaskId is not { } key || !Guid.TryParseExact(key, "D", out var id) ||
			    id == Guid.Empty || busy.Contains(id) || references.Contains(row.Id) ||
			    owners.GetValueOrDefault(key) != 1 || !records.TryGetValue(key, out var record) ||
			    unsafeHosts.Contains(record.EmploymentHostStateId) || !live.TryGetValue(row.Id, out var request) ||
			    !loaded.TryGetValue(row.HospitalId, out var state) || request.EmploymentTaskId != id ||
			    links.GetValueOrDefault(row.Id) != record.EmploymentActionPlan.Steps.Count ||
			    !IsCompletedBooking(request, id, record, state, tasks.GetValueOrDefault(id))) continue;
			allowed[row.Id] = new(record.Id, record.EmploymentActionPlanId, id, record.AssignedEmployeeId,
				state?.TaskBoard as EmploymentTaskBoard);
		}
		return allowed;
	}

	private static bool IsCompletedBooking(IHospitalServiceRequest request, Guid id, Db.EmploymentActiveTaskRecord record,
		IEmploymentHostState? state, EmploymentActiveTask? current)
	{
		var plan = record.EmploymentActionPlan;
		var host = record.EmploymentHostState;
		if (request.Status != HospitalServiceRequestStatus.Completed || host.HostId != request.Hospital.Id ||
		    host.HostType != nameof(EmploymentHostType.Hospital) || plan.EmploymentHostStateId != host.Id ||
		    record.IdempotencyKey != FormattableString.Invariant($"hospital-request:{request.Id}") ||
		    record.BlockedReason is not null || !Guid.TryParseExact(record.CorrelationId, "D", out var correlation) ||
		    correlation == Guid.Empty) return false;

		var steps = plan.Steps.OrderBy(x => x.SortOrder).ToArray();
		var states = record.StepStates.OrderBy(x => x.SortOrder).ToArray();
		if (steps.Length != states.Length || !NativeBookingSteps(steps.Select(x => (EmploymentActionStepType)x.StepType).ToArray()))
			return false;
		var binding = PlanBinding(steps);
		var document = EmploymentApprovalJson.Read<EmploymentApprovalJson.Document>(record.ProvenanceJson);
		if (!EmploymentApprovalJson.Valid(document, id, request.Hospital, correlation, binding) ||
		    document!.LegacyApproval || !SettledBookingProvenance(document.Provenance)) return false;

		for (var i = 0; i < steps.Length; i++)
		{
			var step = steps[i];
			var checkpoint = states[i];
			if (step.SortOrder != i || checkpoint.SortOrder != i ||
			    checkpoint.Status != (int)EmploymentActionStepStatus.Completed ||
			    step.IsFinancialStep || step.RequiresPaymentAuthorisation ||
			    ReadRequestLink(step.BoardText) != (request.Hospital.Id, request.Id) ||
			    !HospitalMedicalServiceRunner.SettledBookingStep(request, (EmploymentActionStepType)step.StepType,
				    ToOperationalState(checkpoint))) return false;
		}

		// Unloaded employment has no second copy. Never hydrate an offline patient or
		// employee during inspection. When present the runtime must agree with storage.
		return state is null || state.TaskBoard is EmploymentTaskBoard &&
		       current is { Status: EmploymentTaskStatus.Completed, BlockedReason: null, LegacyApproval: false } &&
		       ReferenceEquals(current.Employer, request.Hospital) && current.CorrelationId == correlation &&
		       current.ApprovalPlanBinding == binding && current.IdempotencyKey == record.IdempotencyKey &&
		       current.AuthorisationGrant.Id == document.Provenance.AuthorisationGrant.Id &&
		       current.AuthorisationGrant.Revision == document.Provenance.AuthorisationGrant.Revision &&
		       SettledBookingProvenance(current.Provenance) &&
		       current.StepStates.Count == steps.Length &&
		       current.StepStates.All(x => x == EmploymentActionStepStatus.Completed) &&
		       current.StepOperationalStates.SequenceEqual(states.Select(ToOperationalState)) &&
		       current.ActionPlan.Steps.All(x => ReferenceEquals(HospitalStepRequest(x), request)) &&
		       current.ActionPlan.Steps.Select(x => (int)x.StepType).SequenceEqual(steps.Select(x => x.StepType));
	}

	internal static bool NativeBookingSteps(EmploymentActionStepType[] steps) => steps is
		[EmploymentActionStepType.HospitalService] or
		[EmploymentActionStepType.HospitalSupplyPreparation, EmploymentActionStepType.HospitalService] or
		[EmploymentActionStepType.HospitalPatientPreparation, EmploymentActionStepType.HospitalService] or
		[EmploymentActionStepType.HospitalPatientPreparation, EmploymentActionStepType.HospitalSupplyPreparation,
			EmploymentActionStepType.HospitalService];

	internal static bool SettledBookingProvenance(EmploymentTaskProvenance provenance) =>
		provenance is { SourceKind: EmploymentTaskSourceKind.HostSystem, SourceRuleId: null, SourceGoalId: null,
			RecoveryIssue: null, RequiresExplicitRetry: false, CompletedAt: not null, UncertainFinancialSteps: null or { Count: 0 } };

	internal static void DeleteBookingWork(FuturemudDatabaseContext db, BookingWork[] work)
	{
		if (work.Length == 0) return;
		if (db.Database.CurrentTransaction is null)
			throw new InvalidOperationException("A booking and its work must be removed in the same transaction.");
		var tasks = work.Select(x => x.TaskId).ToArray();
		var plans = work.Select(x => x.PlanId).ToArray();
		if (db.EmploymentActiveTasks.Where(x => tasks.Contains(x.Id) &&
		        x.Status == (int)EmploymentTaskStatus.Completed).ExecuteDelete() != work.Length ||
		    db.EmploymentActionPlans.Where(x => plans.Contains(x.Id) && !x.ActiveTasks.Any() &&
		        !x.ScheduledTaskRules.Any() && !x.ScheduledRuleTemplates.Any() && !x.ManagerGoals.Any())
			    .ExecuteDelete() != work.Length)
			throw new InvalidOperationException("Hospital employment changed during maintenance.");
	}
}

public sealed partial class EmploymentTaskBoard
{
	// Completed bookings stay on the board until explicitly expired. Maintain the lookup at
	// the three native publication sites so a page never needs to rescan every old plan.
	private sealed class HospitalBookingIndex
	{
		private readonly Dictionary<Guid, LinkedListNode<IEmploymentActiveTask>> _tasks = [];
		private readonly Dictionary<long, (Guid Owner, IHospitalServiceRequest Request)> _claims = [];
		private readonly HashSet<Guid> _referenced = [];

		internal void Add(LinkedListNode<IEmploymentActiveTask> node)
		{
			var task = node.Value;
			foreach (var step in task.ActionPlan.Steps)
			{
				if (step is ActiveTaskAdministrationActionStep admin) _referenced.Add(admin.TaskId);
				if (EmploymentPersistenceStore.HospitalStepRequest(step) is not { } request) continue;
				if (!_claims.TryAdd(request.Id, (task.Id, request)) &&
				    (_claims[request.Id].Owner != task.Id || !ReferenceEquals(_claims[request.Id].Request, request)))
				{
					// Multiple owners cannot be expired as a private plan.
					_claims[request.Id] = (Guid.Empty, request);
				}
				if (!_tasks.TryAdd(task.Id, node) && _tasks[task.Id] != node) _referenced.Add(task.Id);
			}
		}

		internal bool Match(IHospitalServiceRequest request, out EmploymentActiveTask? task)
		{
			task = null;
			if (!_claims.TryGetValue(request.Id, out var claim)) return request.EmploymentTaskId is null;
			if (claim.Owner == Guid.Empty || claim.Owner != request.EmploymentTaskId ||
			    !ReferenceEquals(claim.Request, request) || _referenced.Contains(claim.Owner) ||
			    _tasks[claim.Owner].Value is not EmploymentActiveTask current) return false;
			task = current;
			return true;
		}

		internal void Forget(Guid taskId)
		{
			if (!_tasks.TryGetValue(taskId, out var node) || node.Value.Status != EmploymentTaskStatus.Completed) return;
			foreach (var step in node.Value.ActionPlan.Steps)
				if (EmploymentPersistenceStore.HospitalStepRequest(step) is { } request)
					_claims.Remove(request.Id);
			_tasks.Remove(taskId);
			node.List!.Remove(node);
		}
	}

	private HospitalBookingIndex? _bookings;

	private void PublishTask(IEmploymentActiveTask task)
	{
		var node = _activeTasks.AddLast(task);
		if (_host is IHospital) (_bookings ??= new HospitalBookingIndex()).Add(node);
	}

	internal bool MatchBooking(IHospitalServiceRequest request, out EmploymentActiveTask? task)
	{
		task = null;
		return _bookings is null ? request.EmploymentTaskId is null : _bookings.Match(request, out task);
	}

	internal void ForgetCompletedBooking(Guid taskId) => _bookings?.Forget(taskId);
}
