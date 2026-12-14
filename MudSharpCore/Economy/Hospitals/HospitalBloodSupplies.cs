#nullable enable

using MudSharp.Economy.Employment;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Health;

namespace MudSharp.Economy.Hospitals;

/// <summary>Shared stock rules for booking, orderly selection and bedside IV use.</summary>
internal static class HospitalBloodSupplies
{
	// Quantities on containers are in world units. Compare only a rounding
	// residue in litres, never write off part of a small bag as delivered.
	internal const double EpsilonLitres = 1.0e-8;

	internal static bool IsBloodService(IHospitalService service) =>
		service.ServiceType is HospitalServiceType.BloodDonation or HospitalServiceType.BloodTransfusion;

	internal static IHospitalService Definition(IHospital hospital, IHospitalService service) =>
		HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType)
			? HospitalServiceBilling.CombinedComponent(hospital, HospitalServiceType.BloodTransfusion) ?? service
			: service;

	internal static double TargetLitres(IHospital hospital, IHospitalService service)
	{
		var amount = Definition(hospital, service).BloodVolumeLitres;
		return double.IsFinite(amount) && amount > 0.0 ? amount : 0.5;
	}

	internal static double NeededLitres(IHospital hospital, IHospitalService service, ICharacter recipient) =>
		Math.Min(TargetLitres(hospital, service),
			Math.Max(0.0, recipient.Body.TotalBloodVolumeLitres - recipient.Body.CurrentBloodVolumeLitres));

	internal static string? AccessSite(IHospital hospital, IHospitalService service, string? requested) =>
		!HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType) && !string.IsNullOrWhiteSpace(requested)
			? requested
			: Definition(hospital, service).ProcedureParameters;

	internal sealed record Circuit(ICannula Access, bool Installed, IDrip Drip,
		IReadOnlyList<ILiquidContainer> Bags, bool UseSubstitute)
	{
		public IEnumerable<IGameItem> Stock()
		{
			if (!Installed)
			{
				yield return Access.Parent;
			}

			yield return Drip.Parent;
			foreach (var bag in Bags)
			{
				yield return bag.Parent;
			}
		}
	}

	// Choose a complete physical set at once. A free drip and a free bag
	// need not have matching ports, even if both are called IV equipment.
	internal static Circuit? SelectCircuit(IHospital hospital, IHospitalService service, ICharacter? patient,
		IEnumerable<IGameItem> available, string? requestedSite, long? installedId = null,
		double? remainingLitres = null, bool? useSubstitute = null)
	{
		var donation = service.ServiceType == HospitalServiceType.BloodDonation;
		var required = donation || patient is null ? 0.0 : NeededLitres(hospital, service, patient);
		if (remainingLitres is { } limit)
		{
			required = Math.Min(required, limit);
		}

		if (!donation && patient is not null && (patient.Body.Bloodtype is null || required <= EpsilonLitres))
		{
			return null;
		}

		var items = available.DistinctBy(x => x.Id).ToList();
		var lines = HospitalIvEquipment.Lines(Definition(hospital, service), patient, items,
			AccessSite(hospital, service, requestedSite), installedId).ToList();
		var containers = items
			.Where(x => HospitalMedicalServiceRunner.IsIvCapableLiquidContainerItem(x, donation ? "drain" : "drip"))
			.Select(x => x.GetItemType<ILiquidContainer>()).OfType<ILiquidContainer>()
			.Where(x => HospitalIvEquipment.Free(x.Parent)).ToList();
		var toLitres = hospital.Gameworld.UnitManager.BaseFluidToLitres;

		Circuit? Choose(bool substitute)
		{
			var products = donation ? null : Products(containers, patient?.Body.Bloodtype, substitute).ToList();
			foreach (var line in lines)
			{
				if (donation)
				{
					if (DonationBag(containers.Where(line.Fits), toLitres) is { } bag)
					{
						return new Circuit(line.Access, line.Installed, line.Drip, [bag], false);
					}

					continue;
				}

				var remaining = required;
				var bags = new List<ILiquidContainer>();
				foreach (var (container, amount) in products!)
				{
					if (!line.Fits(container)) continue;
					bags.Add(container);
					remaining -= amount * toLitres;
					if (remaining <= EpsilonLitres)
					{
						return new Circuit(line.Access, line.Installed, line.Drip, bags, substitute);
					}
				}
			}

			return null;
		}

		// Look for real blood across every circuit before considering a
		// substitute. Never change the product of an order already in progress.
		if (useSubstitute != true && Choose(false) is { } match) return match;
		return useSubstitute != false && HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType)
			? Choose(true) : null;
	}

	internal static ILiquidContainer? DonationBag(IEnumerable<ILiquidContainer> containers, double toLitres) =>
		containers.FirstOrDefault(x => HospitalIvEquipment.Free(x.Parent) &&
			HospitalMedicalServiceRunner.IsAvailableBloodDonationContainer(x, EpsilonLitres / toLitres));

	// The native bag transfers a fraction of the entire mixture. Filtering out
	// the unsuitable instances when summing would still give them to the patient.
	internal static double ProductAmount(ILiquidContainer container, IBloodtype? recipient, bool substitute)
	{
		if (container.LiquidMixture is not { IsEmpty: false } mixture)
		{
			return 0.0;
		}

		var total = 0.0;
		foreach (var liquid in mixture.Instances)
		{
			if (!double.IsFinite(liquid.Amount) || liquid.Amount <= 0.0)
			{
				return 0.0;
			}

			if (substitute)
			{
				if (liquid is BloodLiquidInstance || liquid.Liquid.InjectionConsequence != LiquidInjectionConsequence.BloodVolume)
				{
					return 0.0;
				}
			}
			else if (liquid is not BloodLiquidInstance { BloodType: { } donor } ||
			         recipient is not null && !recipient.IsCompatibleWithDonorBlood(donor))
			{
				return 0.0;
			}

			total += liquid.Amount;
		}

		return total;
	}

	internal static IEnumerable<(ILiquidContainer Container, double Amount)> Products(
		IEnumerable<ILiquidContainer> containers, IBloodtype? recipient, bool substitute = false) =>
		containers.Where(x => HospitalIvEquipment.Free(x.Parent))
			.DistinctBy(x => x.Parent.Id)
			.Select(x => (Container: x, Amount: ProductAmount(x, recipient, substitute)))
			.Where(x => x.Amount > 0.0)
			.OrderByDescending(x => !substitute && recipient is not null &&
				x.Container.LiquidMixture!.Instances.OfType<BloodLiquidInstance>().All(y => y.BloodType.Id == recipient.Id))
			.ThenByDescending(x => x.Amount);
}
