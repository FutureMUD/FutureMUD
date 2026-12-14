using MudSharp.Economy.Currency;

#nullable enable

namespace MudSharp.Economy.Hospitals;

public static class HospitalServiceBilling
{
	public static bool IsDonorPaidServiceType(HospitalServiceType serviceType)
	{
		return serviceType == HospitalServiceType.BloodDonation;
	}

	public static bool IsUsageBilledServiceType(HospitalServiceType serviceType)
	{
		return serviceType is HospitalServiceType.Stabilisation or HospitalServiceType.FullTreatment;
	}

	public static string DescribePrice(IHospital hospital, IHospitalService service, ICharacter actor)
	{
		if (IsDonorPaidServiceType(service.ServiceType))
		{
			return service.Price > 0.0M
				? $"pays {hospital.Currency.Describe(service.Price, CurrencyDescriptionPatternType.ShortDecimal)} by default"
				: "no default payout";
		}

		return IsUsageBilledServiceType(service.ServiceType)
			? "as used"
			: hospital.Currency.Describe(service.Price, CurrencyDescriptionPatternType.ShortDecimal);
	}

	public static HospitalPaymentMethod NormalisePaymentMethod(IHospitalService service,
		HospitalPaymentMethod requestedMethod)
	{
		if (IsDonorPaidServiceType(service.ServiceType))
		{
			return HospitalPaymentMethod.DonorPayout;
		}

		return IsUsageBilledServiceType(service.ServiceType) && requestedMethod != HospitalPaymentMethod.Waived
			? HospitalPaymentMethod.Debt
			: requestedMethod;
	}

	public static decimal DonorPayout(IHospital hospital, IHospitalService service, ICharacter donor,
		double collectedLitres, double stockBeforeLitres)
	{
		if (!IsDonorPaidServiceType(service.ServiceType) || donor.Body.Bloodtype is not { } bloodtype ||
		    !double.IsFinite(collectedLitres) || collectedLitres <= 0.0 ||
		    !double.IsFinite(stockBeforeLitres) || stockBeforeLitres < 0.0)
		{
			return 0.0M;
		}

		var policy = hospital.BloodStockPolicyFor(bloodtype, false);
		if (policy is null)
		{
			return Math.Max(0.0M, service.Price);
		}

		if (!double.IsFinite(policy.TargetLitres) || policy.TargetLitres <= stockBeforeLitres || policy.PricePerLitre <= 0.0M)
		{
			return 0.0M;
		}

		var eligibleLitres = Math.Min(collectedLitres, policy.TargetLitres - stockBeforeLitres);
		// Volumes are doubles. A residual such as 0.005000000000000004 L
		// must not make an exact five-coin payment impossible to mint.
		var billableLitres = decimal.Round((decimal)eligibleLitres, 9);
		return policy.PricePerLitre * billableLitres;
	}

	// Use one deterministic choice for preparation, treatment and the price
	// secured when a phase starts. A missing component is distinct from a free one.
	internal static IHospitalService? CombinedComponent(IHospital hospital, HospitalServiceType type) =>
		hospital.Services
			.Where(x => x.ServiceType == type && x.IsActive && !IsUsageBilledServiceType(x.ServiceType))
			.Where(HospitalMedicalServiceRunner.CanBeUsedByCombinedService)
			.OrderBy(x => x.SortOrder)
			.ThenBy(x => x.Price)
			.ThenBy(x => x.Id)
			.FirstOrDefault();

	internal static IEnumerable<IHospitalService> BedsideComponents(IHospital hospital, HospitalServiceType serviceType)
	{
		if (!IsUsageBilledServiceType(serviceType))
		{
			yield break;
		}

		foreach (var type in BedsideOrder)
		{
			if (serviceType == HospitalServiceType.Stabilisation && type == HospitalServiceType.WoundCleaning)
			{
				yield break;
			}

			if (CombinedComponent(hospital, type) is { } component)
			{
				yield return component;
			}
		}
	}

	private static readonly HospitalServiceType[] BedsideOrder =
	[
		HospitalServiceType.Binding, HospitalServiceType.WoundClosing, HospitalServiceType.WoundCleaning,
		HospitalServiceType.WoundTending, HospitalServiceType.BoneRelocation
	];

	public static decimal UnitPriceForServiceType(IHospital hospital, HospitalServiceType serviceType) =>
		CombinedComponent(hospital, serviceType)?.Price ?? 0.0M;

	internal static string DescribePatientReceipt(IHospitalServiceRequest request, ICharacter patient)
	{
		var number = request.Id.ToString("N0", patient).ColourValue();
		if (request.PaymentMethod == HospitalPaymentMethod.Waived)
		{
			return $"The hospital waived the charge for request #{number}.";
		}

		if (request.PaymentMethod == HospitalPaymentMethod.DonorPayout)
		{
			return $"There was no patient fee for donation request #{number}. Only a complete collection can earn a payout.";
		}

		if (request.AmountPaid > 0M)
		{
			var payment = request.Hospital.Currency.Describe(request.AmountPaid, CurrencyDescriptionPatternType.ShortDecimal);
			return $"The {payment.ColourValue()} paid at booking for hospital request #{number} has not been refunded.";
		}

		if (request.DebtCharged == 0M)
		{
			return $"No charge was recorded for hospital request #{number}.";
		}

		var total = request.Hospital.Currency.Describe(request.DebtCharged, CurrencyDescriptionPatternType.ShortDecimal);
		return $"Total charged to your hospital account for request #{number} was {total.ColourValue()}. Use {"hospital debt".ColourCommand()} to check your balance.";
	}

	internal static string DescribeComponentRates(IHospital hospital, HospitalServiceType type)
	{
		var components = BedsideComponents(hospital, type).ToList();
		if (CombinedComponent(hospital, HospitalServiceType.BloodTransfusion) is { } transfusion)
		{
			components.Add(transfusion);
		}

		if (components.Count == 0)
		{
			return "No active components are available for combined care.".ColourError();
		}

		var rates = components.Select(component =>
		{
			var unit = component.ServiceType switch
			{
				HospitalServiceType.BloodTransfusion => "transfusion",
				HospitalServiceType.BoneRelocation => "relocation",
				HospitalServiceType.WoundTending => "application",
				_ => "wound"
			};
			var price = hospital.Currency.Describe(component.Price, CurrencyDescriptionPatternType.ShortDecimal);
			return $"{component.Name.ColourName()} {price.ColourValue()} per {unit}";
		});
		return $"Current rates are {rates.ListToString()}.";
	}

	public static string DescribeUsageLine(IHospital hospital, HospitalServiceType serviceType, int count, ICharacter actor)
	{
		var unitPrice = UnitPriceForServiceType(hospital, serviceType);
		var total = unitPrice * count;
		return $"{count.ToString("N0", actor).ColourValue()}x {serviceType.DescribeEnum().ColourName()} @ {hospital.Currency.Describe(unitPrice, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} = {hospital.Currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}";
	}

	public static string DescribeUsageTotal(IHospital hospital, decimal total)
	{
		return hospital.Currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal);
	}
}
