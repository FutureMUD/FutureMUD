using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.Health;
using DbHospitalServiceRequest = MudSharp.Models.HospitalServiceRequest;

#nullable enable

namespace MudSharp.Economy.Hospitals;

public class HospitalServiceRequest : SaveableItem, IHospitalServiceRequest
{
	private ICharacter? _requester;
	private ICharacter? _patient;
	private HospitalServiceRequestStatus _status;
	private HospitalPaymentMethod _paymentMethod;
	private decimal _amountPaid;
	private decimal _debtCharged;
	private Guid? _employmentTaskId;
	private long? _assignedEmployeeId;
	private long? _operatingTheatreRoomId;
	private bool _usedInPlaceFallback;
	private bool _supplyPrepared;
	private long? _preparedByEmployeeId;
	private DateTimeOffset? _preparedAt;
	private long? _recoveryRoomRoomId;
	private long? _returnRoomId;
	private DateTimeOffset _lastUpdatedAt;
	private DateTimeOffset? _completedAt;
	private string _operationalNotes;
	private string _procedureParameters;

	public HospitalServiceRequest(IHospital hospital, IHospitalService service, ICharacter requester, ICharacter patient,
		HospitalPaymentMethod paymentMethod)
	{
		Gameworld = hospital.Gameworld;
		Hospital = hospital;
		Service = service;
		RequesterId = CharacterInstanceIdentityComparer.IdentityId(requester);
		RequesterName = requester.PersonalName.GetName(NameStyle.FullName);
		PatientId = CharacterInstanceIdentityComparer.IdentityId(patient);
		PatientName = patient.PersonalName.GetName(NameStyle.FullName);
		_requester = requester;
		_patient = patient;
		_status = HospitalServiceRequestStatus.Queued;
		_paymentMethod = paymentMethod;
		Price = HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType) ? 0M : service.Price;
		_amountPaid = 0.0M;
		_debtCharged = 0.0M;
		_returnRoomId = patient.Location?.Id;
		CreatedAt = DateTimeOffset.UtcNow;
		_lastUpdatedAt = CreatedAt;
		_operationalNotes = string.Empty;
		_procedureParameters = string.Empty;

		using (new FMDB())
		{
			var dbitem = new DbHospitalServiceRequest
			{
				HospitalId = hospital.Id,
				HospitalServiceId = service.Id,
				RequesterId = RequesterId,
				RequesterName = RequesterName,
				PatientId = PatientId,
				PatientName = PatientName,
				Status = (int)_status,
				PaymentMethod = (int)_paymentMethod,
				Price = Price,
				AmountPaid = 0.0M,
				DebtCharged = 0.0M,
				UsedInPlaceFallback = false,
				SupplyPrepared = false,
				ReturnRoomId = _returnRoomId,
				CreatedAtUtc = CreatedAt.UtcDateTime,
				LastUpdatedAtUtc = LastUpdatedAt.UtcDateTime,
				OperationalNotes = string.Empty,
				ProcedureParameters = string.Empty
			};
			FMDB.Context.HospitalServiceRequests.Add(dbitem);
			FMDB.Context.SaveChanges();
			_id = dbitem.Id;
		}
	}

	public HospitalServiceRequest(DbHospitalServiceRequest request, IHospital hospital)
	{
		Gameworld = hospital.Gameworld;
		Hospital = hospital;
		_id = request.Id;
		var plan = HospitalImplantPlan.Read(request.ProcedureParameters, hospital.Id, request.PatientId,
			request.HospitalServiceId, request.Price);
		Service = plan is null
			? hospital.Services.FirstOrDefault(x => x.Id == request.HospitalServiceId)!
			: new HospitalService(hospital, plan);
		RequesterId = request.RequesterId;
		RequesterName = request.RequesterName;
		PatientId = request.PatientId;
		PatientName = request.PatientName;
		_status = (HospitalServiceRequestStatus)request.Status;
		_paymentMethod = (HospitalPaymentMethod)request.PaymentMethod;
		Price = request.Price;
		_amountPaid = request.AmountPaid;
		_debtCharged = request.DebtCharged;
		_employmentTaskId = Guid.TryParse(request.EmploymentTaskId, out var parsedTaskId) ? parsedTaskId : null;
		_assignedEmployeeId = request.AssignedEmployeeId;
		_operatingTheatreRoomId = request.OperatingTheatreRoomId;
		_usedInPlaceFallback = request.UsedInPlaceFallback;
		_supplyPrepared = request.SupplyPrepared;
		_preparedByEmployeeId = request.PreparedByEmployeeId;
		_preparedAt = request.PreparedAtUtc.HasValue
			? new DateTimeOffset(DateTime.SpecifyKind(request.PreparedAtUtc.Value, DateTimeKind.Utc))
			: null;
		_recoveryRoomRoomId = request.RecoveryRoomId;
		_returnRoomId = request.ReturnRoomId;
		CreatedAt = new DateTimeOffset(DateTime.SpecifyKind(request.CreatedAtUtc, DateTimeKind.Utc));
		_lastUpdatedAt = new DateTimeOffset(DateTime.SpecifyKind(request.LastUpdatedAtUtc, DateTimeKind.Utc));
		_completedAt = request.CompletedAtUtc.HasValue
			? new DateTimeOffset(DateTime.SpecifyKind(request.CompletedAtUtc.Value, DateTimeKind.Utc))
			: null;
		_operationalNotes = request.OperationalNotes;
		_procedureParameters = request.ProcedureParameters;
	}

	public override string FrameworkItemType => "HospitalServiceRequest";
	public IHospital Hospital { get; }
	public IHospitalService Service { get; private set; }

	// A request queued by an older build still has keyword arguments. Bind
	// them once, before preparation, and never guess between multiple devices.
	internal bool BindLegacyImplants(ICharacter patient, out string reason)
	{
		var catalogue = new HospitalImplantCatalogue(Hospital, patient);
		if (!catalogue.TrySingle(Service, ProcedureParameters, out var plan, out reason)) return false;
		if (plan!.Total != Price)
		{
			reason = "The recorded implant charge differs from the current service. Review the booking.";
			return false;
		}

		Service = new HospitalService(Hospital, plan);
		ProcedureParameters = plan.Save();
		return true;
	}
	public long RequesterId { get; }
	public string RequesterName { get; }
	public long PatientId { get; }
	public string PatientName { get; }
	public HospitalServiceRequestStatus Status => _status;
	public HospitalPaymentMethod PaymentMethod => _paymentMethod;
	public decimal Price { get; private set; }
	public decimal AmountPaid => _amountPaid;
	public decimal DebtCharged => _debtCharged;

	public Guid? EmploymentTaskId
	{
		get => _employmentTaskId;
		set
		{
			_employmentTaskId = value;
			Touch();
		}
	}

	public long? AssignedEmployeeId
	{
		get => _assignedEmployeeId;
		set
		{
			_assignedEmployeeId = value;
			Touch();
		}
	}

	public long? OperatingTheatreRoomId
	{
		get => _operatingTheatreRoomId;
		set
		{
			_operatingTheatreRoomId = value;
			Touch();
		}
	}

	public bool UsedInPlaceFallback
	{
		get => _usedInPlaceFallback;
		set
		{
			_usedInPlaceFallback = value;
			Touch();
		}
	}

	public bool SupplyPrepared
	{
		get => _supplyPrepared;
		set
		{
			_supplyPrepared = value;
			Touch();
		}
	}

	public long? PreparedByEmployeeId
	{
		get => _preparedByEmployeeId;
		set
		{
			_preparedByEmployeeId = value;
			Touch();
		}
	}

	public DateTimeOffset? PreparedAt
	{
		get => _preparedAt;
		set
		{
			_preparedAt = value;
			Touch();
		}
	}

	public long? RecoveryRoomId
	{
		get => _recoveryRoomRoomId;
		set
		{
			_recoveryRoomRoomId = value;
			Touch();
		}
	}

	public long? ReturnRoomId
	{
		get => _returnRoomId;
		set
		{
			_returnRoomId = value;
			Touch();
		}
	}

	public DateTimeOffset CreatedAt { get; }
	public DateTimeOffset LastUpdatedAt => _lastUpdatedAt;
	public DateTimeOffset? CompletedAt => _completedAt;

	public string OperationalNotes
	{
		get => _operationalNotes;
		set
		{
			_operationalNotes = value;
			Touch();
		}
	}

	public string ProcedureParameters
	{
		get => _procedureParameters;
		set
		{
			_procedureParameters = value;
			Touch();
		}
	}

	public ICharacter? Requester => _requester ??= Gameworld.TryGetCharacter(RequesterId, true);
	public ICharacter? Patient => _patient ??= Gameworld.TryGetCharacter(PatientId, true);

	public void MarkStatus(HospitalServiceRequestStatus status, string note)
	{
		var changedStatus = _status != status;
		_status = status;
		if (changedStatus && status is HospitalServiceRequestStatus.Failed or HospitalServiceRequestStatus.Cancelled &&
		    HospitalImplantPlan.For(this) is { } plan)
		{
			note = $"{note} Completed {plan.Completed} of {plan.Steps.Length} implant procedures. " +
			       $"The fixed booking charge stands. {RetirePendingImplant(plan)}".TrimEnd();
		}

		if (!string.IsNullOrWhiteSpace(note))
		{
			_operationalNotes = string.IsNullOrWhiteSpace(OperationalNotes)
				? note
				: $"{OperationalNotes}\n{note}";
		}

		if (changedStatus && status is (HospitalServiceRequestStatus.Completed or HospitalServiceRequestStatus.Failed or
		    HospitalServiceRequestStatus.Cancelled or HospitalServiceRequestStatus.Declined))
		{
			_completedAt = DateTimeOffset.UtcNow;
		}

		Touch();
	}

	// An interrupted native effect is not re-created on restart. Reclaim only
	// the uninstalled item still in the original doctor's hands. A transferred
	// device, or an install saved before its receipt, needs human reconciliation.
	private string RetirePendingImplant(HospitalImplantPlan plan)
	{
		if (plan.Issuing)
		{
			return $"Supply of implant line {plan.Started + 1} was interrupted before its ID was recorded. Check the original doctor's inventory.";
		}

		if (plan.Started <= plan.Completed || !plan.Supplied.TryGetValue(plan.Started, out var id) ||
		    plan.Steps[plan.Started - 1] is not { Offer.Kind: SurgicalProcedureType.InstallImplant } step)
		{
			return string.Empty;
		}

		var doctor = AssignedEmployeeId is { } employee ? Gameworld.TryGetCharacter(employee, true) : null;
		var item = doctor?.Body.HeldItems.FirstOrDefault(x => x.Id == id);
		if (item is null || !step.Device.Matches(item) ||
		    item.GetItemType<IImplant>() is not { InstalledBody: null } ||
		    Patient?.Body.Implants.Any(x => x.Parent.Id == id) != false)
		{
			return $"Check the location of supplied implant #{id} before further treatment.";
		}

		item.Delete();
		return $"Retired unused implant #{id}.";
	}

	internal void RestoreUsageOnRollback()
	{
		var original = (Price, _amountPaid, _debtCharged, _lastUpdatedAt, _operationalNotes);
		Lending.LoanService.OnRollback(() =>
		{
			(Price, _amountPaid, _debtCharged, _lastUpdatedAt, _operationalNotes) = original;
			Changed = false;
			Gameworld.SaveManager.Abort(this);
		});
	}

	public void MarkCharged(decimal amountPaid, decimal debtCharged, decimal? finalPrice = null)
	{
		if (finalPrice is not null)
		{
			Price = Math.Max(0.0M, finalPrice.Value);
		}

		_amountPaid = amountPaid;
		_debtCharged = debtCharged;
		Touch();
	}

	public void MarkSuppliesPrepared(ICharacter employee, string note)
	{
		_supplyPrepared = true;
		_preparedByEmployeeId = CharacterInstanceIdentityComparer.IdentityId(employee);
		_preparedAt = DateTimeOffset.UtcNow;
		MarkStatus(HospitalServiceRequestStatus.Assigned, note);
	}

	// Read inside the serializable settlement. This protects an old unpaid
	// task snapshot from issuing a second physical pile for the same visit.
	internal bool HasDonorDebit()
	{
		using var handle = new FMDB();
		var ownerType = Hospital.FrameworkItemType;
		var hospitalId = Hospital.Id;
		var reference = FrameworkItemType;
		return FMDB.Context.VirtualCashLedgerEntries.AsNoTracking().Any(x =>
			x.OwnerType == ownerType && x.OwnerId == hospitalId && x.DestinationKind == "BloodDonor" &&
			x.ReferenceType == reference && x.ReferenceId == Id && x.Amount < 0M);
	}

	// Only used after losing the reply to COMMIT. The task GUID distinguishes this booking
	// even if a later insert reuses the request number after a database restart.
	internal bool IsBookingCommitted()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
		var task = EmploymentTaskId!.Value.ToString("D");
		return db.Database.SqlQuery<long>($"""
			SELECT Id FROM HospitalServiceRequests
			WHERE Id = {Id} AND EmploymentTaskId = {task}
			FOR UPDATE
			""").ToList().Count != 0;
	}

	// The settlement used a separate EF context. Saving an employment task
	// replaces its step rows, so the worker must not reuse the caller's old
	// row IDs on its very next MarkStep. Leave unrelated tracked work alone.
	internal void ReleaseStaleUsageRows(Guid taskId, long? accountId)
	{
		using var handle = new FMDB();
		var db = FMDB.Context;
		if (!db.Database.IsRelational())
		{
			return;
		}

		void Release(object? row)
		{
			if (row is not null && db.Entry(row).State == EntityState.Unchanged)
			{
				db.Entry(row).State = EntityState.Detached;
			}
		}

		var key = taskId.ToString("D");
		if (db.EmploymentActiveTasks.Local.FirstOrDefault(x => x.PublicId == key) is { } task)
		{
			foreach (var step in db.EmploymentActiveTaskStepStates.Local.Where(x => x.EmploymentActiveTaskId == task.Id).ToList())
			{
				Release(step);
			}

			Release(task);
		}

		Release(db.HospitalServiceRequests.Local.FirstOrDefault(x => x.Id == Id));
		Release(db.HospitalPatientDebtAccounts.Local.FirstOrDefault(x => x.Id == accountId));
		if (PaymentMethod == HospitalPaymentMethod.DonorPayout)
		{
			Release(db.VirtualCashBalances.Local.FirstOrDefault(x => x.OwnerType == Hospital.FrameworkItemType &&
				x.OwnerId == Hospital.Id && x.CurrencyId == Hospital.Currency.Id));
		}
	}

	// A request can have several charges and a failed start can reverse one.
	// After a lost commit reply, check the exact task step and receipt together.
	internal bool IsUsageCommitted(Guid taskId, int step, string payload)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
		var task = taskId.ToString("D");
		return db.Database.SqlQuery<long>($"""
			SELECT r.Id FROM HospitalServiceRequests r
			JOIN EmploymentActiveTasks t ON t.PublicId = r.EmploymentTaskId
			JOIN EmploymentActiveTaskStepStates s ON s.EmploymentActiveTaskId = t.Id
			WHERE r.Id = {Id} AND r.EmploymentTaskId = {task} AND r.Price = {Price}
			  AND r.DebtCharged = {DebtCharged} AND s.SortOrder = {step} AND s.OperationalPayload = {payload}
			FOR UPDATE
			""").ToList().Count != 0;
	}

	public override void Save()
	{
		var dbitem = FMDB.Context.HospitalServiceRequests.Find(Id);
		if (dbitem is null)
		{
			Changed = false;
			return;
		}

		dbitem.Status = (int)Status;
		dbitem.PaymentMethod = (int)PaymentMethod;
		dbitem.Price = Price;
		dbitem.AmountPaid = AmountPaid;
		dbitem.DebtCharged = DebtCharged;
		dbitem.EmploymentTaskId = EmploymentTaskId?.ToString("D");
		dbitem.AssignedEmployeeId = AssignedEmployeeId;
		dbitem.OperatingTheatreRoomId = OperatingTheatreRoomId;
		dbitem.UsedInPlaceFallback = UsedInPlaceFallback;
		dbitem.SupplyPrepared = SupplyPrepared;
		dbitem.PreparedByEmployeeId = PreparedByEmployeeId;
		dbitem.PreparedAtUtc = PreparedAt?.UtcDateTime;
		dbitem.RecoveryRoomId = RecoveryRoomId;
		dbitem.ReturnRoomId = ReturnRoomId;
		dbitem.LastUpdatedAtUtc = LastUpdatedAt.UtcDateTime;
		dbitem.CompletedAtUtc = CompletedAt?.UtcDateTime;
		dbitem.OperationalNotes = OperationalNotes;
		dbitem.ProcedureParameters = ProcedureParameters;
		Changed = false;
	}

	public string Show(ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Hospital Request #{Id.ToString("N0", actor)} - {Service.Name.ColourName()}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Hospital: {Hospital.Name.ColourName()}");
		sb.AppendLine($"Requester: {RequesterName.ColourName()} (#{RequesterId.ToString("N0", actor)})");
		sb.AppendLine($"Patient: {PatientName.ColourName()} (#{PatientId.ToString("N0", actor)})");
		sb.AppendLine($"Status: {Status.DescribeEnum().ColourName()}");
		sb.AppendLine($"Payment: {PaymentMethod.DescribeEnum().ColourName()}");
		sb.AppendLine($"Price: {Hospital.Currency.Describe(Price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
		sb.AppendLine($"Paid: {Hospital.Currency.Describe(AmountPaid, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
		sb.AppendLine($"Debt Charged: {Hospital.Currency.Describe(DebtCharged, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
		sb.AppendLine($"Task: {(EmploymentTaskId?.ToString("D").ColourValue() ?? "None".ColourError())}");
		sb.AppendLine($"Theatre: {(OperatingTheatreRoomId?.ToString("N0", actor).ColourValue() ?? (UsedInPlaceFallback ? "in-place fallback".ColourCommand() : "None".ColourError()))}");
		sb.AppendLine($"Supplies: {(SupplyPrepared ? $"prepared by #{PreparedByEmployeeId?.ToString("N0", actor) ?? "?"} at {PreparedAt?.ToString("g", actor) ?? "?"}".ColourValue() : "Not prepared".ColourError())}");
		sb.AppendLine($"Recovery Room: {(RecoveryRoomId?.ToString("N0", actor).ColourValue() ?? "None".ColourError())}");
		sb.AppendLine($"Return/Lobby Room: {(ReturnRoomId?.ToString("N0", actor).ColourValue() ?? "None".ColourError())}");
		if (HospitalProstheticPlan.For(this) is { } fitting)
		{
			sb.AppendLine($"Fitting: {fitting.Describe(actor)}");
			sb.AppendLine($"Booked fitter #{fitting.FitterId.ToString("F0", actor).ColourValue()}, procedure #{fitting.ProcedureId.ToString("F0", actor).ColourValue()}.");
		}
		else if (HospitalProstheticPlan.IsEncoded(ProcedureParameters))
		{
			sb.AppendLine("The recorded prosthetic fitting is invalid.".ColourError());
		}
		else if (HospitalImplantPlan.For(this) is { } implants)
		{
			sb.AppendLine(implants.Describe(Hospital, actor, Status));
		}
		else if (HospitalImplantPlan.IsEncoded(ProcedureParameters))
		{
			sb.AppendLine("Invalid implant booking. Review the request before further treatment.".ColourError());
		}
		else
		{
			sb.AppendLine($"Procedure Parameters: {HospitalSurgicalPlan.DescribeParameters(this)}");
		}
		sb.AppendLine($"Created: {CreatedAt.ToString("g", actor).ColourValue()}");
		sb.AppendLine($"Updated: {LastUpdatedAt.ToString("g", actor).ColourValue()}");
		sb.AppendLine($"Completed: {(CompletedAt?.ToString("g", actor).ColourValue() ?? "No".ColourError())}");
		sb.AppendLine();
		sb.AppendLine("Notes:");
		sb.AppendLine(string.IsNullOrWhiteSpace(OperationalNotes) ? "\tNone.".ColourError() : OperationalNotes.Wrap(actor.InnerLineFormatLength));
		return sb.ToString();
	}

	private void Touch()
	{
		_lastUpdatedAt = DateTimeOffset.UtcNow;
		Changed = true;
	}
}
