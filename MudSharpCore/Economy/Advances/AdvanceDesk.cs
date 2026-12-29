#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Body.Traits;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Advances;

internal sealed partial class AdvanceDesk(ICharacter actor, IShop? local)
{
	private readonly long _id = CharacterInstanceIdentityComparer.IdentityId(actor);
	private bool Manager(IShop shop) => actor.IsAdministrator() || shop.IsManager(actor) || shop.IsProprietor(actor);
	private static MudDateTime Clock(IShop shop) => shop.EconomicZone.ZoneForTimePurposes.DateTime();
	private static string Money(IShop shop, decimal amount) =>
		shop.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
	private static bool Price(IShop shop, string input, out decimal value) =>
		shop.Currency.TryGetExactPrice(input, out value) && value is > 0 and <= 1_000_000_000_000_000M;
	private static bool Valid(string text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 200 &&
		!text.Any(char.IsControl);
	private double Skill(long trait) => actor.Gameworld.Traits.Get(trait) is { } td ? actor.TraitValue(td) : 0;

	public string Run(StringStack args)
	{
		if (_id <= 0 || actor.Location is null) return "You need a permanent identity and a place of business.";
		var verb = args.IsFinished ? "list" : args.PopSpeech().ToLowerInvariant();
		if (verb is "setup" or "off") return Configure(verb, args);
		if (verb == "list") return List();
		if (verb is "draw" or "issue") return Offer(verb, args);
		if (!long.TryParse(args.PopSpeech(), out var id) || id <= 0)
			return "Specify the advance number. See HELP ADVANCE.";
		if (verb is "collect" or "return" or "repay") return Cash(verb, id, args);

		using (new FMDB())
		{
			var db = FMDB.Context;
			var row = db.CommercialAdvances.SingleOrDefault(x => x.Id == id);
			if (row is null || actor.Gameworld.Shops.Get(row.ShopId) is not { } shop) return Unavailable;
			var book = AdvanceBook.Load(row);
			var employee = row.EmployeeId == _id;
			var manager = !employee && Manager(shop);
			var reviewer = manager || !employee && book.Auditor == _id && shop.IsEmployee(actor);
			if (!employee && !reviewer && !actor.IsAdministrator()) return Unavailable;
			if (verb == "history" && actor.IsAdministrator()) return History(book, shop, true);
			if (shop.Currency.Id != row.CurrencyId) return "The currency has changed. Ask staff to reconcile the account.";
			if (verb == "show") return Show(shop, row, book);
			if (verb == "history") return History(book, shop, false);
			if (verb == "verify" && reviewer) return Verify(db, row, book, args);
			if (employee && book.Editable && verb is "purchases" or "receipt")
				actor.Gameworld.SaveManager.Flush();
			if (verb == "purchases" && employee && book.Editable) return Purchases(db, row, book);
			if (local != shop) return $"Visit {shop.Name.ColourName()} to do that.";
			if (book.Closed && verb != "audit") return "That account is closed.";
			var result = Change(db, shop, row, book, verb, args, employee, manager, reviewer);
			if (result.Success)
			{
				book.Save(row);
				db.SaveChanges();
			}
			return result.Text;
		}
	}

	internal static bool HasRecords(IShop shop)
	{
		using (new FMDB())
		{
			return FMDB.Context.CommercialAdvances.Any(x => x.ShopId == shop.Id) ||
			       FMDB.Context.CommercialCounterfoils.Any(x => x.SupplierId == shop.Id);
		}
	}

	private const string Unavailable = "You have no such advance.";

	private string Configure(string verb, StringStack args)
	{
		if (local is not IPermanentShop shop || !actor.IsAdministrator() && !shop.IsProprietor(actor))
			return "Only a permanent shop's proprietor or an administrator can set its advance policy here.";
		using (new FMDB())
		{
			var db = FMDB.Context;
			var policy = db.CommercialAdvancePolicies.Find(shop.Id);
			if (verb == "off")
			{
				if (policy is not null) db.Remove(policy);
				db.SaveChanges();
				return "New drawings are suspended. Existing accounts still require settlement.";
			}

			var amount = args.PopSpeech();
			var trait = actor.Gameworld.Traits.GetByIdOrName(args.PopSpeech());
			var mode = args.PopSpeech().ToLowerInvariant();
			if (!Price(shop, amount, out var limit) || trait is null || trait.TraitType != TraitType.Skill ||
			    mode is not ("standing" or "manual") || !args.IsFinished)
				return "Use ADVANCE SETUP \"<limit>\" <skill> standing|manual.";
			shop.Currency.FindCoinsForAmount(limit, out var exact);
			if (!exact) return "Choose a limit payable in the shop's coins.";
			if (policy is null)
			{
				policy = new CommercialAdvancePolicy { ShopId = shop.Id };
				db.Add(policy);
			}
			policy.CurrencyId = shop.Currency.Id;
			policy.Limit = limit;
			policy.AuditTraitId = trait.Id;
			policy.Standing = mode == "standing";
			db.SaveChanges();
			return $"Set {mode} advances of up to {Money(shop, limit)} using {trait.Name.ColourName()}.";
		}
	}

	private string List()
	{
		using (new FMDB())
		{
			var db = FMDB.Context;
			var here = local?.Id ?? 0;
			var manager = local is not null && Manager(local);
			var sb = new StringBuilder();
			if (local is not null && db.CommercialAdvancePolicies.Find(here) is { } policy)
				sb.AppendLine($"{local.Name.ColourName()} offers {(policy.Standing ? "standing" : "manager-approved")} advances up to {Money(local, policy.Limit)}.");
			foreach (var row in db.CommercialAdvances.AsNoTracking().Where(x => !x.Closed &&
				         (x.EmployeeId == _id || x.ShopId == here)).OrderByDescending(x => x.Id))
			{
				var book = AdvanceBook.Load(row);
				if (row.EmployeeId != _id && !manager && !(book.Auditor == _id && local?.IsEmployee(actor) == true)) continue;
				if (actor.Gameworld.Shops.Get(row.ShopId) is { } shop)
					sb.AppendLine($"#{row.Id.ToString("N0",actor)} {shop.Name} · {book.Employee} · {book.State} · {Money(shop, book.Amount)} · {book.Purpose}");
			}
			return sb.Length == 0 ? "No current advances. See HELP ADVANCE." : sb.ToString();
		}
	}

	private string Offer(string verb, StringStack args)
	{
		if (local is not IPermanentShop shop) return "Visit a permanent shop.";
		var standing = verb == "draw";
		if (!standing && !Manager(shop)) return "Only management can issue an advance.";
		var worker = standing ? actor : actor.TargetActor(args.PopSpeech());
		if (worker is null || !shop.IsEmployee(worker)) return "The recipient must be a current employee here.";
		var recipient = CharacterInstanceIdentityComparer.IdentityId(worker);
		if (recipient <= 0 || !standing && recipient == _id) return "You cannot issue an advance to yourself.";
		long number;
		string purpose;
		using (new FMDB())
		{
			var db = FMDB.Context;
			var policy = db.CommercialAdvancePolicies.Find(shop.Id);
			if (policy is null || shop.Currency.Id != policy.CurrencyId || standing && !policy.Standing)
				return "This shop has not authorised that kind of advance.";
			var days = 7;
			var amount = policy.Limit;
			if (!standing && (!Price(shop, args.PopSpeech(), out amount) || amount > policy.Limit ||
			    !int.TryParse(args.PopSpeech(), out days) || days is < 1 or > 90))
				return $"Specify at most {Money(shop, policy.Limit)}, 1 to 90 days, and a purpose.";
			purpose = args.SafeRemainingArgument;
			if (!Valid(purpose)) return "Supply a purpose of up to 200 characters.";
			if (db.CommercialAdvances.Any(x => x.ShopId == shop.Id && x.EmployeeId == recipient && !x.Closed))
				return "That employee already has an unsettled advance here.";
			var row = new CommercialAdvanceRecord { ShopId = shop.Id, EmployeeId = recipient,
				CurrencyId = shop.Currency.Id, AuditTraitId = policy.AuditTraitId };
			var now = Clock(shop);
			var book = new AdvanceBook { Employee = worker.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName),
				Purpose = purpose, Amount = amount, Author = standing ? 0 : _id,
				Due = (now + MudTimeSpan.FromDays(days)).GetDateTimeString() };
			var offer = standing ? "Standing request" : "Offer";
			book.Journal.Add(new(_id, now.GetDateTimeString(), offer, purpose,
				Act: DocumentaryRegistry.Capture(actor, now.GetDateTimeString(), offer, shop)));
			book.Save(row);
			db.Add(row);
			db.SaveChanges();
			number = row.Id;
		}
		if (standing) return $"Advance #{number} requested. " + Cash("collect", number, new StringStack(""));
		worker.OutputHandler.Send($"You may collect advance #{number} for {purpose}. Use ADVANCE SHOW {number} to check the terms.");
		return $"Offered advance #{number}. Funds leave the shop only on collection.";
	}

	private sealed record Settlement(string Text, long Revision = 0);

	private string Cash(string verb, long id, StringStack args)
	{
		if (local is not IPermanentShop shop) return "Visit the issuing shop.";
		var collect = verb == "collect";
		var restitution = verb == "repay";
		var value = 0M;
		if (!collect && !Price(shop, args.PopSpeech(), out value) || !args.IsFinished)
			return "Use ADVANCE COLLECT <id> or ADVANCE RETURN <id> \"<amount>\".";

		Settlement Transfer()
		{
			using var handle = new FMDB();
			var db = FMDB.Context;
			var row = db.CommercialAdvances.SingleOrDefault(x => x.Id == id && x.ShopId == shop.Id &&
				x.EmployeeId == _id && (!x.Closed || restitution) && x.CurrencyId == shop.Currency.Id);
			if (row is null) return new(Unavailable);
			var book = AdvanceBook.Load(row);
			var now = Clock(shop);
			var currency = shop.Currency;
			var reference = $"Advance #{id} revision {row.Revision + 1}";
			if (collect)
			{
				var policy = db.CommercialAdvancePolicies.Find(shop.Id);
				if (book.State != "Offered" || !shop.IsEmployee(actor) || policy is null ||
				    policy.CurrencyId != currency.Id || book.Amount > policy.Limit ||
				    now >= new MudDateTime(book.Due, actor.Gameworld) ||
				    (book.Author == 0 ? !policy.Standing :
					    actor.Gameworld.TryGetCharacter(book.Author, true) is not { } author ||
					    !(shop.IsManager(author) || shop.IsProprietor(author) || author.IsAdministrator())))
					return new("This offer is no longer available. Check the account before trying again.");
				value = book.Amount;
				var coins = currency.FindCoinsForAmount(value, out var exact);
				if (!exact || coins.Count == 0) return new("The shop cannot make that amount in coins.");
				if (VirtualCashLedger.Balance(shop, currency) - EmploymentFinanceService.ReservedForTasks(shop, currency) < value)
					return new("The shop lacks unreserved working funds. Collect later or cancel the offer.");
				if (!VirtualCashLedger.Debit(shop, currency, value, actor, actor, "CommercialAdvance", reference,
					    null, now, out var reason, referenceText: $"advance/{id}")) return new(reason);
				LoanService.PrepareCashPayment(actor, currency, coins, "Your advance is on the ground at the counter.");
				book.State = "Open";
				book.FirstSale = (db.ShopTransactionRecords.Max(x => (long?)x.Id) ?? 0) + 1;
			}
			else
			{
				var order = DocumentaryRegistry.FinalOrder(actor.Gameworld, shop.EconomicZone.Id, id);
				if (order is not null && (order.Currency != currency.Id || order.Shop != shop.Id ||
				    value > order.Due(book.Amount, book.Returned)))
					return new("That would exceed the outstanding court order.");
				if (restitution)
				{
					if (DocumentaryRegistry.Policy(actor.Gameworld, shop.EconomicZone.Id)?.Accepts("advance", shop.Id) != true &&
					    order is null || !book.CanRepay(value, order is not null))
						return new("Repay only a collected, outstanding sum after acceptance or judgment. Use ADVANCE RETURN for an open account.");
				}
				else if (!book.CanReturn(value)) return new("Return only the unpaid portion of an open or queried advance.");
				if (!LoanService.CanTender(actor, currency, value)) return new("You cannot tender that much in accessible coin.");
				var available = actor.Body.ExternalItems.RecursiveGetItems<ICurrencyPile>(true).ToList();
				var selected = currency.FindCurrency(available, value);
				var tender = selected.Values.Sum(pile => pile.Sum(coin => coin.Key.Value * coin.Value));
				if (tender < value || selected.Keys.Any(x => SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent)))
					return new("You need ordinary currency for this payment.");
				var change = currency.FindCoinsForAmount(tender - value, out var exact);
				if (tender > value && !exact) return new("You cannot make exact change.");
				LoanService.ApplyCashTender(actor, currency, available, selected, change);
				VirtualCashLedger.Credit(shop, currency, value, actor, actor,
					restitution ? "AdvanceRestitution" : "AdvanceReturn", reference, now, referenceText: $"advance/{id}");
				book.Returned += value;
				if (order is not null && order.Due(book.Amount, book.Returned) == 0M) book.State = "Restored";
			}
			var action = collect ? "Collected" : restitution ? "Restitution" : "Returned";
			book.Journal.Add(new(_id, now.GetDateTimeString(), action, value.ToString(System.Globalization.CultureInfo.InvariantCulture),
				Act: DocumentaryRegistry.Capture(actor, now.GetDateTimeString(), action, shop)));
			book.Save(row);
			return new($"{action} {Money(shop, value)} on advance #{id}.", row.Revision);
		}

		return LoanService.GuardedTransaction(actor.Gameworld, Transfer, result =>
		{
			if (result.Revision == 0) return true;
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
			return db.Database.SqlQuery<long>($"SELECT Id FROM CommercialAdvances WHERE Id = {id} AND Revision = {result.Revision} FOR UPDATE")
				.ToList().Count == 1;
		}).Text;
	}
}
