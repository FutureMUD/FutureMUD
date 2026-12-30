#nullable enable

using MudSharp.Economy.Employment;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Returns;

internal sealed partial class RevenueDesk
{
	private (bool Save, string Message) Merchant(EconomicZone zone, IShop shop, FilingPolicy policy, ReturnBook book,
		string verb, StringStack args)
	{
		var signatory = Staff || Authorised(shop, policy, _id, true);
		var clerk = Staff || Authorised(shop, policy, _id, false);
		if (verb == "disclose" && signatory)
		{
			var answer = args.PopSpeech().ToLowerInvariant();
			if (answer is not ("yes" or "no")) return (false, "Permit an inspection? Choose YES or NO.");
			book.Disclosed = answer == "yes";
			book.Journal.Add(Note(zone, book.Disclosed ? "Inspection authorised" : "Permission withdrawn"));
			return (true, "Updated voluntary access to the books for this return.");
		}
		var withinFiling = Now(zone) < new MudDateTime(book.FileBy, actor.Gameworld);
		if ((!withinFiling || book.Decided || book.PendingDecision) && !book.Queried)
			return (false, "Ask the revenue office to query the return before submitting a further correction.");

		if (verb == "prepare" && clerk)
		{
			var draft = book.Draft ?? book.Latest?.Schedule.Copy() ?? new TaxSchedule();
			draft.Prepared = Note(zone, "Prepared", hidden: true);
			draft.Signed = null;
			book.Draft = draft;
			book.Journal.Add(draft.Prepared);
			return (true, "Schedule prepared. Check the figures and arrange a signature.");
		}
		if (book.Draft is not { Prepared: not null } schedule)
			return (false, "A bookkeeper must prepare the return at the shop first.");
		if (verb == "sign" && signatory)
		{
			if (schedule.Signed?.Actor == _id) return (false, "You already signed this version.");
			schedule.Signed = Note(zone, "Signed", hidden: true);
			schedule.Contract = shop.ActiveEmploymentContracts().FirstOrDefault(x => x.Employee.Id == _id)?.Id;
			book.Journal.Add(schedule.Signed);
			return (true, $"Signed. Lodge the return at {FilingRoom(zone.RevenueOffice!)}.");
		}
		if (verb == "file")
		{
			if (!signatory) return (false, "Only an authorised signatory may lodge this declaration.");
			if (schedule.Signed is not { } signature)
				return (false, "The current draft requires a signature.");
			if (!(Staff && signature.Actor == _id) &&
			    (!Authorised(shop, policy, signature.Actor, true) ||
			     !shop.ActiveEmploymentContracts().Any(x => x.Id == schedule.Contract && x.Employee.Id == signature.Actor)))
				return (false, "The signer no longer has authority. Obtain a new signature.");
			var pending = book.Decided || book.Queried || !withinFiling;
			var note = Note(zone, pending ? "Correction lodged" : "Filed");
			book.Lodge(note, pending);
			return (true, pending ? "Correction lodged for review. The existing assessment remains payable." :
				$"Declaration filed. Total assessment {Money(shop, book.Assessment)}. Use SHOP PAYTAX ALL at the shop to settle outstanding taxes.");
		}
		if (!clerk) return (false, "This action requires authority to prepare the books.");
		return Edit(zone, shop, book, schedule, verb, args);
	}

	private (bool, string) Edit(EconomicZone zone, IShop shop, ReturnBook book, TaxSchedule schedule, string verb,
		StringStack args)
	{
		TaxNote entry;
		if (verb == "allowance")
		{
			if (schedule.Allowances.Count >= 50 || !Price(shop, args.PopSpeech(), out var amount) ||
			    !Valid(args.SafeRemainingArgument) || amount > schedule.Totals(book.Books).Due)
				return (false, "Claim a positive reduction within the remaining duty and give a reason (up to 50 claims).");
			schedule.Allowances.Add(new Allowance(amount, args.SafeRemainingArgument));
			entry = Note(zone, "Claimed allowance", $"{amount} · {args.SafeRemainingArgument}", true);
		}
		else if (verb == "remove")
		{
			if (!int.TryParse(args.PopSpeech(), out var index) || index < 1 || index > schedule.Allowances.Count)
				return (false, "Specify an allowance number.");
			var old = schedule.Allowances[index - 1];
			schedule.Allowances.RemoveAt(index - 1);
			entry = Note(zone, "Withdrew allowance", $"{old.Tax} · {old.Reason}", true);
		}
		else
		{
			if (verb is not ("restore" or "omit" or "classify" or "copy"))
				return (false, "Check your authority or see SHOP RETURN HELP.");
			if (!long.TryParse(args.PopSpeech(), out var sale) ||
			    book.Books.FirstOrDefault(x => x.Sale == sale) is not { Refund: false } source)
				return (false, "Choose a sale from SHOP RETURN BOOKS.");
			if (verb == "restore")
			{
				schedule.Omitted.Remove(sale);
				schedule.Exempt.Remove(sale);
				schedule.Copies.Remove(sale);
				schedule.Traces.Remove(sale);
				entry = Note(zone, "Restored", "", true, sale);
			}
			else
			{
				if (CommercialChecks.Skill(actor, book.Skill) <= 0)
					return (false, "Reworking a schedule requires training in the office's accounting skill.");
				if (schedule.Omitted.Contains(sale))
					return (false, "Restore this sale before making another change.");
				switch (verb)
				{
					case "omit":
						schedule.Omitted.Add(sale);
						schedule.Exempt.Remove(sale);
						schedule.Copies.Remove(sale);
						entry = Note(zone, "Omitted", "", true, sale);
						break;
					case "classify":
						if (!args.PopSpeech().EqualTo("exempt") || source.Tax <= 0M || schedule.Exempt.Contains(sale))
							return (false, "Choose a taxed sale and specify EXEMPT.");
						schedule.Exempt.Add(sale);
						entry = Note(zone, "Claimed exemption", "", true, sale);
						break;
					default:
						if (!Price(shop, args.PopSpeech(), out var total) || !Valid(args.SafeRemainingArgument))
							return (false, "Give the total on the supporting copy and a description.");
						schedule.Copies[sale] = new(sale, args.SafeRemainingArgument, total);
						entry = Note(zone, "Reworked copy", $"{total} · {args.SafeRemainingArgument}", true, sale);
						break;
				}

				if (!book.Concealment.TryGetValue(sale, out var strength))
				{
					strength = CommercialChecks.Strength(actor, book.Skill, true);
					book.Concealment[sale] = strength;
				}
				schedule.Traces[sale] = strength;
			}
		}

		schedule.Prepared = entry;
		schedule.Signed = null;
		book.Journal.Add(entry);
		return (true, "Draft updated. The current version needs a signature.");
	}
}
