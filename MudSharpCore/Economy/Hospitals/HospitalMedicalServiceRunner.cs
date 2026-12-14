using System.Globalization;
using MudSharp.Body;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.Health.Wounds;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Checks;

#nullable enable

namespace MudSharp.Economy.Hospitals;

public static partial class HospitalMedicalServiceRunner
{
	private const string BloodDonationPhase = "blooddonation";
	private const string BloodTransfusionPhase = "bloodtransfusion";
	private const string BloodWorkflowStageCannulating = "cannulating";
	private const string BloodWorkflowStageDraining = "draining";
	private const string BloodWorkflowStageDripping = "dripping";
	private const string BloodWorkflowStageDecannulating = "decannulating";
	private const string BloodWorkflowStagePayingDonor = "payingdonor";
	private const double BloodWorkflowToleranceLitres = HospitalBloodSupplies.EpsilonLitres;
	internal const double MinimumBloodFractionForDonation = 0.8;

	private sealed record UsageCharge(HospitalServiceType ServiceType, int Count);
	private sealed record UsageReservation(int Count, decimal Amount);
	private enum BloodDonorPayoutResult
	{
		NotDue,
		Paid,
		ClaimPending,
		Failed
	}

	private sealed class BloodWorkflowProgress
	{
		public string Kind { get; set; } = string.Empty;
		public string Stage { get; set; } = string.Empty;
		public long? ContainerId { get; set; }
		public Guid? TransferId { get; set; }
		public long? DripId { get; set; }
		public long? CannulaId { get; set; }
		public bool HospitalInsertedCannula { get; set; }
		public bool UseSubstitute { get; set; }
		public double TargetLitres { get; set; }
		public double StartingPatientBloodLitres { get; set; }
		public double StartingContainerVolume { get; set; }
		public double StockBeforeLitres { get; set; }
		public decimal? DonorPayout { get; set; }
		public bool PayoutIssued { get; set; }
		public double CompletedLitres { get; set; }
		public HashSet<long> UsedContainerIds { get; } = new();

		public string ToPayload()
		{
			var parts = new List<string>
			{
				$"kind:{Kind}",
				$"stage:{Stage}",
				$"target:{TargetLitres.ToString("R", CultureInfo.InvariantCulture)}",
				$"startblood:{StartingPatientBloodLitres.ToString("R", CultureInfo.InvariantCulture)}",
				$"startcontainer:{StartingContainerVolume.ToString("R", CultureInfo.InvariantCulture)}",
				$"stockbefore:{StockBeforeLitres.ToString("R", CultureInfo.InvariantCulture)}",
				$"completed:{CompletedLitres.ToString("R", CultureInfo.InvariantCulture)}",
				$"inserted:{HospitalInsertedCannula.ToString(CultureInfo.InvariantCulture)}",
				$"substitute:{UseSubstitute.ToString(CultureInfo.InvariantCulture)}"
			};
			if (ContainerId is not null)
			{
				parts.Add($"container:{ContainerId.Value.ToString("F0", CultureInfo.InvariantCulture)}");
			}

			if (PayoutIssued)
			{
				parts.Add("paid:true");
			}

			if (DonorPayout is { } payout)
			{
				parts.Add($"payout:{payout.ToString(CultureInfo.InvariantCulture)}");
			}

			if (TransferId is { } transferId)
			{
				parts.Add($"meter:{transferId:N}");
			}

			if (DripId is not null)
			{
				parts.Add($"drip:{DripId.Value.ToString("F0", CultureInfo.InvariantCulture)}");
			}

			if (CannulaId is not null)
			{
				parts.Add($"cannula:{CannulaId.Value.ToString("F0", CultureInfo.InvariantCulture)}");
			}

			if (UsedContainerIds.Any())
			{
				parts.Add($"used:{UsedContainerIds.OrderBy(x => x).Select(x => x.ToString("F0", CultureInfo.InvariantCulture)).ListToCommaSeparatedValues()}");
			}

			return string.Join('|', parts);
		}

		public static BloodWorkflowProgress? FromPayload(string payload)
		{
			var parts = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);
			foreach (var part in payload.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			{
				var split = part.Split(':', 2, StringSplitOptions.TrimEntries);
				if (split.Length != 2 || !parts.TryAdd(split[0], split[1]))
				{
					return null;
				}
			}

			if (!parts.TryGetValue("kind", out var kind) ||
			    !parts.TryGetValue("stage", out var stage))
			{
				return null;
			}

			var result = new BloodWorkflowProgress
			{
				Kind = kind,
				Stage = stage
			};

			if (parts.TryGetValue("paid", out var paid))
			{
				if (paid != "true") return null;
				result.PayoutIssued = true;
			}

			if (parts.TryGetValue("payout", out var payout))
			{
				if (!decimal.TryParse(payout, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var quote) ||
				    quote < 0M)
				{
					return null;
				}

				result.DonorPayout = quote;
			}

			if (parts.TryGetValue("meter", out var meter))
			{
				if (!Guid.TryParseExact(meter, "N", out var transferId)) return null;
				result.TransferId = transferId;
			}

			static long? Id(string? text) => long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture,
				out var id) && id > 0L ? id : null;
			result.ContainerId = Id(parts.GetValueOrDefault("container"));
			result.DripId = Id(parts.GetValueOrDefault("drip"));
			result.CannulaId = Id(parts.GetValueOrDefault("cannula"));
			// Old active transfusions may lack initial volume and optional flags.
			static double Volume(string? text) => text is null ? 0.0 :
				double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
				double.IsFinite(value) && value >= 0.0 ? value : double.NaN;
			result.TargetLitres = Volume(parts.GetValueOrDefault("target"));
			result.StartingPatientBloodLitres = Volume(parts.GetValueOrDefault("startblood"));
			result.StartingContainerVolume = Volume(parts.GetValueOrDefault("startcontainer"));
			result.StockBeforeLitres = Volume(parts.GetValueOrDefault("stockbefore"));
			result.CompletedLitres = Volume(parts.GetValueOrDefault("completed"));
			if (!(result.TargetLitres > BloodWorkflowToleranceLitres) || !double.IsFinite(result.StartingPatientBloodLitres) ||
			    !double.IsFinite(result.StartingContainerVolume) || !double.IsFinite(result.StockBeforeLitres) ||
			    !double.IsFinite(result.CompletedLitres) || result.CompletedLitres > result.TargetLitres + BloodWorkflowToleranceLitres ||
			    !bool.TryParse(parts.GetValueOrDefault("inserted", "false"), out var inserted) ||
			    !bool.TryParse(parts.GetValueOrDefault("substitute", "false"), out var substitute))
			{
				return null;
			}

			result.HospitalInsertedCannula = inserted;
			result.UseSubstitute = substitute;
			if (parts.TryGetValue("used", out var used))
			{
				foreach (var token in used.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
				{
					if (Id(token) is not { } usedId || !result.UsedContainerIds.Add(usedId)) return null;
				}
			}

			return result;
		}
	}

	private sealed class HospitalTreatmentProgress
	{
		public string? ActivePhase { get; set; }
		public int ActiveExpectedCount { get; set; }
		public bool PendingStart { get; set; }
		public bool ReleasedBeforeStart { get; set; }
		public bool InvalidUsage { get; private set; }
		public HashSet<string> CompletedPhases { get; } = new(StringComparer.InvariantCultureIgnoreCase);
		public Dictionary<HospitalServiceType, int> Charges { get; } = new();
		public Dictionary<string, UsageReservation> Reservations { get; } = new(StringComparer.InvariantCultureIgnoreCase);
		public BloodWorkflowProgress? BloodWorkflow { get; set; }
		public AnaesthesiaOrder? Anaesthesia { get; set; }
		public HashSet<long> BloodBagIds { get; } = new();

		public IReadOnlyList<UsageCharge> UsageCharges =>
			Charges.Select(x => new UsageCharge(x.Key, x.Value)).ToList();

		public bool HasConsistentBlood(IHospitalServiceRequest request)
		{
			var standalone = HospitalBloodSupplies.IsBloodService(request.Service);
			if (standalone && (InvalidUsage || PendingStart || ReleasedBeforeStart || CompletedPhases.Count != 0 ||
			                   Reservations.Count != 0 || Charges.Count != 0))
			{
				return false;
			}

			if (BloodWorkflow is not { } blood)
			{
				return ActivePhase is not (BloodDonationPhase or BloodTransfusionPhase);
			}

			if (InvalidUsage || blood.Kind != ActivePhase || blood.HospitalInsertedCannula && blood.CannulaId is null ||
			    blood.Stage == BloodWorkflowStageCannulating && !blood.HospitalInsertedCannula)
			{
				return false;
			}

			if (blood.Kind == BloodDonationPhase)
			{
				if (request.Service.ServiceType != HospitalServiceType.BloodDonation || blood.UseSubstitute)
				{
					return false;
				}

				return blood.Stage switch
				{
					BloodWorkflowStageDraining or BloodWorkflowStageCannulating =>
						!blood.PayoutIssued && blood.CompletedLitres == 0.0,
					BloodWorkflowStagePayingDonor or BloodWorkflowStageDecannulating =>
						blood.CompletedLitres > 0.0 && blood.ContainerId is { } id && blood.UsedContainerIds.Contains(id) &&
						(blood.DonorPayout is null || Math.Abs(blood.CompletedLitres - blood.TargetLitres) <= BloodWorkflowToleranceLitres) &&
						(!blood.PayoutIssued || blood.DonorPayout > 0M),
					_ => false
				};
			}

			var combined = HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType);
			return blood.Kind == BloodTransfusionPhase && (request.Service.ServiceType == HospitalServiceType.BloodTransfusion || combined) &&
			       (combined || !blood.UseSubstitute) && !blood.PayoutIssued && blood.DonorPayout is null &&
			       blood.Stage is "" or BloodWorkflowStageCannulating or BloodWorkflowStageDripping or BloodWorkflowStageDecannulating;
		}

		public bool HasConsistentUsage(IHospitalServiceRequest request)
		{
			if (InvalidUsage ||
			    ReleasedBeforeStart && (ActivePhase is not null || BloodWorkflow is not null) ||
			    PendingStart && (ActivePhase is null or BloodDonationPhase ||
				                 ActivePhase == BloodTransfusionPhase && BloodWorkflow is not { Stage: "" } ||
			                     !Reservations.ContainsKey(ActivePhase)) ||
			    ActivePhase is not null && (CompletedPhases.Contains(ActivePhase) ||
			                                UsageServiceTypeForPhase(ActivePhase) == HospitalServiceType.FullTreatment) ||
			    ActivePhase is null && ActiveExpectedCount != 0)
			{
				return false;
			}

			// Old tasks may only have a "done" list, including waived care.
			// Once money is reserved the completed phases must match the bill.
			// An active reservation must never also claim to have finished.
			var billed = Reservations.Count > 0 && request.PaymentMethod != HospitalPaymentMethod.Waived;
			foreach (var phase in CompletedPhases)
			{
				var type = UsageServiceTypeForPhase(phase);
				if (type == HospitalServiceType.FullTreatment ||
				    billed && !Charges.ContainsKey(type))
				{
					return false;
				}
			}

			foreach (var type in Charges.Keys)
			{
				var phase = PhaseForUsageServiceType(type);
				if (type == HospitalServiceType.FullTreatment || UsageServiceTypeForPhase(phase) != type ||
				    !CompletedPhases.Contains(phase) ||
				    type == HospitalServiceType.BloodTransfusion && Charges[type] != 1)
				{
					return false;
				}
			}

			decimal total = 0M;
			foreach (var (phase, reservation) in Reservations)
			{
				var type = UsageServiceTypeForPhase(phase);
				if (type == HospitalServiceType.FullTreatment || reservation.Amount > decimal.MaxValue - total)
				{
					return false;
				}

				var expected = type == HospitalServiceType.BloodTransfusion ? 1 : ActiveExpectedCount;
				if (phase == ActivePhase
					    ? reservation.Count != expected
					    : !CompletedPhases.Contains(phase) || Charges.GetValueOrDefault(type) != reservation.Count)
				{
					return false;
				}

				total += reservation.Amount;
			}

			// Count-only checkpoints predate upfront reservations. Continue to
			// reconcile those once, but never reprice a damaged paid checkpoint.
			return request.DebtCharged == (request.PaymentMethod == HospitalPaymentMethod.Waived ? 0M : total) &&
			       (Reservations.Count == 0 ||
			        request.Price == total && Charges.All(x => Reservations.ContainsKey(PhaseForUsageServiceType(x.Key))));
		}

		public void CompleteActivePhase(HospitalServiceType serviceType)
		{
			if (string.IsNullOrWhiteSpace(ActivePhase))
			{
				return;
			}

			CompletedPhases.Add(ActivePhase);
			if (ActiveExpectedCount > 0)
			{
				Charges[serviceType] = Charges.GetValueOrDefault(serviceType) + ActiveExpectedCount;
			}

			ActivePhase = null;
			ActiveExpectedCount = 0;
		}

		public void AddCharge(HospitalServiceType serviceType, int count = 1)
		{
			if (count <= 0)
			{
				return;
			}

			Charges[serviceType] = Charges.GetValueOrDefault(serviceType) + count;
		}

		public void RememberBloodBags(BloodWorkflowProgress workflow)
		{
			if (workflow.ContainerId is { } containerId)
			{
				BloodBagIds.Add(containerId);
			}

			BloodBagIds.UnionWith(workflow.UsedContainerIds);
		}

		public IReadOnlyCollection<long> TrackedBloodBagIds()
		{
			var ids = BloodBagIds.ToHashSet();
			if (BloodWorkflow is not null)
			{
				if (BloodWorkflow.ContainerId is { } containerId)
				{
					ids.Add(containerId);
				}

				ids.UnionWith(BloodWorkflow.UsedContainerIds);
			}

			return ids;
		}

		public string ToPayload(IHospital hospital, IHospitalServiceRequest request, bool completed)
		{
			var parts = new List<string>
			{
				"hospitalservice",
				$"hospital={hospital.Id.ToString("F0", CultureInfo.InvariantCulture)}",
				$"request={request.Id.ToString("F0", CultureInfo.InvariantCulture)}",
				$"type={request.Service.ServiceType}",
				$"completed={completed.ToString(CultureInfo.InvariantCulture)}"
			};
			if (!string.IsNullOrWhiteSpace(ActivePhase))
			{
				parts.Add($"active={ActivePhase}");
				parts.Add($"activecount={ActiveExpectedCount.ToString("F0", CultureInfo.InvariantCulture)}");
			}

			if (PendingStart)
			{
				parts.Add("pending=true");
			}

			if (ReleasedBeforeStart)
			{
				parts.Add("released=true");
			}

			if (CompletedPhases.Any())
			{
				parts.Add($"done={CompletedPhases.OrderBy(x => x).ListToCommaSeparatedValues()}");
			}

			if (Charges.Any())
			{
				parts.Add(
					$"charges={Charges.Select(x => $"{x.Key}:{x.Value.ToString("F0", CultureInfo.InvariantCulture)}").ListToCommaSeparatedValues()}");
			}

			if (Anaesthesia is not null)
			{
				parts.Add($"anaesthesia={Anaesthesia.ToPayload()}");
			}

			if (BloodWorkflow is not null)
			{
				parts.Add($"blood={BloodWorkflow.ToPayload()}");
			}

			if (Reservations.Any())
			{
				parts.Add($"reserved={string.Join(',', Reservations.Select(x =>
					$"{x.Key}:{x.Value.Count.ToString(CultureInfo.InvariantCulture)}:{x.Value.Amount.ToString(CultureInfo.InvariantCulture)}"))}");
			}

			if (BloodBagIds.Any())
			{
				parts.Add($"bloodbags={BloodBagIds.OrderBy(x => x).Select(x => x.ToString("F0", CultureInfo.InvariantCulture)).ListToCommaSeparatedValues()}");
			}

			return string.Join(';', parts);
		}

		public static HospitalTreatmentProgress FromPayload(string? payload, IHospitalServiceRequest request)
		{
			var progress = new HospitalTreatmentProgress();
			if (string.IsNullOrWhiteSpace(payload))
			{
				return progress;
			}

			var parts = ParsePayload(payload, out var duplicateField);
			if (duplicateField || !parts.TryGetValue("request", out var requestText) ||
			    !long.TryParse(requestText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var requestId) ||
			    requestId != request.Id ||
			    parts.TryGetValue("hospital", out var host) && host != request.Hospital.Id.ToString(CultureInfo.InvariantCulture) ||
			    parts.TryGetValue("type", out var type) && type != request.Service.ServiceType.ToString())
			{
				progress.InvalidUsage = payload.StartsWith("hospitalservice;", StringComparison.OrdinalIgnoreCase);
				return progress;
			}

			if (parts.TryGetValue("anaesthesia", out var order))
			{
				// Do not let a corrupt or foreign checkpoint authorise another
				// induction or the removal of a different patient's equipment.
				var saved = AnaesthesiaOrder.Read(order);
				if (saved is not null && saved.PatientId == request.PatientId && saved.ServiceId == request.Service.Id &&
				    parts.Count == 5 && host is not null && parts.ContainsKey("type") &&
				    parts.GetValueOrDefault("completed") == bool.FalseString)
				{
					progress.Anaesthesia = saved;
				}
				else
				{
					progress.InvalidUsage = true;
				}

				return progress;
			}

			if (parts.TryGetValue("pending", out var pending))
			{
				progress.PendingStart = pending == "true";
				progress.InvalidUsage = !progress.PendingStart;
			}

			if (parts.TryGetValue("released", out var released))
			{
				progress.ReleasedBeforeStart = released == "true";
				progress.InvalidUsage |= !progress.ReleasedBeforeStart;
			}

			if (parts.TryGetValue("active", out var active))
			{
				progress.ActivePhase = active;
			}

			if (parts.TryGetValue("activecount", out var activeCount) &&
			    int.TryParse(activeCount, NumberStyles.Any, CultureInfo.InvariantCulture, out var count))
			{
				progress.ActiveExpectedCount = Math.Max(0, count);
			}

			if (parts.TryGetValue("done", out var done))
			{
				foreach (var phase in done.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
				{
					progress.InvalidUsage |= !progress.CompletedPhases.Add(phase);
				}

				// Earlier combined visits wrote both names for one IV phase.
				if (progress.CompletedPhases.Remove("transfusion"))
				{
					progress.CompletedPhases.Add(BloodTransfusionPhase);
				}
			}

			if (parts.TryGetValue("charges", out var charges))
			{
				foreach (var chargeText in charges.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
				{
					var pair = chargeText.Split(':', 2, StringSplitOptions.TrimEntries);
					if (pair.Length != 2 ||
					    !Enum.TryParse<HospitalServiceType>(pair[0], out var serviceType) ||
					    !int.TryParse(pair[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var chargeCount) ||
					    chargeCount <= 0 || !progress.Charges.TryAdd(serviceType, chargeCount))
					{
						progress.InvalidUsage = true;
					}
				}
			}

			if (parts.TryGetValue("blood", out var blood))
			{
				progress.BloodWorkflow = BloodWorkflowProgress.FromPayload(blood);
				progress.InvalidUsage |= progress.BloodWorkflow is null;
			}

			if (parts.TryGetValue("reserved", out var reserved))
			{
				foreach (var entry in reserved.Split(',', StringSplitOptions.RemoveEmptyEntries))
				{
					var fields = entry.Split(':');
					if (fields.Length != 3 ||
					    !int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var units) || units < 1 ||
					    !decimal.TryParse(fields[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount) ||
					    !progress.Reservations.TryAdd(fields[0], new UsageReservation(units, amount)))
					{
						progress.InvalidUsage = true;
					}
				}
			}

			if (parts.TryGetValue("bloodbags", out var bloodBags))
			{
				foreach (var idText in bloodBags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
				{
					if (long.TryParse(idText, NumberStyles.Any, CultureInfo.InvariantCulture, out var id))
					{
						progress.BloodBagIds.Add(id);
					}
				}
			}

			return progress;
		}
	}

	private sealed record ServiceExecutionResult(
		bool Success,
		string Message,
		string Resource,
		bool Completed = true,
		IReadOnlyList<UsageCharge>? UsageCharges = null,
		HospitalTreatmentProgress? Progress = null);

	public static bool ShouldUseTreatmentTheatre(IHospitalService service)
	{
		return service.PreferOperatingTheatre ||
		       service.ServiceType is HospitalServiceType.Stabilisation or HospitalServiceType.FullTreatment;
	}

	public static bool UsesCommandRoutedWoundCare(IHospitalService service)
	{
		return service.ServiceType is HospitalServiceType.Binding or HospitalServiceType.WoundCleaning or
			HospitalServiceType.WoundClosing or HospitalServiceType.WoundTending or HospitalServiceType.BoneRelocation or
			HospitalServiceType.Stabilisation or HospitalServiceType.FullTreatment;
	}

	public static bool CanBeRequestedStandalone(IHospitalService service)
	{
		return service.OfferingMode is HospitalServiceOfferingMode.StandaloneAndCombined or
			HospitalServiceOfferingMode.StandaloneOnly;
	}

	public static bool CanBeUsedByCombinedService(IHospitalService service)
	{
		return service.OfferingMode is HospitalServiceOfferingMode.StandaloneAndCombined or
			HospitalServiceOfferingMode.CombinedOnly;
	}

	public static bool TryResolveSurgicalProcedureForService(ICharacter employee, ICharacter patient,
		IHospitalService service, string? procedureParameters, out ISurgicalProcedure? procedure)
	{
		if (HospitalSurgicalPlan.AppliesTo(service))
		{
			procedure = HospitalServiceAvailability.EvaluateSiteProcedure(service.Hospital, service, patient,
				procedureParameters, [employee]).Surgery?.Procedure;
			return procedure is not null;
		}

		procedure = service.SurgicalProcedure;
		if (procedure is null)
		{
			procedure = ResolveSurgicalProcedureForService(employee, patient, service, procedureParameters, booking: true);
			return procedure is not null;
		}

		return CanUseProcedure(employee, patient, service, procedureParameters, procedure, booking: true);
	}

	private static bool CanUseProcedure(ICharacter employee, ICharacter patient, IHospitalService service,
		string? procedureParameters, ISurgicalProcedure procedure, bool booking)
	{
		if (booking && service.ServiceType == HospitalServiceType.DetailedExamination &&
		    procedure is MedicalExaminationProcedure examination)
		{
			return examination.CanScheduleExamination(employee, patient);
		}

		if (service.ImplantItemPrototype is not null)
		{
			return true;
		}

		var args = ServiceProcedureArguments(employee, patient, service, procedureParameters, procedure).ToArray();
		return procedure.CanPerformProcedure(employee, patient, args);
	}

	public static SurgicalProcedureType? ServiceTypeToSurgicalProcedureType(HospitalServiceType serviceType)
	{
		return serviceType switch
		{
			HospitalServiceType.Triage => SurgicalProcedureType.Triage,
			HospitalServiceType.DetailedExamination => SurgicalProcedureType.DetailedExamination,
			HospitalServiceType.ExploratorySurgery => SurgicalProcedureType.ExploratorySurgery,
			HospitalServiceType.TraumaControl => SurgicalProcedureType.TraumaControl,
			HospitalServiceType.OrganStabilisation => SurgicalProcedureType.OrganStabilisation,
			HospitalServiceType.OrganExtraction => SurgicalProcedureType.OrganExtraction,
			HospitalServiceType.OrganTransplant => SurgicalProcedureType.OrganTransplant,
			HospitalServiceType.Amputation => SurgicalProcedureType.Amputation,
			HospitalServiceType.Replantation => SurgicalProcedureType.Replantation,
			HospitalServiceType.SurgicalBoneSetting => SurgicalProcedureType.SurgicalBoneSetting,
			HospitalServiceType.Cannulation => SurgicalProcedureType.Cannulation,
			HospitalServiceType.Decannulation => SurgicalProcedureType.Decannulation,
			HospitalServiceType.InvasiveProcedureFinalisation => SurgicalProcedureType.InvasiveProcedureFinalisation,
			HospitalServiceType.InstallImplant => SurgicalProcedureType.InstallImplant,
			HospitalServiceType.RemoveImplant => SurgicalProcedureType.RemoveImplant,
			HospitalServiceType.ConfigureImplantPower => SurgicalProcedureType.ConfigureImplantPower,
			HospitalServiceType.ConfigureImplantInterface => SurgicalProcedureType.ConfigureImplantInterface,
			HospitalServiceType.InstallProsthetic => SurgicalProcedureType.InstallProsthetic,
			_ => null
		};
	}

	public static IReadOnlyCollection<TreatmentType> ImplicitTreatmentSupplyTypes(IHospitalService service)
	{
		return service.ServiceType switch
		{
			HospitalServiceType.Binding => [TreatmentType.Trauma],
			HospitalServiceType.WoundCleaning => [TreatmentType.Clean, TreatmentType.Antiseptic],
			HospitalServiceType.WoundClosing => [TreatmentType.Close],
			HospitalServiceType.WoundTending => [TreatmentType.Tend, TreatmentType.AntiInflammatory],
			_ => []
		};
	}

	public static EmploymentActionStepResult ExecuteServiceRequest(IEmploymentTaskContext context, ICharacter employee,
		IHospital hospital, IHospitalServiceRequest request)
	{
		if (request.Status == HospitalServiceRequestStatus.Completed)
		{
			return CompletedStep(request, $"Hospital request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)} has already completed.");
		}

		if (request.Status is HospitalServiceRequestStatus.Cancelled or HospitalServiceRequestStatus.Declined or HospitalServiceRequestStatus.Failed)
		{
			return EmploymentActionStepResult.Failed($"Hospital request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)} is already {request.Status.DescribeEnum()}.");
		}

		if (HospitalProstheticPlan.IsEncoded(request.ProcedureParameters) || HospitalProstheticPlan.AppliesTo(request.Service))
		{
			var problem = HospitalProstheticPlan.DispatchFailure(request);
			if (problem is null && HospitalProstheticPlan.For(request) is { } fitting)
			{
				if (fitting.Started || request.Status == HospitalServiceRequestStatus.InProgress)
				{
					var fitter = fitting.IsFitter(employee) ? employee : hospital.Gameworld.TryGetCharacter(fitting.FitterId, true);
					if (fitter?.CombinedEffectsOfType<SurgicalProcedureEffect>().Any(x => x.HospitalRequestId == request.Id &&
					        x.Procedure.Id == fitting.ProcedureId) == true)
					{
						return new EmploymentActionStepResult(true, "The fitting is still in progress.", false);
					}

					problem = "The fitting was interrupted. No attempt was repeated. Check the original device and patient.";
				}
				else if (!fitting.IsFitter(employee))
				{
					return EmploymentActionStepResult.Blocked("Only the booked fitter can perform this fitting.");
				}
			}

			if (problem is not null)
			{
				FailStagedRequest(context, employee, hospital, request, problem, $"Hospital request #{request.Id}. {problem}");
				return EmploymentActionStepResult.Failed(problem);
			}
		}

		if (HospitalImplantPlan.IsEncoded(request.ProcedureParameters) && HospitalImplantPlan.For(request) is null)
		{
			const string invalid = "The recorded implant booking is invalid. No procedure was started.";
			FailStagedRequest(context, employee, hospital, request, invalid, $"Hospital request #{request.Id}. {invalid}");
			return EmploymentActionStepResult.Failed(invalid);
		}

		if (RecoverCompletedIvSurgery(context, employee, request) is { } recovered)
		{
			return recovered;
		}

		if (request.Patient is not { } patient)
		{
			FailRequest(request, "The patient is no longer loaded or available for treatment.");
			return EmploymentActionStepResult.Failed("The hospital patient is no longer loaded or available for treatment.");
		}

		if (!employee.ColocatedWith(patient))
		{
			return EmploymentActionStepResult.Blocked("The assigned medical employee must be with the patient to perform the hospital service.");
		}

		if (request.Service.RequiredEquipment.Any() && !request.SupplyPrepared)
		{
			return EmploymentActionStepResult.Blocked("The required hospital supplies have not yet been prepared for this request.");
		}

		// The native effect owns completion. A worker can tick again before its first phase.
		if (request.Status == HospitalServiceRequestStatus.InProgress &&
		    employee.CombinedEffectsOfType<SurgicalProcedureEffect>().Any(x => x.HospitalRequestId == request.Id))
		{
			return new EmploymentActionStepResult(true, "The hospital procedure is still in progress.", false);
		}

		// Once an implant action has started, the original doctor's hands
		// and the native action are authoritative. A replacement worker
		// cannot inherit an item or replay a missing procedure.
		if (HospitalImplantPlan.For(request) is { Started: > 0 } or { Issuing: true })
		{
			var original = request.AssignedEmployeeId is { } id ? hospital.Gameworld.TryGetCharacter(id, true) : null;
			if (original?.CombinedEffectsOfType<SurgicalProcedureEffect>().Any(x => x.HospitalRequestId == request.Id) == true)
			{
				return new EmploymentActionStepResult(true, "The implant procedure is still in progress.", false);
			}

			var reason = $"The recorded implant procedure was interrupted. No procedure was repeated. {HospitalSurgicalPlan.SiteStatus(request)}".TrimEnd();
			FailStagedRequest(context, employee, hospital, request, reason, $"Hospital request #{request.Id}. {reason}");
			return EmploymentActionStepResult.Failed(reason);
		}

		request.AssignedEmployeeId = CharacterInstanceIdentityComparer.IdentityId(employee);
		if (request.Status != HospitalServiceRequestStatus.InProgress)
		{
			request.MarkStatus(HospitalServiceRequestStatus.InProgress,
				$"{employee.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)} began treatment.");
		}

		var progress = HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request);
		if (!progress.HasConsistentBlood(request))
		{
			const string conflict = "The saved IV treatment record is inconsistent. No transfer or payment was retried.";
			FailStagedRequest(context, employee, hospital, request, conflict,
				$"Conflicting IV checkpoint on hospital request #{request.Id}.");
			return EmploymentActionStepResult.Failed(conflict);
		}

		if (HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) &&
		    !progress.HasConsistentUsage(request))
		{
			const string conflict = "The saved treatment record and hospital charges do not agree. Staff must review this request.";
			StopWoundCare(employee, request);
			FailStagedRequest(context, employee, hospital, request, conflict,
				$"Conflicting usage checkpoint on hospital request #{request.Id}.");
			return EmploymentActionStepResult.Failed(conflict);
		}

		// The refund can commit just before the worker records failure or
		// cancellation. This visit is over even if the patient still needs care.
		if (progress.ReleasedBeforeStart && HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType))
		{
			const string stopped = "The hospital already released the reservation for unstarted care. No treatment was retried.";
			FailStagedRequest(context, employee, hospital, request, stopped,
				$"Closed hospital request #{request.Id} after an interrupted reservation release.");
			return EmploymentActionStepResult.Failed(stopped);
		}

		if (progress.PendingStart && progress.ActivePhase is { } pending &&
		    HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType))
		{
			StopWoundCare(employee, request);
			if (!TryReleaseBedsideReservation(context, hospital, request, progress, pending))
			{
				return new EmploymentActionStepResult(true, AwaitingUsageRelease, false);
			}

			var interrupted = $"Treatment was interrupted before {DescribePhase(pending)} started. Its reservation was released.";
			FailStagedRequest(context, employee, hospital, request, interrupted,
				$"Released unstarted {pending} reservation for hospital request #{request.Id}.");
			return EmploymentActionStepResult.Failed(interrupted);
		}

		if (progress.ActivePhase is { } phase && phase is not (BloodTransfusionPhase or BloodDonationPhase))
		{
			if (ActivePhaseEffects(employee, patient, phase).Any(x => x.HospitalRequestId == request.Id))
			{
				return new EmploymentActionStepResult(true, $"Still {DescribePhase(phase)}.", false);
			}

			var reason = $"Hospital treatment was interrupted while {DescribePhase(phase)}. No further treatment was charged.";
			FailStagedRequest(context, employee, hospital, request, reason,
				$"Interrupted hospital treatment request #{request.Id}: {reason}");
			return EmploymentActionStepResult.Failed(reason);
		}

		if (!TryReconcileUsageReservations(context, hospital, request, progress, out var creditError))
		{
			FailStagedRequest(context, employee, hospital, request, creditError,
				$"Refused unfunded hospital treatment request #{request.Id}: {creditError}");
			return EmploymentActionStepResult.Failed(creditError);
		}

		var result = request.Service.ServiceType switch
		{
			HospitalServiceType.Binding or HospitalServiceType.WoundCleaning or HospitalServiceType.WoundClosing or
				HospitalServiceType.WoundTending or HospitalServiceType.BoneRelocation =>
				PerformCommandRoutedWoundService(context, employee, patient, hospital, request, progress),
			HospitalServiceType.BoneSetting => TreatWorstBoneFracture(employee, patient, TreatmentType.SurgicalSet,
				CheckType.SurgicalSetCheck, "surgically set a fracture"),
			HospitalServiceType.SurgicalProcedure or HospitalServiceType.ImplantProcedure =>
				BeginSurgicalProcedure(context, employee, patient, hospital, request, progress),
			HospitalServiceType.BloodDonation => PerformBloodDonation(context, employee, patient, request, progress),
			HospitalServiceType.BloodTransfusion => PerformBloodTransfusion(context, employee, patient, request, progress),
			HospitalServiceType.Stabilisation or HospitalServiceType.FullTreatment =>
				PerformCombinedTreatment(context, employee, patient, hospital, request, progress),
			_ when ServiceTypeToSurgicalProcedureType(request.Service.ServiceType) is not null =>
				BeginSurgicalProcedure(context, employee, patient, hospital, request, progress),
			_ => new ServiceExecutionResult(false, "Unsupported hospital service type.", string.Empty)
		};

		if (!result.Success)
		{
			CleanupIvWorkflowForTerminalRequest(context, employee, request, result.Progress);
			var failure = $"{result.Message} {HospitalSurgicalPlan.SiteStatus(request)}".TrimEnd();
			FailRequest(request, failure);
			AnnounceRequestFailed(employee, request, failure);
			HospitalPatientFlow.TransferAfterFailedTreatment(hospital, request, employee,
				"Hospital failed-treatment recovery routing");
			return EmploymentActionStepResult.Failed(failure);
		}

		if (!result.Completed)
		{
			var state = OperationalState(hospital, request, result);
			// A long transfusion can span hundreds of worker turns. Record
			// transitions, not repeated observations of the same circuit.
			if (result.Progress?.BloodWorkflow is null && result.Progress?.Anaesthesia is null ||
			    state.OperationalPayload != CurrentOperationalPayload(context))
			{
				context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
					$"Started staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {result.Message}",
					CurrentCorrelationId(context));
			}

			return new EmploymentActionStepResult(true, result.Message, false, state);
		}

		if (!TryCompleteRequest(context, employee, hospital, request, result, out var completionMessage))
		{
			return EmploymentActionStepResult.Failed(completionMessage);
		}

		return new EmploymentActionStepResult(true, completionMessage, true, OperationalState(hospital, request, result));
	}

	public static bool CleanupIvWorkflowForTerminalRequest(IEmploymentTaskContext context, ICharacter employee,
		IHospitalServiceRequest request)
	{
		return CleanupIvWorkflowForTerminalRequest(context, employee, request, null);
	}

	private static bool CleanupIvWorkflowForTerminalRequest(IEmploymentTaskContext context, ICharacter employee,
		IHospitalServiceRequest request, HospitalTreatmentProgress? progress)
	{
		progress ??= HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request);
		if (progress.Anaesthesia is { } order)
		{
			EndAnaesthesia(context, employee, request, order, interrupted: true);
			return true;
		}

		var bagIds = progress.TrackedBloodBagIds();
		if (!bagIds.Any() && progress.BloodWorkflow is null)
		{
			return false;
		}

		if (progress.BloodWorkflow is not null && request.Patient is { } patient)
		{
			NeutralizeBloodWorkflowGear(context, employee, patient, request, progress.BloodWorkflow);
			RemoveHospitalInsertedCannula(employee, patient, progress.BloodWorkflow);
		}

		ReturnBloodBagsToSupplyRoom(context, employee, request, bagIds);
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
			$"Cleaned up IV blood workflow gear for hospital request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)} after terminal interruption.",
			CurrentCorrelationId(context));
		return true;
	}

	internal static string? InterruptedTreatmentPhase(IEmploymentTaskContext context, IHospitalServiceRequest request)
	{
		if (HospitalProstheticPlan.For(request) is { Started: true })
		{
			return "The prosthetic fitting was interrupted. No attempt was repeated.";
		}

		var progress = HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request);
		if (progress.Anaesthesia is { } order)
		{
			var stage = order.Stage == AnaesthesiaStage.Operating ? "during surgery" : "during IV preparation";
			return $"Hospital treatment was interrupted {stage}. {HospitalSurgicalPlan.SiteStatus(request)}".TrimEnd();
		}

		if (progress.BloodWorkflow is { } blood)
		{
			return blood.Stage switch
			{
				BloodWorkflowStageCannulating => "Hospital IV care was interrupted while inserting the cannula.",
				BloodWorkflowStageDraining => "The blood donation was interrupted during collection.",
				BloodWorkflowStageDripping => "The transfusion was interrupted during delivery.",
				BloodWorkflowStagePayingDonor => "The donation was interrupted after collection.",
				BloodWorkflowStageDecannulating => "Hospital IV care was interrupted while removing the cannula.",
				_ => "Hospital IV care was interrupted before the transfer began."
			};
		}

		return progress.ActivePhase is { } phase && phase is not (BloodTransfusionPhase or BloodDonationPhase)
			? $"Hospital treatment was interrupted {(progress.PendingStart ? "before" : "while")} {DescribePhase(phase)}."
			: null;
	}

	internal const string AwaitingUsageRelease =
		"The hospital could not release the reservation for unstarted care. The request remains open for another release attempt.";

	// Cancellation or a missing patient can terminate a reloaded request before
	// the doctor gets another turn. Only release a proven unstarted reservation.
	internal static bool TryReleasePendingUsage(IHospital hospital, IHospitalServiceRequest request,
		IEmploymentActiveTask? task, out bool released)
	{
		released = false;
		if (!HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) ||
		    task is not EmploymentActiveTask { NextStepIndex: >= 0 } active)
		{
			return true;
		}

		var context = new EmploymentTaskContext(hospital);
		context.HydrateTaskState(active, active.NextStepIndex);
		var progress = HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request);
		if (!progress.PendingStart || progress.ActivePhase is not { } phase ||
		    !progress.HasConsistentBlood(request) || !progress.HasConsistentUsage(request))
		{
			return true;
		}

		released = TryReleaseBedsideReservation(context, hospital, request, progress, phase);
		return released;
	}

	private static bool TryReleaseBedsideReservation(IEmploymentTaskContext context, IHospital hospital,
		IHospitalServiceRequest request, HospitalTreatmentProgress progress, string phase)
	{
		var charge = request.PaymentMethod == HospitalPaymentMethod.Waived ? 0M : progress.Reservations[phase].Amount;
		try
		{
			progress.ReleasedBeforeStart = true;
			RefundUnstartedUsagePhase(context, hospital, request, progress, phase, charge);
			return true;
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error))
		{
			// The transaction restored the pending checkpoint. Retain the job so
			// the next turn can release that amount without replaying the command.
			return false;
		}
	}

	public static bool CleanupIvWorkflowForTerminalRequest(IHospital hospital, IHospitalServiceRequest request,
		IEmploymentActiveTask? task)
	{
		if (task is not EmploymentActiveTask concrete)
		{
			return false;
		}

		var index = concrete.NextStepIndex;
		if (index < 0)
		{
			return false;
		}

		var context = new EmploymentTaskContext(hospital);
		context.HydrateTaskState(task, index);
		return BloodWorkflowDoctor(request, concrete) is { } employee &&
		       CleanupIvWorkflowForTerminalRequest(context, employee, request);
	}

	private static EmploymentActionStepResult CompletedStep(IHospitalServiceRequest request, string message)
	{
		return new EmploymentActionStepResult(true, message, true,
			new EmploymentActionStepOperationalState(
				SelectedResources: $"hospitalservice:request={request.Id.ToString("F0", CultureInfo.InvariantCulture)};patient={request.PatientId.ToString("F0", CultureInfo.InvariantCulture)};service={request.Service.Id.ToString("F0", CultureInfo.InvariantCulture)}",
				OperationalPayload: $"hospitalservice;hospital={request.Hospital.Id.ToString("F0", CultureInfo.InvariantCulture)};request={request.Id.ToString("F0", CultureInfo.InvariantCulture)};type={request.Service.ServiceType}"));
	}

	private static EmploymentActionStepOperationalState OperationalState(IHospital hospital,
		IHospitalServiceRequest request, ServiceExecutionResult result)
	{
		return new EmploymentActionStepOperationalState(
			SelectedResources: $"hospitalservice:request={request.Id.ToString("F0", CultureInfo.InvariantCulture)};patient={request.PatientId.ToString("F0", CultureInfo.InvariantCulture)};service={request.Service.Id.ToString("F0", CultureInfo.InvariantCulture)};resource={result.Resource}",
			OperationalPayload: result.Progress?.ToPayload(hospital, request, result.Completed) ??
			                    $"hospitalservice;hospital={hospital.Id.ToString("F0", CultureInfo.InvariantCulture)};request={request.Id.ToString("F0", CultureInfo.InvariantCulture)};type={request.Service.ServiceType};completed={result.Completed.ToString(CultureInfo.InvariantCulture)}");
	}

	private static bool TryCompleteRequest(IEmploymentTaskContext context, ICharacter employee, IHospital hospital,
		IHospitalServiceRequest request, ServiceExecutionResult result, out string completionMessage)
	{
		if (!TryApplyUsageBilling(context, employee, hospital, request, result, out var billingMessage))
		{
			CleanupIvWorkflowForTerminalRequest(context, employee, request);
			FailRequest(request, billingMessage);
			AnnounceRequestFailed(employee, request, billingMessage);
			HospitalPatientFlow.TransferAfterFailedTreatment(hospital, request, employee,
				"Hospital failed-treatment recovery routing");
			context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
				$"Could not bill hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {billingMessage}",
				CurrentCorrelationId(context));
			completionMessage = billingMessage;
			return false;
		}

		completionMessage = string.IsNullOrWhiteSpace(billingMessage)
			? result.Message
			: $"{result.Message}\n{billingMessage}";
		request.MarkStatus(HospitalServiceRequestStatus.Completed, completionMessage);
		ReturnBloodBagsToSupplyRoom(context, employee, request, result.Progress?.TrackedBloodBagIds() ?? []);
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
			$"Completed hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {completionMessage}",
			CurrentCorrelationId(context));
		AnnounceRequestCompleted(employee, request, request.Service.Name);
		if (HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) && request.Patient is { } patient)
		{
			patient.OutputHandler.Send(HospitalServiceBilling.DescribePatientReceipt(request, patient));
		}

		HospitalPatientFlow.TransferAfterTreatment(hospital, request, employee, "Hospital recovery routing");
		return true;
	}

	private static void AnnounceRequestCompleted(ICharacter employee, IHospitalServiceRequest request,
		string procedureName, string siteStatus = "")
	{
		if (request.Patient is not { } patient)
		{
			return;
		}

		patient.Location?.HandleRoomEcho(new EmoteOutput(new Emote(
			$"@ finish|finishes {procedureName.ColourName()} for $0.", employee, patient)));
		patient.OutputHandler.Send(string.IsNullOrEmpty(siteStatus)
			? $"Your {procedureName.ColourName()} hospital procedure is complete."
			: $"Your {procedureName.ColourName()} hospital procedure has finished. {siteStatus}");
	}

	private static void AnnounceRequestFailed(ICharacter employee, IHospitalServiceRequest request, string reason)
	{
		if (request.Patient is not { } patient)
		{
			return;
		}

		patient.Location?.HandleRoomEcho(new EmoteOutput(new Emote(
			$"@ abandon|abandons {request.Service.Name.ColourName()} for $0 before completion.", employee, patient)));
		patient.OutputHandler.Send(
			$"Your {request.Service.Name.ColourName()} hospital procedure could not be completed: {reason.ColourError()}");
		if (HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) ||
		    HospitalProstheticPlan.IsEncoded(request.ProcedureParameters))
		{
			patient.OutputHandler.Send(HospitalServiceBilling.DescribePatientReceipt(request, patient));
		}
	}

	// The procedure callback can run between worker turns. Preserve its diagnostic
	// even if returning belongings or recovery routing appends another note.
	internal const string StagedFailurePrefix = "Treatment stopped: ";

	internal static string? StagedFailureReason(IHospitalServiceRequest request) =>
		request.Status == HospitalServiceRequestStatus.Failed
			? request.OperationalNotes?.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.LastOrDefault(x => x.StartsWith(StagedFailurePrefix, StringComparison.Ordinal))?[StagedFailurePrefix.Length..]
			: null;

	private static void FailStagedRequest(IEmploymentTaskContext context, ICharacter employee, IHospital hospital,
		IHospitalServiceRequest request, string reason, string auditMessage)
	{
		CleanupIvWorkflowForTerminalRequest(context, employee, request);
		request.MarkStatus(HospitalServiceRequestStatus.Failed, StagedFailurePrefix + reason);
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee, auditMessage,
			CurrentCorrelationId(context));
		AnnounceRequestFailed(employee, request, reason);
		if (!HospitalPatientFlow.DeferRecoveryIfOffline(request))
		{
			HospitalPatientFlow.TransferAfterFailedTreatment(hospital, request, employee,
				"Hospital failed-treatment recovery routing");
		}
	}

	private static bool TryApplyUsageBilling(IEmploymentTaskContext context, ICharacter employee, IHospital hospital,
		IHospitalServiceRequest request, ServiceExecutionResult result, out string message)
	{
		message = string.Empty;
		if (!HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType))
		{
			return true;
		}

		var progress = result.Progress ?? HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request);
		var total = progress.Reservations.Values.Sum(x => x.Amount);
		request.MarkCharged(request.AmountPaid, request.DebtCharged, total);
		if (total <= 0.0M)
		{
			message = "No usage-billed hospital charge was due.";
			return true;
		}

		if (request.PaymentMethod == HospitalPaymentMethod.Waived)
		{
			context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
				$"Waived {hospital.Currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal)} usage-billed hospital charge for request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}.",
				CurrentCorrelationId(context));
			message = $"Usage-billed hospital charge of {hospital.Currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal)} was waived.";
			return true;
		}

		var details = DescribeReservedUsage(hospital, progress, employee).ListToString();
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
			$"Completed prepaid usage-billed hospital request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)} for {request.PatientName} ({details.StripANSIColour()}).",
			CurrentCorrelationId(context));
		message = $"Usage-billed hospital charge: {details}. Charged {hospital.Currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} to the patient's hospital debt account before treatment.";
		return true;
	}

	private static IEnumerable<string> DescribeReservedUsage(IHospital hospital, HospitalTreatmentProgress progress,
		ICharacter actor)
	{
		return progress.Reservations.Select(x =>
			$"{x.Value.Count.ToString("N0", actor).ColourValue()}x {UsageServiceTypeForPhase(x.Key).DescribeEnum(true).ColourName()} = {hospital.Currency.Describe(x.Value.Amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
	}

	private static bool TryReconcileUsageReservations(IEmploymentTaskContext context, IHospital hospital,
		IHospitalServiceRequest request, HospitalTreatmentProgress progress, out string message)
	{
		message = string.Empty;
		if (!HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType))
		{
			return true;
		}

		// Older task payloads contain usage counts but no price/reservation checkpoint.
		var changed = false;
		foreach (var charge in progress.Charges.Where(x => x.Value > 0))
		{
			var phase = PhaseForUsageServiceType(charge.Key);
			changed |= AddUsageQuote(hospital, progress, phase, charge.Key, charge.Value);
		}

		if (!string.IsNullOrWhiteSpace(progress.ActivePhase))
		{
			var serviceType = UsageServiceTypeForPhase(progress.ActivePhase);
			var count = serviceType == HospitalServiceType.BloodTransfusion ? 1 : progress.ActiveExpectedCount;
			changed |= AddUsageQuote(hospital, progress, progress.ActivePhase, serviceType, count);
		}

		return !changed && (request.PaymentMethod == HospitalPaymentMethod.Waived ||
		                   progress.Reservations.Values.Sum(x => x.Amount) <= request.DebtCharged) ||
		       TrySecureUsageReservations(context, hospital, request, progress, out message);
	}

	private static string PhaseForUsageServiceType(HospitalServiceType serviceType)
	{
		return serviceType switch
		{
			HospitalServiceType.Binding => "bind",
			HospitalServiceType.WoundClosing => "suture",
			HospitalServiceType.WoundCleaning => "clean",
			HospitalServiceType.WoundTending => "tend",
			HospitalServiceType.BoneRelocation => "relocate",
			HospitalServiceType.BloodTransfusion => BloodTransfusionPhase,
			_ => serviceType.ToString()
		};
	}

	private static bool AddUsageQuote(IHospital hospital, HospitalTreatmentProgress progress, string phase,
		HospitalServiceType serviceType, int count)
	{
		if (count <= 0 || progress.Reservations.ContainsKey(phase))
		{
			return false;
		}

		progress.Reservations.Add(phase,
			new UsageReservation(count, Math.Max(0.0M, HospitalServiceBilling.UnitPriceForServiceType(hospital, serviceType)) * count));
		return true;
	}

	private static bool TrySecureUsageReservations(IEmploymentTaskContext context, IHospital hospital,
		IHospitalServiceRequest request, HospitalTreatmentProgress progress, out string message)
	{
		message = string.Empty;
		var total = progress.Reservations.Values.Sum(x => x.Amount);
		var charge = request.PaymentMethod == HospitalPaymentMethod.Waived ? 0.0M : Math.Max(0.0M, total - request.DebtCharged);
		IHospitalPatientDebtAccount? account = null;
		if (charge > 0.0M)
		{
			if (!request.Service.AllowDebt || request.Patient is not { } patient)
			{
				message = "The hospital service cannot be funded from patient medical debt.";
				return false;
			}

			account = hospital.DebtAccountFor(patient, false);
			if (account is null && charge > hospital.DefaultMaximumDebt)
			{
				message = "The usage charge could not be secured. It exceeds the hospital's debt limit for a new patient.";
				return false;
			}

			if (account is not null && !account.CanCharge(charge, out message))
			{
				message = $"The hospital treatment cannot start because its usage charge could not be secured: {message}";
				return false;
			}
		}

		try
		{
			CommitUsageReservations(context, hospital, request, progress, account, charge, total,
				$"Usage-billed hospital service {request.Service.Name} for request #{request.Id}");
			return true;
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error))
		{
			message = "The hospital could not save the usage charge. No new treatment started.";
			return false;
		}
	}

	private static void CommitUsageReservations(IEmploymentTaskContext context, IHospital hospital,
		IHospitalServiceRequest request, HospitalTreatmentProgress progress, IHospitalPatientDebtAccount? account,
		decimal change, decimal total, string reference)
	{
		if (context is not EmploymentTaskContext { CurrentTask: EmploymentActiveTask task } concrete)
		{
			throw new InvalidOperationException("Usage billing requires an active hospital employment task.");
		}

		var step = concrete.CurrentStepIndex;
		var payload = progress.ToPayload(hospital, request, false);
		using var caller = new FMDB();
		LoanService.GuardedTransaction(hospital.Gameworld, () =>
		{
			if (change > 0M)
			{
				account ??= hospital.DebtAccountFor(request.Patient!, true)
					?? throw new InvalidOperationException("The patient's account could not be opened.");
				account.Charge(change, reference);
			}
			else if (change < 0M)
			{
				if (account is null)
				{
					throw new InvalidOperationException("The charged hospital account is no longer available.");
				}

				account.Pay(-change, reference);
			}

			(request as HospitalServiceRequest)?.RestoreUsageOnRollback();
			request.MarkCharged(request.AmountPaid, request.DebtCharged + change, total);
			account?.Save();
			request.Save();
			LoanService.OnRollback(task.CaptureStepRollback(step));
			task.MarkStep(step, EmploymentActionStepStatus.InProgress,
				new EmploymentActionStepOperationalState(OperationalPayload: payload));
			return payload;
		}, saved => request is HospitalServiceRequest receipt && receipt.IsUsageCommitted(task.Id, step, saved));

		if (request is HospitalServiceRequest committed)
		{
			committed.ReleaseStaleUsageRows(task.Id, account?.Id);
		}
	}

	private static void RefundUnstartedUsagePhase(IEmploymentTaskContext context, IHospital hospital,
		IHospitalServiceRequest request, HospitalTreatmentProgress progress, string phase, decimal charge)
	{
		progress.Reservations.Remove(phase);
		if (phase == BloodTransfusionPhase)
		{
			if (progress.BloodWorkflow is { } workflow)
			{
				progress.RememberBloodBags(workflow);
			}

			progress.BloodWorkflow = null;
		}

		progress.ActivePhase = null;
		progress.ActiveExpectedCount = 0;
		progress.PendingStart = false;
		var account = charge > 0.0M ? hospital.DebtAccountFor(request.PatientId) : null;
		CommitUsageReservations(context, hospital, request, progress, account, -charge,
			progress.Reservations.Values.Sum(x => x.Amount),
			$"Hospital treatment phase {phase} could not start for request #{request.Id}");
	}

	private static ServiceExecutionResult TreatWorstWound(ICharacter employee,
		ICharacter patient, TreatmentType treatment, CheckType checkType, Func<IWound, bool> filter, string description)
	{
		var wound = patient.VisibleWounds(employee, WoundExaminationType.Examination)
		                   .Where(filter)
		                   .Where(x => x.CanBeTreated(treatment) != Difficulty.Impossible)
		                   .OrderByDescending(x => x.Severity)
		                   .ThenBy(x => x.CanBeTreated(treatment))
		                   .FirstOrDefault();
		if (wound is null)
		{
			return new ServiceExecutionResult(false, $"{patient.HowSeen(employee, true)} has no visible wounds that can be {treatment.Describe().ToLowerInvariant()}.", string.Empty);
		}

		var treatmentItem = BestTreatmentItem(employee, treatment, wound.CanBeTreated(treatment));
		var outcome = employee.Gameworld.GetCheck(checkType).Check(employee, wound.CanBeTreated(treatment), patient);
		wound.Treat(employee, treatment, treatmentItem, outcome.Outcome, false);
		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} {description} for {patient.HowSeen(employee)} with {outcome.Outcome.DescribeEnum()} outcome.",
			wound.Id.ToString("F0", CultureInfo.InvariantCulture));
	}

	private static ServiceExecutionResult CleanWorstWound(ICharacter employee, ICharacter patient)
	{
		var wounds = patient.VisibleWounds(employee, WoundExaminationType.Examination)
		                    .Where(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible ||
		                                x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible)
		                    .ToList();
		if (!wounds.Any())
		{
			return new ServiceExecutionResult(false, $"{patient.HowSeen(employee, true)} has no visible wounds that can benefit from cleaning.", string.Empty);
		}

		var antiseptic = wounds
		                .Where(x => x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible)
		                .OrderByDescending(x => x.Severity)
		                .ThenBy(x => x.CanBeTreated(TreatmentType.Antiseptic))
		                .FirstOrDefault();
		if (antiseptic is not null)
		{
			var treatmentItem = BestTreatmentItem(employee, TreatmentType.Antiseptic,
				antiseptic.CanBeTreated(TreatmentType.Antiseptic));
			if (treatmentItem is not null)
			{
				var outcome = employee.Gameworld.GetCheck(CheckType.CleanWoundCheck)
				                      .Check(employee, antiseptic.CanBeTreated(TreatmentType.Antiseptic), patient);
				antiseptic.Treat(employee, TreatmentType.Antiseptic, treatmentItem, outcome.Outcome, false);
				return new ServiceExecutionResult(true,
					$"{employee.HowSeen(employee, true)} treated a visible wound on {patient.HowSeen(employee)} with antiseptic care and {outcome.Outcome.DescribeEnum()} outcome.",
					antiseptic.Id.ToString("F0", CultureInfo.InvariantCulture));
			}
		}

		var wound = wounds
		           .Where(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible)
		           .OrderByDescending(x => x.Severity)
		           .ThenBy(x => x.CanBeTreated(TreatmentType.Clean))
		           .FirstOrDefault();
		if (wound is null)
		{
			return new ServiceExecutionResult(false, $"{patient.HowSeen(employee, true)} needs antiseptic treatment, but the employee has no antiseptic supplies.", string.Empty);
		}

		var cleanOutcome = employee.Gameworld.GetCheck(CheckType.CleanWoundCheck)
		                           .Check(employee, wound.CanBeTreated(TreatmentType.Clean), patient);
		wound.Treat(employee, TreatmentType.Clean, BestTreatmentItem(employee, TreatmentType.Clean,
			wound.CanBeTreated(TreatmentType.Clean)), cleanOutcome.Outcome, false);
		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} cleaned a visible wound on {patient.HowSeen(employee)} with {cleanOutcome.Outcome.DescribeEnum()} outcome.",
			wound.Id.ToString("F0", CultureInfo.InvariantCulture));
	}

	private static ServiceExecutionResult TendWorstWound(ICharacter employee, ICharacter patient)
	{
		var wound = patient.VisibleWounds(employee, WoundExaminationType.Examination)
		                   .Where(x => x.CanBeTreated(TreatmentType.Tend) != Difficulty.Impossible)
		                   .OrderByDescending(x => x.Severity)
		                   .ThenBy(x => x.CanBeTreated(TreatmentType.Tend))
		                   .FirstOrDefault();
		if (wound is not null)
		{
			return TreatWorstWound(employee, patient, TreatmentType.Tend, CheckType.TendWoundCheck,
				x => x.Id == wound.Id, "tended a wound");
		}

		return TreatWorstWound(employee, patient, TreatmentType.AntiInflammatory, CheckType.CleanWoundCheck,
			x => true, "provided anti-inflammatory wound care");
	}

	private static ServiceExecutionResult TreatWorstBoneFracture(ICharacter employee,
		ICharacter patient, TreatmentType treatment, CheckType checkType, string description)
	{
		var wound = patient.Wounds
		                   .OfType<BoneFracture>()
		                   .Where(x => x.CanBeTreated(treatment) != Difficulty.Impossible)
		                   .OrderByDescending(x => x.Severity)
		                   .ThenBy(x => x.CanBeTreated(treatment))
		                   .FirstOrDefault();
		if (wound is null)
		{
			return new ServiceExecutionResult(false, $"{patient.HowSeen(employee, true)} has no fractures that can be {treatment.Describe().ToLowerInvariant()}.", string.Empty);
		}

		var outcome = employee.Gameworld.GetCheck(checkType).Check(employee, wound.CanBeTreated(treatment), patient);
		wound.Treat(employee, treatment, null, outcome.Outcome, false);
		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} {description} for {patient.HowSeen(employee)} with {outcome.Outcome.DescribeEnum()} outcome.",
			wound.Id.ToString("F0", CultureInfo.InvariantCulture));
	}

	private static ServiceExecutionResult PerformCommandRoutedWoundService(IEmploymentTaskContext context, ICharacter employee, ICharacter patient,
		IHospital hospital, IHospitalServiceRequest request, HospitalTreatmentProgress progress)
	{
		var type = request.Service.ServiceType;
		var phase = PhaseForUsageServiceType(type);
		return progress.CompletedPhases.Contains(phase)
			? CompleteCommandRoutedService(employee, patient, hospital, request, progress)
			: TryStartTreatmentPhase(context, employee, patient, hospital, request, progress, phase, type);
	}

	private static ServiceExecutionResult PerformCombinedTreatment(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospital hospital, IHospitalServiceRequest request, HospitalTreatmentProgress progress)
	{
		var type = request.Service.ServiceType;
		if (progress.BloodWorkflow is null)
		{
			foreach (var component in HospitalServiceBilling.BedsideComponents(hospital, type))
			{
				var phase = PhaseForUsageServiceType(component.ServiceType);
				if (progress.CompletedPhases.Contains(phase) || ExpectedTreatmentCount(employee, patient, phase) <= 0)
				{
					continue;
				}

				var stock = EmploymentWorkerItemLocator.HeldOrWieldedItems(employee)
					.Concat(employee.Location.GameItems)
					.SelectMany(DeepItemsOrSelf)
					.Where(item => employee.CanReachItem(item).Truth)
					.ToList();
				var plan = new Dictionary<long, List<TreatmentType>>();
				// Plan ahead when stock allows. A later shortage must not block
				// starting a currently funded and fully stocked phase.
				if (!HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(hospital, request.Service, patient,
					    stock, out _, out _, doctor: employee, plannedUses: plan) &&
				    !HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(hospital, request.Service, patient,
					    stock, out _, out var missing, component, employee, plan))
				{
					return new ServiceExecutionResult(false, $"Treatment stopped before charging: {missing}.",
						string.Empty, Progress: progress);
				}

				return TryStartTreatmentPhase(context, employee, patient, hospital, request, progress, phase,
					component.ServiceType, plan);
			}
		}

		if (progress.BloodWorkflow is not null ||
		    (!progress.CompletedPhases.Contains(BloodTransfusionPhase) && NeedsCombinedTransfusion(hospital, type, patient)))
		{
			var transfusion = PerformBloodTransfusion(context, employee, patient, request, progress, true);
			if (!transfusion.Success || !transfusion.Completed)
			{
				return transfusion;
			}

			progress.AddCharge(HospitalServiceType.BloodTransfusion);
		}

		if (progress.CompletedPhases.Count == 0)
		{
			var reason = type == HospitalServiceType.Stabilisation
				? $"{patient.HowSeen(employee, true)} has no visible immediately life-threatening wounds or blood loss that this service can stabilise."
				: $"{patient.HowSeen(employee, true)} has no visible wounds, fractures or blood loss that this service can treat.";
			return new ServiceExecutionResult(false, reason, string.Empty, Progress: progress);
		}

		return CompleteCommandRoutedService(employee, patient, hospital, request, progress);
	}

	internal static bool NeedsCombinedTransfusion(IHospital hospital, HospitalServiceType type, ICharacter patient) =>
		HospitalServiceBilling.CombinedComponent(hospital, HospitalServiceType.BloodTransfusion) is not null &&
		patient.Body.TotalBloodVolumeLitres > 0.0 &&
		patient.Body.CurrentBloodVolumeLitres < patient.Body.TotalBloodVolumeLitres *
		(type == HospitalServiceType.Stabilisation ? 0.75 : 1.0);

	private static ServiceExecutionResult TryStartTreatmentPhase(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospital hospital, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		string phase, HospitalServiceType usageServiceType, Dictionary<long, List<TreatmentType>>? plan = null)
	{
		var expectedCount = ExpectedTreatmentCount(employee, patient, phase);
		if (expectedCount <= 0)
		{
			return new ServiceExecutionResult(false, NoValidTreatmentMessage(employee, patient, usageServiceType),
				string.Empty, Progress: progress);
		}

		if (!TryBuildTreatmentCommand(employee, patient, phase, out var command, out var reason))
		{
			return new ServiceExecutionResult(false, reason, string.Empty, Progress: progress);
		}

		var usageBilled = HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType);
		var newlyReserved = usageBilled && !progress.Reservations.ContainsKey(phase);
		var awaitingRelease = false;
		if (newlyReserved)
		{
			progress.ActivePhase = phase;
			progress.ActiveExpectedCount = expectedCount;
			progress.PendingStart = true;
			AddUsageQuote(hospital, progress, phase, usageServiceType, expectedCount);
			if (!TrySecureUsageReservations(context, hospital, request, progress, out var creditError))
			{
				progress.PendingStart = false;
				progress.Reservations.Remove(phase);
				progress.ActivePhase = null;
				progress.ActiveExpectedCount = 0;
				return new ServiceExecutionResult(false, creditError, string.Empty, Progress: progress);
			}
		}

		// Permission is needed only while the native command checks consent. Do not
		// leave a general grant for further medical commands after this invocation.
		var existing = ActivePhaseEffects(employee, patient, phase).ToHashSet();
		var permission = new HospitalTreatmentPermissionEffect(patient, employee, request);
		WoundCareAction? started = null;
		try
		{
			patient.AddEffect(permission);
			if (employee.CommandTree.Commands.Execute(employee, command, employee.State, employee.PermissionLevel,
				    employee.OutputHandler))
			{
				started = ActivePhaseEffects(employee, patient, phase).FirstOrDefault(x => !existing.Contains(x));
			}

			if (started is not null && progress.PendingStart)
			{
				// The delayed action cannot run until this command returns. If its
				// acknowledgement cannot commit, stop it and release the reservation.
				progress.PendingStart = false;
				try
				{
					CommitUsageReservations(context, hospital, request, progress, null, 0M, request.Price, string.Empty);
				}
				catch (Exception error) when (LoanService.IsDatabaseFailure(error))
				{
					started = null;
				}
			}
		}
		finally
		{
			patient.RemoveEffect(permission, true);
			if (started is null)
			{
				foreach (var action in ActivePhaseEffects(employee, patient, phase).Except(existing).ToList())
				{
					employee.RemoveEffect(action, true);
				}

				if (newlyReserved)
				{
					awaitingRelease = !TryReleaseBedsideReservation(context, hospital, request, progress, phase);
				}
			}
		}

		if (awaitingRelease)
		{
			return new ServiceExecutionResult(true, AwaitingUsageRelease, phase, false,
				Progress: HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request));
		}

		if (started is null)
		{
			return new ServiceExecutionResult(false,
				$"{employee.HowSeen(employee, true)} could not start {DescribePhase(phase)} for {patient.HowSeen(employee)}.",
				string.Empty, Progress: progress);
		}

		progress.ActivePhase = phase;
		progress.ActiveExpectedCount = expectedCount;
		started.HospitalRequestId = request.Id;
		started.PlannedUses = plan;
		if (context is EmploymentTaskContext { CurrentTask: EmploymentActiveTask task } concrete)
		{
			var stepIndex = concrete.CurrentStepIndex;
			started.OnTreatmentFinished = () => RecordFinishedPhase(task, stepIndex, hospital, request, phase);
		}

		if (usageBilled)
		{
			var reservation = progress.Reservations[phase];
			var total = hospital.Currency.Describe(reservation.Amount, CurrencyDescriptionPatternType.ShortDecimal);
			var action = request.PaymentMethod == HospitalPaymentMethod.Waived ? "waived" : "charged";
			var receipt = $"{reservation.Count.ToString("N0", patient)}x {usageServiceType.DescribeEnum(true)} started. {total} {action}.";
			request.MarkStatus(HospitalServiceRequestStatus.InProgress, receipt.StripANSIColour());
			patient.OutputHandler.Send($"Hospital request #{request.Id.ToString("N0", patient).ColourValue()} - {receipt}");
		}

		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} began {DescribePhase(phase)} for {patient.HowSeen(employee)}.",
			phase,
			false,
			Progress: progress);
	}

	private static ServiceExecutionResult CompleteCommandRoutedService(ICharacter employee, ICharacter patient,
		IHospital hospital, IHospitalServiceRequest request, HospitalTreatmentProgress progress)
	{
		var summaries = (HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType)
			? DescribeReservedUsage(hospital, progress, employee)
			: progress.Charges.Where(x => x.Value > 0)
				.Select(x => HospitalServiceBilling.DescribeUsageLine(hospital, x.Key, x.Value, employee)))
			.Select(x => x.StripANSIColour())
			.ToList();
		var summary = summaries.Any()
			? summaries.ListToString()
			: progress.CompletedPhases.Select(DescribePhase).ListToString();
		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} completed {request.Service.Name.ColourName()} for {patient.HowSeen(employee)}: {summary}.",
			string.Join(';', progress.CompletedPhases),
			UsageCharges: progress.UsageCharges,
			Progress: progress);
	}

	// A missing action may mean cancellation, a lost tool, or a restart. Only a
	// normal finish can advance to the next phase. Read the live task slot because
	// the worker can move on to a different context before the timer fires.
	private static void RecordFinishedPhase(EmploymentActiveTask task, int index, IHospital hospital,
		IHospitalServiceRequest request, string phase)
	{
		if (request.Status != HospitalServiceRequestStatus.InProgress ||
		    task.Status is EmploymentTaskStatus.Completed or EmploymentTaskStatus.Cancelled or EmploymentTaskStatus.Failed)
		{
			return;
		}

		var progress = HospitalTreatmentProgress.FromPayload(task.StepOperationalStates[index].OperationalPayload, request);
		if (progress.ActivePhase != phase)
		{
			return;
		}

		// Native treatment queues wound and supply writes. Persist them before
		// publishing a finished phase that a reloaded worker is allowed to skip.
		hospital.Gameworld.SaveManager.Flush();
		progress.CompleteActivePhase(UsageServiceTypeForPhase(phase));
		task.MarkStep(index, EmploymentActionStepStatus.InProgress,
			new EmploymentActionStepOperationalState(OperationalPayload: progress.ToPayload(hospital, request, false)));
	}

	private static IEnumerable<WoundCareAction> ActivePhaseEffects(ICharacter employee, ICharacter patient, string phase)
	{
		IEnumerable<WoundCareAction> effects = phase.ToLowerInvariant() switch
		{
			"bind" => employee.EffectsOfType<Binding>(),
			"suture" => employee.EffectsOfType<Suturing>(),
			"clean" => employee.EffectsOfType<CleaningWounds>(),
			"tend" => employee.EffectsOfType<TendingWounds>(),
			"relocate" => employee.EffectsOfType<RelocatingBone>(),
			_ => []
		};
		return effects.Where(x => SameHospitalPatient(x.TargetCharacter, patient));
	}

	internal static int StopWoundCare(ICharacter employee, IHospitalServiceRequest request)
	{
		var actions = employee.CombinedEffectsOfType<WoundCareAction>()
			.Where(x => x.HospitalRequestId == request.Id)
			.ToList();
		foreach (var action in actions)
		{
			action.OnTreatmentFinished = null;
			employee.RemoveEffect(action, true);
		}

		return actions.Count;
	}

	private static bool TryBuildTreatmentCommand(ICharacter employee, ICharacter patient, string phase,
		out string command, out string reason)
	{
		command = string.Empty;
		reason = string.Empty;
		if (!TryPatientCommandSelector(employee, patient, out var selector))
		{
			reason = $"{patient.HowSeen(employee, true)} is not visible to {employee.HowSeen(employee)} for treatment.";
			return false;
		}

		command = phase.ToLowerInvariant() switch
		{
			"bind" => $"bind {selector}",
			"suture" => $"suture {selector}",
			"clean" => $"cleanwounds {selector}",
			"tend" => $"tend {selector}",
			"relocate" when RelocationBodypartToken(patient) is { } bodypart => $"relocate {selector} \"{bodypart}\"",
			"relocate" => string.Empty,
			_ => string.Empty
		};

		if (!string.IsNullOrWhiteSpace(command))
		{
			return true;
		}

		reason = phase.EqualTo("relocate")
			? $"{patient.HowSeen(employee, true)} has no visible fracture that can be relocated."
			: $"Unsupported hospital treatment phase {phase}.";
		return false;
	}

	private static bool TryPatientCommandSelector(ICharacter employee, ICharacter patient, out string selector)
	{
		selector = "me";
		if (CharacterInstanceIdentityComparer.SamePhysicalInstance(employee, patient))
		{
			return true;
		}

		var candidates = employee.Location?.LayerCharacters(employee.RoomLayer)
		                         .Except(employee)
		                         .Where(x => employee.CanSee(x))
		                         .ToList() ?? [];
		var index = candidates.FindIndex(x => SameHospitalPatient(x, patient));
		if (index < 0)
		{
			return false;
		}

		selector = $"#{(index + 1).ToString("N0", CultureInfo.InvariantCulture)}";
		return true;
	}

	private static bool SameHospitalPatient(ICharacter? candidate, ICharacter patient)
	{
		return candidate is not null && CharacterInstanceIdentityComparer.SamePhysicalInstance(candidate, patient);
	}

	private static string? RelocationBodypartToken(ICharacter patient)
	{
		return patient.Wounds
		              .OfType<BoneFracture>()
		              .Where(x => x.CanBeTreated(TreatmentType.Relocation) != Difficulty.Impossible)
		              .OrderByDescending(x => x.Severity)
		              .ThenBy(x => x.CanBeTreated(TreatmentType.Relocation))
		              .Select(x => x.Bone.Name)
		              .FirstOrDefault();
	}

	private static HospitalServiceType UsageServiceTypeForPhase(string? phase)
	{
		return phase?.ToLowerInvariant() switch
		{
			"bind" => HospitalServiceType.Binding,
			"suture" => HospitalServiceType.WoundClosing,
			"clean" => HospitalServiceType.WoundCleaning,
			"tend" => HospitalServiceType.WoundTending,
			"relocate" => HospitalServiceType.BoneRelocation,
			"transfusion" or BloodTransfusionPhase => HospitalServiceType.BloodTransfusion,
			_ => HospitalServiceType.FullTreatment
		};
	}

	private static int ExpectedTreatmentCount(ICharacter employee, ICharacter patient, string phase)
	{
		return phase.ToLowerInvariant() switch
		{
			"bind" => patient.VisibleWounds(employee, WoundExaminationType.Examination)
			                 .Count(x => x.BleedStatus == BleedStatus.Bleeding &&
			                             x.CanBeTreated(TreatmentType.Trauma) != Difficulty.Impossible),
			"suture" => patient.VisibleWounds(employee, WoundExaminationType.Examination)
			                   .Count(x => x.BleedStatus == BleedStatus.TraumaControlled &&
			                               x.CanBeTreated(TreatmentType.Close) != Difficulty.Impossible),
			// Regular and antiseptic cleaning are alternatives for the same wound.
			"clean" => patient.VisibleWounds(employee, WoundExaminationType.Examination)
			                  .Count(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible ||
			                              x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible),
			"tend" => patient.VisibleWounds(employee, WoundExaminationType.Examination)
			                .Sum(x => (x.CanBeTreated(TreatmentType.Tend) != Difficulty.Impossible ? 1 : 0) +
			                          (x.CanBeTreated(TreatmentType.AntiInflammatory) != Difficulty.Impossible ? 1 : 0)),
			"relocate" => HasRelocatableFractures(patient) ? 1 : 0,
			_ => 0
		};
	}

	private static bool HasRelocatableFractures(ICharacter patient)
	{
		return patient.Wounds
		              .OfType<BoneFracture>()
		              .Any(x => x.CanBeTreated(TreatmentType.Relocation) != Difficulty.Impossible);
	}

	private static string DescribePhase(string? phase)
	{
		return phase?.ToLowerInvariant() switch
		{
			"bind" => "binding bleeding wounds",
			"suture" => "suturing traumatic wounds",
			"clean" => "cleaning wounds",
			"tend" => "tending wounds",
			"relocate" => "relocating fractures",
			"transfusion" or BloodTransfusionPhase => "blood transfusion",
			_ => "hospital treatment"
		};
	}

	private static string NoValidTreatmentMessage(ICharacter employee, ICharacter patient, HospitalServiceType serviceType)
	{
		return serviceType switch
		{
			HospitalServiceType.Binding =>
				$"{patient.HowSeen(employee, true)} has no visible bleeding wounds that can be bound.",
			HospitalServiceType.WoundClosing =>
				$"{patient.HowSeen(employee, true)} has no visible traumatic wounds that can be sutured.",
			HospitalServiceType.WoundCleaning =>
				$"{patient.HowSeen(employee, true)} has no visible wounds that can benefit from cleaning.",
			HospitalServiceType.WoundTending =>
				$"{patient.HowSeen(employee, true)} has no visible wounds that can benefit from tending or anti-inflammatory care.",
			HospitalServiceType.BoneRelocation =>
				$"{patient.HowSeen(employee, true)} has no visible fractures that can be relocated.",
			_ => $"{patient.HowSeen(employee, true)} has no visible injuries that this hospital service can treat."
		};
	}

	private static ServiceExecutionResult BeginFitting(IEmploymentTaskContext context, ICharacter fitter,
		ICharacter patient, IHospital hospital, IHospitalServiceRequest request, HospitalProstheticPlan fitting)
	{
		var procedure = HospitalProstheticPlan.Procedures(request.Service).FirstOrDefault(x => x.Id == fitting.ProcedureId);
		if (procedure is null || fitting.HeldDevice(fitter) is not { } item ||
		    !fitting.CanContinue(fitter, patient, procedure, item))
		{
			return new ServiceExecutionResult(false,
				"The booked procedure, prosthetic or fitting site is no longer available.", string.Empty);
		}

		if (!HospitalSurgicalSupplies.Ready(fitter, patient.Location, [procedure], out var reason, [],
			    fittingDevice: item))
		{
			return new ServiceExecutionResult(false, reason, string.Empty);
		}

		var started = (fitting with { Started = true }).Save();
		string? CheckFitting() =>
			request.Status == HospitalServiceRequestStatus.InProgress &&
			request.ProcedureParameters == started && request.OperatingTheatreRoomId == fitting.RoomId &&
			request.AssignedEmployeeId == fitting.FitterId && fitting.CanContinue(fitter, patient, procedure, item)
				? null
				: "The prosthetic, fitter or fitting site changed during treatment.";

		if (!TryBeginTrackedProcedure(context, fitter, patient, hospital, request, procedure, [item],
			    out reason, checkProcedure: CheckFitting))
		{
			return new ServiceExecutionResult(false, reason, string.Empty);
		}

		request.ProcedureParameters = started;
		request.MarkStatus(request.Status, $"Started fitting item #{fitting.ItemId} at the {fitting.Site}.");
		return new ServiceExecutionResult(true, $"Began fitting {fitting.Describe(fitter)}.",
			procedure.Id.ToString(CultureInfo.InvariantCulture), false);
	}

	private static ServiceExecutionResult BeginSurgicalProcedure(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospital hospital, IHospitalServiceRequest request, HospitalTreatmentProgress progress)
	{
		var service = request.Service;
		// A live meter can span several worker turns during induction. Neither
		// its receipt nor a saved procedure start is permission to replay it.
		if (progress.Anaesthesia is { } order)
		{
			if (order.Stage != AnaesthesiaStage.Preparing)
			{
				return new ServiceExecutionResult(false, "The recorded IV surgery was interrupted. No procedure was repeated.", string.Empty);
			}

			if (CheckAnaesthesia(employee, patient, request, order, out var ready) is { } problem)
			{
				return new ServiceExecutionResult(false, problem, string.Empty);
			}

			if (!ready)
			{
				return AwaitAnaesthesia(progress, "Waiting for the IV anaesthetic to take effect.");
			}
		}
		else if (CurrentOperationalPayload(context)?.StartsWith("hospitalservice;", StringComparison.OrdinalIgnoreCase) == true)
		{
			return new ServiceExecutionResult(false,
				"The recorded hospital procedure was interrupted. Check the patient's condition and charges before requesting further treatment.",
				string.Empty);
		}

		if (HospitalProstheticPlan.For(request) is { } fitting)
		{
			return BeginFitting(context, employee, patient, hospital, request, fitting);
		}

		// A dispatcher can hydrate its context for another task before a
		// surgical callback fires. Keep the IV receipt and removal checkpoint
		// bound to the task that started this particular procedure.
		if (HospitalImplantPlan.For(request) is null && !HospitalImplantPlan.IsEncoded(request.ProcedureParameters) &&
		    HospitalImplantCatalogue.UsesPlanner(service) && request is HospitalServiceRequest legacy)
		{
			if (!legacy.BindLegacyImplants(patient, out var error))
			{
				return new ServiceExecutionResult(false, error, string.Empty);
			}

			service = request.Service;
		}

		var implants = HospitalImplantPlan.For(request);
		if ((service.AnesthesiaCannulationProcedure is not null || implants is not null) &&
		    context is EmploymentTaskContext { CurrentTask: { } task } source)
		{
			context = new EmploymentTaskContext(hospital, usePhysicalItemMovement: true);
			context.HydrateTaskState(task, source.CurrentStepIndex);
		}

		if (implants is not null)
		{
			var catalogue = new HospitalImplantCatalogue(hospital, patient);
			if (!catalogue.TryReplay(implants, true, out var reason) ||
			    !HospitalServiceAvailability.ImplantVisitReady(employee, patient, service, catalogue.Procedures,
				    patient.Location, [], true, out reason) ||
			    !TryPrepareImplantSites(employee, patient, request, implants, catalogue.Procedures, out reason))
			{
				return new ServiceExecutionResult(false, reason, string.Empty);
			}

			return BeginConfiguredSurgicalProcedure(context, employee, patient, hospital, request,
				catalogue.Procedures[0], progress, surgeries: catalogue.Procedures);
		}

		if (HospitalSurgicalPlan.AppliesTo(service) || HospitalSurgicalPlan.IsBooked(request.ProcedureParameters))
		{
			return BeginSiteProcedure(context, employee, patient, hospital, request, progress);
		}

		var procedure = service.SurgicalProcedure ?? ResolveSurgicalProcedureForService(employee, patient, request);
		if (procedure is null)
		{
			return new ServiceExecutionResult(false, SurgicalResolverFailureMessage(service), string.Empty);
		}

		return BeginConfiguredSurgicalProcedure(context, employee, patient, hospital, request, procedure, progress);
	}

	private static string SurgicalResolverFailureMessage(IHospitalService service)
	{
		return ServiceTypeToSurgicalProcedureType(service.ServiceType) is { } procedureType
			? $"Hospital service {service.Name} has no available {procedureType.DescribeEnum()} procedure for this patient and doctor."
			: $"Hospital service {service.Name} has no surgical procedure configured.";
	}

	private static ISurgicalProcedure? ResolveSurgicalProcedureForService(ICharacter employee, ICharacter patient,
		IHospitalServiceRequest request)
	{
		return ResolveSurgicalProcedureForService(employee, patient, request.Service, request.ProcedureParameters);
	}

	private static ISurgicalProcedure? ResolveSurgicalProcedureForService(ICharacter employee, ICharacter patient,
		IHospitalService service, string? procedureParameters, bool booking = false)
	{
		if (ServiceTypeToSurgicalProcedureType(service.ServiceType) is not { } procedureType)
		{
			return null;
		}

		return employee.Gameworld.SurgicalProcedures
			.Where(x => x.Procedure == procedureType)
			.Where(x => x.TargetBodyType is null || patient.Body.Prototype.CountsAs(x.TargetBodyType))
			.OrderBy(x => x.Name)
			.FirstOrDefault(x => CanUseProcedure(employee, patient, service, procedureParameters, x, booking));
	}

	private static ServiceExecutionResult BeginSiteProcedure(IEmploymentTaskContext context,
		ICharacter employee, ICharacter patient, IHospital hospital, IHospitalServiceRequest request,
		HospitalTreatmentProgress progress)
	{
		if (!HospitalSurgicalPlan.TrySelect(employee, patient, request.Service, request.ProcedureParameters,
			    patient.Location, starting: true, out var plan, out var reason))
		{
			return new ServiceExecutionResult(false, reason, string.Empty);
		}

		return BeginConfiguredSurgicalProcedure(context, employee, patient, hospital, request, plan!.Procedure, progress, plan.Site);
	}

	private static ServiceExecutionResult BeginConfiguredSurgicalProcedure(IEmploymentTaskContext context,
		ICharacter employee, ICharacter patient, IHospital hospital, IHospitalServiceRequest request,
		ISurgicalProcedure procedure, HospitalTreatmentProgress progress, IBodypart? selectedSite = null,
		IReadOnlyList<ISurgicalProcedure>? surgeries = null)
	{
		var service = request.Service;
		if (progress.Anaesthesia is { } active)
		{
			if (active.ProcedureId != procedure.Id || !procedure.RequiresUnconsciousPatient)
			{
				return new ServiceExecutionResult(false, "The planned procedure changed during IV preparation.", string.Empty);
			}

			progress.Anaesthesia = active with { Stage = AnaesthesiaStage.Operating };
		}
		else if (procedure.RequiresUnconsciousPatient && !patient.IsHelpless)
		{
			if (service.AnesthesiaCannulationProcedure is not null)
			{
				return BeginAnaesthesia(context, employee, patient, request, procedure, progress, surgeries);
			}

			if (service.AnesthesiaDrug is not { } drug || !drug.DrugTypes.Contains(DrugType.Anesthesia) ||
			    !drug.DrugVectors.HasFlag(DrugVector.Injected))
			{
				return new ServiceExecutionResult(false, "This procedure requires a configured injectable anaesthetic.", string.Empty);
			}

			if (!PrepareDirectInjectedAnesthesia(employee, patient, service, request, drug, out var message))
			{
				return new ServiceExecutionResult(false, message, string.Empty);
			}
		}

		if (HospitalImplantPlan.For(request) is { } plan)
		{
			if (!TryStartImplantStep(context, employee, patient, request, plan, progress.Anaesthesia, out var reason))
			{
				return new ServiceExecutionResult(false, reason, string.Empty, Progress: progress);
			}

			return new ServiceExecutionResult(true, $"Began implant surgery with {procedure.ProcedureName}.",
				procedure.Id.ToString(CultureInfo.InvariantCulture), false, Progress: progress);
		}

		object[] args = selectedSite is null
			? ServiceProcedureArguments(employee, patient, request, procedure).ToArray()
			: [selectedSite];
		if (!TryBeginTrackedProcedure(context, employee, patient, hospital, request, procedure, args, out var failure,
			    anaesthesia: progress.Anaesthesia))
		{
			return new ServiceExecutionResult(false, failure, string.Empty);
		}

		if (progress.Anaesthesia is not null)
		{
			request.MarkStatus(request.Status, $"{procedure.ProcedureName} began under IV anaesthesia.");
		}

		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} began {procedure.ProcedureName.ColourName()} for {patient.HowSeen(employee)}.",
			procedure.Id.ToString("F0", CultureInfo.InvariantCulture), false,
			Progress: progress.Anaesthesia is null ? null : progress);
	}

	private static void ResolveStagedProcedure(IEmploymentTaskContext context, ICharacter employee, IHospital hospital,
		IHospitalServiceRequest request, SurgicalProcedureEffect effect, bool completed, CheckOutcome outcome,
		AnaesthesiaOrder? anaesthesia)
	{
		var procedure = effect.Procedure;
		if (procedure is InstallProstheticProcedure)
		{
			if (request.Status != HospitalServiceRequestStatus.InProgress) return;
			// Reaching the last phase means the roll ran. A failed roll, an
			// intervening prog or a lost item can all leave the patient unfitted.
			if (completed && (!outcome.IsPass() || HospitalProstheticPlan.For(request) is not { Started: true } fitting ||
			                  !fitting.IsFitter(employee) || procedure.Id != fitting.ProcedureId ||
			                  effect.AdditionalArguments.FirstOrDefault() is not IGameItem item ||
			                  !fitting.IsAttached(employee, effect.Patient, item)))
			{
				var failure = !outcome.IsPass()
					? $"{procedure.ProcedureName} failed with {outcome.Outcome.DescribeEnum()} outcome. The fit was not secure."
					: "The original prosthetic could not be confirmed on the patient after fitting.";
				FailStagedRequest(context, employee, hospital, request, failure, $"Hospital request #{request.Id}. {failure}");
				return;
			}
		}

		if (IsBloodWorkflowAccessProcedure(request, procedure))
		{
			if (completed)
			{
				context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
					$"Continued staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {procedure.ProcedureName} completed with {outcome.Outcome.DescribeEnum()} outcome for the IV blood workflow.",
					CurrentCorrelationId(context));
				return;
			}

			var failureReason =
				$"{procedure.ProcedureName} aborted with {outcome.Outcome.DescribeEnum()} outcome during IV blood workflow.";
			FailStagedRequest(context, employee, hospital, request, failureReason,
				$"Failed staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {failureReason}");
			return;
		}

		if (completed)
		{
			var implants = HospitalImplantPlan.For(request);
			var pipelineMessage = string.Empty;
			var next = implants is null
				? ImplantPipelineResolution.NoNextStep
				: ContinueImplantVisit(context, employee, request, implants, effect, outcome, anaesthesia, out pipelineMessage);
			switch (next)
			{
				case ImplantPipelineResolution.Started:
					context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
						$"Continued staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {pipelineMessage}",
						CurrentCorrelationId(context));
					return;
				case ImplantPipelineResolution.Failed:
					FailStagedRequest(context, employee, hospital, request, pipelineMessage,
						$"Failed staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {pipelineMessage}");
					return;
			}

			var siteStatus = HospitalSurgicalPlan.SiteStatus(request, effect.AdditionalArguments.FirstOrDefault() as IBodypart,
				reportClosed: procedure is InvasiveProcedureFinalisation);
			var summary = $"{procedure.ProcedureName} completed with {outcome.Outcome.DescribeEnum()} outcome. {siteStatus}".TrimEnd();
			void Complete(string? removalResult = null)
			{
				// The removal checkpoint already records the operation on the
				// request. Keep the full outcome together in the work register.
				request.MarkStatus(HospitalServiceRequestStatus.Completed, removalResult ?? summary);
				var result = removalResult is null ? summary : $"{summary} {removalResult}";
				context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
					$"Completed staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {result}",
					CurrentCorrelationId(context));
				AnnounceRequestCompleted(employee, request, implants is null ? procedure.ProcedureName : request.Service.Name, siteStatus);
				if (anaesthesia is not null)
				{
					RouteAfterIvSurgery(request, employee, anaesthesia);
					return;
				}

				HospitalPatientFlow.TransferAfterTreatment(hospital, request, employee, "Hospital recovery routing");
			}

			if (anaesthesia is not null)
			{
				FinishAnaesthesia(context, employee, effect.Patient, request, anaesthesia, summary, Complete);
				return;
			}

			Complete();
			return;
		}

		var reason = effect.InterruptionReason is { } interruption
			? $"{procedure.ProcedureName} stopped. {interruption}"
			: $"{procedure.ProcedureName} aborted with {outcome.Outcome.DescribeEnum()} outcome.";
		var status = HospitalSurgicalPlan.SiteStatus(request, effect.AdditionalArguments.FirstOrDefault() as IBodypart);
		var abortedReason = $"{reason} {status}".TrimEnd();
		FailStagedRequest(context, employee, hospital, request, abortedReason,
			$"Failed staged hospital service request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}: {abortedReason}");
	}

	private enum ImplantPipelineResolution
	{
		NoNextStep,
		Started,
		Failed
	}

	private static bool PrepareDirectInjectedAnesthesia(ICharacter employee, ICharacter patient, IHospitalService service,
		IHospitalServiceRequest request, IDrug drug, out string message)
	{
		if (!TryCalculateAnesthesiaDose(employee, patient, service, drug, out var grams, out message))
		{
			return false;
		}

		if (grams > 0.0)
		{
			patient.Body.DoseImmediate(drug, DrugVector.Injected, grams, request);
			employee.OutputHandler.Send(new EmoteOutput(new Emote(
				"@ administer|administers a measured anesthetic dose to $0 before surgery.", employee, patient)));
		}

		return ValidateAnesthesiaOutcome(employee, patient, out message);
	}

	internal static bool TryCalculateAnesthesiaDose(ICharacter employee, ICharacter patient, IHospitalService service,
		IDrug drug, out double grams, out string message)
	{
		grams = 0.0;
		message = string.Empty;
		var targetIntensity = Math.Clamp(service.AnesthesiaIntensity <= 0.0 ? 1.25 : service.AnesthesiaIntensity, 1.0, 2.45);
		var currentIntensity = patient.Body.EffectsOfType<Anesthesia>()
		                              .Select(x => x.IntensityPerGramMass)
		                              .DefaultIfEmpty(0.0)
		                              .Sum();
		var deficit = targetIntensity - currentIntensity;
		var intensityPerGram = drug.IntensityForType(DrugType.Anesthesia);
		if (!double.IsFinite(deficit) || !double.IsFinite(intensityPerGram) || intensityPerGram <= 0.0)
		{
			message = $"{drug.Name} does not have a positive anesthesia intensity.";
			return false;
		}

		var patientMassFactor = patient.Body.Weight * patient.Gameworld.UnitManager.BaseWeightToKilograms * 0.001;
		if (!double.IsFinite(patientMassFactor) || patientMassFactor <= 0.0)
		{
			message = $"{patient.HowSeen(employee, true)} has no valid body mass for anesthesia dosing.";
			return false;
		}

		// IV injections are absorbed over several drug ticks. Never replace a
		// dose that is still being absorbed, even when the patient is awake.
		var pending = patient.Body.LatentDrugDosages
			.Where(x => x.Drug.Id == drug.Id)
			.Sum(x => x.Grams);
		var missing = deficit * patientMassFactor / intensityPerGram;
		if (service.AnesthesiaCannulationProcedure is not null)
		{
			// The active mass may precede its effect on load or between
			// drug ticks. Cap the very first draw as well as the drip.
			var active = patient.Body.ActiveDrugDosages
				.Where(x => x.Drug.Id == drug.Id)
				.Sum(x => x.Grams);
			missing = double.IsFinite(active) && active >= 0
				? Math.Min(missing, targetIntensity * patientMassFactor / intensityPerGram - active)
				: double.NaN;
		}

		grams = Math.Max(0, missing - pending);
		if (!double.IsFinite(grams) || !double.IsFinite(pending) || pending < 0)
		{
			message = "The anaesthetic requirement could not be calculated.";
			return false;
		}

		return true;
	}

	private static bool ValidateAnesthesiaOutcome(ICharacter employee, ICharacter patient, out string message)
	{
		if (patient.NeedsToBreathe && !patient.IsBreathing)
		{
			message = $"{patient.HowSeen(employee, true)} is not breathing safely after anesthesia.";
			return false;
		}

		if (!patient.IsHelpless)
		{
			message = $"{patient.HowSeen(employee, true)} was not made helpless or unconscious by the configured anesthesia dose.";
			return false;
		}

		message = $"{patient.HowSeen(employee, true)} has been anesthetised for surgery.";
		return true;
	}

	private static ICannula? PatientCannula(ICharacter patient)
	{
		return patient.Body.Implants
		              .Select(x => x.Parent.GetItemType<ICannula>()).Where(x => x is not null).Select(x => x!)
		              .FirstOrDefault();
	}

	private static bool EnsureHeld(ICharacter employee, IGameItem item, out string reason)
	{
		if (EmploymentWorkerItemLocator.IsHeldOrWielded(employee, item))
		{
			reason = string.Empty;
			return true;
		}

		if (!employee.Body.CanGet(item, 0, ItemCanGetIgnore.IgnoreWeight))
		{
			reason = $"{employee.HowSeen(employee, true)} cannot pick up {item.HowSeen(employee)} for the procedure.";
			return false;
		}

		employee.Body.Get(item, silent: true, ignoreFlags: ItemCanGetIgnore.IgnoreWeight);
		reason = string.Empty;
		return true;
	}

	private static bool ConnectIfNeeded(ICharacter employee, IConnectable source, IConnectable target, out string reason)
	{
		if (source.ConnectedItems.Any(x => x.Item2 == target))
		{
			reason = string.Empty;
			return true;
		}

		if (!source.CanConnect(employee, target))
		{
			reason = source.WhyCannotConnect(employee, target);
			return false;
		}

		source.Connect(employee, target);
		if (!source.ConnectedItems.Any(x => x.Item2 == target))
		{
			reason = "The IV equipment could not be connected.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private static void DisconnectIfNeeded(ICharacter employee, IConnectable source, IConnectable target)
	{
		if (source.ConnectedItems.All(x => x.Item2 != target))
		{
			return;
		}

		if (source.CanDisconnect(employee, target))
		{
			source.Disconnect(employee, target);
			return;
		}

		source.RawDisconnect(target, true);
	}

	internal static bool SetDripRate(ICharacter employee, IDrip drip, double primingVolume, out string reason,
		bool forAnaesthesia = false)
	{
		reason = string.Empty;
		if (drip is not ISelectable selectable)
		{
			return true;
		}

		var minimum = 0.0005 / employee.Gameworld.UnitManager.BaseFluidToLitres;
		var maximum = 0.01 / employee.Gameworld.UnitManager.BaseFluidToLitres;
		// Blood orders spread their volume over thirty minutes. A controlled
		// anaesthetic order may replace up to one target per minute, still
		// subject to the measured shortfall on each individual heartbeat.
		var rate = Math.Clamp(forAnaesthesia ? primingVolume : primingVolume / 30.0, minimum, maximum);
		// The smallest display unit may round a fractional rate to zero.
		// Never inherit the previous order's setting on a native drip.
		if (drip is DripGameItemComponent native)
		{
			return native.TrySetRate(employee, rate, out reason);
		}

		var rateText = employee.Gameworld.UnitManager.DescribeExact(rate, UnitType.FluidVolume, employee);
		if (selectable.Select(employee, rateText, new Emote(string.Empty, employee), true))
		{
			return true;
		}

		if (drip.RatePerMinute >= minimum && drip.RatePerMinute <= maximum)
		{
			return true;
		}

		reason = $"{drip.Parent.HowSeen(employee, true)} could not be set to a safe IV drip rate.";
		return false;
	}

	public static bool IsIvCapableLiquidContainerItem(IGameItem item, string switchMode)
	{
		return item.GetItemType<ILiquidContainer>() is not null &&
		       item.GetItemTypes<IConnectable>().Any() &&
		       item.GetItemType<ISwitchable>() is { } switchable &&
		       switchable.SwitchSettings.Any(x => x.EqualTo(switchMode));
	}

	private static bool IsIvCapableLiquidContainer(ILiquidContainer container, string switchMode)
	{
		return container.Parent.GetItemTypes<IConnectable>().Any() &&
		       container.Parent.GetItemType<ISwitchable>() is { } switchable &&
		       switchable.SwitchSettings.Any(x => x.EqualTo(switchMode));
	}

	private static IEnumerable<ILiquidContainer> CandidateIvLiquidContainers(IEmploymentTaskContext context,
		ICharacter employee, IHospitalServiceRequest request, string switchMode)
	{
		return CandidateLiquidContainers(context, employee, request)
		       .Where(x => IsIvCapableLiquidContainer(x, switchMode));
	}

	internal static bool IsAvailableBloodDonationContainer(ILiquidContainer container, double minimumSpareVolume)
	{
		return container.LiquidVolume <= minimumSpareVolume &&
		       container.LiquidCapacity - container.LiquidVolume > minimumSpareVolume &&
		       (container.LiquidMixture is null || container.LiquidMixture.IsEmpty);
	}

	internal static int ReturnBloodBagsToSupplyRoom(IEmploymentTaskContext context, ICharacter employee,
		IHospitalServiceRequest request, IReadOnlyCollection<long> bagIds)
	{
		return request.Service.ServiceType is HospitalServiceType.BloodDonation or HospitalServiceType.BloodTransfusion
			or HospitalServiceType.Stabilisation or HospitalServiceType.FullTreatment
			? ReturnIvBagsToSupplyRoom(context, employee, request, bagIds)
			: 0;
	}

	private static int ReturnIvBagsToSupplyRoom(IEmploymentTaskContext context, ICharacter employee,
		IHospitalServiceRequest request, IReadOnlyCollection<long> bagIds)
	{
		if (!bagIds.Any() ||
		    HospitalPatientFlow.PreparedTreatmentRoom(request) is not { } theatre ||
		    request.Hospital.SupplyRooms.FirstOrDefault() is not { } supplyRoom ||
		    supplyRoom.Id == theatre.Id)
		{
			return 0;
		}

		var bags = CandidateHospitalItems(context, employee, request)
			.Where(x => bagIds.Contains(x.Id))
			.Where(x => IsIvCapableLiquidContainerItem(x, "drain") &&
			            IsIvCapableLiquidContainerItem(x, "drip"))
			.Where(HospitalIvEquipment.Free)
			.Where(x => x.InInventoryOf is null || x.InInventoryOf == employee.Body)
			.Where(x => x.InInventoryOf == employee.Body || x.TrueLocations.Any(y => y.Id == theatre.Id) ||
			            theatre.GameItems.Any(y => y.Id == x.Id))
			.DistinctBy(x => x.Id)
			.ToList();
		if (!bags.Any())
		{
			return 0;
		}

		theatre.HandleRoomEcho(new EmoteOutput(new Emote(
			"@ collect|collects $1 for return to hospital storage.", employee, employee,
			new PerceivableGroup(bags))));
		foreach (var bag in bags)
		{
			bag.ContainedIn?.Take(bag);
			bag.InInventoryOf?.Take(bag);
			bag.Location?.Extract(bag);
			if (theatre.GameItems.Any(x => x.Id == bag.Id))
			{
				theatre.Extract(bag);
			}

			bag.RoomLayer = RoomLayer.GroundLevel;
			supplyRoom.Insert(bag, true);
		}

		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
			$"Returned {bags.Count.ToString("N0", CultureInfo.InvariantCulture)} IV bag{(bags.Count == 1 ? "" : "s")} from {theatre.Name} to supply room {supplyRoom.Name} after hospital request #{request.Id.ToString("N0", CultureInfo.InvariantCulture)}.",
			CurrentCorrelationId(context));
		return bags.Count;
	}

	private static IEnumerable<IGameItem> CandidateHospitalItems(IEmploymentTaskContext context,
		ICharacter employee, IHospitalServiceRequest request)
	{
		var theatre = HospitalPatientFlow.PreparedTreatmentRoom(request);
		var theatreItems = theatre is null
			? Enumerable.Empty<IGameItem>()
			: (context.AvailableItems(theatre) ?? Enumerable.Empty<IGameItem>())
			  .Concat(theatre.GameItems ?? Enumerable.Empty<IGameItem>())
			  .SelectMany(DeepItemsOrSelf);
		var seed = EmploymentWorkerItemLocator.TaskHeldItems(context, employee)
		                  .SelectMany(DeepItemsOrSelf)
		                  .Concat(employee.Location?.GameItems.SelectMany(x => x.DeepItems.Append(x)) ?? Enumerable.Empty<IGameItem>())
		                  .Concat(theatreItems)
		                  .DistinctBy(x => x.Id)
		                  .ToList();
		var connected = seed.SelectMany(x => x.GetItemTypes<IConnectable>())
		                    .SelectMany(x => x.ConnectedItems.Select(y => y.Item2.Parent));
		return seed.Concat(connected).DistinctBy(x => x.Id);
	}

	internal static IEnumerable<ISurgicalProcedure> ResolveBloodAccessProcedures(ICharacter employee, ICharacter patient,
		IHospital hospital, IHospitalService service, SurgicalProcedureType procedureType)
	{
		var definition = HospitalBloodSupplies.Definition(hospital, service);
		IEnumerable<ISurgicalProcedure> candidates;
		if (procedureType == SurgicalProcedureType.Cannulation &&
		    definition.AnesthesiaCannulationProcedure is { } binding)
		{
			candidates = [binding];
		}
		else
		{
			var type = procedureType == SurgicalProcedureType.Cannulation
				? HospitalServiceType.Cannulation
				: HospitalServiceType.Decannulation;
			var configured = hospital.ActiveServices
				.Where(x => x.ServiceType == type && CanBeUsedByCombinedService(x))
				.Select(x => x.SurgicalProcedure)
				.OfType<ISurgicalProcedure>();
			candidates = configured.Concat(employee.Gameworld.SurgicalProcedures
				.Where(x => x.Procedure == procedureType)
				.OrderByDescending(x => !string.IsNullOrWhiteSpace(employee.PreferredSurgicalSchool) &&
				                        x.MedicalSchool.EqualTo(employee.PreferredSurgicalSchool))
				.ThenBy(x => x.Name));
		}

		return candidates.Where(x => x.Procedure == procedureType)
			.DistinctBy(x => x.Id)
			.Where(x => x.TargetBodyType is null || patient.Body.Prototype.CountsAs(x.TargetBodyType))
			.Where(x => x.KnowledgeRequired is null || employee.Knowledges.Contains(x.KnowledgeRequired))
			.Where(x => x.UsabilityProg is null || x.UsabilityProg.ExecuteBool(employee, patient));
	}

	internal static bool IsBloodWorkflowAccessProcedure(IHospitalServiceRequest request,
		ISurgicalProcedure procedure)
	{
		return (HospitalBloodSupplies.IsBloodService(request.Service) ||
		        HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType)) &&
		       procedure.Procedure is SurgicalProcedureType.Cannulation or SurgicalProcedureType.Decannulation;
	}

	private static bool TryBeginBloodCannulation(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow, IGameItem cannulaItem, out string message)
	{
		var procedures = ResolveBloodAccessProcedures(employee, patient, request.Hospital, request.Service,
			SurgicalProcedureType.Cannulation).ToList();
		var removal = ResolveBloodAccessProcedures(employee, patient, request.Hospital, request.Service,
			SurgicalProcedureType.Decannulation).ToList();
		if (!procedures.Any())
		{
			message = "No hospital cannulation procedure is available for IV blood access.";
			return false;
		}

		if (!EnsureHeld(employee, cannulaItem, out message))
		{
			return false;
		}

		var failures = new List<string>();
		foreach (var procedure in procedures)
		{
			if (!TryGetBloodAccessBodyparts(patient, request, procedure, out var bodyparts, out var targetReason))
			{
				failures.Add(targetReason);
				continue;
			}

			foreach (var bodypart in bodyparts.Where(part => removal.Any(x => x.IsPermissibleBodypart(part))))
			{
				var args = new object[] { HeldItemSelector(employee, cannulaItem), bodypart.Name };
				if (!procedure.CanPerformProcedure(employee, patient, args))
				{
					failures.Add(procedure.WhyCannotPerformProcedure(employee, patient, args));
					continue;
				}

				workflow.Stage = BloodWorkflowStageCannulating;
				workflow.CannulaId = cannulaItem.Id;
				workflow.HospitalInsertedCannula = true;
				progress.BloodWorkflow = workflow;
				if (!TryBeginTrackedProcedure(context, employee, patient, request.Hospital, request, procedure, args,
					out message))
				{
					progress.RememberBloodBags(workflow);
					progress.BloodWorkflow = null;
					failures.Add(message);
					continue;
				}

				message = $"{employee.HowSeen(employee, true)} began {procedure.ProcedureName.ColourName()} on {bodypart.FullDescription().ColourName()} for IV blood access on {patient.HowSeen(employee)}.";
				return true;
			}
		}

		StageUnusedCannula(employee, cannulaItem.Id);
		message = failures
		          .Where(x => !string.IsNullOrWhiteSpace(x))
		          .Distinct(StringComparer.InvariantCultureIgnoreCase)
		          .FirstOrDefault() ??
		          "No available hospital cannulation procedure can use a valid bodypart on this patient.";
		return false;
	}

	internal static bool TryGetBloodAccessBodyparts(ICharacter patient, IHospitalServiceRequest request,
		ISurgicalProcedure procedure, out IReadOnlyList<IBodypart> bodyparts, out string reason)
	{
		var parameterText = HospitalBloodSupplies.AccessSite(request.Hospital, request.Service, request.ProcedureParameters);
		if (!string.IsNullOrWhiteSpace(parameterText))
		{
			var requestedBodypart = HospitalSurgicalPlan.FindSite(patient, parameterText);
			if (requestedBodypart is null)
			{
				bodyparts = [];
				reason = $"{patient.HowSeen(patient, true)} does not have a bodypart matching {parameterText.ColourCommand()} for IV access.";
				return false;
			}

			if (!procedure.IsPermissibleBodypart(requestedBodypart))
			{
				bodyparts = [];
				reason = $"{procedure.ProcedureName} cannot target {requestedBodypart.FullDescription()}; its bodypart restriction is {procedure.BodypartTargetingDescription}.";
				return false;
			}

			bodyparts = [requestedBodypart];
			reason = string.Empty;
			return true;
		}

		bodyparts = patient.Body.Bodyparts
		                   .Where(procedure.IsPermissibleBodypart)
		                   .Where(x => IsPeripheralBloodAccessBodypart(patient.Body, x))
		                   .OrderByDescending(x => IsBodypartExposed(patient.Body, x))
		                   .ThenByDescending(x => x.RelativeHitChance)
		                   .ToList();
		if (bodyparts.Any())
		{
			reason = string.Empty;
			return true;
		}

		reason = $"{procedure.ProcedureName} has no valid bodypart target on this patient; its restriction is {procedure.BodypartTargetingDescription}.";
		return false;
	}

	internal static bool IsPeripheralBloodAccessBodypart(IBody body, IBodypart bodypart)
	{
		return body.GetLimbFor(bodypart)?.LimbType is LimbType.Arm or LimbType.Leg or LimbType.Appendage or LimbType.Wing;
	}

	private static bool TryDecannulationArguments(ICharacter employee, ICharacter patient, ISurgicalProcedure procedure,
		ICannula cannula, out object[] args, out string message)
	{
		args = [];
		// Match the same list and ordinal used by DecannulationProcedure.
		// Several installed cannulas can share the same keyword.
		var position = patient.Body.Implants.Where(x => x.Parent.IsItemType<ICannula>())
			.ToList().FindIndex(x => x.Parent.Id == cannula.Parent.Id);
		if (position < 0)
		{
			message = "The hospital cannula is no longer installed.";
			return false;
		}

		args = new object[] { $"#{(position + 1).ToString(CultureInfo.InvariantCulture)}" };
		if (!procedure.CanPerformProcedure(employee, patient, args))
		{
			message = procedure.WhyCannotPerformProcedure(employee, patient, args);
			return false;
		}

		message = string.Empty;
		return true;
	}

	private static bool TryBeginBloodDecannulation(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow, out string message)
	{
		if (WorkflowCannula(patient, workflow) is not { } cannula)
		{
			message = string.Empty;
			return false;
		}

		if (ResolveBloodAccessProcedures(employee, patient, request.Hospital, request.Service, SurgicalProcedureType.Decannulation)
			    .FirstOrDefault(x => x.IsPermissibleBodypart(cannula.TargetBodypart)) is not { } procedure)
		{
			message = "No hospital decannulation procedure is available to remove the IV cannula.";
			return false;
		}

		if (!TryDecannulationArguments(employee, patient, procedure, cannula, out var args, out message))
		{
			return false;
		}

		workflow.Stage = BloodWorkflowStageDecannulating;
		workflow.CannulaId = cannula.Parent.Id;
		progress.BloodWorkflow = workflow;
		if (!TryBeginTrackedProcedure(context, employee, patient, request.Hospital, request, procedure, args,
			out message))
		{
			return false;
		}

		message = $"{employee.HowSeen(employee, true)} began {procedure.ProcedureName.ColourName()} for {patient.HowSeen(employee)} after IV blood work.";
		return true;
	}

	private static bool TryPrepareBloodIvCircuit(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow, HospitalBloodSupplies.Circuit circuit, string switchMode, out string message)
	{
		var container = circuit.Bags[0];
		var drip = circuit.Drip;
		var cannula = circuit.Access;
		if (!circuit.Installed || !HospitalIvEquipment.Free(container.Parent) ||
		    !HospitalIvEquipment.Free(cannula.Parent) || !HospitalIvEquipment.Free(drip.Parent) ||
		    container is not IConnectable containerConnection)
		{
			message = "The selected IV circuit is no longer available.";
			return false;
		}

		workflow.TransferId = null;
		workflow.ContainerId = container.Parent.Id;
		workflow.DripId = drip.Parent.Id;
		workflow.CannulaId = cannula.Parent.Id;
		if (!ConnectIfNeeded(employee, containerConnection, drip, out message) ||
		    !ConnectTreatmentDrip(employee, patient, request, drip, cannula, out message))
		{
			NeutralizeBloodWorkflowGear(context, employee, patient, request, workflow);
			return false;
		}

		var targetAmount = (switchMode.EqualTo("drain")
			? HospitalBloodSupplies.TargetLitres(request.Hospital, request.Service)
			: workflow.TargetLitres) / employee.Gameworld.UnitManager.BaseFluidToLitres;
		if (!SetDripRate(employee, drip, targetAmount, out message))
		{
			NeutralizeBloodWorkflowGear(context, employee, patient, request, workflow);
			return false;
		}

		if (container.Parent.GetItemType<ISwitchable>() is not { } switchable)
		{
			message = $"{container.Parent.HowSeen(employee, true)} cannot be switched into {switchMode} mode.";
			NeutralizeBloodWorkflowGear(context, employee, patient, request, workflow);
			return false;
		}

		if (!switchable.Switch(employee, switchMode))
		{
			message = switchable.WhyCannotSwitch(employee, switchMode);
			NeutralizeBloodWorkflowGear(context, employee, patient, request, workflow);
			return false;
		}

		if (!BeginMeteredTransfer(request, patient, container, drip, cannula, workflow))
		{
			message = "The prepared IV bag could not begin a measured transfer for this patient.";
			NeutralizeBloodWorkflowGear(context, employee, patient, request, workflow);
			return false;
		}

		workflow.StartingPatientBloodLitres = patient.Body.CurrentBloodVolumeLitres;
		workflow.StartingContainerVolume = container.LiquidVolume;
		workflow.Stage = switchMode.EqualTo("drain") ? BloodWorkflowStageDraining : BloodWorkflowStageDripping;
		progress.BloodWorkflow = workflow;
		patient.Location?.HandleRoomEcho(new EmoteOutput(new Emote(
			switchMode.EqualTo("drain")
				? "@ connect|connects $1 through $2 to $0's cannula and start|starts drawing blood."
				: "@ connect|connects $1 through $2 to $0's cannula and start|starts the transfusion.",
			employee, patient, container.Parent, drip.Parent)));
		message = string.Empty;
		return true;
	}

	private static void NeutralizeBloodWorkflowGear(IEmploymentTaskContext context, ICharacter employee,
		ICharacter patient, IHospitalServiceRequest request, BloodWorkflowProgress workflow)
	{
		// Nothing to disconnect before access is installed or after the first
		// cleanup. A released bag may already be back in use for someone else.
		if (workflow.DripId is null || workflow.ContainerId is null)
		{
			return;
		}

		var items = CandidateHospitalItems(context, employee, request)
		            .Concat(patient.Body.Implants.Select(x => x.Parent))
		            .DistinctBy(x => x.Id)
		            .ToList();
		var containerItem = workflow.ContainerId is { } containerId
			? items.FirstOrDefault(x => x.Id == containerId)
			: null;
		var dripItem = workflow.DripId is { } dripId
			? items.FirstOrDefault(x => x.Id == dripId)
			: null;
		var cannulaItem = workflow.CannulaId is { } cannulaId
			? items.FirstOrDefault(x => x.Id == cannulaId)
			: WorkflowCannula(patient, workflow)?.Parent;

		if (containerItem?.GetItemType<ILiquidContainer>() is IVBagGameItemComponent bag &&
		    workflow.TransferId is { } id)
		{
			if (bag.TransferReceipt?.Id != id)
			{
				return;
			}

			bag.EndMetering(id);
			workflow.TransferId = null;
		}

		if (containerItem?.GetItemType<ISwitchable>() is { } switchable &&
		    switchable.SwitchSettings.Any(x => x.EqualTo("neutral")) &&
		    switchable.CanSwitch(employee, "neutral"))
		{
			switchable.Switch(employee, "neutral");
		}

		var containerConnection = containerItem?.GetItemTypes<IConnectable>().FirstOrDefault();
		var drip = dripItem?.GetItemType<IDrip>();
		var cannula = cannulaItem?.GetItemType<ICannula>();
		if (containerConnection is not null && drip is not null)
		{
			DisconnectIfNeeded(employee, containerConnection, drip);
		}

		if (drip is not null && cannula is not null)
		{
			DisconnectIfNeeded(employee, drip, cannula);
		}

		workflow.DripId = null;
	}

	private static void RemoveHospitalInsertedCannula(ICharacter employee, ICharacter patient,
		BloodWorkflowProgress workflow)
	{
		if (!workflow.HospitalInsertedCannula || workflow.CannulaId is null)
		{
			return;
		}

		RemoveHospitalInsertedCannula(employee, patient, workflow.CannulaId.Value);
	}

	private static void RemoveHospitalInsertedCannula(ICharacter employee, ICharacter patient, long itemId,
		long removalProcedureId = 0)
	{
		if (InstalledCannula(patient, itemId) is not { } cannula)
		{
			StageUnusedCannula(employee, itemId);
			return;
		}

		if (cannula.ConnectedItems.Any() || (patient.Location ?? employee.Location) is not { } location)
		{
			return;
		}

		var cannulaItem = cannula.Parent;
		patient.Body.RemoveImplant(cannula);
		// Emergency release skips the native procedure, but the configured
		// disposition still applies once this hospital line has been used.
		if (removalProcedureId > 0 && patient.Gameworld.SurgicalProcedures?.Get(removalProcedureId)
		    is DecannulationProcedure { DestroyCannula: true })
		{
			cannulaItem.Delete();
		}
		else
		{
			cannulaItem.RoomLayer = patient.Location is null ? employee.RoomLayer : patient.RoomLayer;
			location.Insert(cannulaItem);
		}

		patient.Location?.HandleRoomEcho(new EmoteOutput(new Emote(
			"@ remove|removes the hospital-installed cannula from $0 at the end of IV treatment.",
			employee, patient)));
	}

	// Native decannulation can leave a reusable item in the doctor's hand.
	// Keep only that tracked item available to the next supply check.
	private static void StageUnusedCannula(ICharacter employee, long itemId)
	{
		if (employee.Location is not null &&
		    EmploymentWorkerItemLocator.HeldOrWieldedItems(employee).FirstOrDefault(x => x.Id == itemId) is { } item &&
		    item.GetItemType<ICannula>() is { InstalledBody: null } && HospitalIvEquipment.Free(item) &&
		    employee.Body.CanDrop(item, 0))
		{
			employee.Body.Drop(item, silent: true);
		}
	}

	private static IEnumerable<IGameItem> DeepItemsOrSelf(IGameItem item)
	{
		var deepItems = item.DeepItems?.ToList();
		return deepItems?.Any() == true ? deepItems : [item];
	}

	private static bool TryBeginTrackedProcedure(IEmploymentTaskContext context, ICharacter employee, ICharacter patient,
		IHospital hospital, IHospitalServiceRequest request, ISurgicalProcedure procedure, object[] args,
		out string reason,
		Action<SurgicalProcedureEffect, bool, CheckOutcome>? onResolved = null, AnaesthesiaOrder? anaesthesia = null,
		Func<string?>? checkProcedure = null)
	{
		if (procedure.RequiresUnconsciousPatient && !patient.IsHelpless)
		{
			reason = $"{procedure.ProcedureName} requires the patient to be helpless or unconscious.";
			return false;
		}

		if (!procedure.CanPerformProcedure(employee, patient, args))
		{
			reason = procedure.WhyCannotPerformProcedure(employee, patient, args);
			return false;
		}

		if (!TryPrepareSurgicalTarget(employee, patient, request, procedure, args, out reason))
		{
			return false;
		}

		var existing = employee.CombinedEffectsOfType<SurgicalProcedureEffect>().ToHashSet();
		procedure.PerformProcedure(employee, patient, args);
		var effect = employee.CombinedEffectsOfType<SurgicalProcedureEffect>()
		                     .FirstOrDefault(x => !existing.Contains(x) &&
		                                          CharacterInstanceIdentityComparer.SamePhysicalInstance(x.Patient, patient));
		if (effect is null)
		{
			reason = $"{procedure.ProcedureName} did not start a trackable procedure for this patient.";
			return false;
		}

		effect.HospitalRequestId = request.Id;
		if (anaesthesia is { Stage: AnaesthesiaStage.RemovingAccess })
		{
			effect.ContinueRemovalOnWaking = true;
			effect.HospitalPhaseFailure = () =>
				request.Status == HospitalServiceRequestStatus.InProgress &&
				InstalledCannula(patient, anaesthesia.CannulaId) is { } line && !line.ConnectedItems.Any() &&
				line.InstalledBody == patient.Body && !line.Parent.Deleted
					? null
					: "The IV access changed before it could be removed.";
		}
		else if (anaesthesia is not null)
		{
			effect.HospitalPhaseFailure = () => CheckAnaesthesia(employee, patient, request, anaesthesia, out _);
		}

		if (checkProcedure is not null)
		{
			var checkAccess = effect.HospitalPhaseFailure;
			effect.HospitalPhaseFailure = () => checkAccess?.Invoke() ?? checkProcedure();
		}

		effect.OnProcedureResolved = onResolved ?? ((resolved, completed, outcome) =>
			ResolveStagedProcedure(context, employee, hospital, request, resolved, completed, outcome, anaesthesia));
		reason = string.Empty;
		return true;
	}

	private static bool TryPrepareSurgicalTarget(ICharacter employee, ICharacter patient,
		IHospitalServiceRequest request, ISurgicalProcedure procedure, object[] args, out string reason)
	{
		reason = string.Empty;
		if (!procedure.RequiresTargetBodypartExposure)
		{
			return true;
		}

		IBodypart? bodypart;
		try
		{
			bodypart = procedure.TargetBodypart(employee, patient, args);
		}
		catch (Exception)
		{
			reason = $"{procedure.ProcedureName} could not resolve its target bodypart for preparation.";
			return false;
		}

		if (bodypart is null)
		{
			reason = $"{procedure.ProcedureName} requires an exposed bodypart, but no valid target bodypart was supplied.";
			return false;
		}

		if (IsBodypartExposed(patient.Body, bodypart))
		{
			return true;
		}

		return TryExposeSurgicalBodypart(employee, patient, request, bodypart, out reason);
	}

	internal static bool IsBodypartExposed(IBody body, IBodypart bodypart)
	{
		return body.ExposedBodyparts.Any(x => x == bodypart || x.CountsAs(bodypart) || bodypart.CountsAs(x)) ||
		       body.VisiblySeveredBodyparts.Any(x => x == bodypart || x.CountsAs(bodypart) || bodypart.CountsAs(x));
	}

	internal static bool TryExposeSurgicalBodypart(ICharacter employee, ICharacter patient, IBodypart bodypart,
		out string reason)
	{
		return TryExposeSurgicalBodypart(employee, patient, null, bodypart, out reason);
	}

	private static bool TryExposeSurgicalBodypart(ICharacter employee, ICharacter patient,
		IHospitalServiceRequest? request, IBodypart bodypart, out string reason)
	{
		var destination = patient.Location ?? employee.Location;
		if (destination is null)
		{
			reason = $"There is nowhere safe to place clothing removed from {patient.HowSeen(employee)}.";
			return false;
		}

		// Every worn layer at the site affects Body.ExposedBodyparts. A
		// profile's PreventsRemoval only blocks taking off layers below it.
		var coveringItems = patient.Body.WornItemsFullInfo
		                           .Where(x => x.Wearloc == bodypart || x.Wearloc.CountsAs(bodypart) ||
		                                       bodypart.CountsAs(x.Wearloc))
		                           .Select(x => x.Item)
		                           .DistinctBy(x => x.Id)
		                           .ToList();
		if (!coveringItems.Any())
		{
			reason = $"{patient.HowSeen(employee, true)}'s {bodypart.FullDescription()} is not exposed, but no removable covering item could be identified.";
			return false;
		}

		bool RemoveItemAndCoverings(IGameItem item, out IGameItem? problemItem)
		{
			if (!patient.Body.DirectWornItems.Any(x => x.Id == item.Id))
			{
				problemItem = null;
				return true;
			}

			// Grant consent only for this garment and only while running
			// its native removal. Removal events can execute arbitrary progs.
			bool TryRemove() => InventoryModule.WithStripItemConsent(employee, patient, item, true, () =>
			{
				if (!patient.Body.CanBeRemoved(item, employee))
				{
					return false;
				}

				patient.Body.RemoveItem(item, null!, employee);
				return true;
			});

			var originalHolder = item.GetItemType<IHoldable>()?.HeldBy;
			if (!TryRemove())
			{
				// Match Body.CanBeRemoved. A garment may span several
				// parts. Leave non-blocking accessories on other parts alone.
				var outerItems = patient.Body.WornItemsFullInfo
					.GroupBy(x => x.Wearloc)
					.Select(group => group.SkipWhile(x => x.Item.Id != item.Id)
						.Skip(1)
						.LastOrDefault(x => x.Profile.PreventsRemoval).Item)
					.OfType<IGameItem>()
					.DistinctBy(x => x.Id)
					.ToList();
				if (!outerItems.Any())
				{
					problemItem = item;
					return false;
				}

				foreach (var outerItem in outerItems)
				{
					if (!RemoveItemAndCoverings(outerItem, out problemItem))
					{
						return false;
					}
				}

				if (!TryRemove())
				{
					problemItem = item;
					return false;
				}
			}

			// Removing a worn item clears WornBy and the body's worn list
			// before the ordinary drop clears HeldBy. Finish that handoff
			// only if no removal callback actually took custody of the item.
			if (originalHolder == patient.Body && item.GetItemType<IHoldable>()?.HeldBy == originalHolder &&
			    !item.Deleted && !item.Destroyed && item.ContainedIn is null &&
			    ComponentItemTransfer.DirectLocationOf(item) is null &&
			    item.GetItemType<IBeltable>()?.ConnectedTo is null &&
			    item.GetItemType<IWearable>()?.WornBy is null &&
			    !patient.Body.DirectItems.Any(x => x.Id == item.Id))
			{
				item.Drop(null!);
			}

			if (item.Deleted || item.Destroyed || item.InInventoryOf is not null || item.ContainedIn is not null ||
			    item.GetItemType<IBeltable>()?.ConnectedTo is not null ||
			    ComponentItemTransfer.DirectLocationOf(item) is { } room && room != destination ||
			    patient.Body.DirectWornItems.Any(x => x.Id == item.Id))
			{
				problemItem = item;
				return false;
			}

			item.RoomLayer = patient.RoomLayer;
			if (destination.GameItems.All(x => x.Id != item.Id))
			{
				destination.Insert(item, true);
			}
			if (request is not null && !HospitalPatientFlow.StagePatientBelongings(request, patient, destination, [item]))
			{
				problemItem = item;
				return false;
			}
			problemItem = null;
			return true;
		}

		employee.OutputHandler.Send(new EmoteOutput(new Emote(
			$"@ prepare|prepares $0's {bodypart.FullDescription()} for surgery, removing only the clothing needed to expose it.",
			employee, patient)));
		foreach (var item in coveringItems.AsEnumerable().Reverse())
		{
			if (RemoveItemAndCoverings(item, out var problemItem))
			{
				continue;
			}

			reason = $"{patient.HowSeen(employee, true)}'s {bodypart.FullDescription()} could not be exposed because {problemItem?.HowSeen(employee) ?? "an item"} could not be removed.";
			return false;
		}

		if (!IsBodypartExposed(patient.Body, bodypart))
		{
			reason = $"{patient.HowSeen(employee, true)}'s {bodypart.FullDescription()} remains covered after removing the available clothing.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private static ServiceExecutionResult PerformBloodDonation(IEmploymentTaskContext context, ICharacter employee,
		ICharacter donor, IHospitalServiceRequest request, HospitalTreatmentProgress progress)
	{
		// A donor can change after collection. A saved claim is payable
		// without requiring them to qualify for another draw.
		var workflow = progress.BloodWorkflow;
		if (workflow?.Stage is not (BloodWorkflowStagePayingDonor or BloodWorkflowStageDecannulating) &&
		    (donor.Body.BloodLiquid is null || donor.Body.Bloodtype is null || donor.Body.TotalBloodVolumeLitres <= 0.0))
		{
			return new ServiceExecutionResult(false, $"{donor.HowSeen(employee, true)} cannot donate blood.",
				string.Empty, Progress: progress);
		}

		if (workflow is null)
		{
			workflow = new BloodWorkflowProgress { Kind = BloodDonationPhase };
			progress.ActivePhase = BloodDonationPhase;
			progress.ActiveExpectedCount = 0;
			progress.BloodWorkflow = workflow;
		}

		if (string.IsNullOrWhiteSpace(workflow.Stage))
		{
			return StartDonationWorkflow(context, employee, donor, request, progress, workflow);
		}

		if (workflow.Stage.EqualTo(BloodWorkflowStageCannulating))
		{
			if (WorkflowCannula(donor, workflow) is null)
			{
				return new ServiceExecutionResult(false, "IV cannulation was interrupted. The expected cannula is missing.",
					string.Empty, Progress: progress);
			}

			return StartDonationWorkflow(context, employee, donor, request, progress, workflow);
		}

		if (workflow.Stage.EqualTo(BloodWorkflowStageDecannulating))
		{
			if (WorkflowCannula(donor, workflow) is not null)
			{
				return new ServiceExecutionResult(false, "IV decannulation was interrupted. The hospital cannula is still installed.",
					string.Empty, Progress: progress);
			}

			if (workflow.HospitalInsertedCannula && workflow.CannulaId is { } removed)
			{
				StageUnusedCannula(employee, removed);
			}

			return CompleteDonationWorkflow(context, employee, donor, request, progress, workflow);
		}

		if (workflow.Stage.EqualTo(BloodWorkflowStagePayingDonor))
		{
			return CompleteDonationWorkflow(context, employee, donor, request, progress, workflow);
		}

		if (!workflow.Stage.EqualTo(BloodWorkflowStageDraining))
		{
			return new ServiceExecutionResult(false, "The blood donation workflow is in an unknown state.", string.Empty,
				Progress: progress);
		}

		var container = BloodWorkflowContainer(context, employee, request, workflow, "drain");
		if (container is null)
		{
			NeutralizeBloodWorkflowGear(context, employee, donor, request, workflow);
			return new ServiceExecutionResult(false, "The active blood donation IV container is no longer available.",
				string.Empty, Progress: progress);
		}

		if (!TryMeasureTransfer(container, workflow, donor, out var collectedLitres, out var active))
		{
			return new ServiceExecutionResult(false, "The donation bag no longer matches the recorded transfer.",
				string.Empty, Progress: progress);
		}

		if (collectedLitres + BloodWorkflowToleranceLitres < workflow.TargetLitres)
		{
			if (!active || donor.Body.CurrentBloodVolumeLitres <=
			    donor.Body.TotalBloodVolumeLitres * MinimumBloodFractionForDonation + BloodWorkflowToleranceLitres)
			{
				return new ServiceExecutionResult(false,
					$"The donation stopped after {collectedLitres.ToString("N3", employee)}L. No full donation was collected.",
					string.Empty, Progress: progress);
			}

			return new ServiceExecutionResult(true,
				$"{employee.HowSeen(employee, true)} is drawing blood from {donor.HowSeen(employee)} into {container.Parent.HowSeen(employee)}.",
				container.Parent.Id.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
		}

		workflow.CompletedLitres = workflow.TargetLitres;
		workflow.UsedContainerIds.Add(container.Parent.Id);
		workflow.Stage = BloodWorkflowStagePayingDonor;
		return CompleteDonationWorkflow(context, employee, donor, request, progress, workflow);
	}

	private static ServiceExecutionResult StartDonationWorkflow(IEmploymentTaskContext context, ICharacter employee,
		ICharacter donor, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow)
	{
		var hospital = request.Hospital;
		var stockItems = CandidateHospitalItems(context, employee, request)
			.Where(x => workflow.ContainerId is null || x.Id == workflow.ContainerId ||
			            !IsIvCapableLiquidContainerItem(x, "drain"));
		var circuit = HospitalBloodSupplies.SelectCircuit(hospital, request.Service, donor, stockItems,
			request.ProcedureParameters, workflow.CannulaId);
		if (circuit is null)
		{
			// The staged empty bag still goes back to stores if access or
			// the drip became unusable between delivery and bedside checks.
			workflow.ContainerId ??= HospitalBloodSupplies.DonationBag(
				CandidateIvLiquidContainers(context, employee, request, "drain"),
				hospital.Gameworld.UnitManager.BaseFluidToLitres)?.Parent.Id;
			return new ServiceExecutionResult(false, "There is no prepared empty IV blood bag with compatible equipment.",
				string.Empty, Progress: progress);
		}

		var container = circuit.Bags[0];
		workflow.ContainerId = container.Parent.Id;
		if (!HospitalServiceAvailability.TryQuoteDonation(hospital, request.Service, donor, container,
			    out var litres, out var stock, out var payout, out var reason))
		{
			return new ServiceExecutionResult(false, reason, string.Empty, Progress: progress);
		}

		workflow.TargetLitres = litres;
		workflow.StockBeforeLitres = stock;
		workflow.DonorPayout = payout;
		var cannula = circuit.Access;
		if (!circuit.Installed)
		{
			if (!TryBeginBloodCannulation(context, employee, donor, request, progress, workflow,
				    cannula.Parent, out var cannulationMessage))
			{
				return new ServiceExecutionResult(false, cannulationMessage, string.Empty, Progress: progress);
			}

			return new ServiceExecutionResult(true, cannulationMessage,
				workflow.CannulaId?.ToString("F0", CultureInfo.InvariantCulture) ?? string.Empty, false,
				Progress: progress);
		}

		workflow.HospitalInsertedCannula = workflow.HospitalInsertedCannula && workflow.CannulaId == cannula.Parent.Id;
		workflow.CannulaId = cannula.Parent.Id;
		if (!TryPrepareBloodIvCircuit(context, employee, donor, request, progress, workflow, circuit, "drain",
			out var message))
		{
			return new ServiceExecutionResult(false, message, string.Empty, Progress: progress);
		}

		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} prepared an IV blood donation from {donor.HowSeen(employee)} into {container.Parent.HowSeen(employee)}.",
			container.Parent.Id.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
	}

	private static ServiceExecutionResult CompleteDonationWorkflow(IEmploymentTaskContext context, ICharacter employee,
		ICharacter donor, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow)
	{
		var amountLitres = workflow.CompletedLitres;
		var containerId = workflow.UsedContainerIds.OrderBy(x => x).LastOrDefault();
		var payout = TryPayBloodDonor(context, employee, donor, request, progress, workflow, out var payoutMessage);
		if (payout != BloodDonorPayoutResult.ClaimPending)
		{
			NeutralizeBloodWorkflowGear(context, employee, donor, request, workflow);
		}

		if (payout is BloodDonorPayoutResult.ClaimPending or BloodDonorPayoutResult.Failed)
		{
			return new ServiceExecutionResult(true,
				$"{employee.HowSeen(employee, true)} collected {amountLitres.ToString("N3", employee)}L of blood from {donor.HowSeen(employee)}, but completion is waiting for the donor payout: {payoutMessage}",
				containerId.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
		}

		if (workflow.HospitalInsertedCannula && WorkflowCannula(donor, workflow) is not null)
		{
			if (!TryBeginBloodDecannulation(context, employee, donor, request, progress, workflow, out var removal))
			{
				return new ServiceExecutionResult(false, removal, string.Empty, Progress: progress);
			}

			return new ServiceExecutionResult(true, removal, containerId.ToString("F0", CultureInfo.InvariantCulture),
				false, Progress: progress);
		}

		progress.ActivePhase = null;
		progress.ActiveExpectedCount = 0;
		progress.CompletedPhases.Add(BloodDonationPhase);
		progress.RememberBloodBags(workflow);
		progress.BloodWorkflow = null;
		employee.OutputHandler.Send(new EmoteOutput(new Emote(
			"@ finish|finishes drawing blood from $0 and secure|secures the IV collection gear.", employee, donor)));
		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} collected {amountLitres.ToString("N3", employee)}L of blood from {donor.HowSeen(employee)}{payoutMessage}",
			payout == BloodDonorPayoutResult.Paid
				? $"{containerId.ToString("F0", CultureInfo.InvariantCulture)};payout=true"
				: containerId.ToString("F0", CultureInfo.InvariantCulture),
			Progress: progress);
	}

	public static double CurrentBloodStockLitres(IHospital hospital, IBloodtype bloodtype)
	{
		return hospital.Locations
		               .SelectMany(x => x.GameItems.SelectMany(y => y.DeepItems.Append(y)))
		               .DistinctBy(x => x.Id)
		               .Where(x => x is not null)
		               .SelectNotNull(x => x!.GetItemType<ILiquidContainer>())
		               .Sum(x => (x.LiquidMixture?.Instances
		                         .OfType<BloodLiquidInstance>()
		                         .Where(y => y.BloodType?.Id == bloodtype.Id)
		                         .Sum(y => y.Amount) ?? 0.0) * hospital.Gameworld.UnitManager.BaseFluidToLitres);
	}

	private static ServiceExecutionResult PerformBloodTransfusion(IEmploymentTaskContext context, ICharacter employee,
		ICharacter recipient, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		bool allowBloodVolumeSubstitute = false)
	{
		if (recipient.Body.BloodLiquid is null || recipient.Body.Bloodtype is null || recipient.Body.TotalBloodVolumeLitres <= 0.0)
		{
			return new ServiceExecutionResult(false, $"{recipient.HowSeen(employee, true)} cannot receive a blood transfusion.", string.Empty);
		}

		var workflow = progress.BloodWorkflow;
		var hasActiveWorkflow = workflow is not null && workflow.Kind.EqualTo(BloodTransfusionPhase);
		var neededLitres = HospitalBloodSupplies.NeededLitres(request.Hospital, request.Service, recipient);
		if (neededLitres <= BloodWorkflowToleranceLitres && !hasActiveWorkflow)
		{
			return new ServiceExecutionResult(false, $"{recipient.HowSeen(employee, true)} does not need additional blood volume.", string.Empty);
		}

		HospitalBloodSupplies.Circuit? circuit = null;
		if (workflow is null || !workflow.Kind.EqualTo(BloodTransfusionPhase))
		{
			circuit = HospitalBloodSupplies.SelectCircuit(request.Hospital, request.Service, recipient,
				CandidateHospitalItems(context, employee, request), request.ProcedureParameters,
				useSubstitute: allowBloodVolumeSubstitute ? null : false);
			if (circuit is null)
			{
				var sawIncompatible = CandidateIvLiquidContainers(context, employee, request, "drip")
				                      .Any(x => (x.LiquidMixture?.Instances.OfType<BloodLiquidInstance>().Any(y =>
					                      y.BloodType is null ||
					                      !recipient.Body.Bloodtype.IsCompatibleWithDonorBlood(y.BloodType)) ?? false));
				return new ServiceExecutionResult(false, sawIncompatible
					? "The prepared IV blood product is not compatible with the recipient."
					: $"The prepared IV equipment and compatible blood cannot supply {neededLitres.ToString("N3", employee)}L.", string.Empty,
					Progress: progress);
			}

			workflow = new BloodWorkflowProgress
			{
				Kind = BloodTransfusionPhase,
				TargetLitres = neededLitres,
				StartingPatientBloodLitres = recipient.Body.CurrentBloodVolumeLitres,
				UseSubstitute = circuit.UseSubstitute
			};
			progress.BloodBagIds.UnionWith(circuit.Bags.Select(x => x.Parent.Id));

			progress.ActivePhase = BloodTransfusionPhase;
			progress.ActiveExpectedCount = 0;
			progress.BloodWorkflow = workflow;
		}

		if (string.IsNullOrWhiteSpace(workflow.Stage))
		{
			var newlyReserved = HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) &&
			                    !progress.Reservations.ContainsKey(BloodTransfusionPhase);
			if (newlyReserved)
			{
				progress.PendingStart = true;
				AddUsageQuote(request.Hospital, progress, BloodTransfusionPhase, HospitalServiceType.BloodTransfusion, 1);
				if (!TrySecureUsageReservations(context, request.Hospital, request, progress, out var creditError))
				{
					progress.PendingStart = false;
					progress.Reservations.Remove(BloodTransfusionPhase);
					progress.BloodWorkflow = null;
					progress.ActivePhase = null;
					return new ServiceExecutionResult(false, creditError, string.Empty, Progress: progress);
				}
			}

			var result = StartTransfusionWorkflow(context, employee, recipient, request, progress, workflow, circuit);
			if (!newlyReserved)
			{
				return result;
			}

			if (result.Success)
			{
				// Neither the procedure nor the IV can tick before this turn returns.
				progress.PendingStart = false;
				try
				{
					CommitUsageReservations(context, request.Hospital, request, progress, null, 0M, request.Price, string.Empty);
					return result;
				}
				catch (Exception error) when (LoanService.IsDatabaseFailure(error))
				{
					foreach (var effect in employee.CombinedEffectsOfType<SurgicalProcedureEffect>()
						         .Where(x => x.HospitalRequestId == request.Id).ToList())
					{
						effect.OnProcedureResolved = null;
						employee.RemoveEffect(effect, true);
					}

					NeutralizeBloodWorkflowGear(context, employee, recipient, request, workflow);
					result = new ServiceExecutionResult(false, "The hospital could not record the start of the transfusion.",
						string.Empty, Progress: progress);
				}
			}

			if (!TryReleaseBedsideReservation(context, request.Hospital, request, progress, BloodTransfusionPhase))
			{
				return new ServiceExecutionResult(true, AwaitingUsageRelease, BloodTransfusionPhase, false,
					Progress: HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request));
			}

			return result;
		}

		if (workflow.Stage.EqualTo(BloodWorkflowStageCannulating))
		{
			if (WorkflowCannula(recipient, workflow) is null)
			{
				return new ServiceExecutionResult(false, "IV cannulation was interrupted. The expected cannula is missing.",
					string.Empty, Progress: progress);
			}

			if (HospitalBloodSupplies.NeededLitres(request.Hospital, request.Service, recipient) <= BloodWorkflowToleranceLitres)
			{
				return new ServiceExecutionResult(false, "The patient's volume recovered before transfusion. No liquid was given.",
					string.Empty, Progress: progress);
			}

			return StartTransfusionWorkflow(context, employee, recipient, request, progress, workflow);
		}

		if (workflow.Stage.EqualTo(BloodWorkflowStageDecannulating))
		{
			if (WorkflowCannula(recipient, workflow) is not null)
			{
				return new ServiceExecutionResult(false, "IV decannulation was interrupted. The hospital cannula is still installed.",
					string.Empty, Progress: progress);
			}

			if (workflow.HospitalInsertedCannula && workflow.CannulaId is { } removed)
			{
				StageUnusedCannula(employee, removed);
			}

			return CompleteTransfusionWorkflow(employee, recipient, progress, workflow);
		}

		if (!workflow.Stage.EqualTo(BloodWorkflowStageDripping))
		{
			return new ServiceExecutionResult(false, "The blood transfusion workflow is in an unknown state.",
				string.Empty, Progress: progress);
		}

		var container = BloodWorkflowContainer(context, employee, request, workflow, "drip");
		if (container is null)
		{
			NeutralizeBloodWorkflowGear(context, employee, recipient, request, workflow);
			return new ServiceExecutionResult(false, "The active transfusion IV container is no longer available.",
				string.Empty, Progress: progress);
		}

		if (!TryMeasureTransfer(container, workflow, recipient, out var deliveredThisContainer, out var active))
		{
			return new ServiceExecutionResult(false, "The transfusion bag no longer matches the recorded transfer.",
				string.Empty, Progress: progress);
		}

		var deliveredTotal = Math.Min(workflow.TargetLitres, workflow.CompletedLitres + deliveredThisContainer);
		if (deliveredTotal + BloodWorkflowToleranceLitres >= workflow.TargetLitres ||
		    recipient.Body.CurrentBloodVolumeLitres >= recipient.Body.TotalBloodVolumeLitres - BloodWorkflowToleranceLitres)
		{
			workflow.CompletedLitres = deliveredTotal;
			workflow.UsedContainerIds.Add(container.Parent.Id);
			NeutralizeBloodWorkflowGear(context, employee, recipient, request, workflow);
			if (workflow.HospitalInsertedCannula && WorkflowCannula(recipient, workflow) is not null)
			{
				if (!TryBeginBloodDecannulation(context, employee, recipient, request, progress, workflow,
					out var decannulationMessage))
				{
					return new ServiceExecutionResult(false, decannulationMessage, string.Empty, Progress: progress);
				}

				return new ServiceExecutionResult(true, decannulationMessage,
					container.Parent.Id.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
			}

			return CompleteTransfusionWorkflow(employee, recipient, progress, workflow);
		}

		if (container.LiquidVolume * recipient.Gameworld.UnitManager.BaseFluidToLitres > BloodWorkflowToleranceLitres)
		{
			if (!active || HospitalBloodSupplies.ProductAmount(container, recipient.Body.Bloodtype, workflow.UseSubstitute) <= 0.0)
			{
				return new ServiceExecutionResult(false,
					$"The IV transfusion was interrupted after {deliveredTotal.ToString("N3", employee)}L.",
					string.Empty, Progress: progress);
			}

			return new ServiceExecutionResult(true,
				$"{employee.HowSeen(employee, true)} is administering {(workflow.UseSubstitute ? "blood-volume substitute" : "compatible blood")} to {recipient.HowSeen(employee)} through {container.Parent.HowSeen(employee)}.",
				container.Parent.Id.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
		}

		workflow.CompletedLitres = deliveredTotal;
		workflow.UsedContainerIds.Add(container.Parent.Id);
		NeutralizeBloodWorkflowGear(context, employee, recipient, request, workflow);
		var next = NextTransfusionCircuit(context, employee, request, recipient, workflow);
		if (next is null)
		{
			return new ServiceExecutionResult(false,
				$"The transfusion stopped after {workflow.CompletedLitres.ToString("N3", employee)}L because no further compatible IV blood product was available.",
				string.Empty, Progress: progress);
		}

		if (!TryPrepareBloodIvCircuit(context, employee, recipient, request, progress, workflow, next, "drip",
			out var nextMessage))
		{
			return new ServiceExecutionResult(false, nextMessage, string.Empty, Progress: progress);
		}

		var nextContainer = next.Bags[0];
		return new ServiceExecutionResult(true,
			$"{employee.HowSeen(employee, true)} continued the transfusion for {recipient.HowSeen(employee)} with {nextContainer.Parent.HowSeen(employee)}.",
			nextContainer.Parent.Id.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
	}

	private static ServiceExecutionResult StartTransfusionWorkflow(IEmploymentTaskContext context, ICharacter employee,
		ICharacter recipient, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow, HospitalBloodSupplies.Circuit? circuit = null)
	{
		circuit ??= NextTransfusionCircuit(context, employee, request, recipient, workflow);
		if (circuit is null)
		{
			return new ServiceExecutionResult(false, "The prepared transfusion supplies are no longer suitable.",
				string.Empty, Progress: progress);
		}

		var cannula = circuit.Access;
		if (!circuit.Installed)
		{
			if (!TryBeginBloodCannulation(context, employee, recipient, request, progress, workflow,
				    cannula.Parent, out var cannulationMessage))
			{
				return new ServiceExecutionResult(false, cannulationMessage, string.Empty, Progress: progress);
			}

			return new ServiceExecutionResult(true, cannulationMessage,
				workflow.CannulaId?.ToString("F0", CultureInfo.InvariantCulture) ?? string.Empty, false,
				Progress: progress);
		}

		workflow.HospitalInsertedCannula = workflow.HospitalInsertedCannula && workflow.CannulaId == cannula.Parent.Id;
		workflow.CannulaId = cannula.Parent.Id;
		var container = circuit.Bags[0];
		if (!TryPrepareBloodIvCircuit(context, employee, recipient, request, progress, workflow, circuit, "drip",
			out var message))
		{
			return new ServiceExecutionResult(false, message, string.Empty, Progress: progress);
		}

		return new ServiceExecutionResult(true,
			workflow.UseSubstitute
				? $"{employee.HowSeen(employee, true)} prepared an IV blood-volume substitute for {recipient.HowSeen(employee)} because compatible blood was insufficient."
				: $"{employee.HowSeen(employee, true)} prepared compatible IV blood for transfusion into {recipient.HowSeen(employee)}.",
			container.Parent.Id.ToString("F0", CultureInfo.InvariantCulture), false, Progress: progress);
	}

	private static ServiceExecutionResult CompleteTransfusionWorkflow(ICharacter employee, ICharacter recipient,
		HospitalTreatmentProgress progress, BloodWorkflowProgress workflow)
	{
		progress.ActivePhase = null;
		progress.ActiveExpectedCount = 0;
		progress.CompletedPhases.Add(BloodTransfusionPhase);
		progress.RememberBloodBags(workflow);
		progress.BloodWorkflow = null;
		var amountLitres = Math.Min(workflow.TargetLitres, workflow.CompletedLitres);
		employee.OutputHandler.Send(new EmoteOutput(new Emote(
			workflow.UseSubstitute
				? "@ finish|finishes administering an IV blood-volume substitute to $0 and secure|secures the IV gear."
				: "@ finish|finishes transfusing compatible blood into $0 and secure|secures the IV gear.",
			employee, recipient)));
		return new ServiceExecutionResult(true,
			workflow.UseSubstitute
				? $"{employee.HowSeen(employee, true)} administered {amountLitres.ToString("N3", employee)}L of blood-volume substitute to {recipient.HowSeen(employee)} because compatible blood was insufficient."
				: $"{employee.HowSeen(employee, true)} transfused {amountLitres.ToString("N3", employee)}L of compatible blood into {recipient.HowSeen(employee)} from {workflow.UsedContainerIds.Count.ToString("N0", employee)} container{(workflow.UsedContainerIds.Count == 1 ? "" : "s")}.",
			workflow.UsedContainerIds.Select(x => x.ToString("F0", CultureInfo.InvariantCulture)).ListToCommaSeparatedValues(),
			Progress: progress);
	}

	private static ILiquidContainer? BloodWorkflowContainer(IEmploymentTaskContext context, ICharacter employee,
		IHospitalServiceRequest request, BloodWorkflowProgress workflow, string switchMode)
	{
		if (workflow.ContainerId is not { } containerId)
		{
			return null;
		}

		return CandidateIvLiquidContainers(context, employee, request, switchMode)
		       .FirstOrDefault(x => x.Parent.Id == containerId);
	}

	private static HospitalBloodSupplies.Circuit? NextTransfusionCircuit(IEmploymentTaskContext context,
		ICharacter employee, IHospitalServiceRequest request, ICharacter recipient, BloodWorkflowProgress workflow)
	{
		var available = CandidateHospitalItems(context, employee, request)
			.Where(x => !workflow.UsedContainerIds.Contains(x.Id));
		return HospitalBloodSupplies.SelectCircuit(request.Hospital, request.Service, recipient, available,
			request.ProcedureParameters, workflow.CannulaId, workflow.TargetLitres - workflow.CompletedLitres,
			workflow.UseSubstitute);
	}

	private static IEnumerable<ILiquidContainer> CandidateLiquidContainers(IEmploymentTaskContext context,
		ICharacter employee, IHospitalServiceRequest request)
	{
		return CandidateHospitalItems(context, employee, request)
		       .Select(x => x.GetItemType<ILiquidContainer>()).Where(x => x is not null).Select(x => x!);
	}

	private static IEnumerable<object> ServiceProcedureArguments(ICharacter employee, ICharacter patient,
		IHospitalServiceRequest request, ISurgicalProcedure procedure)
	{
		return ServiceProcedureArguments(employee, patient, request.Service, request.ProcedureParameters, procedure);
	}

	private static IEnumerable<object> ServiceProcedureArguments(ICharacter employee, ICharacter patient,
		IHospitalService service, string? procedureParameters, ISurgicalProcedure procedure)
	{
		var parameterText = string.IsNullOrWhiteSpace(procedureParameters)
			? service.ProcedureParameters
			: procedureParameters;
		if (string.IsNullOrWhiteSpace(parameterText))
		{
			foreach (var argument in AutomaticProcedureArguments(employee, patient, procedure))
			{
				yield return argument;
			}

			yield break;
		}

		var stack = new StringStack(parameterText);
		while (!stack.IsFinished)
		{
			var token = stack.PopSpeech();
			if (patient.Body.GetTargetBodypart(token) is { } bodypart)
			{
				yield return bodypart;
				continue;
			}

			if (patient.Body.Organs.FirstOrDefault(x => x.Name.EqualTo(token) || x.FullDescription().EqualTo(token)) is { } organ)
			{
				yield return organ;
				continue;
			}

			yield return token;
		}
	}

	private static IEnumerable<object> AutomaticProcedureArguments(ICharacter employee, ICharacter patient,
		ISurgicalProcedure procedure)
	{
		switch (procedure.Procedure)
		{
			case SurgicalProcedureType.Triage:
			case SurgicalProcedureType.DetailedExamination:
				yield break;
			case SurgicalProcedureType.Decannulation:
				if (PatientCannula(patient)?.Parent is { } cannulaItem)
				{
					yield return cannulaItem.Keywords.FirstOrDefault() ?? cannulaItem.Name;
				}
				yield break;
			case SurgicalProcedureType.Cannulation:
			case SurgicalProcedureType.ExploratorySurgery:
			case SurgicalProcedureType.TraumaControl:
			case SurgicalProcedureType.Amputation:
			case SurgicalProcedureType.Replantation:
			case SurgicalProcedureType.SurgicalBoneSetting:
			case SurgicalProcedureType.InvasiveProcedureFinalisation:
			case SurgicalProcedureType.RemoveImplant:
			case SurgicalProcedureType.ConfigureImplantPower:
			case SurgicalProcedureType.ConfigureImplantInterface:
				if (BestSurgicalBodypartTarget(patient, procedure) is { } bodypart)
				{
					yield return bodypart;
				}
				yield break;
			case SurgicalProcedureType.InstallImplant:
				if (BestSurgicalBodypartTarget(patient, procedure) is { } implantBodypart)
				{
					yield return implantBodypart;
				}
				yield break;
			case SurgicalProcedureType.InstallProsthetic:
				yield break;
			case SurgicalProcedureType.OrganStabilisation:
			case SurgicalProcedureType.OrganExtraction:
				if (BestOrganSurgeryTarget(patient) is var (access, organ) && access is not null && organ is not null)
				{
					yield return access;
					yield return organ;
				}
				yield break;
			case SurgicalProcedureType.OrganTransplant:
				if (BestSurgicalBodypartTarget(patient, procedure) is { } transplantAccess)
				{
					yield return transplantAccess;
				}
				yield break;
		}
	}

	internal static IBodypart? BestSurgicalBodypartTarget(ICharacter patient, ISurgicalProcedure procedure)
	{
		if (procedure.Procedure == SurgicalProcedureType.InvasiveProcedureFinalisation)
		{
			return patient.EffectsOfType<ISurgeryFinalisationRequiredEffect>()
			              .Select(x => x.Bodypart)
			              .FirstOrDefault(x => patient.Body.Bodyparts.Contains(x) && procedure.IsPermissibleBodypart(x));
		}

		bool IsCandidate(IBodypart part) => procedure is ExploratorySurgery exploration
			? patient.Body.Bodyparts.Contains(part) && exploration.CanExplore(part)
			: procedure.IsPermissibleBodypart(part);

		if (patient.Wounds
		           .Where(x => x.Bodypart is IBodypart)
		           .Select(x => (IBodypart)x.Bodypart)
		           .Where(IsCandidate)
		           .OrderByDescending(x => IsBodypartExposed(patient.Body, x))
		           .ThenByDescending(x => x.RelativeHitChance)
		           .FirstOrDefault() is { } woundBodypart)
		{
			return woundBodypart;
		}

		return patient.Body.Bodyparts
		              .Where(IsCandidate)
		              .OrderByDescending(x => IsBodypartExposed(patient.Body, x))
		              .ThenByDescending(x => x.RelativeHitChance)
		              .FirstOrDefault();
	}

	private static (IBodypart? AccessBodypart, IOrganProto? Organ) BestOrganSurgeryTarget(ICharacter patient)
	{
		var organ = patient.Wounds
		                   .Where(x => x.Bodypart is IOrganProto)
		                   .OrderByDescending(x => x.CurrentDamage)
		                   .Select(x => (IOrganProto)x.Bodypart)
		                   .FirstOrDefault() ??
		            patient.Body.EffectsOfType<IInternalBleedingEffect>()
		                   .OrderByDescending(x => x.BloodlossPerTick)
		                   .Select(x => x.Organ)
		                   .FirstOrDefault();
		if (organ is null)
		{
			return (null, null);
		}

		var access = patient.Body.Bodyparts
		                    .Where(x => x.Organs.Contains(organ))
		                    .FirstMax(x => (x.Alignment.FrontRearOnly() == Alignment.Front ? 10 : 1) *
		                                   x.RelativeHitChance);
		return (access, organ);
	}

	private static string HeldItemSelector(ICharacter employee, IGameItem item)
	{
		var held = EmploymentWorkerItemLocator.HeldOrWieldedItems(employee).ToList();
		var index = held.FindIndex(x => x.Id == item.Id);
		return index >= 0
			? $"#{(index + 1).ToString("N0", CultureInfo.InvariantCulture)}"
			: item.Keywords.FirstOrDefault() ?? item.Name;
	}

	private static ITreatment? BestTreatmentItem(ICharacter employee, TreatmentType treatment, Difficulty difficulty)
	{
		return EmploymentWorkerItemLocator.HeldOrWieldedItems(employee)
		               .Select(x => x.GetItemType<ITreatment>())
		               .Where(x => x is not null && x.IsTreatmentType(treatment))
		               .Cast<ITreatment>()
		               .FirstMin(x => x.GetTreatmentDifficulty(difficulty));
	}

	private static string? CurrentOperationalPayload(IEmploymentTaskContext context)
	{
		return context is EmploymentTaskContext concrete && concrete.CurrentTask is not null
			? concrete.CurrentTask.StepOperationalStates.ElementAtOrDefault(concrete.CurrentStepIndex)?.OperationalPayload
			: null;
	}

	private static Dictionary<string, string> ParsePayload(string payload, out bool duplicateField)
	{
		duplicateField = false;
		var result = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);
		foreach (var part in payload.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			var split = part.Split('=', 2, StringSplitOptions.TrimEntries);
			if (split.Length != 2)
			{
				continue;
			}

			duplicateField |= !result.TryAdd(split[0], split[1]);
		}

		return result;
	}

	private static void FailRequest(IHospitalServiceRequest request, string reason)
	{
		request.MarkStatus(HospitalServiceRequestStatus.Failed, reason);
	}

	private static Guid? CurrentCorrelationId(IEmploymentTaskContext context)
	{
		return context is EmploymentTaskContext concrete && concrete.CurrentTask is not null
			? concrete.CurrentTask.CorrelationId
			: null;
	}
}
