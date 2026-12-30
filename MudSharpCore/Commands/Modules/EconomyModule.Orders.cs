using MudSharp.Commands.Trees;
using MudSharp.Economy;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Units;

#nullable enable

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string OrdersHelp = @"Find local supply work. ORDERS CLAIM uses your own goods. Where available, COMMISSION ACCEPT uses the buyer's money. Deliver intact lots to the named counter. A released or expired order returns to staff. You keep goods you bought.

	#3orders#0 - list local requirements
	#3orders commissions|agreements#0 - browse commercial offers
	#3orders show <id>#0 - inspect terms and suggested source
	#3orders claim <id>#0 - reserve the work until the delivery deadline
	#3orders release <id>#0 - surrender your claim
	#3orders deliver <id> <held items>#0 - exchange goods for cash";

	[PlayerCommand("Orders", "orders")]
	[DelayBlock("general", "You must first stop {0} before handling orders.")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[NoCombatCommand]
	[NoHideCommand]
	[HelpInfo("orders", OrdersHelp, AutoHelp.HelpArg)]
	protected static void Orders(ICharacter actor, string command)
	{
		var input = new StringStack(command.RemoveFirstWord());
		var action = input.IsFinished ? string.Empty : input.Pop().ToLowerInvariant();
		if (action is "commissions" or "agreements")
		{
			CommercialCommand(actor, new StringStack("open"), action == "agreements");
			return;
		}
		var key = input.IsFinished ? string.Empty : input.PopSpeech();
		var orders = actor.Gameworld.Shops.OfType<IPermanentShop>()
			.Where(x => x.ShopfrontRooms.Any(room => room.Zone == actor.Location.Zone))
			.SelectMany(x => x.TaskBoard.ActiveTasks.OfType<EmploymentActiveTask>())
			.Where(PublicSupply.Held)
			.Where(x => CommercialBoard.Visible(actor, x))
			.Where(x => x.Id.ToString("N")[..8].EqualTo(key) || action == "")
			.ToList();
		if (action is "" or "show")
		{
			if (action == "show" && orders.Count != 1)
			{
				actor.OutputHandler.Send("Specify one local order using the reference shown by " + "orders".ColourCommand() + ".");
				return;
			}

			var rows = new List<string>();
			foreach (var task in orders)
			{
				var shop = (IPermanentShop)task.Employer;
				var offer = task.Provenance.PublicSupply!;
				if (!shop.IsTrading || shop.Currency.Id != offer.CurrencyId || PublicSupply.Line(task) is not { } line ||
				    offer.CommissionId == null && (!EmploymentApprovalPolicy.CanExecute(task, out _) || !PublicSupply.Needed(task) ||
				    !EmploymentFinanceService.CanFundSupply(shop, task.Id, offer.Payment))) continue;

				var buy = (PurchaseActionStep)task.ActionPlan.Steps[2];
				var amount = buy.CommodityWeight is { } weight
					? actor.Gameworld.UnitManager.DescribeExact(weight, UnitType.Mass, actor)
					: $"{buy.Quantity:N0} x";
				var until = PublicSupply.DescribeDeadline(shop, offer, actor);
				var reference = task.Id.ToString("N")[..8].ColourCommand();
				if (offer.CommissionId is { } number)
				{
					rows.Add($"{reference}  {shop.Name.ColourName()} · {amount} {line.Name} · due {until}. " +
					         $"Check {($"commission show {number}").ColourCommand()} for your locked terms.");
				}
				else if (offer.AccountLimit > 0M && CommercialBoard.Enabled(actor.Gameworld))
				{
					try { rows.Add(CommercialBoard.For(actor.Gameworld).DescribeOrder(actor, task, $"{amount} {line.Name}")); }
					catch (CommercialRefusal error) { rows.Add($"{reference}  {error.Message.ColourError()}"); }
				}
				else
				{
					var price = shop.Currency.Describe(offer.Payment, CurrencyDescriptionPatternType.ShortDecimal);
					var status = offer.ClaimantId is null ? "Open" : "Yours";
					if (task.Provenance.PurchaseFreshness is { } rule)
						status += $" · {PerishableStock.Describe(rule, actor)}";
					rows.Add($"{reference}  {shop.Name.ColourName()} pays {price.ColourValue()} for {amount} {line.Name}. {status} until {until}.");
				}
				if (action == "show")
				{
					rows.Add($"Suggested source {line.Shop.Name.ColourName()}. Deliver intact goods to the buyer's counter.");
				}
			}

			actor.OutputHandler.Send(rows.Count == 0 ? "No matching supply orders are available here." : string.Join("\n", rows));
			return;
		}

		if (action is not ("claim" or "release" or "deliver") || key.Length == 0)
		{
			actor.OutputHandler.Send(OrdersHelp.SubstituteANSIColour());
			return;
		}

		if (orders.Count != 1)
		{
			actor.OutputHandler.Send("There is no unique local order with that reference.");
			return;
		}

		if (action == "deliver" && orders[0].Provenance.PublicSupply?.CommissionId is { } commission)
		{
			CommercialCommand(actor, new StringStack($"deliver {commission} {input.RemainingArgument}"), false);
			return;
		}

		var item = action == "deliver" && !input.IsFinished ? actor.TargetHeldItem(input.PopSpeech()) : null;
		actor.OutputHandler.Send(PublicSupply.Act(actor, orders[0], action, item));
	}
}
