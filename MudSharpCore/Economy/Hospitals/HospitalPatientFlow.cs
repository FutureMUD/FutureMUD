using System.Globalization;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Construction;
using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

#nullable enable

namespace MudSharp.Economy.Hospitals;

public static class HospitalPatientFlow
{
	private const string DonationPaymentPrefix = "Donation paid with coin pile #";
	private const string StagedBelongingsNotePrefix = "Patient belongings staged for recovery: item #";
	private const string ReturnedBelongingsNotePrefix = "Patient belongings returned after treatment: item #";

	internal static bool StagePatientBelongings(IHospitalServiceRequest request, ICharacter patient, IRoom stagingRoom,
		IReadOnlyCollection<IGameItem> strippedItems)
	{
		if (strippedItems.Count == 0) return true;

		var existing = TryGetStagedBelongings(request, patient, stagingRoom);
		var pile = existing?.GetItemType<PileGameItemComponent>();
		var items = strippedItems.Where(x => x.Id != existing?.Id).DistinctBy(x => x.Id).ToList();
		if (existing is not null && pile is null) items.Add(existing);
		if (items.Count == 1 && pile is null)
		{
			items[0].SetOwner(patient);
			RecordBelongingsReference(request, items[0].Id, false);
			return true;
		}

		// Extract alone removes a room list entry but leaves the item's direct
		// location pointing to theatre. Use the normal pickup so each child
		// inherits the bundle's location, including before the first reload.
		static bool Detached(IGameItem item) =>
			ComponentItemTransfer.IsDetached(item) && !ComponentItemTransfer.HasDirectBodyCustody(item);

		var lifted = new List<IGameItem>();
		try
		{
			foreach (var item in items)
			{
				if (item.Deleted || item.Destroyed || item.ContainedIn is not null || item.InInventoryOf is not null ||
				    ComponentItemTransfer.HasDirectBodyCustody(item) || item.GetItemType<IBeltable>()?.ConnectedTo is not null ||
				    ComponentItemTransfer.DirectLocationOf(item) != stagingRoom ||
				    !stagingRoom.GameItems.Contains(item, ReferenceEqualityComparer.Instance)) return false;

				item.Get(null!);
				lifted.Add(item);
				if (!Detached(item)) return false;
			}

			// A removal event can collect the old bundle or an earlier item.
			if (!lifted.All(Detached)) return false;
			if (pile is not null)
			{
				foreach (var item in lifted)
				{
					if (!ReferenceEquals(existing, TryGetStagedBelongings(request, patient, stagingRoom)) ||
					    !Detached(item)) return false;

					pile.Put(null, item, allowMerge: false);
					if (!ReferenceEquals(item.ContainedIn, existing)) return false;
				}

				return true;
			}

			var bundle = PileGameItemComponentProto.CreateNewBundle(lifted);
			request.Hospital.Gameworld.Add(bundle);
			bundle.SetOwner(patient);
			bundle.RoomLayer = patient.RoomLayer;
			stagingRoom.Insert(bundle, true);
			RecordBelongingsReference(request, bundle.Id, false);
			return lifted.All(item => ReferenceEquals(item.ContainedIn, bundle));
		}
		finally
		{
			// On interruption only put back items with no new custodian.
			foreach (var item in lifted.Where(Detached))
			{
				stagingRoom.Insert(item, true);
			}
		}
	}

	internal static long? StagedPatientBelongingsItemId(IHospitalServiceRequest request) =>
		ReferencedItemId(request, StagedBelongingsNotePrefix);

	internal static string DonationPaymentNote(long itemId) =>
		$"{DonationPaymentPrefix}{itemId.ToString(CultureInfo.InvariantCulture)}";

	private static long? ReferencedItemId(IHospitalServiceRequest request, string prefix)
	{
		var line = (request.OperationalNotes ?? string.Empty)
			.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.LastOrDefault(x => x.StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase));

		return line is not null &&
		       long.TryParse(line[prefix.Length..], NumberStyles.Integer,
			       CultureInfo.InvariantCulture, out var itemId)
			? itemId
			: null;
	}

	private static IGameItem? TryGetStagedBelongings(IHospitalServiceRequest request, ICharacter patient, IRoom? origin)
	{
		if (StagedPatientBelongingsItemId(request) is not { } id)
		{
			return null;
		}

		// The patient or another character can collect a garment while the
		// doctor works. The request only covers the original loose item.
		if (origin is null || request.OperatingTheatreRoomId != origin.Id ||
		    origin.GameItems.FirstOrDefault(x => x.Id == id) is not { } item ||
		    item.Deleted || item.Destroyed || item.InInventoryOf is not null || item.ContainedIn is not null ||
		    ComponentItemTransfer.DirectLocationOf(item) != origin || !item.IsOwnedBy(patient))
		{
			request.MarkStatus(request.Status,
				$"Patient belongings #{id} were no longer loose in the treatment room. Check their location before collection.");
			return null;
		}

		return item;
	}

	private static void ReturnPatientBelongings(IHospitalServiceRequest request, ICharacter patient,
		IRoom? origin, IRoom destination)
	{
		if (TryGetStagedBelongings(request, patient, origin) is not { } belongings)
		{
			return;
		}

		origin!.Extract(belongings);
		belongings.RoomLayer = patient.RoomLayer;
		destination.Insert(belongings, true);
		RecordBelongingsReference(request, belongings.Id, true);
		patient.OutputHandler.Send(
			$"Your belongings have been returned here as {belongings.HowSeen(patient)}.");
	}

	// Payment commits before removal of the cannula. The donor may have
	// no free hand, or may pick up the pile before the escort. Bring only
	// the original loose, donor-owned payment along on the actual move.
	private static void ReturnDonationPayment(IHospitalServiceRequest request, ICharacter patient,
		IRoom? origin, IRoom destination)
	{
		if (request.PaymentMethod != HospitalPaymentMethod.DonorPayout ||
		    request.Service.ServiceType != HospitalServiceType.BloodDonation ||
		    request.PatientId != CharacterInstanceIdentityComparer.IdentityId(patient) ||
		    origin is null || origin == destination || patient.Location != destination ||
		    request.OperatingTheatreRoomId != origin.Id ||
		    ReferencedItemId(request, DonationPaymentPrefix) is not { } id ||
		    origin.GameItems.FirstOrDefault(x => x.Id == id) is not { } pile ||
		    pile.Deleted || pile.Destroyed || !pile.IsOwnedBy(patient) ||
		    pile.InInventoryOf is not null || pile.ContainedIn is not null ||
		    ComponentItemTransfer.DirectLocationOf(pile) != origin ||
		    pile.GetItemType<ICurrencyPile>()?.Currency != request.Hospital.Currency)
		{
			return;
		}

		origin.Extract(pile);
		pile.RoomLayer = patient.RoomLayer;
		destination.Insert(pile, true);
		if (destination.GameItems.Any(x => ReferenceEquals(x, pile)))
		{
			patient.OutputHandler.Send($"Staff have brought your donation payment to {destination.Name.ColourName()}. The coins are on the ground here.");
		}
	}

	private static void RecordBelongingsReference(IHospitalServiceRequest request, long itemId, bool returned)
	{
		var notes = (request.OperationalNotes ?? string.Empty)
			.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Where(x => !x.StartsWith(StagedBelongingsNotePrefix, StringComparison.InvariantCultureIgnoreCase) &&
			            !x.StartsWith(ReturnedBelongingsNotePrefix, StringComparison.InvariantCultureIgnoreCase))
			.ToList();
		notes.Add($"{(returned ? ReturnedBelongingsNotePrefix : StagedBelongingsNotePrefix)}{itemId.ToString(CultureInfo.InvariantCulture)}");
		request.OperationalNotes = string.Join('\n', notes);
	}

	public static bool TryReserveTreatmentLocation(IHospital hospital, IHospitalServiceRequest request,
		out IRoom? location, out string reason)
	{
		return TrySelectTreatmentLocation(hospital, request, out location, out reason, reserve: true);
	}

	internal static bool TrySelectTreatmentLocation(IHospital hospital, IHospitalServiceRequest request,
		out IRoom? location, out string reason, bool reserve)
	{
		location = null;
		reason = string.Empty;

		if (!HospitalMedicalServiceRunner.ShouldUseTreatmentTheatre(request.Service))
		{
			location = request.Patient?.Location ?? hospital.WaitingRooms.FirstOrDefault();
			return location is not null;
		}

		if (request.OperatingTheatreRoomId is { } theatreId)
		{
			var reserved = (hospital.OperatingTheatres ?? Array.Empty<IRoom>()).FirstOrDefault(x => x.Id == theatreId);
			if (reserved is null)
			{
				reason = "The reserved operating theatre is no longer configured for this hospital.";
				return false;
			}

			if (!IsTheatreAvailable(hospital, request, reserved, out reason))
			{
				return false;
			}

			location = reserved;
			return true;
		}

		foreach (var theatre in hospital.OperatingTheatres ?? Array.Empty<IRoom>())
		{
			if (!IsTheatreAvailable(hospital, request, theatre, out _))
			{
				continue;
			}

			if (reserve)
			{
				request.OperatingTheatreRoomId = theatre.Id;
				request.UsedInPlaceFallback = false;
			}

			location = theatre;
			return true;
		}

		reason = $"{hospital.Name} has no empty operating theatre for request #{request.Id.ToString("N0")}.";
		return false;
	}

	public static bool TransferForTreatment(IHospital hospital, IHospitalServiceRequest request, ICharacter employee,
		ICharacter patient, IRoom treatmentLocation, out string reason)
	{
		reason = string.Empty;
		request.ReturnRoomId ??= patient.Location?.Id;
		var patientAlreadyThere = patient.Location?.Id == treatmentLocation.Id;
		if (patientAlreadyThere && employee.Location?.Id == treatmentLocation.Id)
		{
			return true;
		}

		var origin = patient.Location ?? employee.Location;
		if (origin is not null && origin.Id != treatmentLocation.Id)
		{
			origin.HandleRoomEcho(new EmoteOutput(new Emote(
				"@ take|takes $0 into an operating theatre for treatment.", employee, patient)));
		}

		if (!patientAlreadyThere)
		{
			patient.OutputHandler.Send(
				$"You are taken into {treatmentLocation.Name.ColourName()} for hospital treatment.");
		}

		MoveCharacter(patient, treatmentLocation);
		MoveCharacter(employee, treatmentLocation);
		treatmentLocation.HandleRoomEcho(new EmoteOutput(new Emote(
			"@ arrive|arrives with $0 for hospital treatment.", employee, patient)));
		return true;
	}

	public static void TransferAfterTreatment(IHospital hospital, IHospitalServiceRequest request, ICharacter? employee,
		string auditPrefix)
	{
		if (!request.Service.RequiresRecovery)
		{
			return;
		}

		TransferToPostTreatmentDestination(hospital, request, employee, auditPrefix, true);
	}

	public static void TransferAfterFailedTreatment(IHospital hospital, IHospitalServiceRequest request,
		ICharacter? employee, string auditPrefix)
	{
		if (request.Patient is not { } patient ||
		    patient.State.HasFlag(CharacterState.Dead) || patient.State.HasFlag(CharacterState.Stasis) ||
		    request.OperatingTheatreRoomId is not { } theatreId ||
		    patient.Location?.Id != theatreId)
		{
			return;
		}

		TransferToPostTreatmentDestination(hospital, request, employee, auditPrefix, false);
	}

	private const string PendingRecovery = "Recovery on return for patient instance #";

	// The ordinary login path only needs the final line. Retention also guards malformed or
	// superseded recovery markers until there is an explicit completion note.
	internal static bool HasUnresolvedRecovery(string? notes)
	{
		if (string.IsNullOrWhiteSpace(notes)) return false;
		var pending = false;
		foreach (var line in notes.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			if (line.StartsWith(StagedBelongingsNotePrefix, StringComparison.OrdinalIgnoreCase)) return true;
			if (line.StartsWith(PendingRecovery, StringComparison.OrdinalIgnoreCase)) pending = true;
			if (line == "Hospital recovery on return checked.") pending = false;
		}
		return pending;
	}

	internal static (bool Valid, long? ItemId) DonorPaymentReceipt(IHospitalServiceRequest request)
	{
		// Gameplay can use the latest note to deliver a pile. Expiry needs an unambiguous
		// receipt for every claim, so never silently ignore a duplicate or malformed note.
		long? item = null;
		foreach (var line in (request.OperationalNotes ?? string.Empty).AsSpan().EnumerateLines())
		{
			var note = line.Trim();
			if (!note.StartsWith(DonationPaymentPrefix, StringComparison.InvariantCultureIgnoreCase)) continue;
			if (item.HasValue || !long.TryParse(note[DonationPaymentPrefix.Length..], NumberStyles.None,
				    CultureInfo.InvariantCulture, out var id) || id <= 0) return (false, null);
			item = id;
		}
		return (true, item);
	}

	internal static bool HasPendingRecovery(IHospitalServiceRequest request)
	{
		var notes = request.OperationalNotes;
		return request.Status is (HospitalServiceRequestStatus.Failed or HospitalServiceRequestStatus.Cancelled or HospitalServiceRequestStatus.Completed) &&
		       !string.IsNullOrEmpty(notes) &&
		       notes.AsSpan(notes.LastIndexOf('\n') + 1).StartsWith(PendingRecovery, StringComparison.Ordinal);
	}

	private static string RecoveryNote(ICharacter patient) =>
		$"{PendingRecovery}{patient.InstanceId.ToString(CultureInfo.InvariantCulture)}";

	internal static bool DeferRecoveryIfOffline(IHospitalServiceRequest request)
	{
		if ((!HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) &&
		     !HospitalBloodSupplies.IsBloodService(request.Service) &&
		     !HospitalSurgicalPlan.AppliesTo(request.Service) && HospitalImplantPlan.For(request) is null &&
		     !HospitalProstheticPlan.IsEncoded(request.ProcedureParameters) &&
		     request.Service.AnesthesiaCannulationProcedure is null) ||
		    request.Patient is not { IsPlayerCharacter: true, IsPrimaryInstance: true } patient ||
		    !patient.State.HasFlag(CharacterState.Stasis) || patient.State.HasFlag(CharacterState.Dead) ||
		    request.OperatingTheatreRoomId is not { } theatre || patient.Location?.Id != theatre)
		{
			return false;
		}

		request.MarkStatus(request.Status, RecoveryNote(patient));
		(request.Hospital as Hospital)?.IndexPendingRecovery(request);
		return true;
	}

	internal static void RecoverOnLogin(ICharacter patient)
	{
		if (!patient.IsPrimaryInstance || patient.State.HasFlag(CharacterState.Dead) ||
		    patient.State.HasFlag(CharacterState.Stasis))
		{
			return;
		}

		foreach (var hospital in patient.Gameworld.Hospitals.OfType<Hospital>())
		{
			hospital.RecoverReturningPatient(patient);
		}
	}

	internal static IRoom? PreparedTreatmentRoom(IHospitalServiceRequest request)
	{
		if (request.OperatingTheatreRoomId is not { } roomId)
		{
			return null;
		}

		// In-place orders record the actual hospital room when treatment starts.
		var rooms = request.UsedInPlaceFallback ? request.Hospital.Locations : request.Hospital.OperatingTheatres;
		return rooms.FirstOrDefault(x => x.Id == roomId);
	}

	internal static void RecoverReturningPatient(ICharacter patient, IHospitalServiceRequest request)
	{
		if (!HasPendingRecovery(request) ||
		    request.PatientId != CharacterInstanceIdentityComparer.IdentityId(patient) ||
		    !patient.IsPrimaryInstance || patient.State.HasFlag(CharacterState.Stasis) ||
		    patient.State.HasFlag(CharacterState.Dead))
		{
			return;
		}

		if (!request.OperationalNotes.EndsWith(RecoveryNote(patient), StringComparison.Ordinal) ||
		    PreparedTreatmentRoom(request) is not { } room || patient.Location?.Id != room.Id)
		{
			request.MarkStatus(request.Status, "Recovery on return skipped. The original patient or room changed.");
			return;
		}

		var outcome = request.Status switch
		{
			HospitalServiceRequestStatus.Cancelled => "cancelled",
			HospitalServiceRequestStatus.Completed => "completed",
			_ => "interrupted"
		};
		patient.OutputHandler.Send($"Hospital request #{request.Id.ToString("N0", patient).ColourValue()} was {outcome} while you were away. No further treatment will be charged.");
		patient.OutputHandler.Send(HospitalServiceBilling.DescribePatientReceipt(request, patient));
		TransferToPostTreatmentDestination(request.Hospital, request, null, "Hospital recovery on return",
			request.Status == HospitalServiceRequestStatus.Completed, patient);
		request.MarkStatus(request.Status, "Hospital recovery on return checked.");
	}

	private static void TransferToPostTreatmentDestination(IHospital hospital, IHospitalServiceRequest request,
		ICharacter? employee, string auditPrefix, bool completed, ICharacter? returningPatient = null)
	{
		if ((returningPatient ?? request.Patient) is not { } patient)
		{
			return;
		}

		var recoveryRoom = hospital.RecoveryRooms.FirstOrDefault();
		var destination = recoveryRoom ?? hospital.WaitingRooms.FirstOrDefault();
		if (destination is null)
		{
			request.MarkStatus(request.Status,
				$"{auditPrefix}: no recovery or waiting room was available, so the patient was left in place.");
			return;
		}

		var destinationIsRecovery = recoveryRoom is not null;
		var origin = patient.Location;
		var employeeCanEscort = employee is not null &&
		                        origin is not null &&
		                        employee.Location?.Id == origin.Id;
		if (origin is not null && origin.Id != destination.Id)
		{
			if (employeeCanEscort)
			{
				origin.HandleRoomEcho(new EmoteOutput(new Emote(
					completed
						? destinationIsRecovery
							? "@ escort|escorts $0 to recovery after treatment."
							: "@ escort|escorts $0 back to the waiting room after treatment."
						: destinationIsRecovery
							? "@ escort|escorts $0 to recovery after the procedure is abandoned."
							: "@ escort|escorts $0 back to the waiting room after the procedure is abandoned.",
					employee!, patient)));
			}
			else
			{
				origin.HandleRoomEcho(new EmoteOutput(new Emote(
					completed
						? destinationIsRecovery
							? "$0 $0|are|is taken to recovery after treatment."
							: "$0 $0|are|is escorted back to the waiting room after treatment."
						: destinationIsRecovery
							? "$0 $0|are|is taken to recovery after the procedure is abandoned."
							: "$0 $0|are|is escorted back to the waiting room after the procedure is abandoned.",
					patient, patient)));
			}
		}

		MoveCharacter(patient, destination);
		if (employeeCanEscort)
		{
			MoveCharacter(employee!, destination);
		}

		ReturnPatientBelongings(request, patient, origin, destination);
		ReturnDonationPayment(request, patient, origin, destination);

		if (destinationIsRecovery)
		{
			request.RecoveryRoomId = destination.Id;
			if (patient.IsHelpless)
			{
				PlaceOnRecoveryBed(patient, destination);
			}

			if (origin?.Id == destination.Id)
			{
				patient.OutputHandler.Send(completed
					? "Your hospital treatment is complete. You remain here for recovery."
					: "Your hospital procedure could not be completed. You remain here for recovery.");
				return;
			}

			patient.OutputHandler.Send(completed
				? $"Your hospital treatment is complete, and you are {(patient.IsHelpless ? "brought" : "escorted")} to {destination.Name.ColourName()} for recovery."
				: $"Your hospital procedure could not be completed, and you are {(patient.IsHelpless ? "brought" : "escorted")} to {destination.Name.ColourName()} for recovery.");
			destination.HandleRoomEcho(new EmoteOutput(employeeCanEscort
				? new Emote(completed
					? "@ arrive|arrives with $0 for recovery."
					: "@ arrive|arrives with $0 for recovery after an abandoned procedure.", employee!, patient)
				: new Emote(completed
					? "$0 $0|are|is brought in for recovery."
					: "$0 $0|are|is brought in for recovery after an abandoned procedure.", patient, patient)));
			return;
		}

		request.ReturnRoomId = destination.Id;
		patient.OutputHandler.Send(completed
			? $"Your hospital treatment is complete, and you are returned to {destination.Name.ColourName()}."
			: $"Your hospital procedure could not be completed, and you are returned to {destination.Name.ColourName()}.");
		destination.HandleRoomEcho(new EmoteOutput(employeeCanEscort
			? new Emote(completed
				? "@ arrive|arrives with $0 after hospital treatment."
				: "@ arrive|arrives with $0 after an abandoned hospital procedure.", employee!, patient)
			: new Emote(completed
				? "$0 $0|return|returns from hospital treatment."
				: "$0 $0|return|returns after an abandoned hospital procedure.", patient, patient)));
	}

	public static bool TryGetUnavailablePatientReason(IHospital hospital, IHospitalServiceRequest request,
		ICharacter? employee, bool requirePreparedTreatmentLocation, out string reason)
	{
		reason = string.Empty;
		if (request.Patient is not { } patient)
		{
			reason = "The patient is no longer loaded or available for treatment.";
			return true;
		}

		var patientName = patient.HowSeen(employee ?? patient, colour: false);
		if (patient.State.HasFlag(CharacterState.Dead))
		{
			reason = $"{patientName} has died and can no longer receive hospital treatment.";
			return true;
		}

		if (patient.State.HasFlag(CharacterState.Stasis))
		{
			reason = $"{patientName} is no longer present and can no longer receive hospital treatment.";
			return true;
		}

		var patientLocation = patient.Location;
		if (patientLocation is null)
		{
			reason = $"{patientName} is not presently in a known location.";
			return true;
		}

		var hospitalLocations = (hospital.Locations ?? Enumerable.Empty<IRoom>()).ToList();
		if (hospitalLocations.Any() && hospitalLocations.All(x => x.Id != patientLocation.Id))
		{
			reason = $"{patientName} is no longer in a configured location for {hospital.Name}.";
			return true;
		}

		// A bedside request has no pre-escort return room. Once its IV
		// work begins, leaving that room still breaks the physical order.
		if (requirePreparedTreatmentLocation && request.UsedInPlaceFallback &&
		    (HospitalBloodSupplies.IsBloodService(request.Service) || request.Service.AnesthesiaCannulationProcedure is not null) &&
		    request.OperatingTheatreRoomId is { } bedside && patientLocation.Id != bedside)
		{
			reason = $"{patientName} has left the room where IV care began.";
			return true;
		}

		if (requirePreparedTreatmentLocation &&
		    request.ReturnRoomId.HasValue &&
		    request.OperatingTheatreRoomId is { } theatreId &&
		    patientLocation.Id != theatreId)
		{
			var theatre = (hospital.OperatingTheatres ?? Enumerable.Empty<IRoom>()).FirstOrDefault(x => x.Id == theatreId);
			reason = theatre is null
				? $"{patientName} is no longer in the reserved operating theatre."
				: $"{patientName} is no longer in the reserved operating theatre {theatre.Name}.";
			return true;
		}

		if (employee is not null &&
		    employee.ColocatedWith(patient) &&
		    !employee.CanSee(patient))
		{
			reason = $"{employee.HowSeen(employee, colour: false)} can no longer see {patientName} to continue hospital treatment.";
			return true;
		}

		return false;
	}

	public static bool IsTheatreAvailable(IHospital hospital, IHospitalServiceRequest request, IRoom theatre,
		out string reason)
	{
		return IsTheatreAvailable(hospital, theatre, candidate => !IsSameRequest(candidate, request),
			occupant => IsRequestPatient(request, occupant), out reason);
	}

	/// <summary>
	/// Checks whether a theatre can accept a new hospital request before that request has been created. This must
	/// use the same reservation and occupant checks as the task runner, without mutating a request merely to test
	/// availability.
	/// </summary>
	public static bool IsTheatreAvailableForNewRequest(IHospital hospital, ICharacter? patient, IRoom theatre,
		out string reason)
	{
		return IsTheatreAvailable(hospital, theatre, _ => true,
			occupant => IsRequestPatient(patient, occupant), out reason);
	}

	private static bool IsTheatreAvailable(IHospital hospital, IRoom theatre,
		Func<IHospitalServiceRequest, bool> isConflictingRequest, Func<ICharacter, bool> isRequestPatient,
		out string reason)
	{
		var conflictingRequest = (hospital.ActiveServiceRequests ?? Array.Empty<IHospitalServiceRequest>())
		                                 .FirstOrDefault(x =>
			                                 isConflictingRequest(x) && x.OperatingTheatreRoomId == theatre.Id);
		if (conflictingRequest is not null)
		{
			reason = $"Operating theatre {theatre.Name} is already reserved for active hospital request #{conflictingRequest.Id.ToString("N0")}.";
			return false;
		}

		if ((theatre.Characters ?? Array.Empty<ICharacter>()).Any(x => !x.IsAdministrator() && !hospital.IsEmployee(x) && !isRequestPatient(x)))
		{
			reason = $"Operating theatre {theatre.Name} is occupied by someone unrelated to this request.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private static bool IsSameRequest(IHospitalServiceRequest request, IHospitalServiceRequest other)
	{
		if (request.Id != 0 && request.Id == other.Id)
		{
			return true;
		}

		return request.EmploymentTaskId is { } requestTaskId &&
		       other.EmploymentTaskId is { } otherTaskId &&
		       requestTaskId == otherTaskId;
	}

	private static bool IsRequestPatient(IHospitalServiceRequest request, ICharacter occupant)
	{
		if (request.Patient is { } patient &&
		    (CharacterInstanceIdentityComparer.SamePhysicalInstance(occupant, patient) ||
		     CharacterInstanceIdentityComparer.SameIdentity(occupant, patient)))
		{
			return true;
		}

		return request.PatientId > 0 &&
		       CharacterInstanceIdentityComparer.IdentityId(occupant) == request.PatientId;
	}

	private static bool IsRequestPatient(ICharacter? patient, ICharacter occupant)
	{
		return patient is not null &&
		       (CharacterInstanceIdentityComparer.SamePhysicalInstance(occupant, patient) ||
		        CharacterInstanceIdentityComparer.SameIdentity(occupant, patient));
	}

	private static void MoveCharacter(ICharacter character, IRoom destination)
	{
		if (character.Location?.Id == destination.Id)
		{
			return;
		}

		character.Location?.Leave(character);
		// An escort is a hospital transfer. Keep ordinary movement effects suppressed,
		// but queue the new room for the next save even if the patient stays still.
		destination.Enter(character, noSave: true, roomLayer: character.RoomLayer);
		character.Changed = true;
	}

	private static void PlaceOnRecoveryBed(ICharacter patient, IRoom destination)
	{
		var bed = destination.GameItems
		                     .SelectMany(x => x.DeepItems.Append(x))
		                     .DistinctBy(x => x.Id)
		                     .FirstOrDefault(x => x.CanBePositionedAgainst(PositionLyingDown.Instance, PositionModifier.On) &&
		                                          patient.CanMovePosition(PositionLyingDown.Instance, PositionModifier.On, x,
			                                          true, true));
		if (bed is null)
		{
			return;
		}

		patient.MovePosition(PositionLyingDown.Instance, PositionModifier.On, bed, null, null, true, true);
	}
}
