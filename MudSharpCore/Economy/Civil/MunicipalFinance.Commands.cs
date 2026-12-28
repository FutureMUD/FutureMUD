#nullable enable
using System;
using System.Linq;
using System.Text;
using MudSharp.Character;
using MudSharp.Economy.Currency;
using MudSharp.Framework;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	internal const string FinanceHelp = @"Municipal finance
  MUNICIPAL FINANCE STATUS        View treasury balances and commitments
  MUNICIPAL FINANCE TAX           View the latest tax review
  MUNICIPAL FINANCE CLAIM         Collect your earned pay and civic receipts
  MUNICIPAL FINANCE BUDGET <source line>:<target line>:<base units>
  MUNICIPAL FINANCE RESERVE <source clan>:<target clan>:<base units>
  MUNICIPAL FINANCE LEVY <target clan>:<base units>
The treasury custodian may execute an exact, approved council warrant once.";

	internal static void FinanceCommand(ICharacter actor, Municipality office, StringStack args)
	{
		if (!office.Finance.Enabled)
		{
			actor.Send("Municipal finance has not been enabled here.");
			return;
		}
		var command = args.IsFinished ? "status" : args.PopSpeech().ToLowerInvariant();
		if (command == "help") { actor.Send(FinanceHelp); return; }
		var book = FinanceBook(actor.Gameworld, office);
		if (book is null || !book.Commissioned)
		{
			actor.Send("The municipal treasury has not yet been commissioned.");
			return;
		}

		switch (command)
		{
			case "status":
			{
				var currency = actor.Gameworld.Currencies.Get(office.CurrencyId);
				if (currency is null) { actor.Send("The municipal currency is unavailable."); return; }
				var sb = new StringBuilder("Municipal treasury accounts\n");
				foreach (var (name, id) in new[]
				         {
					         ("Lordship", office.Finance.LordshipAccountId),
					         ("Civic administration", office.Finance.CivicAccountId),
					         ("Court", office.Finance.CourtAccountId)
				         })
				{
					var account = actor.Gameworld.BankAccounts.Get(id);
					if (account is null) continue;
					var balance = currency.Describe(account.CurrentBalance, CurrencyDescriptionPatternType.Short);
					var held = currency.Describe(FinanceHeld(office, book, id), CurrencyDescriptionPatternType.Short);
					var floor = currency.Describe(ProtectedBalance(office, id), CurrencyDescriptionPatternType.Short);
					sb.AppendLine($"{name}  {balance} held {held}, protected {floor}");
				}
				foreach (var category in office.Finance.OrderCaps.Keys.OrderBy(x => x))
				{
					var spent = book.Reservations.Values.Where(x => x.Category == category && x.Period == book.PeriodStart && x.State != "Cancelled").Sum(x => x.Amount);
					sb.AppendLine($"{category}  {currency.Describe(spent, CurrencyDescriptionPatternType.Short)} of {currency.Describe(OrderCap(office, book, category), CurrencyDescriptionPatternType.Short)} allocated");
				}
				sb.AppendLine("Pending orders  " + book.Reservations.Values.Count(x => x.State == "Pending"));
				sb.AppendLine("Uncollected receipts  " + book.Payables.Values.Count(x => !x.Collected));
				foreach (var warrant in book.Warrants.Values.OrderByDescending(x => x.MotionId).Take(8))
					sb.AppendLine($"Warrant #{warrant.MotionId}  {warrant.Kind} {warrant.Reference}");
				actor.Send(sb.ToString());
				return;
			}
			case "tax":
			{
				var currency = actor.Gameworld.Currencies.Get(office.CurrencyId);
				if (currency is null) { actor.Send("The municipal currency is unavailable."); return; }
				string Money(decimal amount) => currency.Describe(amount, CurrencyDescriptionPatternType.Short);
				var ceiling = decimal.Floor(office.Finance.VirtualTaxableTurnover * office.Finance.VirtualTaxRate);
				actor.Send($"Current period {book.PeriodStart}\nMeasured tax  {Money(book.PeriodMeasuredTax)}\n" +
				           $"Real tax transferred  {Money(book.PeriodRealTax)}\n" +
				           $"Offstage tax transferred  {Money(book.PeriodVirtualTax)} of {Money(ceiling)} maximum\n" +
				           $"Approved levies  {Money(book.PeriodLevy)}\n" +
				           $"Reserve transfers  {Money(book.PeriodReserveTransfers)}\n" +
				           $"Held tax awaiting allocation  {Money(book.UnallocatedRealTax)}");
				return;
			}
			case "claim":
				if (actor.Location?.Id != office.DeskId)
				{
					actor.Send("Collect municipal pay at the public pay desk.");
					return;
				}
				if (AtPost(actor.Gameworld, office, office.CashierKey)?.Location != actor.Location)
				{
					actor.Send("The cashier and relief clerk are away. Your receipts remain on the register.");
					return;
				}
				ClaimMunicipalPay(actor, office, out var claimMessage);
				actor.Send(claimMessage);
				return;
			case "budget":
			case "reserve":
			case "levy":
				if (actor.Location?.Id != office.DeskId)
				{
					actor.Send("Execute treasury warrants at the public pay desk.");
					return;
				}
				if (args.IsFinished) { actor.Send(FinanceHelp); return; }
				string warrantMessage;
				if (command == "budget") ExecuteBudgetWarrant(actor, office, args.SafeRemainingArgument, out warrantMessage);
				else ExecuteFinanceWarrant(actor, office, command, args.SafeRemainingArgument, out warrantMessage);
				actor.Send(warrantMessage);
				return;
			default:
				actor.Send(FinanceHelp);
				return;
		}
	}
}
