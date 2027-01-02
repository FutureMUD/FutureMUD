#nullable enable

using System;

namespace MudSharp.Models;

/// <summary>
/// One attempt by a timed bedside action. Identifiers deliberately survive
/// deletion of the dressing, healing of the wound and discharge of the patient.
/// </summary>
public class BedsideTreatment
{
	public Guid ActionId { get; set; }
	public int Step { get; set; }
	public DateTime StartedUtc { get; set; }
	public long OperatorId { get; set; }
	public long PatientId { get; set; }
	public long BodyId { get; set; }
	public long WoundId { get; set; }
	public long? BodypartId { get; set; }
	public long? HospitalRequestId { get; set; }
	public int TreatmentType { get; set; }
	public int RawDifficulty { get; set; }
	public int Difficulty { get; set; }
	public int? Outcome { get; set; }
	public int Disposition { get; set; }
	public long? ItemId { get; set; }
	public long? ComponentId { get; set; }
	public int? UsesBefore { get; set; }
	public int? UsesAfter { get; set; }
	public long? DrugId { get; set; }
	public double? ContactGrams { get; set; }
}
