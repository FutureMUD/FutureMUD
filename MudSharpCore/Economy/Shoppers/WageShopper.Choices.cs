#nullable enable
using MudSharp.Economy.Lending;
using MudSharp.Economy.Wages;

namespace MudSharp.Economy.Shoppers;

internal sealed partial class WageShopper
{
	public IReadOnlyList<WageShoppingChoice> Choices { get; private set; } = Array.Empty<WageShoppingChoice>();
	internal IReadOnlyList<WageShoppingChoice>? DraftChoices { get; private set; }
	internal IReadOnlyList<WageShoppingChoice> EffectiveChoices => Choices.Count == 0 ? [Original] : Choices;
	internal decimal DraftLimit => DraftChoices == null ? VisitLimit : DraftChoices.Count == 0 ? Limit : DraftChoices.Max(x => x.Limit);
	internal decimal VisitLimit => Choices.Count == 0 ? Limit : Choices.Max(x => x.Limit);

	internal WageShoppingChoice Original =>
		new(Line!.ShopId, Line.MerchandiseId, Line.Reserve, Limit, Gap, 0, Line.Weight);

	internal PopulationShopperLine RetailLine(WageShoppingChoice choice) =>
		new(choice.ShopId, choice.MerchandiseId, choice.Reserve, Line!.Essential, choice.Weight);

	internal static XElement WriteChoices(string name, IReadOnlyList<WageShoppingChoice> choices) =>
		new(name, choices.Select(x => new XElement("Choice",
			new XAttribute("shop", x.ShopId), new XAttribute("merchandise", x.MerchandiseId),
			new XAttribute("reserve", x.Reserve), new XAttribute("limit", x.Limit),
			new XAttribute("personalDays", x.PersonalDays), new XAttribute("groupDays", x.GroupDays),
			x.Weight is { } weight ? new XAttribute("weight", weight) : null)));

	private static IReadOnlyList<WageShoppingChoice>? ReadChoices(XElement root, string name)
	{
		if (root.Element(name) is not { } element) return null;
		if (root.Elements(name).Skip(1).Any() || element.Elements().Any(x => x.Name != "Choice") ||
		    element.Elements().Skip(4).Any() || name == "Choices" && !element.HasElements)
			throw new FormatException("Invalid wage choices.");
		return Array.AsReadOnly(element.Elements().Select(x => new WageShoppingChoice(
			(long)x.Attribute("shop")!, (long)x.Attribute("merchandise")!, (int)x.Attribute("reserve")!,
			(decimal)x.Attribute("limit")!, (int)x.Attribute("personalDays")!, (int)x.Attribute("groupDays")!,
			(double?)x.Attribute("weight"))).ToArray());
	}

	internal string? ChoiceIssue(IReadOnlyList<WageShoppingChoice> choices, bool checkMarket = true)
	{
		if (choices.Count == 0) return null;
		if (Line is null || choices.Count > 4 ||
		    choices.DistinctBy(x => x.MerchandiseId).Count() != choices.Count ||
		    !choices.Any(x => RetailLine(x) == Line))
			return "Keep the original unit and reserve, with up to three different alternatives.";
		var unit = WageService.Unit(EconomicZone.Currency);
		foreach (var choice in choices)
		{
			if (choice.ShopId <= 0 || choice.MerchandiseId <= 0 || choice.Reserve < 0 ||
			    choice.Weight is { } weight && (!double.IsFinite(weight) || weight <= 0) ||
			    choice.Limit > decimal.MaxValue / 10000M || choice.Limit <= 0 || choice.Limit % unit != 0 ||
			    choice.PersonalDays is < 0 or > 10000 || choice.GroupDays is < 0 or > 10000)
				return "Check each reserve, price in payable denominations and interval of 0 to 10,000 game days.";
			if (checkMarket && !LocalLine(choice))
				return $"Check the shop, market, currency, unit and availability of merchandise #{choice.MerchandiseId}.";
		}
		return null;
	}

	internal bool LocalLine(WageShoppingChoice choice)
	{
		if (Gameworld.Shops.Get(choice.ShopId) is not { } shop ||
		    shop.EconomicZone != EconomicZone || shop.Currency != EconomicZone.Currency ||
		    Gameworld.MarketPopulations.Get(Population)?.Market is not { } market ||
		    market.EconomicZone != EconomicZone || market != shop.MarketForPricingPurposes ||
		    shop.Merchandises.FirstOrDefault(x => x.Id == choice.MerchandiseId) is not { WillSell: true } merch ||
		    merch.Shop != shop)
			return false;
		return choice.Weight is { } weight
			? double.IsFinite(weight) && weight > 0 && merch.MerchandiseType == MerchandiseType.Commodity &&
			  merch.CommodityPricingWeight == weight
			: merch.MerchandiseType == MerchandiseType.Item;
	}

	private void ReplaceDraft(IReadOnlyList<WageShoppingChoice>? next)
	{
		var previous = DraftChoices;
		if (LoanService.GuardingSettlement)
			LoanService.OnRollback(() => { DraftChoices = previous; Changed = true; });
		DraftChoices = next;
		Changed = true;
	}

	internal void ApplyRevision(WageChoiceRevision revision)
	{
		if (!LoanService.GuardingSettlement || revision.ShopperId != Id ||
		    !Choices.SequenceEqual(revision.Before) || DraftChoices is null || !DraftChoices.SequenceEqual(revision.After))
			throw new InvalidOperationException("The reviewed wage choices have changed.");
		var prior = Choices;
		LoanService.OnRollback(() => { Choices = prior; Changed = true; });
		Choices = DraftChoices;
		ReplaceDraft(null);
	}

	private bool EditChoices(ICharacter actor, StringStack command)
	{
		bool Error(string text) { actor.OutputHandler.Send(text.ColourError()); return false; }
		if (Line is null || Group is not { } group)
			return Error("Select a wage group and an original line or population partner first.");
		if (group.ShoppingReview is not null)
			return Error("A review is pending. Cancel it before changing this draft.");
		var live = !WageService.Editable(group);
		var list = (live ? DraftChoices ?? Choices : Choices).ToList();
		if (list.Count == 0) list.Add(Original);
		bool Index(out int i) => int.TryParse(command.PopSpeech(), out i) && i >= 1 && i <= list.Count;
		var action = command.PopForSwitch();
		switch (action)
		{
			case "discard" when live && command.IsFinished:
				ReplaceDraft(null);
				actor.OutputHandler.Send("The approved wage choices are unchanged.");
				return true;
			case "reset" when command.IsFinished:
				list.Clear();
				break;
			case "move":
				if (!Index(out var from) || !Index(out var to) || !command.IsFinished)
					return Error("Specify the original and destination positions.");
				var moved = list[from - 1];
				list.RemoveAt(from - 1);
				list.Insert(to - 1, moved);
				break;
			case "remove":
				if (!Index(out var remove) || !command.IsFinished || list[remove - 1].MerchandiseId == Line.MerchandiseId)
					return Error("Specify the position of an alternative. Use choice reset to return to one original line.");
				list.RemoveAt(remove - 1);
				break;
			case "add":
			case "set":
				var index = list.Count;
				WageShoppingChoice target;
				if (action == "set")
				{
					if (!Index(out var position)) return Error("Specify the position of the choice to edit.");
					index = position - 1;
					target = list[index];
				}
				else
				{
					if (list.Count >= 4 || !long.TryParse(command.PopSpeech(), out var shop) ||
					    !long.TryParse(command.PopSpeech(), out var id) ||
					    Gameworld.Shops.Get(shop)?.Merchandises.FirstOrDefault(x => x.Id == id) is not { } merch)
						return Error("Choose a shop and merchandise ID. A visit permits up to four choices.");
					target = new WageShoppingChoice(shop, id, 0, 0, 0, 0,
						merch.MerchandiseType == MerchandiseType.Commodity ? merch.CommodityPricingWeight : null);
				}
				if (!int.TryParse(command.PopSpeech(), out var floor) ||
				    !int.TryParse(command.PopSpeech(), out var personal) ||
				    !int.TryParse(command.PopSpeech(), out var shared) ||
				    !EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var cap))
					return Error("Specify the reserve, personal days, group days and tax-inclusive price limit.");
				target = target with { Reserve = floor, Limit = cap, PersonalDays = personal, GroupDays = shared };
				if (index == list.Count) list.Add(target);
				else list[index] = target;
				break;
			default:
				return Error("Use choice add, set, remove, move, reset or discard.");
		}
		if (ChoiceIssue(list) is { } issue) return Error(issue);
		if (live) ReplaceDraft(list.AsReadOnly());
		else
		{
			Choices = list.AsReadOnly();
			ReplaceDraft(null);
		}
		Changed = true;
		actor.OutputHandler.Send(live
			? "Updated the draft only. Review and approve it with wagegroup."
			: "Updated the choices for the next wage group approval.");
		actor.OutputHandler.Send(WageService.PreviewLine(this, Gameworld, actor));
		return true;
	}
}
