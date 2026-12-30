#nullable enable

using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using Db = MudSharp.Models;

namespace MudSharp.Economy.Hospitals;

public partial class Hospital
{
	private const int RequestPageSize = 50;

	internal static MaintenanceResult PruneHistory(IFuturemud world, long cursor, DateTime cutoff, bool apply)
	{
		using var scope = FMDB.BeginIndependentScope(requireWrites: apply);
		using var handle = new FMDB();
		var db = FMDB.Context;
		if (EmploymentPersistenceStore.IndexHospitalRequests(db, cursor, apply) is { } index) return index;

		var page = db.HospitalServiceRequests.Where(x => x.Id > cursor && x.CompletedAtUtc < cutoff &&
				x.LastUpdatedAtUtc < cutoff)
			.OrderBy(x => x.Id).Select(x => x.Id).Take(RequestPageSize + 1).ToArray();
		if (page.Length == 0) return new("No more old terminal requests. End of scan.");
		var ids = page.Take(RequestPageSize).ToArray();
		var next = page.Length > RequestPageSize ? ids[^1] : 0;
		using var tx = apply ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null;
		var requests = db.HospitalServiceRequests.AsNoTracking().Where(x => ids.Contains(x.Id))
			.Include(x => x.HospitalService).ToArray();
		var hospitals = requests.Select(x => x.HospitalId).Distinct().Select(id => world.Hospitals.Get(id))
			.OfType<Hospital>().ToDictionary(x => x.Id);
		var live = requests.Select(x => hospitals.GetValueOrDefault(x.HospitalId)?._serviceRequests.GetValueOrDefault(x.Id))
			.OfType<IHospitalServiceRequest>().ToDictionary(x => x.Id);
		var patientIds = requests.Select(x => x.PatientId).Distinct().ToArray();
		var hospitalIds = hospitals.Keys.ToArray();
		var debt = db.HospitalPatientDebtAccounts.AsNoTracking()
			.Where(x => hospitalIds.Contains(x.HospitalId) && patientIds.Contains(x.PatientId))
			.ToDictionary(x => (x.HospitalId, x.PatientId));
		var effects = new HashSet<long>();
		var workers = new HashSet<Guid>();
		foreach (var effect in world.Characters.SelectMany(x => x.CombinedEffectsOfType<IEffect>()))
		{
			switch (effect)
			{
				case HospitalTreatmentPermissionEffect treatment: effects.Add(treatment.RequestId); break;
				case SurgicalProcedureEffect { HospitalRequestId: { } surgery }: effects.Add(surgery); break;
				case WoundCareAction { HospitalRequestId: { } wounds }: effects.Add(wounds); break;
				case EmploymentWorkerTaskContextEffect worker: workers.Add(worker.TaskId); break;
			}
		}

		var held = new Dictionary<string, int>();
		var expired = new List<Db.HospitalServiceRequest>();
		var work = EmploymentPersistenceStore.InspectHospitalWork(db, requests, live,
			hospitals.ToDictionary(x => x.Key, x => x.Value._employment), workers);
		if (work is null)
			return new("Hospital employment dependencies exceed the inspection limit or use an unknown board. Retained this page.", next, Retry: true);
		var coinIds = live.Values.Where(x => x.PaymentMethod == HospitalPaymentMethod.DonorPayout)
			.Select(x => HospitalPatientFlow.DonorPaymentReceipt(x).ItemId).OfType<long>().ToArray();
		var outstandingCoins = coinIds.Length == 0 ? [] :
			db.GameItems.Where(x => coinIds.Contains(x.Id)).Select(x => x.Id).ToHashSet();
		foreach (var request in requests)
		{
			var reason = Hold(request);
			if (reason is null) expired.Add(request);
			else held[reason] = held.GetValueOrDefault(reason) + 1;
		}

		string? Hold(Db.HospitalServiceRequest row)
		{
			if (!hospitals.TryGetValue(row.HospitalId, out var hospital) || !live.TryGetValue(row.Id, out var current) ||
			    !MatchesRequest(row, current) || !SettledRequest(row, cutoff)) return "incomplete or inconsistent";
			if (hospital._pendingRecoveries.GetValueOrDefault(row.PatientId)?.Id == row.Id ||
			    hospital._recoveryBarriers.Contains(row.Id) || effects.Contains(row.Id) ||
			    HospitalPatientFlow.HasUnresolvedRecovery(row.OperationalNotes)) return "treatment or recovery";
			if (KeepProcedureReceipt(current.Service.ServiceType, row.ProcedureParameters)) return "device receipt";

			if (row.DebtCharged > 0M &&
			    (!debt.TryGetValue((row.HospitalId, row.PatientId), out var saved) ||
			     saved.IsSuspended || saved.Balance > 0M || saved.LastUpdatedAtUtc >= cutoff ||
			     hospital.DebtAccountFor(row.PatientId) is not { IsSuspended: false, Changed: false } account ||
			     account.Balance != saved.Balance)) return "debt";
			if (!work.TryGetValue(row.Id, out var booking)) return "employment";
			if (row.PaymentMethod == (int)HospitalPaymentMethod.DonorPayout)
			{
				var (valid, item) = HospitalPatientFlow.DonorPaymentReceipt(current);
				if (booking is null || !valid || item is { } coin &&
				    (outstandingCoins.Contains(coin) || world.Items.Get(coin) is not null)) return "donor payment";
			}
			return null;
		}

		var bookingWork = expired.Select(x => work[x.Id]).OfType<EmploymentPersistenceStore.BookingWork>().ToArray();
		if (apply && expired.Count > 0)
		{
			ServerMaintenanceJobs.PreserveAttribution(db, expired.SelectMany(x => new[]
			{
				x.RequesterId, x.PatientId, x.AssignedEmployeeId ?? 0, x.PreparedByEmployeeId ?? 0
			}).Concat(bookingWork.Select(x => x.EmployeeId ?? 0)));
			EmploymentPersistenceStore.DeleteBookingWork(db, bookingWork);
			var remove = expired.Select(x => x.Id).ToHashSet();
			if (db.HospitalServiceRequests.Where(x => remove.Contains(x.Id)).ExecuteDelete() != remove.Count)
				throw new InvalidOperationException("A hospital request changed during maintenance.");
			tx!.Commit();
			foreach (var booking in bookingWork) booking.Board?.ForgetCompletedBooking(booking.PublicId);
			foreach (var row in expired) hospitals[row.HospitalId]._serviceRequests.Remove(row.Id);
		}

		return new($"Before {cutoff:u}, {expired.Count:N0} {"request".Pluralise(expired.Count != 1)} and " +
			$"{bookingWork.Length:N0} private booking {"task".Pluralise(bookingWork.Length != 1)} {(apply ? "removed" : "eligible")}. " +
			(held.Count > 0 ? "Held " + string.Join(", ", held.Select(x => $"{x.Key} ({x.Value:N0})")) + "." : "") +
			(next > 0 ? " More requests remain." : " End of scan."), next);
	}

	private static bool MatchesRequest(Db.HospitalServiceRequest row, IHospitalServiceRequest live) =>
		!live.Changed && live.Hospital.Id == row.HospitalId && live.Service.Id == row.HospitalServiceId &&
		(int)live.Service.ServiceType == row.HospitalService.ServiceType && row.HospitalService.HospitalId == row.HospitalId &&
		live.RequesterId == row.RequesterId && live.PatientId == row.PatientId &&
		live.AssignedEmployeeId == row.AssignedEmployeeId && live.PreparedByEmployeeId == row.PreparedByEmployeeId &&
		(int)live.Status == row.Status && (int)live.PaymentMethod == row.PaymentMethod && live.Price == row.Price &&
		live.AmountPaid == row.AmountPaid && live.DebtCharged == row.DebtCharged &&
		live.ProcedureParameters == row.ProcedureParameters && live.OperationalNotes == row.OperationalNotes &&
		live.SupplyPrepared == row.SupplyPrepared && live.OperatingTheatreRoomId == row.OperatingTheatreRoomId &&
		live.RecoveryRoomId == row.RecoveryRoomId && live.ReturnRoomId == row.ReturnRoomId &&
		live.UsedInPlaceFallback == row.UsedInPlaceFallback && SameTime(live.PreparedAt, row.PreparedAtUtc) &&
		SameTime(live.CreatedAt, row.CreatedAtUtc) && SameTime(live.CompletedAt, row.CompletedAtUtc) &&
		SameTime(live.LastUpdatedAt, row.LastUpdatedAtUtc) && live.EmploymentTaskId?.ToString("D") == row.EmploymentTaskId;

	private static bool SameTime(DateTimeOffset? current, DateTime? stored) => current.HasValue && stored.HasValue
		? Math.Abs((current.Value.UtcDateTime - stored.Value).Ticks) < 10
		: current.HasValue == stored.HasValue;

	internal static bool KeepProcedureReceipt(HospitalServiceType type, string? parameters) =>
		!Enum.IsDefined(type) || type is HospitalServiceType.ImplantProcedure or HospitalServiceType.InstallImplant or
			HospitalServiceType.RemoveImplant or HospitalServiceType.ConfigureImplantPower or
			HospitalServiceType.ConfigureImplantInterface or HospitalServiceType.InstallProsthetic ||
		HospitalImplantPlan.IsEncoded(parameters) || HospitalProstheticPlan.IsEncoded(parameters);

	internal static bool SettledRequest(Db.HospitalServiceRequest row, DateTime cutoff)
	{
		if (row.CreatedAtUtc == default || row.CompletedAtUtc is not { } completed || completed < row.CreatedAtUtc ||
		    completed >= cutoff || row.LastUpdatedAtUtc < completed || row.LastUpdatedAtUtc >= cutoff ||
		    row.PreparedAtUtc >= cutoff || row.AmountPaid < 0 || row.DebtCharged < 0 || row.Price < 0 ||
		    !Enum.IsDefined((HospitalPaymentMethod)row.PaymentMethod)) return false;
		if (row.Status != (int)HospitalServiceRequestStatus.Completed)
			return (HospitalServiceRequestStatus)row.Status is HospitalServiceRequestStatus.Declined or
				       HospitalServiceRequestStatus.Cancelled or HospitalServiceRequestStatus.Failed &&
			       row.AmountPaid == 0 && row.DebtCharged == 0 && !row.SupplyPrepared;

		return (HospitalPaymentMethod)row.PaymentMethod switch
		{
			HospitalPaymentMethod.Waived => row.AmountPaid == 0 && row.DebtCharged == 0,
			HospitalPaymentMethod.Cash or HospitalPaymentMethod.BankPaymentItem =>
				row.AmountPaid == row.Price && row.DebtCharged == 0,
			HospitalPaymentMethod.Debt => row.DebtCharged == row.Price && row.AmountPaid == 0,
			HospitalPaymentMethod.DonorPayout => row.AmountPaid == 0 && row.DebtCharged == 0 && row.Price == 0,
			_ => false
		};
	}
}

public static partial class HospitalMedicalServiceRunner
{
	// Check the actual terminal checkpoint, including the native workflow payload.
	// A "completed" task alone does not release physical supplies or a donor's payment.
	internal static bool SettledBookingStep(IHospitalServiceRequest request, EmploymentActionStepType type,
		EmploymentActionStepOperationalState state)
	{
		if (state is not { ReservationReference: null, TransactionReference: null, CraftJobReference: null,
			    LoadedAssets: null, FailureDiagnostic: null } ||
		    state.OperationalPayload is not { Length: > 0 and <= 65536 } payload) return false;

		var fields = ParsePayload(payload, out var duplicate);
		if (duplicate || fields.GetValueOrDefault("hospital") != request.Hospital.Id.ToString(CultureInfo.InvariantCulture) ||
		    fields.GetValueOrDefault("request") != request.Id.ToString(CultureInfo.InvariantCulture)) return false;

		switch (type)
		{
			case EmploymentActionStepType.HospitalPatientPreparation:
				return payload.StartsWith("hospitalpatientprep;", StringComparison.Ordinal) && fields.Count == 3 &&
				       fields.GetValueOrDefault("theatre") == request.OperatingTheatreRoomId?.ToString(CultureInfo.InvariantCulture) &&
				       request.OperatingTheatreRoomId is > 0 &&
				       state.SelectedResources == FormattableString.Invariant(
					       $"hospitalpatientprep:request={request.Id};patient={request.PatientId};theatre={request.OperatingTheatreRoomId}");
			case EmploymentActionStepType.HospitalSupplyPreparation:
				if (!request.SupplyPrepared || !payload.StartsWith("hospitalsupply;", StringComparison.Ordinal) ||
				    fields.Count != 4 || fields.GetValueOrDefault("theatre") !=
				    request.OperatingTheatreRoomId?.ToString(CultureInfo.InvariantCulture)) return false;
				if (fields.GetValueOrDefault("phase") == "staged") return state.SelectedResources is null;
				if (fields.GetValueOrDefault("phase") != "delivered" || state.SelectedResources is not { } delivery)
					return false;
				ParsePayload(delivery, out var repeated);
				return !repeated && EmploymentTaskContext.TryParseTaskItemCustody(delivery, out var operation,
					out _, out var items, out _) && operation == "deliver" && items.Length > 0;
			case EmploymentActionStepType.HospitalService:
				var selection = FormattableString.Invariant(
					$"hospitalservice:request={request.Id};patient={request.PatientId};service={request.Service.Id}");
				if (!payload.StartsWith("hospitalservice;", StringComparison.Ordinal) ||
				    fields.GetValueOrDefault("type") != request.Service.ServiceType.ToString() ||
				    fields.GetValueOrDefault("completed") is not (null or "True") ||
				    fields.Keys.Any(x => x is not ("hospital" or "request" or "type" or "completed" or
					    "done" or "charges" or "reserved" or "bloodbags")) ||
				    state.SelectedResources is not { } resources ||
				    resources != selection && !resources.StartsWith(selection + ";resource=", StringComparison.Ordinal))
					return false;
				// CompletedStep also emits a three-field checkpoint for an already finished request.
				if (!fields.ContainsKey("completed") && (fields.Count != 3 || resources != selection)) return false;
				var progress = HospitalTreatmentProgress.FromPayload(payload, request);
				if (progress.InvalidUsage || progress.Reservations.Count > 0 &&
				    progress.Reservations.Values.Sum(x => x.Amount) != request.Price) return false;
				if (request.PaymentMethod != HospitalPaymentMethod.DonorPayout)
					return request.Service.ServiceType != HospitalServiceType.BloodDonation;
				// Only the successful completion branch clears the blood workflow and records
				// the finished draw after a paid or zero-value payout. Never infer settlement
				// from the absence of a virtual cash debit, which can itself have expired.
				const string paidSuffix = ";payout=true";
				if (!resources.StartsWith(selection + ";resource=", StringComparison.Ordinal)) return false;
				var resource = resources.AsSpan(selection.Length + ";resource=".Length);
				var paid = resource.EndsWith(paidSuffix, StringComparison.Ordinal);
				if (paid) resource = resource[..^paidSuffix.Length];
				var receipt = HospitalPatientFlow.DonorPaymentReceipt(request);
				return request.Service.ServiceType == HospitalServiceType.BloodDonation &&
				       fields.GetValueOrDefault("completed") == "True" &&
				       progress.CompletedPhases.Contains(BloodDonationPhase) &&
				       long.TryParse(resource, NumberStyles.None, CultureInfo.InvariantCulture, out var bag) && bag > 0 &&
				       receipt.Valid && (!paid || receipt.ItemId.HasValue);
			default:
				return false;
		}
	}
}
