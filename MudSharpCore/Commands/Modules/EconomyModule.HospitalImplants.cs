#nullable enable

using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.GameItems;
using MudSharp.Health;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	// Keep normal game commands available while browsing. The numbers on a
	// screen refer to the offers/targets actually shown, never a newly sorted list.
	internal sealed class ImplantMenu(ICharacter owner, IHospital hospital) : Effect(owner), IEffectSubtype
	{
		public IHospital Hospital { get; } = hospital;
		public List<HospitalImplantStep> Queue { get; } = [];
		public HospitalImplantOffer[] Offers { get; set; } = [];
		public HospitalImplantStep[] Choices { get; set; } = [];
		public HospitalImplantOffer? Selecting { get; set; }
		public (HospitalService Service, HospitalPaymentSelection Payment)? Quote { get; set; }

		public override string Describe(IPerceiver voyeur) => $"Planning implant surgery at {Hospital.Name}.";
		protected override string SpecificEffectType => "HospitalImplantMenu";

		public HospitalImplantPlan Plan(ICharacter patient) => new(Hospital.Id,
			CharacterInstanceIdentityComparer.IdentityId(patient), Hospital.Currency.Id, Queue.ToArray());

		public bool TryRemove(int line, ICharacter patient, out string reason)
		{
			reason = "Choose a service line in your queue.";
			if (line < 1 || line > Queue.Count) return false;
			if (Queue[line - 1].Offer.Included)
			{
				reason = "That connection is part of the installation. Remove the installation line instead.";
				return false;
			}

			var next = line;
			while (next < Queue.Count && Queue[next].Offer.Included) next++;
			var count = next - line + 1;
			HospitalImplantTarget Reindex(HospitalImplantTarget target) =>
				target.Source > next ? target with { Source = target.Source - count } : target;

			// Rebuild the draft off to the side. Never silently retarget a
			// connection to an identical device, or drop a dependent service.
			var catalogue = new HospitalImplantCatalogue(Hospital, patient);
			var updated = new List<HospitalImplantStep>();
			for (var i = 0; i < Queue.Count; i++)
			{
				if (i >= line - 1 && i < next) continue;
				var step = Queue[i];
				if (step.Targets().Any(x => x.Source >= line && x.Source <= next))
				{
					reason = $"Line {(i + 1).ToString("F0", patient)} still uses that device. Remove that service first.";
					return false;
				}

				var adjusted = step with
				{
					Device = Reindex(step.Device),
					Other = step.Other is null ? null : Reindex(step.Other)
				};
				if (!catalogue.TryAppend(adjusted, out reason)) return false;
				updated.Add(adjusted);
			}

			Back();
			Queue.Clear();
			Queue.AddRange(updated);
			return true;
		}

		public void Back()
		{
			Selecting = null;
			Choices = [];
			Offers = [];
			Quote = null;
		}
	}

	private const string ImplantMenuHelp =
		"Use #3hospital i <number>#0 to choose a service, then a site or a pair of devices. " +
		"Queue the source or neural link first if an installation includes a connection. " +
		"Removal and connections need an open site or an earlier installation there.\n" +
		"#3hospital i back#0 returns to services. #3hospital i undo#0 drops the last service. " +
		"#3hospital i remove <line>#0 drops a service and its included work. #3hospital i clear#0 starts over. #3hospital i quit#0 discards this draft.\n" +
		"#3hospital i checkout cash|debt|with <item>#0 reviews one payment. " +
		"#3hospital i status [request]#0 shows your booked work.";

	internal static void HospitalImplants(ICharacter actor, StringStack ss)
	{
		var input = ss.PopSpeech().ToLowerInvariant();
		var menu = actor.EffectsOfType<ImplantMenu>().FirstOrDefault();
		if (input is "quit" or "discard")
		{
			if (menu is not null) actor.RemoveEffect(menu);
			actor.Send("The implant planner is closed. Existing bookings are unchanged.");
			return;
		}

		if (!DoHospitalCommandFindHospital(actor, out var hospital)) return;
		if (input is "status" or "receipt")
		{
			ImplantReceipt(actor, hospital, ss);
			return;
		}

		if (input is "help" or "?")
		{
			actor.Send(ImplantMenuHelp.SubstituteANSIColour());
			return;
		}

		if (!hospital.IsTrading || actor.IsHelpless || actor.State.IsInStatis())
		{
			actor.Send("You must be able to choose for yourself at an open hospital to plan implant surgery.");
			return;
		}

		if (HasActiveHospitalRequest(actor, hospital, actor, out var active))
		{
			actor.Send($"{active} Use {"hospital i status".ColourCommand()} to review your latest implant booking.");
			return;
		}

		if (menu is null || menu.Hospital != hospital)
		{
			if (menu is not null) actor.RemoveEffect(menu);
			menu = new ImplantMenu(actor, hospital);
			actor.AddEffect(menu);
			if (input.Length > 0) actor.Send("Choose from this hospital's current implant menu first.");
			input = string.Empty;
		}

		if (input is not ("checkout" or "review" or "remove") && !ss.IsFinished)
		{
			actor.Send($"Choose one menu option at a time. Use {"hospital i help".ColourCommand()} for help.");
			return;
		}

		switch (input)
		{
			case "confirm":
				if (menu.Quote is not { } quote)
				{
					actor.Send($"Review the payment with {"hospital i checkout".ColourCommand()} before confirming.");
					return;
				}

				menu.Back();
				if (quote.Payment.Method == HospitalPaymentMethod.Waived && !HasHospitalManagementAccess(actor, hospital))
				{
					actor.Send("You can no longer waive this fee. Review a different payment method.");
					return;
				}

				if (TryCreateHospitalRequest(actor, hospital, quote.Service, actor, quote.Payment, string.Empty,
					    out _, out var result))
				{
					actor.RemoveEffect(menu);
				}

				actor.Send(result);
				return;
			case "clear":
				menu.Queue.Clear();
				menu.Back();
				break;
			case "back":
				menu.Back();
				break;
			case "remove":
				if (!int.TryParse(ss.PopSpeech(), out var line) || !ss.IsFinished)
				{
					actor.Send($"Use {"hospital i remove <line>".ColourCommand()} to drop a service from your queue.");
					return;
				}

				if (!menu.TryRemove(line, actor, out var error))
				{
					actor.Send(error);
					return;
				}

				break;
			case "undo":
				var last = menu.Queue.FindLastIndex(x => !x.Offer.Included);
				if (last >= 0) menu.Queue.RemoveRange(last, menu.Queue.Count - last);
				menu.Back();
				break;
			case "checkout":
			case "review":
				if (menu.Queue.Count == 0 || menu.Selecting is not null)
				{
					actor.Send("Finish selecting the procedure and its targets before checkout.");
					return;
				}

				menu.Back();
				ReviewImplantPayment(actor, menu, ss);
				return;
			case "":
			case "show":
				if (menu.Quote is not null)
				{
					ShowImplantQuote(actor, menu);
					return;
				}

				break;
			default:
				if (!int.TryParse(input, out var number) || number <= 0 || menu.Quote is not null ||
				    number > Math.Max(menu.Offers.Length, menu.Choices.Length))
				{
					actor.Send($"That is not a current choice. Use {"hospital i".ColourCommand()} to see the menu.");
					return;
				}

				if (menu.Offers.Length > 0)
				{
					menu.Selecting = menu.Offers[number - 1];
				}
				else
				{
					var selected = menu.Choices[number - 1];
					var current = new HospitalImplantCatalogue(hospital, actor);
					foreach (var step in menu.Queue.Append(selected))
					{
						if (current.TryAppend(step, out var reason)) continue;
						menu.Back();
						actor.Send($"{reason} Nothing was added. Use {"hospital i".ColourCommand()} to refresh.");
						return;
					}

					menu.Queue.Add(selected);
					menu.Back();
				}

				break;
		}

		ShowImplantMenu(actor, menu);
	}

	private static string ImplantChoice(int number, ICharacter actor) =>
		number.ToString("F0", actor).ColourCommand()
			.MXPSend($"hospital i {number}", "Choose this implant option");

	private static void ShowImplantMenu(ICharacter actor, ImplantMenu menu)
	{
		var hospital = menu.Hospital;
		var catalogue = new HospitalImplantCatalogue(hospital, actor);
		var sb = new StringBuilder();
		sb.AppendLine($"Implant planner - {hospital.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		menu.Offers = [];
		menu.Choices = [];

		if (menu.Queue.Count > 0)
		{
			sb.AppendLine("Your queue".ColourName());
			sb.AppendLine(menu.Plan(actor).Describe(hospital, actor));
			foreach (var step in menu.Queue)
			{
				if (catalogue.TryAppend(step, out var reason)) continue;
				menu.Back();
				sb.AppendLine(reason.ColourError());
				sb.AppendLine($"Use {"hospital i undo".ColourCommand()} or {"hospital i clear".ColourCommand()} to revise it.");
				actor.Send(sb.ToString());
				return;
			}
		}

		var offers = catalogue.Offers().ToList();
		if (catalogue.NeedsFollowUp) menu.Selecting = offers.Single().Offer;
		if (menu.Selecting is { } selected)
		{
			var option = offers.FirstOrDefault(x => x.Offer == selected);
			if (option.Service is null)
			{
				menu.Back();
				actor.Send($"The selected offer changed. Use {"hospital i".ColourCommand()} to refresh.");
				return;
			}

			menu.Choices = catalogue.Options(option.Service, option.Procedure, selected).ToArray();
			sb.AppendLine($"{selected.ProcedureName.ColourName()} " +
			              (selected.Included ? "(included with installation)" : $"for {selected.ServiceName.ColourName()}"));
			for (var i = 0; i < menu.Choices.Length; i++)
			{
				sb.AppendLine($"  {ImplantChoice(i + 1, actor)}  {menu.Choices[i].Describe(actor)}");
			}

			if (menu.Choices.Length == 0)
			{
				sb.AppendLine(selected.Kind switch
				{
					SurgicalProcedureType.InstallImplant => "No permitted site has enough free implant space.",
					SurgicalProcedureType.RemoveImplant => "No removable implant has an open site.",
					_ => "No compatible pair is available. Both sites need surgical access. Queue the required devices first."
				});
			}

			sb.AppendLine($"Use {"hospital i <number>".ColourCommand()} to select, or " +
			              (selected.Included ? "hospital i undo" : "hospital i back").ColourCommand() + " to go back.");
			actor.Send(sb.ToString());
			return;
		}

		var installed = catalogue.Devices.Where(x => x.Source == 0).Select(x => x.Describe(actor)).ToList();
		if (installed.Count > 0) sb.AppendLine($"Installed devices remaining in this plan: {installed.ListToString()}.");
		menu.Offers = offers.Select(x => x.Offer).ToArray();
		if (menu.Offers.Length == 0)
		{
			sb.AppendLine("No compatible implant services are available here.".ColourError());
		}
		else
		{
			sb.AppendLine("Choose a procedure".ColourName());
			for (var i = 0; i < menu.Offers.Length; i++)
			{
				var offer = menu.Offers[i];
				var price = hospital.Currency.Describe(offer.Price, CurrencyDescriptionPatternType.ShortDecimal);
				sb.AppendLine($"  {ImplantChoice(i + 1, actor)}  {offer.ServiceName.ColourName()} " +
				              $"({price.ColourValue()}) - {offer.ProcedureName}" +
				              (offer.PowerId is null ? "" : " + power") +
				              (offer.InterfaceId is null ? "" : " + interface"));
			}
		}

		sb.AppendLine($"Use {"hospital i <number>".ColourCommand()} to choose, {"hospital i help".MXPSend().ColourCommand()} for help " +
		              $"or {"hospital i quit".MXPSend().ColourCommand()} to leave.");
		if (menu.Queue.Count > 0)
		{
			sb.AppendLine($"Edit with {"hospital i undo".MXPSend().ColourCommand()}, {"hospital i remove <line>".ColourCommand()} " +
			              $"or {"hospital i clear".ColourCommand()}.");
			sb.AppendLine($"Review one payment with {"hospital i checkout cash".MXPSend().ColourCommand()}, " +
			              $"{"hospital i checkout debt".MXPSend().ColourCommand()} or {"hospital i checkout with <item>".ColourCommand()}.");
		}
		else
		{
			sb.AppendLine("For an included connection, queue its power source or interface first. " +
			              "Connections and removal need an open site or an earlier installation there.");
		}
		actor.Send(sb.ToString());
	}

	private static void ReviewImplantPayment(ICharacter actor, ImplantMenu menu, StringStack ss)
	{
		var hospital = menu.Hospital;
		var method = ss.PopSpeech().ToLowerInvariant();
		var card = method == "with" && !ss.IsFinished
			? actor.TargetItem(ss.SafeRemainingArgument)?.GetItemType<IBankPaymentItem>()
			: null;
		HospitalPaymentMethod? selected = method switch
		{
			"" or "cash" => HospitalPaymentMethod.Cash,
			"debt" => HospitalPaymentMethod.Debt,
			"with" when card is not null => HospitalPaymentMethod.BankPaymentItem,
			"waive" when HasHospitalManagementAccess(actor, hospital) => HospitalPaymentMethod.Waived,
			_ => null
		};
		if (selected is null || method != "with" && !ss.IsFinished)
		{
			actor.Send("Choose cash, debt, or with <carried bank payment item>.");
			return;
		}

		var payment = new HospitalPaymentSelection { Method = selected.Value, PaymentItem = card };
		var plan = menu.Plan(actor);
		var service = new HospitalService(hospital, plan);
		var available = HospitalServiceAvailability.Evaluate(hospital, service, actor, actor);
		if (!available.Available)
		{
			actor.Send($"This visit is unavailable: {available.Reason.Fullstop()}");
			return;
		}

		if (!TryPrepareHospitalCharge(actor, hospital, service, payment, actor, out _, out var error))
		{
			actor.Send(error);
			return;
		}

		menu.Quote = (service, payment);
		ShowImplantQuote(actor, menu);
	}

	private static void ShowImplantQuote(ICharacter actor, ImplantMenu menu)
	{
		var (service, payment) = menu.Quote!.Value;
		var method = payment.Method switch
		{
			HospitalPaymentMethod.Debt => "your hospital account",
			HospitalPaymentMethod.BankPaymentItem => payment.PaymentItem!.Parent.HowSeen(actor),
			HospitalPaymentMethod.Waived => "fee waived",
			_ => "cash"
		};
		var sb = new StringBuilder();
		sb.AppendLine("Review implant surgery".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine(service.ImplantPlan!.Describe(menu.Hospital, actor));
		sb.AppendLine($"Payment: {method}.{HospitalBankFee(menu.Hospital, payment)}");
		sb.AppendLine(service.AnesthesiaCannulationProcedure is null
			? "This visit uses injected anaesthesia." : "This visit uses IV anaesthesia.");
		sb.AppendLine(("Confirming books one visit and settles the full fee once. If treatment stops, completed changes and " +
		               "the booking charge stand. Surgical closure may still be needed.").ColourError());
		sb.AppendLine($"Use {"hospital i confirm".MXPSend().ColourCommand()} to book or {"hospital i back".MXPSend().ColourCommand()} to revise.");
		actor.Send(sb.ToString());
	}

	private static void ImplantReceipt(ICharacter actor, IHospital hospital, StringStack ss)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var request = ss.IsFinished
			? hospital.ServiceRequests.Where(x => x.PatientId == id && HospitalImplantPlan.For(x) is not null)
				.MaxBy(x => x.Id)
			: hospital.RequestById(ss.PopSpeech());
		if (!ss.IsFinished || request?.PatientId != id || HospitalImplantPlan.For(request) is not { } plan)
		{
			actor.Send("There is no matching implant booking for you here.");
			return;
		}

		string Money(decimal amount) =>
			hospital.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
		actor.Send($"Implant booking #{request.Id.ToString("F0", actor)} - {request.Status.DescribeEnum().ColourName()}\n" +
		           $"{plan.Describe(hospital, actor, request.Status)}\n" +
		           $"Paid {Money(request.AmountPaid)}. Charged to your account {Money(request.DebtCharged)}. " +
		           plan.SiteStatus(actor));
	}
}
