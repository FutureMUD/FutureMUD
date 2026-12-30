#nullable enable
using System.Globalization;
using System.Xml.Linq;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shops;
using MudSharp.Framework.Units;

namespace MudSharp.Economy.Shoppers;

internal sealed record PopulationShopperLine(long ShopId, long MerchandiseId, int Reserve, bool Essential, double? Weight = null);

internal static class PopulationShoppingPolicy
{
	// Stress is the remaining shortfall as a fraction of expected expenditure.
	public static decimal DiscretionaryCapacity(int availableUnits, decimal stress) =>
		Math.Max(0, availableUnits) * (1M - Math.Clamp(stress, 0M, 1M));

	public static int DiscretionaryUnits(int availableUnits, decimal stress, decimal roll)
	{
		var capacity = DiscretionaryCapacity(availableUnits, stress);
		var whole = (int)decimal.Floor(capacity);
		return whole + (roll < capacity - whole ? 1 : 0);
	}

	public static bool CanTakeUnit(long displayed, int reserve) => reserve >= 0 && displayed > reserve;
}

internal sealed class PopulationShopper : ShopperBase
{
	private long _populationId;
	private decimal _budget;
	private int _unitCap = 1;
	private bool _valid = true;
	private bool _paused;
	private bool _once;
	private readonly List<PopulationShopperLine> _lines = [];

	public static void RegisterLoaders() => RegisterLoader(
		"population", (game, row) => new PopulationShopper(row, game),
		(game, name, zone) => new PopulationShopper(game, name, zone),
		new PopulationShopper().HelpText,
		"An opt-in shopper for a market population with protected stock and stress-sensitive demand");

	private PopulationShopper() { }

	private PopulationShopper(Models.Shopper row, IFuturemud game) : base(row, game) { }

	private PopulationShopper(IFuturemud game, string name, IEconomicZone zone) : base(game, name, zone)
	{
		DoDatabaseInsert("population");
	}

	private PopulationShopper(PopulationShopper source, string name) : base(source, name)
	{
		FinishClone(source);
	}

	internal bool CanPair => _valid && !_paused && !_once && _unitCap == 1 && _lines.Count == 1 && _budget > 0M;
	internal long PopulationId => _populationId;
	internal decimal Budget => _budget;
	internal PopulationShopperLine? SingleLine => _lines.Count == 1 ? _lines[0] : null;
	public override string ShopperType => "population";
	public override IShopper Clone(string name) => new PopulationShopper(this, name);

	protected override XElement SaveDefinition() => new("Shopper",
		new XAttribute("valid", _valid),
		new XAttribute("paused", _paused),
		new XAttribute("once", _once),
		new XElement("Population", _populationId),
		new XElement("Budget", _budget.ToString(CultureInfo.InvariantCulture)),
		new XElement("Units", _unitCap),
		new XElement("Lines", _lines.Select(x => new XElement("Line",
			new XAttribute("shop", x.ShopId), new XAttribute("merchandise", x.MerchandiseId),
			new XAttribute("reserve", x.Reserve), new XAttribute("essential", x.Essential),
			x.Weight.HasValue ? new XAttribute("weight", x.Weight.Value) : null))));

	protected override void LoadFromDefinition(XElement root)
	{
		_lines.Clear();
		_paused = (string?)root.Attribute("paused") == "true";
		_once = (string?)root.Attribute("once") == "true";
		_valid = (string?)root.Attribute("valid") == "true" &&
			(string?)root.Attribute("paused") is "true" or "false" &&
			(string?)root.Attribute("once") is "true" or "false" &&
			long.TryParse((string?)root.Element("Population"), out _populationId) && _populationId >= 0 &&
			decimal.TryParse((string?)root.Element("Budget"), NumberStyles.Number, CultureInfo.InvariantCulture, out _budget) && _budget >= 0M &&
			int.TryParse((string?)root.Element("Units"), out _unitCap) && _unitCap is >= 1 and <= 100 &&
			root.Element("Lines") is not null;
		if (!_valid) return;
		foreach (var line in root.Element("Lines")!.Elements("Line"))
		{
			var weightText = (string?)line.Attribute("weight");
			var weight = 0.0;
			if (!long.TryParse((string?)line.Attribute("shop"), out var shop) || shop <= 0 ||
			    !long.TryParse((string?)line.Attribute("merchandise"), out var merch) || merch <= 0 ||
			    !int.TryParse((string?)line.Attribute("reserve"), out var reserve) || reserve < 0 ||
			    !bool.TryParse((string?)line.Attribute("essential"), out var essential) ||
			    weightText is not null && (!double.TryParse(weightText, NumberStyles.Float, CultureInfo.InvariantCulture, out weight) ||
			                               !double.IsFinite(weight) || weight <= 0.0) ||
			    _lines.Any(x => x.ShopId == shop && x.MerchandiseId == merch))
			{
				_valid = false;
				_lines.Clear();
				return;
			}
			_lines.Add(new(shop, merch, reserve, essential, weightText is null ? null : weight));
		}
	}

	protected override string SubtypeHelpText => @"	#3population <id>#0 - select a population in this economic zone
	#3budget <amount>#0 - maximum spending per visit
	#3units <1-100>#0 - maximum units per visit
	#3line <shop id> <merchandise id> essential|discretionary <reserve>#0 - keep this many items or whole priced portions on sale
	#3remove <shop id> <merchandise id>#0 - remove an allowed line
	#3preview#0 - show the maximum possible visit without buying
	#3once#0 - make the next scheduled visit the last until resumed
	#3pause#0 - suspend purchases
	#3resume#0 - resume recurring purchases
	#3reset#0 - clear the configuration";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (!command.PeekSpeech().EqualTo("preview") &&
		    Gameworld.Shoppers?.OfType<IWageShopper>().Any(x => x.PopulationShopperId == Id &&
			    (x.IsPaired || Wages.WageService.Group(Gameworld, x.WageGroupId) is { } group &&
				    !Wages.WageService.Editable(group))) == true)
		{
			actor.OutputHandler.Send("Unpair this schedule through its wage group before editing it.");
			return false;
		}
		switch (command.PopForSwitch())
		{
			case "population":
				var population = Gameworld.MarketPopulations.GetByIdOrName(command.SafeRemainingArgument);
				if (population is null || population.Market?.EconomicZone != EconomicZone)
				{
					actor.OutputHandler.Send("Select a population in this economic zone.");
					return false;
				}
				_populationId = population.Id;
				break;
			case "budget":
				if (!EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var budget) || budget < 0M)
				{
					actor.OutputHandler.Send("Enter a nonnegative amount in the zone currency.");
					return false;
				}
				_budget = budget;
				break;
			case "units":
				if (!int.TryParse(command.SafeRemainingArgument, out var units) || units is < 1 or > 100)
				{
					actor.OutputHandler.Send("Enter a unit cap from 1 to 100.");
					return false;
				}
				_unitCap = units;
				break;
			case "line":
			{
				if (!long.TryParse(command.PopSpeech(), out var shopId) ||
				    !long.TryParse(command.PopSpeech(), out var merchId))
				{
					actor.OutputHandler.Send("Specify a shop ID and merchandise ID.");
					return false;
				}
				var kind = command.PopSpeech().ToLowerInvariant();
				if (kind is not ("essential" or "discretionary") ||
				    !int.TryParse(command.SafeRemainingArgument, out var reserve) || reserve < 0)
				{
					actor.OutputHandler.Send("Specify essential or discretionary and a nonnegative reserve.");
					return false;
				}
				var shop = Gameworld.Shops.Get(shopId);
				var merch = shop?.Merchandises.FirstOrDefault(x => x.Id == merchId);
				if (shop?.EconomicZone != EconomicZone || merch is not { WillSell: true } ||
				    merch.MerchandiseType is not (MerchandiseType.Item or MerchandiseType.Commodity) ||
				    merch.MerchandiseType == MerchandiseType.Commodity &&
				    (!double.IsFinite(merch.CommodityPricingWeight) || merch.CommodityPricingWeight <= 0.0))
				{
					actor.OutputHandler.Send("Choose a sellable item or a commodity with a valid pricing weight in this economic zone.");
					return false;
				}
				_lines.RemoveAll(x => x.ShopId == shopId && x.MerchandiseId == merchId);
				_lines.Add(new(shopId, merchId, reserve, kind == "essential",
					merch.MerchandiseType == MerchandiseType.Commodity ? merch.CommodityPricingWeight : null));
				break;
			}
			case "remove":
			{
				if (!long.TryParse(command.PopSpeech(), out var shopId) ||
				    !long.TryParse(command.SafeRemainingArgument, out var merchId) ||
				    _lines.RemoveAll(x => x.ShopId == shopId && x.MerchandiseId == merchId) == 0)
				{
					actor.OutputHandler.Send("Specify an existing shop ID and merchandise ID.");
					return false;
				}
				break;
			}
			case "preview":
				actor.OutputHandler.Send(Visit(false));
				return true;
			case "once":
				_paused = false;
				_once = true;
				break;
			case "pause":
				_paused = true;
				_once = false;
				break;
			case "resume":
				_paused = false;
				_once = false;
				break;
			case "reset":
				_populationId = 0;
				_budget = 0M;
				_unitCap = 1;
				_lines.Clear();
				_valid = true;
				_paused = false;
				_once = false;
				break;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}
		Changed = true;
		actor.OutputHandler.Send("The population shopper configuration has been updated.");
		return true;
	}

	protected override string ShowSubtype(ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Configuration valid: {_valid.ToColouredString()}");
		sb.AppendLine($"Population ID: {_populationId}");
		sb.AppendLine($"Paused: {_paused.ToColouredString()}; once: {_once.ToColouredString()}");
		sb.AppendLine($"Visit budget: {EconomicZone.Currency.Describe(_budget, CurrencyDescriptionPatternType.ShortDecimal)}");
		sb.AppendLine($"Unit cap: {_unitCap}");
		foreach (var line in _lines)
		{
			var portion = line.Weight is { } mass ? $" per {Gameworld.UnitManager.DescribeExact(mass, UnitType.Mass, actor)}" : "";
			sb.AppendLine($"Shop #{line.ShopId}, merchandise #{line.MerchandiseId}{portion}, {(line.Essential ? "essential" : "discretionary")}, reserve {line.Reserve}");
		}
		return sb.ToString();
	}

	protected override bool Paused => _paused;

	protected override void BeforeScheduledVisit()
	{
		if (_once)
		{
			_once = false;
			_paused = true;
		}
	}

	protected override string PerformVisit()
	{
		var result = Visit(true);
		DoLogEntry("visit", result);
		return result;
	}

	private string Visit(bool purchase)
	{
		var population = Gameworld.MarketPopulations.Get(_populationId);
		if (!_valid || population is null || population.Market?.EconomicZone != EconomicZone || _budget <= 0M)
		{
			return "Skipped: configure a valid same-zone population and positive visit budget.";
		}

		var stress = Math.Clamp(population.CurrentStress, 0M, 1M);
		var remaining = _budget;
		var units = _unitCap;
		var taken = new Dictionary<long, int>();
		var messages = new List<string>();
		var skipped = new List<string>();
		foreach (var essential in new[] { true, false })
		{
			if (!essential && units > 0 && _lines.Any(x => !x.Essential))
			{
				// Preview shows the upper bound. Only a real visit draws randomness.
				units = PopulationShoppingPolicy.DiscretionaryUnits(units, stress,
					purchase ? (decimal)Random.Shared.NextDouble() : 0M);
				if (units == 0)
				{
					skipped.Add("Stress left no allowance for discretionary purchases.");
				}
			}
			foreach (var line in _lines.Where(x => x.Essential == essential))
			{
				if (units == 0) break;
				var label = $"Shop #{line.ShopId}, merchandise #{line.MerchandiseId}";
				while (units > 0)
				{
					var shop = Gameworld.Shops.Get(line.ShopId);
					var merch = shop?.Merchandises.FirstOrDefault(x => x.Id == line.MerchandiseId);
					if (shop is null || shop.EconomicZone != EconomicZone ||
					    shop.MarketForPricingPurposes != population.Market || !shop.IsTrading ||
				    !shop.IsReadyToDoBusiness || merch is not { WillSell: true } ||
				    (line.Weight is { } weight
					    ? merch.MerchandiseType != MerchandiseType.Commodity || merch.CommodityPricingWeight != weight
					    : merch.MerchandiseType != MerchandiseType.Item))
					{
						skipped.Add($"{label} is unavailable in this market.");
						break;
					}

					var stock = Shop.AvailableVirtualStock(shop, merch);
				long displayed = stock.Sum(x => (long)Shop.VirtualUnits(merch, x));
					if (!purchase) displayed -= stock.Sum(x => (long)taken.GetValueOrDefault(x.Id));
					if (!PopulationShoppingPolicy.CanTakeUnit(displayed, line.Reserve))
					{
						skipped.Add(displayed == 0
							? $"{label} has no eligible stock."
							: $"{label} has {displayed} available against a reserve of {line.Reserve}.");
						break;
					}

				var item = stock.FirstOrDefault(x => (purchase ? 0 : taken.GetValueOrDefault(x.Id)) < Shop.VirtualUnits(merch, x));
					if (item is null) break;
					var calculation = shop is Shop seller && merch.FreshnessPolicy?.Sale is not null
						? seller.QuoteStock(null, merch, 1, null, [item]) : shop.GetPriceCalculation(null, merch, 1);
					if (calculation.UnavailableReason is not null)
					{
						skipped.Add($"{label} has no available sale price.");
						break;
					}

				var quote = calculation.TotalPrice;
					if (quote < 0M || quote > remaining)
					{
						skipped.Add(quote < 0M
							? $"{label} has an invalid price."
							: $"{label} costs {EconomicZone.Currency.Describe(quote, CurrencyDescriptionPatternType.ShortDecimal)}, above the remaining budget.");
						break;
					}
					var price = quote;
				if (purchase && !(line.Weight.HasValue
					    ? shop.TryBuyVirtualCommodityUnit(merch, item, line.Weight.Value, remaining, line.Reserve, this, out price)
					    : shop.TryBuyVirtualShopper(merch, item, 1, remaining, line.Reserve, this, out price)))
					{
						skipped.Add($"{label} could not be purchased at checkout.");
						break;
					}
					if (!purchase) taken[item.Id] = taken.GetValueOrDefault(item.Id) + 1;
					remaining -= price;
					units--;
					messages.Add($"{label}: {EconomicZone.Currency.Describe(price, CurrencyDescriptionPatternType.ShortDecimal)}");
				}
			}
		}

		var summary = messages.Count > 0
			? string.Join("; ", messages)
			: skipped.Count > 0 ? string.Join(" ", skipped) : "No eligible purchases.";
		var total = EconomicZone.Currency.Describe(_budget - remaining, CurrencyDescriptionPatternType.ShortDecimal);
		var spending = purchase
			? $"Spent {total}."
			: messages.Count > 0 ? $"Maximum spend in this preview is {total}." : "No purchases in this preview.";
		return $"Stress {stress:P1}. {spending} {summary}";
	}
}
