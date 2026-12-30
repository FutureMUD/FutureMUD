#nullable enable

using MudSharp.Economy.Returns;
using MudSharp.Models;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal sealed partial class DocumentaryDesk(ICharacter actor, DocumentaryPolicy policy)
{
	private IFuturemud World => actor.Gameworld;
	private long Id => DocumentaryRegistry.Identity(actor);
	private IEconomicZone Zone => World.EconomicZones.Get(policy.ZoneId) ??
		throw new InvalidOperationException("The registered economic zone is no longer available.");
	private ILegalAuthority Authority => World.LegalAuthorities.Get(policy.AuthorityId) ??
		throw new InvalidOperationException("The registered court is no longer available.");
	private MudDateTime Now => Zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
	private IEnforcementAuthority? Role => Authority.GetEnforcementAuthority(actor);
	private bool Judge => actor.Location.Id == policy.Court && Role?.CanConvict == true;
	private bool Investigator => Role?.CanAccuse == true;
	private bool Desk => actor.Location.Id == policy.Court || actor.Location.Id == policy.Intake;
	private DocumentaryAct Act(string role) => DocumentaryRegistry.Capture(actor, Now.GetDateTimeString(), role);
	private static bool Valid(string text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 500 &&
		!text.Any(char.IsControl);
	private static string Unavailable => "No such case is available to you here.";
	private const string BadRecord = "That record is unavailable. Check the business, version and your current authority.";

	internal static string Run(ICharacter actor, string action, StringStack args, long? zone = null)
	{
		var world = actor.Gameworld;
		if (actor.Location is null || DocumentaryRegistry.Identity(actor) <= 0) return Unavailable;
		if (action is "setup" or "enrol" or "limits" or "policy" or "related")
			return Configure(actor, action, args);
		if (action == "produce")
		{
			if (!long.TryParse(args.PopSpeech(), out var orderZone)) return "Specify the zone, receipt and order.";
			zone = orderZone;
		}

		var matches = DocumentaryRegistry.Policies(world).Where(p =>
			(!zone.HasValue || p.ZoneId == zone) && (action == "produce" ||
			p.Court == actor.Location.Id || p.Intake == actor.Location.Id ||
			MunicipalService.DocumentaryRemand(actor, p) || MunicipalService.DocumentaryClerk(actor, p))).ToArray();
		if (matches.Length != 1 || world.EconomicZones.Get(matches[0].ZoneId) is null ||
		    world.LegalAuthorities.Get(matches[0].AuthorityId) is not { } authority ||
		    !authority.EnforcementZones.Contains(actor.Location.Zone))
			return "Visit the designated court or complaints desk. See HELP CASEFILE.";
		return new DocumentaryDesk(actor, matches[0]).Handle(action, args);
	}

	private bool Party(MunicipalJusticeComplaint receipt) => receipt.CrimeId is long number &&
		World.Crimes.Get(number) is { } crime &&
		(crime.CriminalId == Id || crime.VictimId == Id || crime.AccuserId == Id ||
		 MunicipalService.DocumentaryRepresentative(actor, crime));

	private bool FullAccess(MunicipalJusticeComplaint receipt) =>
		Party(receipt) || (Desk && (Judge || Investigator) || MunicipalService.DocumentaryClerk(actor, policy)) &&
			receipt.State is "Investigating" or "Charged" or "Declined";

	private bool CanRead(MunicipalJusticeComplaint receipt) => receipt.ReporterId == Id || FullAccess(receipt);

	private bool CanAdd(MunicipalJusticeComplaint receipt) => receipt.State switch
	{
		"Received" or "NeedsDetails" => receipt.CrimeId is null && receipt.ReporterId == Id,
		"Investigating" => true,
		"Charged" => receipt.CrimeId is long crimeId && World.Crimes.Get(crimeId) is { HasBeenFinalised: false } crime &&
		             MunicipalService.DocumentaryOpen(crime),
		_ => false
	};

	private string Handle(string action, StringStack args)
	{
		if (action == "complaint")
		{
			if (!Desk) return Unavailable;
			if (MunicipalService.DocumentaryComplaint(actor, policy, args)) return "";
			return Create(args.SafeRemainingArgument, []);
		}

		if (action == "list")
		{
			var available = DocumentaryRegistry.Receipts(World, policy.ZoneId)
				.Where(x => CanRead(x) && (x.Papers.Exhibits.Length > 0 || x.State == "Investigating" || x.ReporterId == Id))
				.OrderByDescending(x => x.Number).Take(40)
				.Select(x => $"#{x.Number} · {x.State} · {x.Papers.Exhibits.Length} exhibits" +
					(x.CrimeId.HasValue ? $" · charge #{x.CrimeId}" : "")).ToArray();
			return available.Length == 0 ? "No available complaints." : string.Join("\n", available);
		}

		if (!long.TryParse(args.PopSpeech(), out var number) ||
		    DocumentaryRegistry.Receipt(World, policy.ZoneId, number) is not { } receipt) return Unavailable;
		if (action == "produce") return Produce(receipt, args);
		if (!CanRead(receipt)) return Unavailable;
		if (action != "show" && MunicipalService.DocumentaryClerk(actor, policy) &&
		    receipt.ReporterId != Id && !Party(receipt)) return "The clerk may inspect this file for the bench.";
		switch (action)
		{
			case "show": return Show(receipt, args);
			case "restitution": return Restitution(receipt, args);
			case "settle" when Desk && receipt.ReporterId == Id && receipt.CrimeId is null &&
			                    receipt.State is "Investigating" or "Received" or "NeedsDetails":
			case "decline" when Desk && Investigator && receipt.State == "Investigating" &&
			                     !DocumentaryRegistry.Interested(actor, receipt):
				var reason = args.SafeRemainingArgument;
				if (!Valid(reason)) return "Give a reason of up to 500 characters.";
				var state = action == "settle" ? "Settled" : "Declined";
				Save(receipt with { State = state, ReviewedBy = Id, ReviewNote = reason },
					$"{state} · {reason}");
				return $"{state}. This records a decision only. No money has moved.";
		}
		if (!CanAdd(receipt)) return "This receipt is closed to new evidence.";
		switch (action)
		{
			case "refer" when receipt.ReporterId == Id && receipt.CrimeId is null && Desk:
				Save(receipt with { State = "Investigating" }, "Requested an investigation");
				return "Referred to the investigating officers. No charge has been laid.";
			case "attach":
				if (!ReadRequest(args, out var request) || !args.IsFinished) return "Specify a record as shown in HELP CASEFILE.";
				return Attach(receipt, request, null);
			case "challenge":
				if (!int.TryParse(args.PopSpeech(), out var exhibit) || exhibit < 1 || exhibit > receipt.Papers.Exhibits.Length ||
				    !FullAccess(receipt) && receipt.Papers.Exhibits[exhibit - 1].Submitted.CharacterId != Id ||
				    !Valid(args.SafeRemainingArgument)) return "Give the exhibit number and up to 500 characters of explanation.";
				Save(receipt, args.SafeRemainingArgument, exhibit);
				return $"Your challenge to exhibit {exhibit} has been entered.";
			case "order": return Order(receipt, args);
			case "charge": return Charge(receipt, args);
			default: return "See HELP CASEFILE for the available actions.";
		}
	}

	private void Save(MunicipalJusticeComplaint receipt, string text, int? exhibit = null)
	{
		var papers = receipt.Papers;
		DocumentaryRegistry.Save(World, receipt with
		{
			Papers = papers with { Notes = [.. papers.Notes, new(Act("Court record"), text, exhibit)] }
		});
	}

	private string Create(string statement, DocumentaryExhibit[] exhibits)
	{
		if (!Valid(statement)) return "Give a statement of up to 500 characters.";
		var number = checked(DocumentaryRegistry.Receipts(World, policy.ZoneId).Select(x => x.Number).DefaultIfEmpty().Max() + 1);
		var receipt = new MunicipalJusticeComplaint
		{
			Number = number, ZoneId = policy.ZoneId, ReporterId = Id, Statement = statement,
			FiledDate = Now.GetDateTimeString(), State = "Investigating", Papers = new() { Exhibits = exhibits }
		};
		Save(receipt, "Requested an investigation");
		return $"Complaint receipt #{number} · {exhibits.Length} exhibits. No charge has been laid.";
	}

	internal static string Refer(ICharacter officer, EconomicZone zone, IShop shop, SalesTaxReturn row,
		ReturnBook book, string statement)
	{
		if (DocumentaryRegistry.Policy(officer.Gameworld, zone.Id) is not { } office ||
		    !office.ReturnShops.Contains(shop.Id) || book.Latest?.Lodgement.Actor is not > 0)
			return "Only a personally lodged declaration in this court's jurisdiction may be referred.";
		var desk = new DocumentaryDesk(officer, office);
		if (DocumentaryRegistry.Receipts(officer.Gameworld, zone.Id).Any(x => x.ReporterId == desk.Id &&
		    x.State is "Investigating" or "Charged" && x.Papers.Exhibits.Any(y => y.Record.Source == "return" &&
		    y.Record.RecordId == row.Id && y.Record.Version == book.Filings.Count)))
			return "Your referral for this version is already on record.";

		var version = book.Filings.Count;
		var submitted = desk.Act("Revenue referral");
		var requests = new List<DocumentaryRequest> { new("return", row.Id, version), new("inspection", row.Id, version),
			new("assessment", row.Id, version) };
		requests.AddRange(book.Journal.Where(x => x.Version == version && x.Event == "Compared counterfoil" && x.Sale.HasValue)
			.Select(x => x.Sale!.Value).Distinct().Take(20).Select(sale => new DocumentaryRequest("comparison", row.Id, version, sale)));
		var exhibits = requests.Select(x => CommercialEvidence.Declaration(shop, row, book, x))
			.OfType<DocumentaryRecord>().Select(x => new DocumentaryExhibit(x, submitted)).ToArray();
		return desk.Create(statement, exhibits);
	}
}
