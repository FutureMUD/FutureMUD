#nullable enable
using System.Globalization;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Wages;
using MudSharp.Server;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;

namespace MudSharp.Economy.Shoppers;

internal sealed partial class WageShopper : ShopperBase, IWageShopper
{
	public static void RegisterLoaders() => RegisterLoader("wage",
		(game, row) => new WageShopper(row, game),
		(game, name, zone) => new WageShopper(game, name, zone), new WageShopper().HelpText,
		"A scheduled household purchase paid from one enrolled NPC's settled earnings.");

	private WageShopper() { }
	private WageShopper(Models.Shopper row, IFuturemud world) : base(row, world) { }
	private WageShopper(IFuturemud world, string name, IEconomicZone zone) : base(world, name, zone) =>
		DoDatabaseInsert("wage");

	private WageShopper(WageShopper other, string name) : base(other, name)
	{
		// A copy is a draft template, never a second claimant on a live schedule.
		Line = other.Line;
		Limit = other.Limit;
		Population = other.Population;
		Gap = other.Gap;
		Staple = other.Staple;
		Choices = other.Choices;
		DoDatabaseInsert("wage");
		SetupListener();
	}

	public override IShopper Clone(string name) => new WageShopper(this, name);
	public override string ShopperType => "wage";
	public long WageGroupId { get; private set; }
	public long PopulationShopperId { get; private set; }
	public bool IsPaired => _originalDays > 0;
	internal PopulationShopperLine? Line { get; private set; }
	internal long Population { get; private set; }
	internal decimal Limit { get; private set; }
	internal int Gap { get; private set; }
	internal bool Staple { get; private set; }
	internal string Slot { get; private set; } = "";
	internal decimal Roll { get; private set; }
	internal decimal Stress { get; private set; }
	private int _originalDays;
	private bool _armed;

	private WageGroup? Group => WageGroupId == 0 ? null : WageService.Group(Gameworld, WageGroupId);
	private PopulationShopper? Partner => Gameworld.Shoppers.Get(PopulationShopperId) as PopulationShopper;
	protected override bool Paused => !_armed || Group is not { Commissioned: true, Status: WageStatus.Active };

	protected override XElement SaveDefinition() => new("Wage",
		new XAttribute("group", WageGroupId), new XAttribute("partner", PopulationShopperId),
		new XAttribute("days", _originalDays), new XAttribute("armed", _armed),
		new XAttribute("population", Population), new XAttribute("limit", Limit),
		new XAttribute("gap", Gap), new XAttribute("staple", Staple),
		new XAttribute("slot", Slot), new XAttribute("roll", Roll), new XAttribute("stress", Stress),
		Line is not { } line ? null : new XElement("Line",
			new XAttribute("shop", line.ShopId), new XAttribute("merchandise", line.MerchandiseId),
			new XAttribute("reserve", line.Reserve), new XAttribute("essential", line.Essential),
			line.Weight is { } w ? new XAttribute("weight", w) : null),
		Choices.Count == 0 ? null : WriteChoices("Choices", Choices),
		DraftChoices is null ? null : WriteChoices("DraftChoices", DraftChoices));

	protected override void LoadFromDefinition(XElement root)
	{
		try
		{
			WageGroupId = (long?)root.Attribute("group") ?? 0;
			PopulationShopperId = (long?)root.Attribute("partner") ?? 0;
			_originalDays = (int?)root.Attribute("days") ?? 0;
			Population = (long?)root.Attribute("population") ?? 0;
			Limit = (decimal?)root.Attribute("limit") ?? 0;
			Gap = (int?)root.Attribute("gap") ?? 0;
			Staple = (bool?)root.Attribute("staple") == true;
			Slot = (string?)root.Attribute("slot") ?? "";
			Roll = (decimal?)root.Attribute("roll") ?? 0;
			Stress = (decimal?)root.Attribute("stress") ?? 1;
			if (root.Element("Line") is { } line)
				Line = new PopulationShopperLine((long)line.Attribute("shop")!, (long)line.Attribute("merchandise")!,
					(int)line.Attribute("reserve")!, (bool)line.Attribute("essential")!, (double?)line.Attribute("weight"));
			Choices = ReadChoices(root, "Choices") ?? Array.Empty<WageShoppingChoice>();
			_armed = (bool?)root.Attribute("armed") == true && (PopulationShopperId > 0) == IsPaired &&
			         Line != null && Limit > 0 && Roll is >= 0M and < 1M && Gap >= 0;
		}
		catch (Exception error) when (error is FormatException or OverflowException or ArgumentException)
		{
			_armed = false;
			Line = null;
			return;
		}

		try
		{
			DraftChoices = ReadChoices(root, "DraftChoices");
		}
		catch (Exception error) when (error is FormatException or OverflowException or ArgumentException)
		{
			// A corrupt proposal must never disable the approved schedule. Its
			// missing snapshot will also invalidate any pending approval.
			DraftChoices = null;
		}
	}

	internal bool Matches(WageGroup group)
	{
		if (group.ZoneId != EconomicZone.Id || group.Id != WageGroupId || Line == null ||
		    Gameworld.MarketPopulations.Get(Population)?.Market is not { } market || market.EconomicZone != EconomicZone ||
		    Gameworld.Shops.Get(Line.ShopId) is not { } shop || shop.EconomicZone != EconomicZone ||
		    shop.MarketForPricingPurposes != market || !shop.Merchandises.Any(x => x.Id == Line.MerchandiseId && x.WillSell) ||
		    Limit <= 0 || Gap < 0 || Line.Reserve < 0 || ChoiceIssue(Choices, false) != null) return false;
		if (PopulationShopperId == 0) return !IsPaired;
		var source = Partner;
		return source is { CanPair: true } && source.EconomicZone == EconomicZone && source.SingleLine == Line &&
		       source.PopulationId == Population && source.Budget == Limit &&
		       source.ShoppingInterval is { Type: IntervalType.Daily, IntervalAmount: > 0 and <= 10000, Modifier: 0 } &&
		       (!IsPaired || source.ShoppingInterval.IntervalAmount == 2 * _originalDays &&
			       ShoppingInterval.ToString() == source.ShoppingInterval.ToString());
	}

	private static RecurringInterval Every(int days) => new() { Type = IntervalType.Daily, IntervalAmount = days };

	internal void Arm(WageGroup group, bool active)
	{
		if (!LoanService.GuardingSettlement || active && !Matches(group))
			throw new InvalidOperationException($"Check the schedule for wage shopper #{Id}.");
		var previous = (_originalDays, _armed, Slot);
		LoanService.OnRollback(() => { (_originalDays, _armed, Slot) = previous; Changed = true; });
		if (active && !IsPaired && PopulationShopperId != 0)
		{
			var source = Partner!;
			_originalDays = source.ShoppingInterval.IntervalAmount;
			var interval = Every(checked(_originalDays * 2));
			var first = source.ShoppingInterval.GetNextDateTime(source.NextShop);
			var second = source.ShoppingInterval.GetNextDateTimeAfter(first);
			source.ChangePairSchedule(interval, first);
			ChangePairSchedule(interval, second);
		}
		else if (!active && IsPaired)
		{
			var source = Partner ?? throw new InvalidOperationException("Missing original population schedule.");
			var prior = Every(_originalDays);
			var first = NextShop < source.NextShop ? NextShop : source.NextShop;
			source.ChangePairSchedule(prior, prior.GetNextDateTime(first));
			_originalDays = 0;
		}

		Slot = "";
		if (!active) ReplaceDraft(null);
		_armed = active;
		Changed = true;
	}

	protected override bool PrepareScheduledVisit()
	{
		if (!_armed || Group is not { Commissioned: true } group) return base.PrepareScheduledVisit();
		var now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		if (NextShop > now) return false;
		try
		{
			// Publish the slot, stress sample and following listener as one change.
			// A later failed sale can only retry this same opportunity.
			return WageService.Atomic(Gameworld, group.ZoneId, $"schedule:{Id}", () =>
			{
				WageService.SkipOutstanding(Gameworld, group, this, "Previous opportunity expired.");
				var prior = (Slot, Stress, Roll);
				LoanService.OnRollback(() => { (Slot, Stress, Roll) = prior; Changed = true; });
				Slot = WageService.Stamp(NextShop);
				var open = !Paused && NextShop.Date.Equals(now.Date);
				Stress = open ? Gameworld.MarketPopulations.Get(Population)?.CurrentStress ?? 1M : 1M;
				Roll = open ? Random.Shared.Next(1_000_000) / 1_000_000M : 0M;
				var following = ShoppingInterval.GetNextDateTimeAfter(NextShop);
				ChangePairSchedule(ShoppingInterval, ShoppingInterval.GetNextDateTime(following));
				if (!open) WageService.SkipOutstanding(Gameworld, group, this, Paused ? "Shopping paused." : "Opportunity expired.");
				return open;
			});
		}
		catch (Exception error)
		{
			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Wage schedule #{Id} failed", false));
			SetupListener();
			return false;
		}
	}

	protected override string PerformVisit()
	{
		try
		{
			var message = WageService.Visit(this, Gameworld);
			DoLogEntry("visit", message);
			return message;
		}
		catch (Exception error)
		{
			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Wage shopper #{Id} deferred", false));
			const string message = "Household settlement interrupted. Check the receipt before retrying this game day.";
			DoLogEntry("deferred", message);
			return message;
		}
	}

	protected override string SubtypeHelpText => """
			#3group <id>#0 - select a draft wage group
			#3pair <population shopper id>#0 - share alternate visits to a single retail line
			#3line <population id> <shop id> <merch id> essential|discretionary <reserve> <price cap>#0 - standalone purchase
			#3gap <days>#0 - personal interval for the original single-line policy
			#3choice add <shop> <merch> <reserve> <personal days> <group days> <cap>#0 - add an alternative
			#3choice set <position> <reserve> <personal days> <group days> <cap>#0 - change wage terms
			#3choice move <from> <to>#0, #3choice remove <position>#0 - reorder or remove an alternative
			#3choice reset#0 - propose the original single line and budget
			#3choice discard#0 - discard unapproved changes to a live schedule
			#3staple#0 - prioritise this essential over ordinary household goods
			#3preview#0 - check price and stock without buying
		Use wagegroup to approve the roster, commission both schedules, pause or restore them.
		Live edits stay in a draft until #3wagegroup <id> choices approve confirm <reason>#0.
		""";

	protected override string ShowSubtype(ICharacter actor)
	{
		var display = Line is null ? "No retail line" :
			$"Shop #{Line.ShopId.ToStringN0(actor)}, line #{Line.MerchandiseId.ToStringN0(actor)}, leave {Line.Reserve.ToStringN0(actor)}, limit {EconomicZone.Currency.Describe(Limit, CurrencyDescriptionPatternType.ShortDecimal)}";
		return $"Wage group #{WageGroupId.ToStringN0(actor)}, original buyer #{PopulationShopperId.ToStringN0(actor)}, armed {_armed.ToColouredString()}, paired {IsPaired.ToColouredString()}\n" +
		       $"{display}. Personal interval {Gap.ToStringN0(actor)} game days. Staple {Staple.ToColouredString()}." +
		       (Choices.Count == 0 && DraftChoices is null ? "" : $"\n{WageService.PreviewLine(this, Gameworld, actor)}");
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		bool Error(string message) { actor.OutputHandler.Send(message.ColourError()); return false; }
		var option = command.PopForSwitch();
		if (option == "preview")
		{
			actor.OutputHandler.Send(WageService.PreviewLine(this, Gameworld, actor));
			return true;
		}
		if (option == "choice") return EditChoices(actor, command);
		if (_armed || IsPaired || Group is { ShoppingReview: not null } || Group is { } current && !WageService.Editable(current))
			return Error("Restore the original schedules and reopen the group before editing.");
		switch (option)
		{
			case "group":
				if (!long.TryParse(command.SafeRemainingArgument, out var groupId) ||
				    WageService.Group(Gameworld, groupId) is not { } group || !WageService.Editable(group) ||
				    group.ZoneId != EconomicZone.Id)
					return Error("Choose a draft wage group in this economic zone.");
				WageGroupId = groupId;
				break;
			case "pair":
				if (!long.TryParse(command.SafeRemainingArgument, out var id) ||
				    Gameworld.Shoppers.Get(id) is not PopulationShopper { CanPair: true } source ||
				    source.EconomicZone != EconomicZone || source.ShoppingInterval.Type != IntervalType.Daily ||
				    Gameworld.Shoppers.OfType<IWageShopper>().Any(x => x.Id != Id && x.PopulationShopperId == id && x.WageGroupId > 0))
					return Error("Choose an unpaired, recurring single-unit daily population shopper in this zone.");
				PopulationShopperId = id;
				Choices = Array.Empty<WageShoppingChoice>();
				Population = source.PopulationId;
				Line = source.SingleLine;
				Limit = source.Budget;
				Staple = false;
				break;
			case "line":
				if (!long.TryParse(command.PopSpeech(), out var population) ||
				    !long.TryParse(command.PopSpeech(), out var shopId) ||
				    !long.TryParse(command.PopSpeech(), out var merchId))
					return Error("Specify a population, shop and merchandise ID.");
				var priority = command.PopSpeech().ToLowerInvariant();
				var shop = Gameworld.Shops.Get(shopId);
				var merch = shop?.Merchandises.FirstOrDefault(x => x.Id == merchId);
				if (priority is not ("essential" or "discretionary") ||
				    !int.TryParse(command.PopSpeech(), out var reserve) || reserve < 0 ||
				    !EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var cap) || cap <= 0 ||
				    shop?.EconomicZone != EconomicZone || shop.MarketForPricingPurposes is null ||
				    Gameworld.MarketPopulations.Get(population)?.Market != shop.MarketForPricingPurposes ||
				    merch is not { WillSell: true, MerchandiseType: MerchandiseType.Item or MerchandiseType.Commodity })
					return Error("Choose a valid local retail line, priority, reserve and positive price cap.");
				Population = population;
				Choices = Array.Empty<WageShoppingChoice>();
				PopulationShopperId = 0;
				Limit = cap;
				Staple = false;
				Line = new PopulationShopperLine(shopId, merchId, reserve, priority == "essential",
					merch.MerchandiseType == MerchandiseType.Commodity ? merch.CommodityPricingWeight : null);
				break;
			case "staple":
				if (Line?.Essential != true) return Error("Only essential goods can be staples.");
				Staple = !Staple;
				break;
			case "gap":
				if (!int.TryParse(command.SafeRemainingArgument, out var days) || days is < 0 or > 10000)
					return Error("Use a minimum personal interval of 0 to 10,000 game days.");
				Gap = days;
				break;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}
		Changed = true;
		actor.OutputHandler.Send(ShowSubtype(actor));
		return true;
	}
}
