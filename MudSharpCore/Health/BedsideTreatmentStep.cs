#nullable enable

using MudSharp.Body;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Health.Wounds;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace MudSharp.Health;

// Persisted in BedsideTreatments. A claim has no known result and must never be replayed.
internal enum TreatmentDisposition
{
	Claimed = 0,
	NoMaterial = 1,
	Contact = 2,
	Discarded = 3,
	Interrupted = 4
}

internal enum TreatmentClaim { New, Completed, Uncertain }

internal interface ITreatmentJournal
{
	TreatmentClaim Claim(BedsideTreatmentStep step);
	bool Commit(BedsideTreatmentStep step);
}

/// <summary>
/// One scheduled attempt. A check is not evidence of contact. Only a wound which
/// actually uses material can commit a debit and publish a contact dose.
/// </summary>
internal sealed class BedsideTreatmentStep
{
	private readonly ITreatmentJournal _journal;
	private readonly Func<bool> _stillAuthorised;
	private bool _started;
	private bool _committing;
	private bool _committed;
	internal bool Committed => _committed;
	internal bool Interrupted { get; private set; }
	internal ICharacter Operator { get; }
	internal ICharacter Patient { get; }
	internal IBody Body { get; }
	internal SimpleOrganicWound Wound { get; }
	internal ITreatment? Supply { get; }
	internal TreatmentType Type { get; }
	internal BedsideTreatment Record { get; }
	internal IDrug? Drug { get; private set; }
	internal BedsideProtection? Protection { get; private set; }

	internal BedsideTreatmentStep(Guid actionId, int step, ICharacter medic, ICharacter patient, SimpleOrganicWound wound,
		TreatmentType type, ITreatment? supply, Difficulty raw, Difficulty difficulty, long? hospitalRequestId,
		Func<bool> stillAuthorised, ITreatmentJournal journal)
	{
		Operator = medic;
		Patient = patient;
		Body = patient.Body;
		Wound = wound;
		Supply = supply;
		_journal = journal;
		_stillAuthorised = stillAuthorised;
		Type = type;
		Record = new BedsideTreatment
		{
			ActionId = actionId, Step = step, StartedUtc = DateTime.UtcNow, OperatorId = medic.Id,
			PatientId = patient.Id, BodyId = Body.Id, WoundId = wound.Id, BodypartId = wound.Bodypart?.Id,
			HospitalRequestId = hospitalRequestId, TreatmentType = (int)type, RawDifficulty = (int)raw,
			Difficulty = (int)difficulty, ItemId = supply?.Parent.Id, ComponentId = supply?.Id,
			UsesBefore = supply?.UsesRemaining
		};
	}

	internal bool CanApply()
	{
		if (Record.RawDifficulty == (int)Difficulty.Impossible || Record.Difficulty == (int)Difficulty.Impossible ||
		    !ReferenceEquals(Patient.Body, Body) || !ReferenceEquals(Body.Actor, Patient) ||
		    !ReferenceEquals(Wound.Parent, Patient) || Wound.Bodypart?.Id != Record.BodypartId ||
		    Wound.CanBeTreated(Type) != (Difficulty)Record.RawDifficulty || !_stillAuthorised())
			return false;

		if (Supply is null)
			return Record.HospitalRequestId is null && Type is TreatmentType.Trauma or TreatmentType.Clean;

		if (Supply.UsesRemaining != Record.UsesBefore || Supply.UsesRemaining == 0 || !Supply.IsTreatmentType(Type) ||
		    Supply.Parent.Deleted || Supply.Parent.Destroyed || !Operator.Body.HeldOrWieldedItems.Contains(Supply.Parent) ||
		    !BedsideSupplies.Components(Supply.Parent).Contains(Supply) || !ItemManipulationGuard.CanManipulate(Operator, out _, Supply.Parent))
			return false;

		if (!Supply.RequiresExplicitSelection) return true;
		return Record.HospitalRequestId is null && BedsideSupplies.CanReceiveMedication(Body, Wound) &&
			Supply is TreatmentGameItemComponent { Medication: { } profile } treatment &&
			profile.Compatible(treatment.MedicationDrug);
	}

	internal bool Resolve(ICheck check) => Execute(check, discard: false);
	internal bool Discard() => Supply is not null && Execute(null, discard: true);

	private bool Execute(ICheck? check, bool discard)
	{
		if (_started) return _committed;
		_started = true;
		// A completed receipt is authoritative even if the last use deleted the item.
		switch (_journal.Claim(this))
		{
			case TreatmentClaim.Completed:
				Interrupted = Record.Disposition == (int)TreatmentDisposition.Interrupted;
				return _committed = !Interrupted;
			case TreatmentClaim.Uncertain:
				return false;
		}

		(Supply as TreatmentGameItemComponent)?.AcceptSavedBalance();
		if (!CanApply()) return Interrupt();
		if (discard)
		{
			Record.Outcome = (int)Outcome.NotTested;
			return Commit(TreatmentDisposition.Discarded);
		}

		var outcome = check!.Check(Operator, (Difficulty)Record.Difficulty).Outcome;
		Record.Outcome = (int)outcome;
		// Skill improvement, event hooks and inventory callbacks can move people or stock.
		if (outcome is < Outcome.MajorFail or > Outcome.MajorPass || !CanApply()) return Interrupt();

		Wound.TreatAtBedside(this, outcome);

		return _committed || !_committing && NoMaterial();
	}

	private bool Interrupt()
	{
		Commit(TreatmentDisposition.Interrupted);
		return false;
	}

	internal bool ApplyMaterial(BedsideProtection? protection = null)
	{
		Protection = protection;
		return Commit(Supply is null ? TreatmentDisposition.NoMaterial : TreatmentDisposition.Contact);
	}

	internal bool NoMaterial() => Commit(TreatmentDisposition.NoMaterial);

	private bool Commit(TreatmentDisposition disposition)
	{
		if (_committing || _committed) return false;
		_committing = true;
		Record.Disposition = (int)disposition;
		var spent = disposition is TreatmentDisposition.Contact or TreatmentDisposition.Discarded;
		Record.UsesAfter = spent && Record.UsesBefore > 0 ? Record.UsesBefore - 1 : Record.UsesBefore;
		if (disposition == TreatmentDisposition.Contact &&
		    Supply is TreatmentGameItemComponent { Medication: { } profile } treatment && profile.Action == Type)
		{
			Drug = treatment.MedicationDrug;
			if (!profile.Compatible(Drug)) return false;
			Record.DrugId = profile.DrugId;
			Record.ContactGrams = profile.Grams;
		}

		if (!_journal.Commit(this)) return false;
		Interrupted = disposition == TreatmentDisposition.Interrupted;
		if (Interrupted) return false;
		_committed = true;
		if (!spent) return true;
		if (Supply is TreatmentGameItemComponent component)
		{
			if (Record.UsesBefore > 0) component.PublishBalance(Record.UsesAfter!.Value, persisted: true);
			try
			{
				Protection?.Publish();
				if (Drug is not null) Body.Dose(Drug, DrugVector.Touched, Record.ContactGrams!.Value);
			}
			finally
			{
				component.FinishUse();
			}
		}
		else
		{
			Supply!.UseTreatment();
			Protection?.Publish();
		}

		return true;
	}
}
