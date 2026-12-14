#nullable enable

using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static readonly TimeSpan HospitalConsentDuration = TimeSpan.FromMinutes(2);

	// Service rows are mutable. Consent is for the quoted treatment and payment, not
	// whatever a builder configures on that row before the patient answers.
	private sealed record HospitalTreatmentTerms(
		string HospitalName, long CurrencyId, string ServiceName, HospitalServiceType ServiceType,
		HospitalServiceConsentPolicy Consent, decimal Price, string Parameters,
		bool PreferTheatre, bool Recovery, long? ProcedureId, long? ImplantId, int? ImplantRevision,
		long? PowerId, long? InterfaceId,
		long? AnaestheticId, double AnaestheticIntensity, long? CannulationId, double BloodVolume)
	{
		public static HospitalTreatmentTerms Capture(IHospital hospital, IHospitalService service, string parameters) =>
			new(hospital.Name, hospital.Currency.Id, service.Name, service.ServiceType,
				service.ConsentPolicy, service.Price,
				string.IsNullOrWhiteSpace(parameters) ? service.ProcedureParameters ?? string.Empty : parameters,
				service.PreferOperatingTheatre, service.RequiresRecovery, service.SurgicalProcedure?.Id,
				service.ImplantItemPrototype?.Id, service.ImplantItemPrototype?.RevisionNumber,
				service.ImplantPowerProcedure?.Id, service.ImplantInterfaceProcedure?.Id,
				service.AnesthesiaDrug?.Id, service.AnesthesiaIntensity,
				service.AnesthesiaCannulationProcedure?.Id, service.BloodVolumeLitres);
	}

	private static bool HospitalParticipantsPresent(ICharacter requester, ICharacter patient, IRoom room)
	{
		return requester.Location == room && patient.Location == room && requester.ColocatedWith(patient) &&
		       requester.State.IsConscious() && !requester.State.IsInStatis() &&
		       requester.Combat is null && !requester.AffectedBy<IHideEffect>() &&
		       !patient.State.IsDead() && !patient.State.IsInStatis() &&
		       room.Characters.Any(x => ReferenceEquals(x, requester)) &&
		       room.Characters.Any(x => ReferenceEquals(x, patient)) && requester.CanSee(patient);
	}

	private sealed class HospitalConsentProposal(
		ICharacter requester, ICharacter patient, IHospital hospital, IHospitalService service,
		HospitalPaymentSelection payment, string parameters, HospitalSurgicalPlan? surgery, HospitalImplantPlan? implants,
		HospitalProstheticPlan? fitting) : Proposal
	{
		private readonly IRoom _room = requester.Location;
		private readonly HospitalTreatmentTerms _terms = HospitalTreatmentTerms.Capture(hospital, service, parameters);
		private readonly string _requester = requester.HowSeen(patient, true);
		private readonly string _payment = DescribePayment(hospital, service, payment.Method, true);
		private bool _resolved;

		public override IEnumerable<string> Keywords => ["hospital", "treatment"];

		private string Target => fitting is not null
			? $" (fit {fitting.Describe(patient)})"
			: surgery is not null
			? $" ({surgery.Description.ColourName()})"
			: string.IsNullOrWhiteSpace(_terms.Parameters)
			? string.Empty
			: $" (target or parameters: {_terms.Parameters.ColourCommand()})";

		public override string Describe(IPerceiver voyeur) =>
			$"{_requester} offers you {_terms.ServiceName.ColourName()}{Target} at {_terms.HospitalName.ColourName()}. {_payment}" +
			(implants is null ? string.Empty : $"\n{implants.Describe(hospital, patient)}");

		public void Offer()
		{
			patient.AddEffect(new Accept(patient, this), HospitalConsentDuration);
			requester.OutputHandler.Send(
				$"You offer {_terms.ServiceName.ColourName()}{Target} at {_terms.HospitalName.ColourName()} to {patient.HowSeen(requester)}. " +
				$"{DescribePayment(hospital, service, payment.Method, false)}{HospitalBankFee(hospital, payment)} Stay here until the patient answers. No payment has been taken.");
			patient.OutputHandler.Send(
				$"{Describe(patient)}\nStay here and use {"accept hospital".ColourCommand()} or {"decline hospital".ColourCommand()} within {HospitalConsentDuration.Describe(patient).ColourValue()}. Use {"accept ?".ColourCommand()} to review the terms.");
		}

		private static string DescribePayment(IHospital hospital, IHospitalService service, HospitalPaymentMethod method,
			bool forPatient)
		{
			if (method == HospitalPaymentMethod.DonorPayout)
			{
				return "There is no patient charge. Any donor payout depends on successful collection and the hospital's blood stock policy.";
			}

			if (method == HospitalPaymentMethod.Waived)
			{
				return "The hospital has waived the charge.";
			}

			var debtor = forPatient ? "your hospital account" : "the patient's hospital account";
			if (HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType))
			{
				return $"The hospital will charge {debtor} for each treatment as it starts, at the rates then in effect. There is no fixed total. " +
				       $"Cancelling keeps charges for work already started. {HospitalServiceBilling.DescribeComponentRates(hospital, service.ServiceType)}";
			}

			if (service.Price == 0M)
			{
				return "There is no charge.";
			}

			var terms = HospitalProstheticPlan.AppliesTo(service) ? $" {HospitalProstheticPlan.FeeTerms}" : string.Empty;
			var price = hospital.Currency.Describe(service.Price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
			if (method == HospitalPaymentMethod.Debt)
			{
				return $"The hospital will charge {price} to {debtor} on acceptance.{terms}";
			}

			var payer = forPatient ? "The requester will pay" : "You will pay";
			var source = method == HospitalPaymentMethod.Cash ? "in cash" : "by bank payment item";
			return $"{payer} {price} {source} on acceptance.{terms}";
		}

		public override void Accept(string message = "")
		{
			if (_resolved)
			{
				return;
			}

			_resolved = true;
			if (!HospitalParticipantsPresent(requester, patient, _room) || !patient.State.IsConscious() ||
			    patient.IsHelpless || CurrentHospital(requester) != hospital)
			{
				Refuse("Both people must still be present together and able to proceed at the original hospital.");
				return;
			}

			if (!hospital.IsTrading || !hospital.Services.Any(x => ReferenceEquals(x, service)) ||
			    !service.IsActive || !HospitalMedicalServiceRunner.CanBeRequestedStandalone(service))
			{
				Refuse("This hospital service is no longer available.");
				return;
			}

			if (_terms != HospitalTreatmentTerms.Capture(hospital, service, parameters) ||
			    payment.Method == HospitalPaymentMethod.Debt && !service.AllowDebt)
			{
				Refuse("The treatment or price has changed. Make a new request to review the current terms.");
				return;
			}

			if (payment.Method == HospitalPaymentMethod.Waived && !HasHospitalManagementAccess(requester, hospital))
			{
				Refuse("The requester can no longer waive the charge.");
				return;
			}

			if (!TryCreateHospitalRequest(requester, hospital, service, patient, payment, _terms.Parameters,
				    out var request, out var receipt, surgery, implants, fitting))
			{
				requester.OutputHandler.Send($"Treatment was not booked. {receipt}");
				patient.OutputHandler.Send("Treatment was not booked. No payment was taken.");
				return;
			}

			requester.OutputHandler.Send(receipt);
			patient.OutputHandler.Send(
				$"Hospital request #{request!.Id.ToString("F0", patient).ColourValue()} for {_terms.ServiceName.ColourName()} at {_terms.HospitalName.ColourName()} is queued for you. " +
				(request.DebtCharged > 0M
					? $"The hospital charged {hospital.Currency.Describe(request.DebtCharged, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} to your hospital account."
					: request.AmountPaid > 0M
						? $"The requester paid {hospital.Currency.Describe(request.AmountPaid, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}."
						: _payment));
		}

		private void Refuse(string reason)
		{
			var text = $"Treatment was not booked. {reason} No payment was taken.";
			requester.OutputHandler.Send(text);
			patient.OutputHandler.Send(text);
		}

		public override void Reject(string message = "") => Close(false);

		public override void Expire() => Close(true);

		private void Close(bool expired)
		{
			if (_resolved)
			{
				return;
			}

			_resolved = true;
			var treatment = $"{_terms.ServiceName.ColourName()} at {_terms.HospitalName.ColourName()}";
			var timeout = $"The offer of {treatment} expired.";
			requester.OutputHandler.Send(expired ? timeout : $"The patient declined {treatment}.");
			patient.OutputHandler.Send(expired ? timeout : $"You decline {treatment}.");
		}
	}
}
