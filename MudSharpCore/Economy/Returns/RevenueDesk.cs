#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Body.Traits;
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Returns;

internal sealed partial class RevenueDesk(ICharacter actor, IShop? local)
{
	private readonly long _id = CharacterInstanceIdentityComparer.IdentityId(actor);
	private bool Staff => actor.IsAdministrator();
	private const string Denied = "You have no such return available here.";
	private static bool Valid(string text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 200 &&
		!text.Any(char.IsControl);
	private static MudDateTime Now(EconomicZone zone) => zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
	private static string Money(IShop shop, decimal amount) =>
		shop.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
	private string Date(string raw) =>
		new MudDateTime(raw, actor.Gameworld).ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
	private static bool Price(IShop shop, string token, out decimal value) =>
		shop.Currency.TryGetExactPrice(token, out value) && value is > 0M and <= 1_000_000_000_000_000M;
	private IShop? _business;
	private string _capacity = "";
	private int _version;

	private TaxNote Note(EconomicZone zone, string action, string detail = "", bool hidden = false, long? sale = null)
	{
		var date = Now(zone).GetDateTimeString();
		var role = hidden && action != "Signed" ? "Prepared" : action;
		var act = DocumentaryRegistry.Capture(actor, date, $"{role} · {_capacity}", _business);
		return new(_id, act.Name, date, action, detail, hidden, sale, act, _version);
	}

	private static bool Authorised(IShop shop, FilingPolicy policy, long who, bool sign)
	{
		var grant = policy.Grants.GetValueOrDefault(who);
		return shop.ActiveEmploymentContracts().Any(x => x.Employee.Id == who &&
			(x.Role == EmploymentRole.Proprietor || grant?.Contract == x.Id &&
				(grant.Role == "both" || grant.Role == (sign ? "sign" : "books"))));
	}

	private IEnumerable<string> Duties(EconomicZone zone, bool visit = false)
	{
		if (Staff) return ["senior"];
		if (zone.ControllingClan is null || zone.RevenueOffice is not { } office) return [];
		var appointments = actor.ClanMemberships
			.Where(x => !x.IsArchivedMembership && x.Clan == zone.ControllingClan)
			.SelectMany(x => x.Appointments)
			.Select(x => x.Id)
			.ToHashSet();
		return office.Posts.Where(x => appointments.Contains(x.Appointment) && (visit || x.Room == actor.Location.Id))
			.Select(x => x.Role);
	}

	internal bool CanDisclose(EconomicZone zone, IShop shop, string source)
	{
		if (zone.RevenueOffice?.Shops.GetValueOrDefault(shop.Id) is not { } policy) return false;
		var roles = Duties(zone, true).ToList();
		if (source is "inspection" or "comparison")
			return roles.Any(x => x is "inspect" or "assess" or "audit" or "senior") && !shop.IsEmployee(actor);
		return roles.Count != 0 || shop.IsManager(actor) || Authorised(shop, policy, _id, true) ||
		       Authorised(shop, policy, _id, false);
	}

	private static SalesTaxReturn? Read(long id)
	{
		using (new FMDB())
			return FMDB.Context.SalesTaxReturns.AsNoTracking().SingleOrDefault(x => x.Id == id);
	}

	internal string Run(StringStack args, bool civic)
	{
		if (_id <= 0 || actor.Location is null) return Denied;
		var verb = args.IsFinished ? "returns" : args.PopSpeech().ToLowerInvariant();
		if (civic && verb is "setup" or "post" or "enrol" or "policy")
			return Configure(verb, args);
		if (civic && verb is "returns" or "overdue")
		{
			var token = args.PopSpeech();
			var zones = actor.Gameworld.EconomicZones.OfType<EconomicZone>()
				.Where(x => x.RevenueOffice != null && Duties(x).Any()).ToList();
			var zone = token.Length == 0 && zones.Count == 1 ? zones[0] : zones.GetByIdOrName(token);
			return zone is null ? "Visit your revenue office and specify the economic zone." :
				List(zone, null, verb == "overdue");
		}
		if (!civic && verb is "returns" or "list" or "grant" or "mode")
		{
			if (local?.EconomicZone is not EconomicZone here || here.RevenueOffice?.Shops.GetValueOrDefault(local.Id) is not { } terms)
				return "This counter does not use sales tax declarations.";
			if (verb is "grant" or "mode") return Manage(here, local, terms, verb, args);
			if (!Staff && !local.IsManager(actor) && !Authorised(local, terms, _id, true) &&
			    !Authorised(local, terms, _id, false)) return Denied;
			return List(here, local, false);
		}
		if (!long.TryParse(args.PopSpeech(), out var id) || id <= 0)
			return "Specify a return number. See SHOP RETURN HELP or HELP REVENUE.";
		var row = Read(id);
		if (row is null || actor.Gameworld.Shops.Get(row.ShopId) is not { } shop ||
		    shop.EconomicZone is not EconomicZone issuer || issuer.Id != row.EconomicZoneId ||
		    issuer.RevenueOffice is not { } office || office.Shops.GetValueOrDefault(row.ShopId) is not { } policy ||
		    shop.Currency.Id != row.CurrencyId) return Denied;

		if (civic)
		{
			if (!Duties(issuer, verb is "inspect" or "compare").Any()) return Denied;
		}
		else
		{
			if (!Staff && !Authorised(shop, policy, _id, true) && !Authorised(shop, policy, _id, false) &&
			    !shop.IsManager(actor)) return Denied;
			if (verb == "file" ? actor.Location.Id != office.FilingRoom : local != shop)
				return verb == "file" ? $"Lodge the signed declaration at {FilingRoom(office)}." :
					$"Visit {shop.Name.ColourName()} to work with these accounts.";
		}
		var book = ReturnBook.Load(row);
		if (!row.Filed && Now(issuer) >= new MudDateTime(book.FileBy, actor.Gameworld))
		{
			issuer.FileOverdueReturns();
			row = Read(id)!;
			book = ReturnBook.Load(row);
		}
		if (verb == "history") return History(shop, row, book, civic);
		if (verb == "show") return Show(shop, row, book, civic);
		if (verb == "schedule" || !civic && verb == "books")
			return Schedule(shop, book, verb == "books", civic, args);
		if (Now(issuer) >= new MudDateTime(book.ReviewUntil, actor.Gameworld))
			return "The review period has ended. The record is retained for reference.";

		_business = shop;
		_capacity = civic ? string.Join(", ", Duties(issuer, verb is "inspect" or "compare")) :
			shop.IsProprietor(actor) ? "proprietor" : Staff ? "administrator" :
			policy.Grants.GetValueOrDefault(_id)?.Role ?? "manager";
		_version = book.Filings.Count + (civic ? 0 : 1);
		var result = civic ? Review(issuer, shop, row, book, verb, args) : Merchant(issuer, shop, policy, book, verb, args);
		if (result.Save) issuer.SaveReturn(row, book);
		return result.Message;
	}

	private string FilingRoom(SalesTaxOffice office) =>
		actor.Gameworld.Rooms.Get(office.FilingRoom)?.HowSeen(actor).ColourName() ?? "the designated filing office";

	private string Configure(string verb, StringStack args)
	{
		if (!Staff) return "Only administrators may configure revenue offices.";
		var zoneToken = args.PopSpeech();
		if (actor.Gameworld.EconomicZones.GetByIdOrName(zoneToken) is not EconomicZone zone)
			return "Specify an economic zone.";
		var office = zone.RevenueOffice?.Copy() ?? new SalesTaxOffice();
		if (verb == "setup")
		{
			var skill = actor.Gameworld.Traits.GetByIdOrName(args.PopSpeech());
			if (skill is null || skill.TraitType != TraitType.Skill ||
			    !int.TryParse(args.PopSpeech(), out var days) || days is < 1 or > 365 ||
			    !int.TryParse(args.PopSpeech(), out var payment) || payment < days || payment > 730 ||
			    !int.TryParse(args.PopSpeech(), out var months) || months is < 1 or > 120 || !args.IsFinished)
				return "Give a skill, 1–365 filing days, at least that many payment days (up to 730) and 1–120 review months.";
			var today = Now(zone);
			if (today + MudTimeSpan.FromMonths(months) <= today + MudTimeSpan.FromDays(payment))
				return "The review window must extend beyond the payment deadline.";
			office.FilingRoom = actor.Location.Id;
			office.Skill = skill.Id;
			office.FilingDays = days;
			office.PaymentDays = payment;
			office.ReviewMonths = months;
		}
		else if (zone.RevenueOffice is null) return "Use REVENUE SETUP at the filing office first.";
		else if (verb == "post")
		{
			var name = args.PopSpeech();
			var post = zone.ControllingClan?.Appointments.GetByIdOrName(name);
			var role = args.PopSpeech().ToLowerInvariant();
			if (post is null || role is not ("register" or "audit" or "inspect" or "assess" or "senior" or "none") || !args.IsFinished)
				return "Choose a controlling clan appointment and register, audit, inspect, assess, senior or none.";
			office.Posts.RemoveAll(x => x.Appointment == post.Id);
			if (role != "none") office.Posts.Add(new(post.Id, actor.Location.Id, role));
		}
		else if (verb == "enrol")
		{
			var name = args.PopSpeech();
			var mode = args.PopSpeech().ToLowerInvariant();
			if (actor.Gameworld.Shops.Where(x => x.EconomicZone == zone).GetByIdOrName(name) is not IPermanentShop shop ||
			    shop.Currency != zone.Currency || mode is not ("standard" or "senior" or "off") || !args.IsFinished)
				return "Choose a permanent shop in the zone currency and standard, senior or off.";
			if (!office.Shops.TryGetValue(shop.Id, out var policy))
			{
				if (mode == "off") return "That shop is not enrolled.";
				office.Shops.Add(shop.Id, policy = new FilingPolicy());
			}
			if (mode == "off") policy.Mode = "off";
			else
			{
				if (!policy.Enrolled) policy.Mode = "standing";
				policy.SeniorReview = mode == "senior";
			}
		}
		if (verb != "policy") zone.SetRevenueOffice(office);
		var sb = new StringBuilder();
		sb.AppendLine($"{zone.Name.ColourName()} · {FilingRoom(office)} · {actor.Gameworld.Traits.Get(office.Skill)?.Name}");
		sb.AppendLine($"File within {office.FilingDays} days, pay within {office.PaymentDays} days, review for {office.ReviewMonths} months.");
		foreach (var post in office.Posts)
			sb.AppendLine($"Appointment #{post.Appointment} · {post.Role} · room #{post.Room}");
		foreach (var (id, policy) in office.Shops)
			sb.AppendLine($"#{id} {actor.Gameworld.Shops.Get(id)?.Name} · {policy.Mode} · senior review {policy.SeniorReview.ToColouredString()}");
		return sb.ToString();
	}

	private string Manage(EconomicZone zone, IShop shop, FilingPolicy policy, string verb, StringStack args)
	{
		if (verb == "mode")
		{
			if (!Staff && !Authorised(shop, policy, _id, true)) return "Only a signatory can change the filing arrangement.";
			if (!policy.Enrolled) return "New declarations are suspended here.";
			var mode = args.PopSpeech().ToLowerInvariant();
			if (mode is not ("standing" or "next" or "manual") || !args.IsFinished)
				return "Choose STANDING, NEXT or MANUAL.";
			policy.Mode = mode;
			zone.Changed = true;
			return $"Filing mode for the next close is {mode.ColourName()}.";
		}

		if (!shop.IsProprietor(actor)) return "Only the proprietor can assign filing duties.";
		var person = args.PopSpeech();
		var duty = args.PopSpeech().ToLowerInvariant();
		if (duty is not ("books" or "sign" or "both" or "none") || !args.IsFinished)
			return "Choose an employee and BOOKS, SIGN, BOTH or NONE.";
		var employee = actor.TargetActor(person);
		var id = employee is null && long.TryParse(person, out var number) ? number :
			CharacterInstanceIdentityComparer.IdentityId(employee);
		if (duty == "none")
		{
			if (!policy.Grants.Remove(id)) return "No such delegation.";
		}
		else
		{
			var contract = shop.ActiveEmploymentContracts().FirstOrDefault(x => x.Employee.Id == id);
			if (contract is null || contract.Id <= 0) return "Choose a current employee of this shop.";
			policy.Grants[id] = new(contract.Id, duty);
		}
		zone.Changed = true;
		return $"Filing authority updated for employee #{id} · {duty.ColourName()}.";
	}
}
