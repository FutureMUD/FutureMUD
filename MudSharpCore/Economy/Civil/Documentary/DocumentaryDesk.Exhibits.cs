#nullable enable

using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Civil;

internal sealed partial class DocumentaryDesk
{
	private string Date(string raw) => MudDateTime.TryParseStored(raw, World, out var date, out _)
		? date.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short) : "undated";

	private string Who(DocumentaryAct act) => $"{act.Name} (#{act.CharacterId}) · {act.Capacity}" +
		(act.ContractId is long contract ? $" · contract #{contract}" : "") + $" · {Date(act.Date)}";

	private string Show(MunicipalJusticeComplaint receipt, StringStack args)
	{
		var papers = receipt.Papers;
		// Providing a tip does not give the reporter access to evidence compelled from somebody else.
		var full = FullAccess(receipt);
		bool Visible(DocumentaryExhibit exhibit) => full || exhibit.Submitted.CharacterId == Id;
		var sb = new StringBuilder();
		sb.AppendLine($"Complaint #{receipt.Number} · {receipt.State} · {Date(receipt.FiledDate)}");
		sb.AppendLine(receipt.Statement);
		foreach (var more in receipt.Supplements) sb.AppendLine(more);
		if (full && receipt.CrimeId is long id && World.Crimes.Get(id) is { } crime && DocumentaryRegistry.Charge(crime) is { } charge)
		{
			sb.AppendLine($"Charge #{id} · {crime.Name} · exhibit {charge.Exhibit} · {charge.Reason}");
			sb.AppendLine(MunicipalService.DocumentaryStatus(crime));
		}
		else if (full && receipt.CrimeId.HasValue && receipt.State == "Charged")
			sb.AppendLine("The charge is no longer on the court register.");
		if (args.IsFinished)
		{
			for (var i = 0; i < papers.Exhibits.Length; i++)
			{
				if (!Visible(papers.Exhibits[i])) continue;
				var record = papers.Exhibits[i].Record;
				sb.AppendLine($"Exhibit {i + 1} · {record.Source} · {record.Title} · version {record.Version}");
			}
			for (var i = 0; full && i < papers.Orders.Length; i++)
			{
				var order = papers.Orders[i];
				sb.AppendLine($"Order {i + 1} · {order.Request.Source} #{order.Request.RecordId} · shop #{order.Shop} · " +
					$"version {order.Request.Version} · officer #{order.Investigator} · " +
					$"{(order.Executed ? "produced" : $"until {Date(order.Due)}")} · {order.Reason}");
			}
			if (papers.Exhibits.Length > 0) sb.AppendLine($"Read an exhibit with CASEFILE SHOW {receipt.Number} <exhibit>.");
			foreach (var note in papers.Notes.Where(x => full || x.Author.CharacterId == Id))
				sb.AppendLine($"{Who(note.Author)} · {(note.Exhibit.HasValue ? $"Exhibit {note.Exhibit} · " : "")}{note.Text}");
			return sb.ToString();
		}
		if (!int.TryParse(args.PopSpeech(), out var which) || which <= 0 || which > papers.Exhibits.Length || !args.IsFinished)
			return "Specify a listed exhibit.";
		var exhibit = papers.Exhibits[which - 1];
		if (!Visible(exhibit)) return Unavailable;
		var doc = exhibit.Record;
		sb.AppendLine($"Exhibit {which} · {doc.Title} · {doc.Source} #{doc.RecordId} · version {doc.Version}");
		sb.AppendLine($"Source: {Who(doc.Act)}");
		foreach (var participant in doc.Participants.Where(x => x != doc.Act)) sb.AppendLine(Who(participant));
		sb.AppendLine($"Presented by {Who(exhibit.Submitted)}" + (exhibit.Order is long n ? $" · order {n}" : ""));
		foreach (var line in doc.Lines) sb.AppendLine(line);
		var overlaps = papers.Exhibits.Select((x, i) => (x.Record, Number: i + 1))
			.Where(x => x.Number != which && Visible(papers.Exhibits[x.Number - 1]) &&
			            x.Record.SaleIds.Intersect(doc.SaleIds).Any())
			.Select(x => x.Number.ToString("N0", actor)).ToArray();
		if (overlaps.Length > 0) sb.AppendLine($"Shared underlying sales with exhibits {overlaps.ListToString()}.");
		foreach (var note in papers.Notes.Where(x => x.Exhibit == which && (full || x.Author.CharacterId == Id)))
			sb.AppendLine($"Challenge by {Who(note.Author)} · {note.Text}");
		return sb.ToString();
	}

	internal static bool ReadRequest(StringStack args, out DocumentaryRequest request)
	{
		var source = args.PopSpeech().ToLowerInvariant();
		request = new(source, 0);
		if (!long.TryParse(args.PopSpeech(), out var id) || id <= 0 ||
		    source is not ("advance" or "till" or "verification" or "return" or "inspection" or "comparison" or "assessment"))
			return false;
		long line = 0;
		if (source == "till" && !args.IsFinished) return false;
		if (source is "verification" or "comparison" &&
		    (!long.TryParse(args.PopSpeech(), out line) || line <= 0)) return false;
		var version = 0;
		if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out version) || version < 1)) return false;
		if (source == "return" && !args.IsFinished &&
		    (!long.TryParse(args.PopSpeech(), out line) || line <= 0)) return false;
		request = new(source, id, version, line);
		return true;
	}

	private string Attach(MunicipalJusticeComplaint receipt, DocumentaryRequest request, int? orderNumber)
	{
		var papers = receipt.Papers;
		if (papers.Exhibits.Length >= 64) return "The clerk cannot take any more exhibits on this receipt.";
		var order = orderNumber.HasValue ? papers.Orders[orderNumber.Value - 1] : null;
		var record = new CommercialEvidence(policy).Extract(actor, request, order?.Shop);
		if (record is null) return BadRecord;
		if (!papers.SameAccount(record))
			return "Use a separate complaint for a different account. You may cite the common sale.";
		if (papers.Contains(record)) return "That version is already on file.";
		var orders = papers.Orders.ToArray();
		if (order is not null) orders[orderNumber!.Value - 1] = order with { Executed = true };
		var exhibit = new DocumentaryExhibit(record, Act("Filed an exhibit"), orderNumber);
		Save(receipt with
		{
			State = receipt.CrimeId.HasValue ? "Charged" : "Investigating",
			Papers = papers with { Exhibits = [.. papers.Exhibits, exhibit], Orders = orders }
		}, $"Lodged exhibit {papers.Exhibits.Length + 1}");
		return $"Exhibit {papers.Exhibits.Length + 1} filed on receipt #{receipt.Number}.";
	}

	private string Order(MunicipalJusticeComplaint receipt, StringStack args)
	{
		if (!Judge || DocumentaryRegistry.Interested(actor, receipt) || receipt.Papers.Orders.Length >= 16 ||
		    !MunicipalService.DocumentaryJudge(actor, policy, receipt))
			return "An independent judge must issue a production order at court.";
		var investigator = actor.TargetActor(args.PopSpeech());
		if (investigator is null || DocumentaryRegistry.Identity(investigator) == Id ||
		    Authority.GetEnforcementAuthority(investigator)?.CanAccuse != true ||
		    DocumentaryRegistry.Interested(investigator, receipt))
			return "Name a different, independent investigating officer here.";
		if (!long.TryParse(args.PopSpeech(), out var shopId) || World.Shops.Get(shopId) is not IPermanentShop shop ||
		    shop.EconomicZone.Id != policy.ZoneId || shop.IsEmployee(actor) || shop.IsEmployee(investigator))
			return "Specify a local business independent of the judge and officer.";
		var source = args.PopSpeech().ToLowerInvariant();
		if (source is not ("advance" or "till" or "inspection") || !policy.Accepts(source, shop.Id) ||
		    !long.TryParse(args.PopSpeech(), out var record) || record <= 0 ||
		    !int.TryParse(args.PopSpeech(), out var version) || version < 0 || source == "till" && version != 0 ||
		    !int.TryParse(args.PopSpeech(), out var days) || days is < 1 or > 30 ||
		    !Valid(args.SafeRemainingArgument))
			return "Specify advance, till or inspection, record number, version (0 for latest), 1–30 days and grounds.";
		var first = receipt.Papers.Exhibits.FirstOrDefault()?.Record;
		if (first is not null && (first.ShopId != shop.Id ||
		    first.AccountKey != $"{(source == "inspection" ? "return" : "advance")}/{record}"))
			return "This order must concern the same business and account.";
		if (CommercialEvidence.PinOrder(shop, new(source, record, version)) is not { } request) return BadRecord;
		if (receipt.Papers.Orders.Any(x => !x.Executed && x.Shop == shop.Id &&
		    x.Investigator == DocumentaryRegistry.Identity(investigator) && x.Request == request &&
		    MudDateTime.TryParseStored(x.Due, World, out var due, out _) && Now < due))
			return "An unexpired order already covers that officer and record.";
		var order = new ProductionOrder(shop.Id, request, DocumentaryRegistry.Identity(investigator), Act("Ordered production"),
			(Now + MudTimeSpan.FromDays(days)).GetDateTimeString(), args.SafeRemainingArgument);
		var papers = receipt.Papers;
		Save(receipt with { Papers = papers with { Orders = [.. papers.Orders, order] } }, "Ordered production of one record");
		return $"Production order {papers.Orders.Length + 1} issued. At the business use CASEFILE PRODUCE " +
			$"{policy.ZoneId} {receipt.Number} {papers.Orders.Length + 1}.";
	}

	private string Produce(MunicipalJusticeComplaint receipt, StringStack args)
	{
		if (!Investigator || !CanAdd(receipt) || !int.TryParse(args.PopSpeech(), out var index) ||
		    index < 1 || index > receipt.Papers.Orders.Length || !args.IsFinished) return Unavailable;
		var order = receipt.Papers.Orders[index - 1];
		if (order.Investigator != Id || order.Executed ||
		    !policy.Accepts(order.Request.Source, order.Shop) ||
		    !MudDateTime.TryParseStored(order.Due, World, out var due, out _) || Now >= due ||
		    World.Shops.Get(order.Shop) is not IPermanentShop shop || !shop.ShopfrontRooms.Contains(actor.Location) ||
		    shop.IsEmployee(actor) || receipt.ReporterId == Id || receipt.Papers.Exhibits.Any(x =>
			    x.Record.Interests.Contains(Id) || x.Record.Participants.Any(p => p.CharacterId == Id)) ||
		    receipt.CrimeId is long crimeId && World.Crimes.Get(crimeId)?.CriminalId == Id)
			return "You have no enforceable order here.";
		return Attach(receipt, order.Request, index);
	}
}
