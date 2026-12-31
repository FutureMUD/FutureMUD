using MoreLinq.Extensions;
using MudSharp.Database;
using MudSharp.Economy.Appraisal;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using NCalc;
using Expression = ExpressionEngine.Expression;

#nullable enable
#nullable disable warnings

namespace MudSharp.Economy.Markets;

internal class Market : SaveableItem, IMarket
{
	/// <inheritdoc />
	public sealed override string FrameworkItemType => "Market";

	public Market(IFuturemud gameworld, Models.Market dbitem)
	{
		Gameworld = gameworld;
		_id = dbitem.Id;
		_name = dbitem.Name;
		Description = dbitem.Description;
		EconomicZone = Gameworld.EconomicZones.Get(dbitem.EconomicZoneId);
		MarketScoutingTicksPerProgress = Math.Max(1, dbitem.MarketScoutingTicksPerProgress);
		MarketPriceFormula = new Expression(dbitem.MarketPriceFormula);
		foreach (Models.MarketCategory item in dbitem.MarketCategories)
		{
			_marketCategories.AddNotNull(Gameworld.MarketCategories.Get(item.Id));
		}

		foreach (Models.MarketInfluence influence in dbitem.Influences)
		{
			MarketInfluence inf = new(this, influence);
			_marketInfluences.Add(inf);
			Gameworld.Add(inf);
		}
	}

	public IMarket Clone(string newName)
	{
		return new Market(this, newName);
	}

	public Market(Market rhs, string name)
	{
		Gameworld = rhs.Gameworld;
		_name = name;
		Description = rhs.Description;
		EconomicZone = rhs.EconomicZone;
		MarketScoutingTicksPerProgress = rhs.MarketScoutingTicksPerProgress;
		MarketPriceFormula = new Expression(rhs.MarketPriceFormula.OriginalExpression);
		_marketCategories.AddRange(rhs.MarketCategories);
		using (new FMDB())
		{
			Models.Market dbitem = new()
			{
				Name = Name,
				Description = Description,
				EconomicZoneId = EconomicZone.Id,
				MarketScoutingTicksPerProgress = MarketScoutingTicksPerProgress,
				MarketPriceFormula = MarketPriceFormula.OriginalExpression
			};
			dbitem.MarketCategories = new HashSet<Models.MarketCategory>(
				rhs.MarketCategories
				   .Select(x => FMDB.Context.MarketCategories.Find(x.Id))
				   .Where(x => x is not null)!);
			foreach (IMarketInfluence influence in rhs.MarketInfluences)
			{
				Models.MarketInfluence dbinfluence = new()
				{
					Name = influence.Name,
					Description = influence.Description,
					AppliesFrom = influence.AppliesFrom.GetDateTimeString(),
					AppliesUntil = influence.AppliesUntil?.GetDateTimeString(),
					CharacterKnowsAboutInfluenceProgId = influence.CharacterKnowsAboutInfluenceProg.Id,
					MarketInfluenceTemplateId = influence.MarketInfluenceTemplate?.Id,
					Market = dbitem,
					Impacts = influence.SaveImpacts().ToString(),
					PopulationImpacts = SavePopulationImpacts(influence.PopulationIncomeImpacts).ToString()
				};
				dbitem.Influences.Add(dbinfluence);
			}

			FMDB.Context.Markets.Add(dbitem);
			FMDB.Context.SaveChanges();
			_id = dbitem.Id;

			foreach (Models.MarketInfluence influence in dbitem.Influences)
			{
				MarketInfluence inf = new(this, influence);
				_marketInfluences.Add(inf);
				Gameworld.Add(inf);
			}
		}
	}

	public Market(IFuturemud gameworld, string name, IEconomicZone zone)
	{
		Gameworld = gameworld;
		_name = name;
		EconomicZone = zone;
		Description = "An undescribed market.";
		MarketPriceFormula =
			new Expression("if(demand<=0,0,if(supply<=0,100,1 + (elasticity * min(1, max(-1, (demand-supply) / min(demand,supply))))))");
		using (new FMDB())
		{
			Models.Market dbitem = new()
			{
				Name = name,
				EconomicZoneId = zone.Id,
				MarketScoutingTicksPerProgress = MarketScoutingTicksPerProgress,
				Description = Description,
				MarketPriceFormula = MarketPriceFormula.OriginalExpression
			};
			FMDB.Context.Markets.Add(dbitem);
			FMDB.Context.SaveChanges();
			_id = dbitem.Id;
		}
	}

	/// <inheritdoc />
	public override void Save()
	{
		Models.Market dbitem = FMDB.Context.Markets.Find(Id);
		dbitem.Name = Name;
		dbitem.EconomicZoneId = EconomicZone.Id;
		dbitem.Description = Description;
		dbitem.MarketPriceFormula = MarketPriceFormula.OriginalExpression;
		dbitem.MarketScoutingTicksPerProgress = MarketScoutingTicksPerProgress;
		dbitem.MarketCategories.Clear();
		foreach (IMarketCategory item in MarketCategories)
		{
			dbitem.MarketCategories.Add(FMDB.Context.MarketCategories.Find(item.Id));
		}

		Changed = false;
	}

	public const string HelpText = @"You can use the following options with this command:

	#3name <name>#0 - changes the name
	#3ez <zone>#0 - changes the economic zone
	#3category <which>#0 - toggles a category as being part of the market
	#3scoutingticks <count>#0 - sets the number of project ticks per scouting improvement
	#3scoutingzone <zone|default>#0 - sets the physical zone for scouting
	#3knowledge on|off#0 - toggles market surveys
	#3publish shop|room <id> remote|local|off#0 - publishes a commercial site
	#3publish influence|population <id> <public label>|off#0 - publishes news
	#3desc#0 - drops you into an editor for the market's description
	#3formula <formula>#0 - edits the market's price formula

In the market price formula, you can use the following variables:

	#6elasticity#0 - the elasticity of the market good
	#6supply#0 - the net supply percentage
	#6demand#0 - the net demand percentage";

	/// <inheritdoc />
	public bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var option = command.PopForSwitch();
		switch (option)
		{
			case "knowledge":
			case "scoutingzone":
			case "publish":
				return MarketKnowledge.Configure(actor, this, option, command);
			case "scoutingticks":
				if (!int.TryParse(command.SafeRemainingArgument, out var ticks) || ticks < 1)
				{
					actor.Send("You must supply a positive whole number of project ticks.");
					return false;
				}

				MarketScoutingTicksPerProgress = ticks;
				Changed = true;
				actor.Send($"Scouting {Name.ColourName()} now takes {ticks.ToString("N0", actor).ColourValue()} project ticks per step.");
				return true;
			case "name":
				return BuildingCommandName(actor, command);
			case "ez":
			case "economiczone":
			case "zone":
				return BuildingCommandEconomicZone(actor, command);
			case "formula":
				return BuildingCommandFormula(actor, command);
			case "category":
				return BuildingCommandCategory(actor, command);
			case "description":
			case "desc":
				return BuildingCommandDescription(actor);
		}

		actor.OutputHandler.Send(HelpText.SubstituteANSIColour());
		return false;
	}

	private bool BuildingCommandDescription(ICharacter actor)
	{
		actor.EditorMode(DescriptionPost, DescriptionCancel, suppliedArguments: [actor.InnerLineFormatLength]);
		return true;
	}

	private void DescriptionPost(string text, IOutputHandler handler, object[] args)
	{
		Description = text;
		Changed = true;
		InvalidatePricingCache();
		handler.Send($"You set the description for this market to:\n\n{Description.Wrap((int)args[0], "\t")}");
	}

	private void DescriptionCancel(IOutputHandler handler, object[] args)
	{
		handler.Send("You decide not to edit the description.");
	}

	private bool BuildingCommandCategory(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Which market category do you want to toggle as belonging to this market?");
			return false;
		}

		IMarketCategory category = Gameworld.MarketCategories.GetByIdOrName(command.SafeRemainingArgument);
		if (category is null)
		{
			actor.OutputHandler.Send("There is no such market category.");
			return false;
		}

		Changed = true;
		InvalidatePricingCache();
		if (_marketCategories.Contains(category))
		{
			_marketCategories.Remove(category);
			actor.OutputHandler.Send(
				$"This market will no longer contain the {category.Name.ColourValue()} market category.");
			return true;
		}

		_marketCategories.Add(category);
		actor.OutputHandler.Send($"This market will now contain the {category.Name.ColourValue()} market category.");
		return true;
	}

	private bool BuildingCommandFormula(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("What formula would you like to use for prices for this market?");
			return false;
		}

		Expression formula = new(command.SafeRemainingArgument);
		if (formula.HasErrors())
		{
			actor.OutputHandler.Send(formula.Error);
			return false;
		}

		MarketPriceFormula = formula;
		Changed = true;
		InvalidatePricingCache();
		actor.OutputHandler.Send(
			$"The formula for this market's prices is now {formula.OriginalExpression.ColourCommand()}.");
		return true;
	}

	private bool BuildingCommandName(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("What new name do you want to give to this market?");
			return false;
		}

		string name = command.SafeRemainingArgument.TitleCase();
		if (Gameworld.Markets.Any(x => x.Name.EqualTo(name)))
		{
			actor.OutputHandler.Send($"There is already a market called {name.ColourName()}. Names must be unique.");
			return false;
		}

		actor.OutputHandler.Send($"You rename this market from {Name.ColourName()} to {name.ColourName()}.");
		_name = name;
		Changed = true;
		return true;
	}

	private bool BuildingCommandEconomicZone(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Which economic zone do you want to change this market to?");
			return false;
		}

		IEconomicZone ez = Gameworld.EconomicZones.GetByIdOrName(command.SafeRemainingArgument);
		if (ez is null)
		{
			actor.OutputHandler.Send("There is no such economic zones.");
			return false;
		}

		EconomicZone = ez;
		Changed = true;
		InvalidatePricingCache();
		actor.OutputHandler.Send($"This market now belongs to the {ez.Name.ColourName()} economic zones.");
		return true;
	}

	/// <inheritdoc />
	public string Show(ICharacter actor)
	{
		StringBuilder sb = new();
		sb.AppendLine(
			$"Market #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Yellow, Telnet.BoldWhite));
		sb.AppendLine($"Economic Zone: {EconomicZone.Name.ColourValue()}");
		var minutes = Gameworld.GetStaticDouble("ProjectTickMinutes");
		sb.AppendLine($"Market Scouting Ticks Per Progress: {MarketScoutingTicksPerProgress.ToString("N0", actor).ColourValue()} " +
		              $"({minutes.ToString("0.##", actor)} min per tick, {(10.0 * MarketScoutingTicksPerProgress * minutes).ToString("#,0.##", actor)} min from Impossible to Automatic)");
		sb.AppendLine();
		sb.AppendLine(MarketKnowledge.BuilderSummary(actor, this));
		sb.AppendLine("Description:");
		sb.AppendLine();
		sb.AppendLine(Description.Wrap(actor.InnerLineFormatLength, "\t").ColourCommand());
		sb.AppendLine();
		sb.AppendLine($"Price Formula: {MarketPriceFormula.OriginalExpression.ColourCommand()}");
		sb.AppendLine();
		sb.AppendLine("Categories:");
		sb.AppendLine();
		sb.AppendLine(StringUtilities.GetTextTable(
			from item in _marketCategories
			select new List<string>
			{
				item.Id.ToString("N0", actor),
				item.Name,
				item.CategoryType.DescribeEnum(),
				item.ElasticityFactorBelow.ToString("N3", actor),
				item.ElasticityFactorAbove.ToString("N3", actor),
				NetSupply(item).ToString("P2", actor),
				NetDemand(item).ToString("P2", actor),
				FlatPriceAdjustmentForCategory(item).ToString("P2", actor),
				PriceMultiplierForCategory(item).ToString("P3", actor),
				Gameworld.ItemProtos.GetAllApprovedOrMostRecent().Count(x => item.BelongsToCategory(x))
				         .ToString("N0", actor)
			},
			new List<string>
			{
				"Id",
				"Name",
				"Type",
				"E(Under)",
				"E(Over)",
				"Supply",
				"Demand",
				"Flat Price",
				"Current Price %",
				"# Items"
			},
			actor,
			Telnet.BoldYellow
		));
		sb.AppendLine();
		sb.AppendLine("Influences:");
		sb.AppendLine();
		sb.AppendLine(StringUtilities.GetTextTable(
			from item in MarketInfluences
			select new List<string>
			{
				item.Id.ToString("N0", actor),
				item.Name,
				item.AppliesFrom.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
				item.AppliesUntil?.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short) ?? "Until Removed",
				item.Applies(null, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime).ToColouredString()
			},
			new List<string>
			{
				"Id",
				"Name",
				"From",
				"Until",
				"Active?"
			},
			actor,
			Telnet.BoldYellow
		));
		foreach (IMarketInfluence influence in _marketInfluences)
		{
			sb.AppendLine(influence.TextForMarketShow(actor));
		}

		return sb.ToString();
	}

	/// <inheritdoc />
	public IEconomicZone EconomicZone { get; set; }

	/// <inheritdoc />
	public string Description { get; set; }

	private readonly List<IMarketInfluence> _marketInfluences = [];

	/// <inheritdoc />
	public IEnumerable<IMarketInfluence> MarketInfluences => _marketInfluences;

	private readonly List<IMarketCategory> _marketCategories = [];

	public IEnumerable<IMarketCategory> MarketCategories => _marketCategories;
	public int MarketScoutingTicksPerProgress { get; private set; } = 1;

	public Expression MarketPriceFormula { get; private set; }

	private readonly Dictionary<long, CategoryPricingSnapshot> _categoryPricingCache = [];
	private Dictionary<long, IReadOnlyCollection<ExpandedMarketImpact>> _expandedImpactLookup = [];
	private bool _pricingCacheDirty = true;
	private DateTime? _pricingCacheLastUpdatedUtc;
	private MudDateTime? _nextInfluenceBoundary;
	private bool _rebuildingPricingCache;
	private static readonly TimeSpan PricingCacheRefreshInterval = TimeSpan.FromMinutes(60);
	private static readonly CategoryPricingSnapshot DefaultPricingSnapshot = new(1.0, 1.0, 0.0m, 1.0m);

	public void InvalidatePricingCache()
	{
		_pricingCacheDirty = true;
	}

	public void RefreshPricingCache()
	{
		EnsurePricingCache(force: true);
	}

	private void EnsurePricingCache(bool force = false)
	{
		if (_rebuildingPricingCache)
		{
			return;
		}

		var now = DateTime.UtcNow;
		if (!force &&
		    !_pricingCacheDirty &&
		    _pricingCacheLastUpdatedUtc.HasValue &&
		    now - _pricingCacheLastUpdatedUtc.Value < PricingCacheRefreshInterval &&
		    (_nextInfluenceBoundary is null ||
		     EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime < _nextInfluenceBoundary))
		{
			return;
		}

		RebuildPricingCache();
	}

	private void RebuildPricingCache()
	{
		_rebuildingPricingCache = true;
		try
		{
			_categoryPricingCache.Clear();
			_expandedImpactLookup = BuildExpandedImpactLookup();
			foreach (var category in _marketCategories)
			{
				GetCategoryPricingSnapshot(category, []);
			}

			_pricingCacheDirty = false;
			_pricingCacheLastUpdatedUtc = DateTime.UtcNow;
		}
		finally
		{
			_rebuildingPricingCache = false;
		}
	}

	private Dictionary<long, IReadOnlyCollection<ExpandedMarketImpact>> BuildExpandedImpactLookup()
	{
		Dictionary<long, List<ExpandedMarketImpact>> lookup = [];
		MudDateTime now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		// A timed grant or shortage can change between hourly refreshes. Follow the
		// market calendar even when the game runs faster than wall time.
		_nextInfluenceBoundary = null;
		foreach (var influence in _marketInfluences)
		{
			var boundary = influence.AppliesFrom > now ? influence.AppliesFrom : influence.AppliesUntil;
			if (boundary is not null && boundary > now &&
			    (_nextInfluenceBoundary is null || boundary < _nextInfluenceBoundary))
			{
				_nextInfluenceBoundary = boundary;
			}
		}

		foreach (var impact in _marketInfluences
			             .Where(x => x.Applies(null, now))
			             .SelectMany(x => x.MarketImpacts))
		{
			foreach (var expanded in MarketImpactExpansion.ExpandImpactToLeafCategories(impact))
			{
				if (!lookup.TryGetValue(expanded.LeafCategory.Id, out var list))
				{
					list = [];
					lookup[expanded.LeafCategory.Id] = list;
				}

				list.Add(expanded);
			}
		}

		return lookup.ToDictionary(x => x.Key, x => (IReadOnlyCollection<ExpandedMarketImpact>)x.Value);
	}

	private CategoryPricingSnapshot GetCategoryPricingSnapshot(IMarketCategory category, HashSet<long> visiting)
	{
		if (category is null)
		{
			return DefaultPricingSnapshot;
		}

		EnsurePricingCache();
		if (_categoryPricingCache.TryGetValue(category.Id, out var snapshot))
		{
			return snapshot;
		}

		if (!visiting.Add(category.Id))
		{
			return DefaultPricingSnapshot;
		}

		try
		{
			snapshot = category.CategoryType == MarketCategoryType.Combination
				? BuildCombinationPricingSnapshot(category, visiting)
				: BuildStandalonePricingSnapshot(category);
			_categoryPricingCache[category.Id] = snapshot;
			return snapshot;
		}
		finally
		{
			visiting.Remove(category.Id);
		}
	}

	private CategoryPricingSnapshot BuildCombinationPricingSnapshot(IMarketCategory category, HashSet<long> visiting)
	{
		var components = MarketImpactExpansion.GetNormalizedComponents(category);
		if (!components.Any())
		{
			return DefaultPricingSnapshot;
		}

		double supply = 0.0;
		double demand = 0.0;
		decimal flatPrice = 0.0m;
		decimal multiplier = 0.0m;
		foreach (var component in components)
		{
			var snapshot = GetCategoryPricingSnapshot(component.MarketCategory, visiting);
			supply += snapshot.Supply * (double)component.Weight;
			demand += snapshot.Demand * (double)component.Weight;
			flatPrice += snapshot.FlatPriceAdjustment * component.Weight;
			multiplier += snapshot.PriceMultiplier * component.Weight;
		}

		return new CategoryPricingSnapshot(supply, demand, flatPrice, multiplier);
	}

	private CategoryPricingSnapshot BuildStandalonePricingSnapshot(IMarketCategory category)
	{
		var impacts = _expandedImpactLookup.TryGetValue(category.Id, out var impactList)
			? impactList
			: Array.Empty<ExpandedMarketImpact>();
		double supply = impacts.Sum(x => x.SupplyImpact) + 1.0;
		double demand = impacts.Sum(x => x.DemandImpact) + 1.0;
		double elasticity = supply > demand ? category.ElasticityFactorBelow : category.ElasticityFactorAbove;
		var formulaResult = MarketPriceFormula.EvaluateWith(
			("supply", supply),
			("demand", demand),
			("elasticity", elasticity)
		);
		decimal formulaMultiplier = formulaResult is double value ? value.ToAccountingDecimal() : Convert.ToDecimal(formulaResult);
		decimal flatPrice = impacts.Sum(x => x.FlatPriceImpact).ToAccountingDecimal();
		return new CategoryPricingSnapshot(
			supply,
			demand,
			flatPrice,
			decimal.Max(0.0m, formulaMultiplier + flatPrice));
	}

	private IReadOnlyCollection<MarketPopulationIncomeImpact> ApplicablePopulationIncomeImpacts(IMarketPopulation population)
	{
		MudDateTime now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		return _marketInfluences
		       .Where(x => x.Applies(null, now))
		       .SelectMany(x => x.PopulationIncomeImpacts)
		       .Where(x => x.MarketPopulation == population)
		       .ToList();
	}

	public double NetDemand(IMarketCategory category)
	{
		return GetCategoryPricingSnapshot(category, []).Demand;
	}

	public double NetSupply(IMarketCategory category)
	{
		return GetCategoryPricingSnapshot(category, []).Supply;
	}

	/// <inheritdoc />
	public decimal FlatPriceAdjustmentForCategory(IMarketCategory? category)
	{
		if (category is null)
		{
			return 0.0M;
		}

		return GetCategoryPricingSnapshot(category, []).FlatPriceAdjustment;
	}

	/// <inheritdoc />
	public decimal PriceMultiplierForCategory(IMarketCategory? category)
	{
		if (category is null)
		{
			return 1.0M;
		}

		return GetCategoryPricingSnapshot(category, []).PriceMultiplier;
	}

	public decimal EffectiveIncomeFactorForPopulation(IMarketPopulation population)
	{
		IReadOnlyCollection<MarketPopulationIncomeImpact> impacts = ApplicablePopulationIncomeImpacts(population);
		decimal additiveImpact = impacts.Sum(x => x.AdditiveIncomeImpact);
		decimal multiplicativeImpact =
			impacts.Aggregate(1.0M, (current, impact) => current * impact.MultiplicativeIncomeImpact);
		return decimal.Max(0.0M, (population.IncomeFactor + additiveImpact) * multiplicativeImpact);
	}

	/// <inheritdoc />
	public decimal FlatPriceAdjustmentForItem(IGameItem item)
	{
		return MarketCategories.Where(x => x.BelongsToCategory(item))
		                       .Select(FlatPriceAdjustmentForCategory)
		                       .DefaultIfEmpty(0.0M)
		                       .Max();
	}

	public decimal PriceMultiplierForItem(IGameItem item)
	{
		return MarketCategories.Where(x => x.BelongsToCategory(item))
		                       .Select(PriceMultiplierForCategory)
		                       .DefaultIfEmpty(1.0M)
		                       .Max();
	}

	/// <inheritdoc />
	public decimal FlatPriceAdjustmentForItem(IGameItemProto item)
	{
		return MarketCategories.Where(x => x.BelongsToCategory(item))
		                       .Select(FlatPriceAdjustmentForCategory)
		                       .DefaultIfEmpty(0.0M)
		                       .Max();
	}

	public decimal PriceMultiplierForItem(IGameItemProto item)
	{
		return MarketCategories.Where(x => x.BelongsToCategory(item))
		                       .Select(PriceMultiplierForCategory)
		                       .DefaultIfEmpty(1.0M)
		                       .Max();
	}

	/// <inheritdoc />
	public decimal FlatPriceAdjustmentForMerchandise(IMerchandise merchandise)
	{
		return CategoriesForMerchandise(merchandise)
			.Select(FlatPriceAdjustmentForCategory)
			.DefaultIfEmpty(0.0M)
			.Max();
	}

	public decimal PriceMultiplierForMerchandise(IMerchandise merchandise)
	{
		return CategoriesForMerchandise(merchandise)
			.Select(PriceMultiplierForCategory)
			.DefaultIfEmpty(1.0M)
			.Max();
	}

	private IEnumerable<IMarketCategory> CategoriesForMerchandise(IMerchandise merchandise)
	{
		if (merchandise.IgnoreMarketPricing)
		{
			return [];
		}

		// Many commodities share a pile prototype. Quote from the profile even when the shelf is empty.
		var tag = merchandise.MerchandiseType == MerchandiseType.Commodity ? merchandise.CommodityTag : null;
		return MarketCategories.Where(x => x.BelongsToCategory(merchandise.Item) ||
		                                   tag is not null && x.BelongsToCategory(tag));
	}

	/// <inheritdoc />
	public void ApplyMarketInfluence(IMarketInfluence influence)
	{
		_marketInfluences.Add(influence);
		InvalidatePricingCache();
	}

	/// <inheritdoc />
	public void RemoveMarketInfluence(IMarketInfluence influence)
	{
		_marketInfluences.Remove(influence);
		InvalidatePricingCache();
	}

	private static XElement SavePopulationImpacts(IEnumerable<MarketPopulationIncomeImpact> impacts)
	{
		return new XElement("PopulationImpacts",
			from impact in impacts
			select new XElement("PopulationImpact",
				new XAttribute("population", impact.MarketPopulation.Id),
				new XAttribute("additive", impact.AdditiveIncomeImpact),
				new XAttribute("multiplier", impact.MultiplicativeIncomeImpact)
			)
		);
	}

	#region FutureProgs

	/// <inheritdoc />
	public ProgVariableTypes Type => ProgVariableTypes.Market;

	/// <inheritdoc />
	public object GetObject => this;

	/// <inheritdoc />
	public IProgVariable GetProperty(string property)
	{
		switch (property.ToLowerInvariant())
		{
			case "id":
				return new NumberVariable(Id);
			case "name":
				return new TextVariable(Name);
			case "categories":
				return new CollectionVariable(_marketCategories.ToList(), ProgVariableTypes.MarketCategory);
			case "influences":
				return new DictionaryVariable(
					_marketInfluences.ToDictionary<IMarketInfluence, string, IProgVariable>(x => x.Name,
						x => new NumberVariable(x.Id)), ProgVariableTypes.Number);
		}

		throw new ArgumentOutOfRangeException(nameof(property));
	}

	private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
	{
		return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
		{
			{ "name", ProgVariableTypes.Text },
			{ "id", ProgVariableTypes.Number },
			{ "categories", ProgVariableTypes.MarketCategory | ProgVariableTypes.Collection },
			{ "influences", ProgVariableTypes.Dictionary | ProgVariableTypes.Number }
		};
	}

	private static IReadOnlyDictionary<string, string> DotReferenceHelp()
	{
		return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
		{
			{ "name", "The name of the market" },
			{ "id", "The Id of the market" },
			{ "categories", "The market categories that apply in this market" },
			{ "influences", "A dictionary with the names and IDs of influences effecting this market" }
		};
	}

	public static void RegisterFutureProgCompiler()
	{
		ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Market, DotReferenceHandler(),
			DotReferenceHelp());
	}

	#endregion

	private sealed record CategoryPricingSnapshot(double Supply, double Demand, decimal FlatPriceAdjustment,
		decimal PriceMultiplier);
}
