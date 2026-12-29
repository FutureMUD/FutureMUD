#nullable enable
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Shops;
using MudSharp.Framework.Units;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	private sealed record Purchase(WageShoppingChoice Choice, Shop Shop, WageQuote Quote, Buyer Customer);

	// An account belongs to one group in its zone. Keep former members in this
	// calculation so retirement cannot reset a shared interval. The account and
	// its line dates already commit with the debit, stock movement and receipt.
	private static Dictionary<long, int> LastPurchases(IFuturemud world, WageGroup group, MudDateTime now)
	{
		var ages = new Dictionary<long, int>();
		foreach (var person in group.Sources.Select(x => x.CharacterId).Distinct())
		{
			foreach (var (line, date) in Account(world, group.ZoneId, person).LastByLine)
			{
				var age = now.Date.SignedDaysDifference(Date(world, date).Date);
				ages[line] = Math.Min(ages.GetValueOrDefault(line, int.MaxValue), age);
			}
		}

		return ages;
	}

	// OrderBy is stable. Never-bought goods come first and same-day ties
	// keep the builder's order, even when stock or prices change.
	internal static IEnumerable<WageShoppingChoice> OrderedChoices(IReadOnlyList<WageShoppingChoice> choices,
		IReadOnlyDictionary<long, int> ages) =>
		choices.OrderByDescending(x => ages.GetValueOrDefault(x.MerchandiseId, int.MaxValue));

	private static Purchase? FindPurchase(IFuturemud world, WageGroup group, WageShopper shopper,
		MudDateTime now, long last, HashSet<long> busy, List<WageOffer>? offers)
	{
		var ages = shopper.Choices.Count > 0 ? LastPurchases(world, group, now) : [];
		foreach (var choice in OrderedChoices(shopper.EffectiveChoices, ages))
		{
			var id = choice.MerchandiseId;
			void Record(string result, long? stock = null, decimal? price = null) =>
				offers?.Add(new WageOffer(choice.ShopId, id, stock, choice.Reserve, choice.Limit, price, result));

			if (group.SuspendedLines.Contains(id))
			{
				Record("Purchases suspended.");
				continue;
			}

			if (ages.GetValueOrDefault(id, int.MaxValue) < choice.GroupDays)
			{
				Record("Group interval has not elapsed.");
				continue;
			}

			if (!shopper.LocalLine(choice) || world.Shops.Get(choice.ShopId) is not Shop shop)
			{
				Record("Check the shop, market and sale unit.");
				continue;
			}

			var quote = shop.InspectHouseholdQuote(shopper.RetailLine(choice), choice.Limit, out var reason,
				out var units, out var price);
			if (quote == null)
			{
				Record(reason, units, price);
				continue;
			}

			var customer = Choose(world, group, now, shopper, choice, shop, quote, last, busy, out var declined);
			if (customer == null)
			{
				Record(declined, units, price);
				continue;
			}

			Record("Selected", units, price);
			return new Purchase(choice, shop, quote, customer);
		}

		return null;
	}

	internal static string PreviewLine(WageShopper shopper, IFuturemud world, ICharacter? actor = null)
	{
		if (shopper.Line is not { } line || world.Shops.Get(line.ShopId) is not Shop shop) return "No retail line.";
		var group = shopper.WageGroupId > 0 ? Group(world, shopper.WageGroupId) : null;
		if (shopper.WageGroupId > 0 && (group == null || !ValidPair(world, group, shopper)))
			return "Check the approved shop, market and schedule.";

		if (group == null || actor == null || shopper.Choices.Count == 0 && shopper.DraftChoices == null &&
		    !group.SuspendedLines.Contains(line.MerchandiseId))
		{
			var quote = shop.HouseholdQuote(line, shopper.Limit, out var reason);
			return quote == null ? reason :
				$"{quote.Line.Name} at {shop.Name} for {shop.Currency.Describe(quote.Price, CurrencyDescriptionPatternType.ShortDecimal)} including tax, leaving at least {line.Reserve}.";
		}

		var zone = Zone(world, group);
		var now = zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		var ages = LastPurchases(world, group, now);
		var sb = new StringBuilder();
		void Show(string label, IReadOnlyList<WageShoppingChoice> choices)
		{
			sb.AppendLine(label.ColourName());
			for (var i = 0; i < choices.Count; i++)
			{
				var choice = choices[i];
				var id = choice.MerchandiseId;
				sb.Append($"  {(i + 1).ToStringN0(actor)}. Shop #{choice.ShopId.ToStringN0(actor)}, #{id.ToStringN0(actor)} ");
				if (!shopper.LocalLine(choice) || world.Shops.Get(choice.ShopId) is not Shop counter)
				{
					sb.AppendLine("Check the shop, market and unit.".ColourError());
					continue;
				}

				counter.InspectHouseholdQuote(shopper.RetailLine(choice), choice.Limit, out var reason, out var stock,
					out var amount);
				var name = counter.Merchandises.First(x => x.Id == id).Name;
				var price = amount.HasValue ? Money(zone, amount.Value) : "unavailable";
				var quantity = choice.Weight is { } mass ? world.UnitManager.DescribeExact(mass, UnitType.Mass, actor) : "one item";
				var wait = choice.GroupDays - ages.GetValueOrDefault(id, int.MaxValue);
				var next = group.SuspendedLines.Contains(id) ? "suspended".ColourError()
					: wait > 0 ? (now + MudTimeSpan.FromDays(wait)).Date.Display(CalendarDisplayMode.Short).ColourValue() : "today";
				sb.AppendLine($"{name.ColourName()} at {counter.Name.ColourName()}, {quantity}, quote {price}, cap {Money(zone, choice.Limit)}, " +
				              $"stock {stock.ToStringN0(actor)}, leave {choice.Reserve.ToStringN0(actor)}. Personal gap {choice.PersonalDays.ToStringN0(actor)}, " +
				              $"group gap {choice.GroupDays.ToStringN0(actor)} game days, group eligible {next}. {reason}".TrimEnd());
			}
		}

		Show("Current", shopper.EffectiveChoices);
		if (shopper.DraftChoices is { } draft) Show("Draft", draft.Count == 0 ? [shopper.Original] : draft);
		return sb.ToString().TrimEnd();
	}
}
