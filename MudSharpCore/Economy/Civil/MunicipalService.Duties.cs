#nullable enable
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Economy.Lending;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	internal const string DutyHelp = """
		municipal duty petition <matter> - dictate a public request to the clerk
		municipal duty files - ask for your own papers or the files of your office
		municipal duty advice <number> <text> - submit a memorial and disclosure to the Regent
		municipal duty copy <number> - certify an exact copy for the register
		municipal duty audience <number> - place a petition on the next audience roll
		municipal duty serve <number> - take a sealed copy, then present it to the receiving clerk
		municipal duty receipt - account for listed dues at the receipts desk
		municipal duty inspect <offer> - examine the nominated market measure or supply
		""";

	private static IEnumerable<MunicipalDutyOrder> Files(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).All<MunicipalDutyOrder>(DutyKind).Where(x => x.ZoneId == office.ZoneId);

	private static void SaveFile(IFuturemud world, MunicipalDutyOrder file) =>
		CivilRegistry.For(world).Put(file.ZoneId, DutyKind,
			file.Number.ToString(System.Globalization.CultureInfo.InvariantCulture), file);

	private static string? FileStep(string state) => state switch
	{
		"Filed" => "Copied",
		"Copied" => "On roll",
		"On roll" => "Delivered",
		"Carried" => "Delivered",
		"Delivered" => "Heard",
		_ => null
	};

	private static MunicipalDutyOrder AdvanceFile(IFuturemud world, Municipality office, MunicipalDutyOrder file,
		string status, long officer)
	{
		var next = file with { Status = status, Deadline = Seconds(world, office) + (status == "Carried" ? 600 : 60),
			Recipient = status == "Carried" ? officer : 0, AwaySince = 0,
			Signatures = [.. file.Signatures, new MunicipalSignature(status, officer, Seconds(world, office))] };
		SaveFile(world, next);
		if (status == "On roll")
			Notice(world, office, $"Petition {file.Number} placed on the next audience roll. Enquire at the desk for its progress.");
		if (status == "Heard")
			Notice(world, office, $"Petition {file.Number} heard. The record and any advice remain with the chancery.");
		return next;
	}

	private static void DutyCommand(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var operation = args.PopForSwitch();
		var date = Date(world, office).Date.GetRoundtripString();
		var now = Seconds(world, office);
		var files = Files(world, office).ToList();
		var present = LocalClerk(actor, office);
		if (operation is "" or "files")
		{
			var sb = new StringBuilder(DutyHelp);
			if (present is not null)
			{
				var staff = office.Duties.Any(x => x.Key is "advice" or "copy" or "audience" or "serve" &&
					Officer(actor, x.Value.AppointmentId));
				foreach (var item in files.Where(x => x.Author == id || staff || x.Recipient == id)
					         .OrderByDescending(x => x.Number).Take(20))
				{
					sb.AppendLine();
					sb.Append($"{item.Number.ToString("N0", actor)}  {item.Status}  {item.Text}");
					if (item.Advice.Length > 0) sb.Append($"  Advice: {item.Advice}");
				}
			}
			else sb.Append("\nAsk at a staffed public counter to consult your papers.");
			actor.OutputHandler.Send(sb.ToString());
			return;
		}

		if (operation == "petition")
		{
			var text = args.SafeRemainingArgument.Trim();
			if (actor.Location.Id != office.DeskId || present is null || text.Length is < 6 or > 400 ||
			    text.Any(char.IsControl) || files.Any(x => x.Author == id && x.Date == date))
			{
				actor.OutputHandler.Send("Dictate one request of six to four hundred characters per game day at the petition desk.");
				return;
			}
			var key = files.Select(x => x.Number).DefaultIfEmpty().Max() + 1;
			var request = new MunicipalDutyOrder(office.ZoneId, id, "petition", text, date, now + 60,
				"Filed", Number: key);
			SaveFile(world, request);
			actor.OutputHandler.Send($"Petition {key.ToString("N0", actor)} filed for the chancery. " +
				"The first copy falls due in one running minute. Ask with municipal duty files. No grant is implied.");
			return;
		}

		if (!office.Duties.TryGetValue(operation, out var duty) || !Officer(actor, duty.AppointmentId) ||
		    CouncilOnLeave(world, office, id))
		{
			actor.OutputHandler.Send("That duty requires a current commission.");
			return;
		}
		var clerk = AtPost(world, office, duty.Clerk);
		if (operation == "receipt" && Near(actor, clerk))
		{
			if (!ReceiptTax(world, office, out var total))
			{
				actor.OutputHandler.Send("There are no new collected dues to receipt.");
				return;
			}
			var money = WorkMoney(world, office, total);
			Credit(actor, office, "receipts");
			Notice(world, office, $"The Receiver certified {money} in collected dues for the next settlement.");
			actor.OutputHandler.Send($"You give the accounts clerk a receipt for {money}. The funds are on deposit.");
			return;
		}

		if (operation == "inspect" && Near(actor, clerk) && office.Lines.TryGetValue("market", out var line))
		{
			var name = args.PopForSwitch();
			var offer = line.Offers.FirstOrDefault(x => x.Name == name);
			if (offer is null || SupplierConflict(world.Shops.Get(offer.ShopId), id) ||
			    RecordFor(world, office, id)?.Activities.GetValueOrDefault("inspection")?.Contains(date) == true)
			{
				actor.OutputHandler.Send("Name one listed market offer per day, excluding your own business.");
				return;
			}
			var quote = Quote(clerk!, office, offer, id);
			var result = quote is null ? "No compliant stock was available. Refer any suspected wrongdoing at the court." :
				$"A sound sample was offered for {WorkMoney(world, office, quote.Price)} within the warrant.";
			Notice(world, office, $"Inspection of {offer.Purpose}. {result}");
			Credit(actor, office, "inspection");
			actor.OutputHandler.Send(result);
			return;
		}

		if (!long.TryParse(args.PopSpeech(), out var number) || files.FirstOrDefault(x => x.Number == number) is not { } file ||
		    file.Author == id || file.Status == "Heard")
		{
			actor.OutputHandler.Send("Choose an outstanding paper other than your own at the appropriate desk.");
			return;
		}
		var status = operation switch
		{
			"copy" when file.Status == "Filed" => "Copied",
			"audience" when file.Status == "Copied" => "On roll",
			"serve" when file.Status == "On roll" && !files.Any(x => x.Recipient == id) => "Carried",
			"serve" when file.Status == "Carried" && file.Recipient == id && file.Deadline > now => "Delivered",
			"advice" when file.Advice.Length == 0 => "Advised",
			_ => ""
		};
		if (status == "Carried") clerk = AtPost(world, office, office.CashierKey);
		if (status.Length == 0 || !Near(actor, clerk))
		{
			actor.OutputHandler.Send(DutyNextStep(actor, clerk, file.Status));
			return;
		}
		if (status == "Advised")
		{
			var note = args.SafeRemainingArgument.Trim();
			if (note.Length is < 10 or > 320 || note.Any(char.IsControl))
			{
				actor.OutputHandler.Send("Record the issue, your interests and your recommendation in ten to 320 characters.");
				return;
			}
			SaveFile(world, file with { Advice = note, Signatures = [.. file.Signatures, new(status, id, now)] });
		}
		else AdvanceFile(world, office, file, status, id);
		if (status != "Carried") Credit(actor, office, operation == "serve" ? "delivery" : operation);
		actor.OutputHandler.Send(status == "Carried"
			? DutyDeliveryInstructions(actor, office, duty.Clerk, number)
			: $"The clerk records your act on petition {number.ToString("N0", actor)}. {status}.");
	}

	internal static string DutyNextStep(ICharacter actor, ICharacter? clerk, string status)
	{
		var counter = RoomProgMarkup.ReportTitle(clerk?.Location, actor).IfNullOrWhiteSpace("the staffed counter");
		return $"That paper is {status.ToLowerInvariant()}. Check at {counter} for the next step.";
	}

	internal static string DutyDeliveryInstructions(ICharacter actor, Municipality office, string clerkKey, long number)
	{
		var room = office.Stations.TryGetValue(clerkKey, out var id) ? actor.Gameworld.Rooms.Get(id) : null;
		var counter = RoomProgMarkup.ReportTitle(room, actor).IfNullOrWhiteSpace("the receiving counter");
		return $"Take the duplicate to {counter} within ten running minutes. Use municipal duty serve {number} there.";
	}

	private static void DutyPulse(IFuturemud world, Municipality office)
	{
		var now = Seconds(world, office);
		foreach (var file in Files(world, office).Where(x => x.Status != "Heard").ToList())
		{
			if (file.Status == "Carried" && file.Deadline > now)
			{
				var carrier = world.Actors.Get(file.Recipient);
				if (carrier is null || carrier.State.IsInStatis() || carrier.Controller is null)
				{
					if (file.AwaySince == 0) SaveFile(world, file with { AwaySince = now });
					if (file.AwaySince == 0 || now - file.AwaySince < 120) continue;
				}
				else if (carrier.State.IsAble() && office.Duties.TryGetValue("serve", out var duty) &&
				         Officer(carrier, duty.AppointmentId))
				{
					if (file.AwaySince != 0) SaveFile(world, file with { AwaySince = 0 });
					continue;
				}
			}
			else if (file.Deadline > now) continue;
			var next = FileStep(file.Status);
			var key = next switch { "Copied" => "copy", "On roll" => "audience", "Delivered" => "serve", _ => "advice" };
			if (next is null || !office.Duties.TryGetValue(key, out var step)) continue;
			var clerk = AtPost(world, office, step.Clerk);
			if (clerk is null) continue;
			if (next == "Delivered")
			{
				var runner = world.NPCs.Get(office.StaffIds.GetValueOrDefault(office.RunnerKey));
				if (runner is null || CurrentCarriage(world, office) || !StaffWalk(runner, clerk.Location)) continue;
				AdvanceFile(world, office, file, next, runner.Id);
				continue;
			}
			AdvanceFile(world, office, file, next, clerk.Id);
		}
	}

	private static bool CurrentCarriage(IFuturemud world, Municipality office) =>
		office.Lines.Keys.Any(x => CurrentOrder(world, office, x)?.State == "Carried");
}
