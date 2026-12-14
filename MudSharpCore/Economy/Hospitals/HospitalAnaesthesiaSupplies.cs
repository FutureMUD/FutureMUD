#nullable enable

using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Economy.Employment;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Health;

namespace MudSharp.Economy.Hospitals;

internal sealed record HospitalAnaesthesiaSupplies(HospitalIvEquipment Line, IVBagGameItemComponent Bag)
{
	internal IEnumerable<IGameItem> Stock()
	{
		if (!Line.Installed)
		{
			yield return Line.Access.Parent;
		}

		yield return Line.Drip.Parent;
		yield return Bag.Parent;
	}

	internal static bool Required(IHospitalService service, ICharacter? patient)
	{
		if (service.AnesthesiaCannulationProcedure is null || patient?.IsHelpless == true ||
		    HospitalBloodSupplies.IsBloodService(service) ||
		    HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType))
		{
			return false;
		}

		return service.SurgicalProcedure?.RequiresUnconsciousPatient ??
		       (HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType) is { } family &&
		        service.Hospital.Gameworld.SurgicalProcedures.Any(x => x.Procedure == family && x.RequiresUnconsciousPatient));
	}

	// The native health strategy injects every instance, including the carrier.
	// A second active ingredient or an injection consequence changes the order.
	internal static double Concentration(ILiquidContainer bag, IDrug drug)
	{
		if (bag.LiquidMixture is not { } mixture || !double.IsFinite(mixture.TotalVolume) || mixture.TotalVolume <= 0)
		{
			return 0;
		}

		var grams = 0.0;
		foreach (var instance in mixture.Instances)
		{
			var liquid = instance.Liquid;
			if (instance is BloodLiquidInstance || liquid.InjectionConsequence != LiquidInjectionConsequence.Benign ||
			    !double.IsFinite(instance.Amount) || instance.Amount <= 0)
			{
				return 0;
			}

			if (liquid.Drug is null)
			{
				continue;
			}

			if (liquid.Drug.Id != drug.Id || !double.IsFinite(liquid.DrugGramsPerUnitVolume) ||
			    liquid.DrugGramsPerUnitVolume <= 0)
			{
				return 0;
			}

			grams += instance.Amount * liquid.DrugGramsPerUnitVolume;
		}

		var concentration = grams / mixture.TotalVolume;
		return double.IsFinite(concentration) ? concentration : 0;
	}

	internal static bool TrySelect(IHospitalService service, ICharacter? patient, IEnumerable<IGameItem> available,
		out HospitalAnaesthesiaSupplies? supplies, out string reason)
	{
		supplies = null;
		if (!HospitalMedicalServiceRunner.AnaesthesiaOrder.ValidTarget(service.AnesthesiaIntensity))
		{
			reason = "The service has an invalid IV anaesthesia intensity.";
			return false;
		}

		if (service.AnesthesiaDrug is not { } drug || !drug.DrugTypes.Contains(DrugType.Anesthesia) ||
		    !drug.DrugVectors.HasFlag(DrugVector.Injected) || drug.DoseBehaviour != DrugDoseBehaviour.Normal ||
		    !double.IsFinite(drug.IntensityForType(DrugType.Anesthesia)) || drug.IntensityForType(DrugType.Anesthesia) <= 0)
		{
			reason = "IV anaesthesia needs an injectable anaesthetic with a positive intensity and normal dose behaviour.";
			return false;
		}

		var grams = 0.0;
		if (patient is not null && !HospitalMedicalServiceRunner.TryCalculateAnesthesiaDose(patient, patient, service,
			    drug, out grams, out reason))
		{
			return false;
		}

		var items = available.DistinctBy(x => x.Id).ToList();
		var bags = items.Select(x => x.GetItemType<ILiquidContainer>()).OfType<IVBagGameItemComponent>()
			.Where(x => x.TransferReceipt is null && x.Mode == IVBagGameItemComponent.IVMode.Neutral &&
			            HospitalIvEquipment.Free(x.Parent) && Concentration(x, drug) is > 0 and var strength &&
			            x.LiquidVolume >= grams / strength)
			.OrderByDescending(x => HospitalSupplyPreparationActionStep.RequiredBy(service, x.Parent))
			.ToList();
		if (bags.Count == 0)
		{
			reason = $"No free IV bag has enough {drug.Name} in a benign solution without other drugs.";
			return false;
		}

		// An abdominal operation does not imply abdominal IV access.
		foreach (var line in HospitalIvEquipment.Lines(service, patient, items, site: null))
		{
			if (bags.FirstOrDefault(line.Fits) is { } bag)
			{
				supplies = new HospitalAnaesthesiaSupplies(line, bag);
				reason = string.Empty;
				return true;
			}
		}

		reason = "No available cannula and drip fit the prepared IV anaesthetic bag.";
		return false;
	}

	internal sealed record AccessPlan(ISurgicalProcedure Insert, ISurgicalProcedure Remove, IBodypart Site);

	internal bool TryPlanAccess(ICharacter doctor, ICharacter patient, IHospitalService service, ISurgicalProcedure surgery,
		IRoom theatre, IReadOnlyCollection<IGameItem>? delivery, out AccessPlan? plan, out string reason,
		IReadOnlyList<ISurgicalProcedure>? surgeries = null)
	{
		surgeries ??= [surgery];
		plan = null;
		if (Line.Installed)
		{
			return HospitalSurgicalSupplies.Ready(doctor, theatre, surgeries, out reason, delivery, Stock().ToList());
		}

		IEnumerable<ISurgicalProcedure> Procedures(SurgicalProcedureType type) =>
			HospitalMedicalServiceRunner.ResolveBloodAccessProcedures(doctor, patient, service.Hospital, service, type)
				.Where(x => x.Phases.Any() && !x.RequiresUnconsciousPatient);

		var insert = Procedures(SurgicalProcedureType.Cannulation).FirstOrDefault();
		var removals = Procedures(SurgicalProcedureType.Decannulation).ToList();
		reason = "The doctor needs a usable IV insertion and removal procedure at the same peripheral site.";
		if (insert is null || insert.Id != service.AnesthesiaCannulationProcedure?.Id || removals.Count == 0)
		{
			return false;
		}

		foreach (var part in patient.Body.Bodyparts
			         .Where(insert.IsPermissibleBodypart)
			         .Where(x => HospitalMedicalServiceRunner.IsPeripheralBloodAccessBodypart(patient.Body, x))
			         .OrderByDescending(x => HospitalMedicalServiceRunner.IsBodypartExposed(patient.Body, x))
			         .ThenByDescending(x => x.RelativeHitChance))
		foreach (var remove in removals.Where(x => x.IsPermissibleBodypart(part)))
		{
			if (!HospitalSurgicalSupplies.Ready(doctor, theatre, [insert, .. surgeries, remove], out reason, delivery, Stock().ToList()))
			{
				continue;
			}

			plan = new AccessPlan(insert, remove, part);
			return true;
		}

		return false;
	}
}
