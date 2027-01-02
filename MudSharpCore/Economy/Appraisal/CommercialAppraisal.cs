#nullable enable
using MudSharp.Body.Traits;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Appraisal;

/// <summary>Ordinary worth in the viewer's currency. This never supplies settlement prices or lending terms.</summary>
internal static class CommercialAppraisal
{
	internal readonly record struct Estimate(decimal Low, decimal High)
	{
		public string Describe(ICurrency currency)
		{
			string Format(decimal amount) => currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
			var smallest = currency.CurrencyDivisions.Select(x => x.BaseUnitConversionRate)
				.Where(x => x > 0).DefaultIfEmpty(0m).Min();
			if (High > 0 && High < smallest && Format(High) == Format(0))
				return $"less than {Format(smallest)}";
			var low = Format(Low);
			var high = Format(High);
			return low == high ? low : $"{low} to {high}";
		}

		public static Estimate operator +(Estimate a, Estimate b) => new(a.Low + b.Low, a.High + b.High);
	}

	internal static ITraitDefinition? Skill(ICharacter actor) =>
		actor.Gameworld.Traits.Get(actor.Gameworld.GetStaticLong("AppraiseCommandSkill"));

	internal static bool CanAssess(ICharacter actor) => actor.IsAdministrator() ||
		!actor.Gameworld.GetStaticBool("AppraiseCommandRequiresSkill") ||
		Skill(actor) is { } skill && actor.HasTrait(skill) && actor.TraitValue(skill) > 0;

	// Deliberately independent of where a lot is stored, its current size, and temporary shop preview ids.
	internal static string Sample(IGameItem item)
	{
		var commodity = item.GetItemType<ICommodity>();
		var claim = item.EffectsOfType<IFalseQuality>().FirstOrDefault();
		return claim is not null ? $"dressing/{claim.Impression:N}" :
			$"goods/{item.Prototype.Id}/{item.Skin?.Id}/{commodity?.Material.Id ?? item.Material?.Id}/{commodity?.Tag?.Id}/{(int)item.Quality}";
	}

	internal static decimal? Reference(IGameItem item, ItemQuality quality, AppraisalRules rules, decimal conversion,
		double? mass = null)
	{
		if (conversion <= 0m) return null;
		try
		{
			if (item.GetItemType<ICurrencyPile>() is { } money)
				return money.Currency.BaseCurrencyToGlobalBaseCurrencyConversion > 0m
					? money.TotalValue * money.Currency.BaseCurrencyToGlobalBaseCurrencyConversion / conversion : null;
			if (rules.UnitPrice(item) is not { } rate) return null;
			var remaining = Math.Min(item.Condition, item.DamageCondition);
			if (!double.IsFinite(remaining)) return null;
			var condition = 1m - rules.ConditionEffect * (1m - (decimal)Math.Clamp(remaining, 0, 1));
			var workmanship = Math.Max(0.1m, 1m + rules.QualityStep * ((int)quality - (int)item.Prototype.BaseItemQuality));
			var units = item.GetItemType<ICommodity>() is { } lot ? (decimal)(mass ?? lot.Weight) : item.Quantity;
			return units > 0m ? rate * units * condition * workmanship / conversion : null;
		}
		catch (OverflowException)
		{
			return null;
		}
	}

	internal static Estimate? Range(decimal basis, Outcome result, decimal skew)
	{
		if (result is Outcome.Fail or Outcome.None or Outcome.NotTested) return null;
		if (basis == 0) return new Estimate(0, 0);
		var spread = result switch
		{
			Outcome.MajorPass => 0.025m,
			Outcome.Pass => 0.08m,
			Outcome.MinorPass => 0.18m,
			Outcome.MinorFail => 0.4m,
			_ => 0.55m
		};
		if (basis > decimal.MaxValue / 4m) return null;
		var centre = basis * (1m + Math.Clamp(skew, -1m, 1m) * spread * 0.8m);
		// Round the bounds outwards. Precise decimal endpoints otherwise reveal the exact basis.
		var width = basis * spread;
		if (width == 0m) return new Estimate(0m, basis);
		var step = 1m;
		while (step > width) step /= 10m;
		while (step * 10m <= width) step *= 10m;
		return new Estimate(decimal.Floor(Math.Max(0m, centre - width) / step) * step,
			decimal.Ceiling((centre + width) / step) * step);
	}

	private static AppraisalJudgement? Recall(ICharacter actor, string sample) =>
		actor.EffectsOfType<AppraisalJudgement>().FirstOrDefault(x => x.Sample == sample && x.Until > RuntimeClock.UtcNow);

	private static AppraisalJudgement Inspect(ICharacter actor, IGameItem item, string sample, Difficulty difficulty,
		bool physical)
	{
		if (Recall(actor, sample) is { } remembered) return remembered;
		var rules = AppraisalRules.For(actor.Gameworld);
		var skill = Skill(actor);
		if (skill is not null && !actor.HasTrait(skill)) skill = null;
		var bonus = rules.Expertise(actor, item);
		Outcome outcome;
		if (physical)
		{
			if (skill is not null) bonus += Math.Clamp(actor.TraitValue(skill) / 4.0, 0, 10);
			outcome = actor.Gameworld.GetCheck(CheckType.AppraiseItemCheck)
				.Check(actor, difficulty, item, customParameters: [(CheckEvaluationContext.FlatBonusParameterName, bonus)]).Outcome;
		}
		else
		{
			if (rules.Intelligence != 0 && actor.Gameworld.Traits.Get(rules.Intelligence) is { } aptitude)
				bonus += Math.Max(0, actor.TraitValue(aptitude) * 2);
			outcome = actor.Gameworld.GetCheck(CheckType.CommercialAppraisalCheck)
				.Check(actor, difficulty, skill, item, customParameters:
				[
					(CheckEvaluationContext.FlatBonusParameterName, bonus),
					(CheckEvaluationContext.ParameterName, new CheckEvaluationContext(rules.Ceiling, Difficulty.Automatic))
				]).Outcome;
		}

		var judgement = new AppraisalJudgement(actor, sample, outcome, (decimal)RandomUtilities.DoubleRandom(-1, 1),
			RuntimeClock.UtcNow + rules.Retention);
		actor.AddEffect(judgement, rules.Retention);
		return judgement;
	}

	internal static bool PhysicalInspection(ICharacter actor, IGameItem item, Difficulty difficulty, string purpose)
	{
		if (actor.IsAdministrator()) return true;
		if (!actor.Gameworld.GetStaticBool("AppraisalEnabled"))
			return actor.Gameworld.GetCheck(CheckType.AppraiseItemCheck).Check(actor, difficulty, item).IsPass();
		return Inspect(actor, item, $"{purpose}/{item.Id}", difficulty, true).Result >= Outcome.MinorPass;
	}

	internal static Difficulty Detection(FalseQuality? claim, ItemQuality actual)
	{
		if (claim is null) return Difficulty.Normal;
		if (claim.DetectionDifficulty is Difficulty.Automatic or Difficulty.Impossible) return claim.DetectionDifficulty;
		var gap = Math.Abs((int)claim.RepresentedQuality - (int)actual);
		return (Difficulty)Math.Max((int)Difficulty.Trivial, (int)claim.DetectionDifficulty - gap / 3);
	}

	public static void AppendEvaluation(StringBuilder sb, ICharacter actor, IGameItem item, double? mass = null)
	{
		if (actor.Currency is null || !CanAssess(actor)) return;
		WriteEstimate(sb, actor, item, false, mass);
	}

	private static Estimate? WriteEstimate(StringBuilder sb, ICharacter actor, IGameItem item, bool deliberate, double? mass)
	{
		var money = item.IsItemType<ICurrencyPile>();
		var claim = item.EffectsOfType<FalseQuality>().FirstOrDefault();
		var admin = actor.IsAdministrator();
		var rules = AppraisalRules.For(actor.Gameworld);
		var sample = Sample(item);
		var assessment = deliberate && !admin && !money && (claim is not null || rules.UnitPrice(item) is not null)
			? Inspect(actor, item, sample, Detection(claim, item.Quality), false) : Recall(actor, sample);

		if (claim is not null)
		{
			if (deliberate && assessment?.Result >= Outcome.Pass) claim.Recognise(actor);
			if (claim.RecognisedBy(actor))
			{
				sb.AppendLine($"Presented as {claim.RepresentedQuality.Describe().ColourName()} quality, the workmanship is actually {item.Quality.Describe().ColourValue()}.");
				if (admin) sb.AppendLine(claim.Describe(actor));
				if (assessment?.Result == Outcome.MajorPass)
					sb.AppendLine(claim.HasOutwardSkin
						? "Closer examination shows a misleading finish over the original work."
						: "The finish gives a misleading impression of the workmanship.");
				if (deliberate) CommercialDiscovery.Inspect(actor, item, claim, sb);
			}
			else if (assessment?.Result == Outcome.MinorPass)
			{
				sb.AppendLine("Something about the finish seems out of keeping with the workmanship.");
			}
		}

		if (deliberate && assessment?.Result == Outcome.MajorFail)
			sb.AppendLine("You feel sure of the apparent workmanship, but cannot put a precise price on it.");
		if (Reference(item, item.ApparentQuality(actor), rules, actor.Currency.BaseCurrencyToGlobalBaseCurrencyConversion, mass) is not { } basis)
		{
			sb.AppendLine("You have no sound reference for its ordinary value.");
			return null;
		}

		var range = money || admin ? new Estimate(basis, basis) :
			Range(basis, assessment?.Result ?? Outcome.MinorFail, assessment?.Skew ?? 0m);
		if (range is null)
		{
			sb.AppendLine("You cannot put a reliable value on it.");
			return null;
		}

		var label = money ? "Face value" : admin ? "Ordinary reference value" :
			assessment is null ? "Very rough ordinary value" :
			assessment.Result <= Outcome.MinorFail ? "Uncertain ordinary value" : "Estimated ordinary value";
		sb.AppendLine($"{label} {range.Value.Describe(actor.Currency)}.");
		return range;
	}

	internal static void AppendWeighedGoods(StringBuilder output, ICharacter actor, IEnumerable<IGameItem> stock,
		IMerchandise merchandise, double mass, bool deliberate)
	{
		// Follow the same allocation order as BuyCommodityWeightFromStockedItems without splitting anything.
		var portions = new List<(IGameItem Item, double Weight)>();
		foreach (var item in stock)
		{
			if (item.GetItemType<ICommodity>() is not { } pile || !merchandise.IsMerchandiseForCommodity(pile)) continue;
			var weight = Math.Min(mass, pile.Weight);
			if (weight <= 0.0) continue;
			portions.Add((item, weight));
			mass -= weight;
			if (mass <= 0.0) break;
		}

		if (portions.Count == 0 || mass > 0.000001) return;
		if (portions.Count == 1)
		{
			WriteEstimate(output, actor, portions[0].Item, deliberate, portions[0].Weight);
			return;
		}

		var total = new Estimate();
		foreach (var (item, weight) in portions)
		{
			if (WriteEstimate(new StringBuilder(), actor, item, false, weight) is not { } range)
			{
				output.AppendLine("You cannot put a reliable value on the whole purchase.");
				return;
			}

			total += range;
		}

		output.AppendLine($"Rough ordinary value for that weight {total.Describe(actor.Currency)}.");
	}

	internal static bool CanInspectContents(ICharacter actor, IGameItem item, IContainer container) =>
		actor.IsAdministrator() || container.Transparent || item.GetItemType<IOpenable>()?.IsOpen == true ||
		container is IOpenable { IsOpen: true };

	internal static string Describe(ICharacter actor, IEnumerable<IGameItem> roots, bool deliberate, bool publicSample = false,
		double? mass = null)
	{
		var sb = new StringBuilder();
		var seen = new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
		var subtotal = new Estimate();
		var valued = 0;
		void Visit(IGameItem item, int depth)
		{
			if ((!publicSample || depth > 0) && !actor.CanSee(item) || !seen.Add(item)) return;
			var flags = publicSample && depth == 0 ? PerceiveIgnoreFlags.IgnoreLoadThings | PerceiveIgnoreFlags.IgnoreCanSee : PerceiveIgnoreFlags.None;
			sb.Append(' ', depth * 2).AppendLine(item.HowSeen(actor, flags: flags).Fullstop());
			if (publicSample && depth == 0 && item.GetItemType<ITreatment>() is { } treatment)
			{
				sb.AppendLine(TreatmentStock(item, treatment, actor));
			}
			if (WriteEstimate(sb, actor, item, deliberate && depth == 0, mass) is { } estimate)
			{
				subtotal += estimate;
				valued++;
			}
			if (publicSample || item.GetItemType<IContainer>() is not { } container || !CanInspectContents(actor, item, container)) return;
			foreach (var child in container.Contents) Visit(child, depth + 1);
		}

		foreach (var root in roots) Visit(root, 0);
		if (seen.Count == 0) return "You cannot see anything to appraise.";
		if (seen.Count > 1 && valued > 0)
			sb.AppendLine(valued < seen.Count ? $"Subtotal for valued items only {subtotal.Describe(actor.Currency)}." :
				$"Total for visible items {subtotal.Describe(actor.Currency)}.");
		if (!deliberate) sb.AppendLine("Use " + "appraise <item>".ColourCommand() + " to examine one item more closely.");
		sb.AppendLine("These are estimates of ordinary worth. A buyer may offer different terms.");
		return sb.ToString();
	}

	internal static string TreatmentStock(IGameItem item, ITreatment supply, IPerceiver voyeur)
	{
		if (!supply.IsValidStock || item.GetItemType<IStackable>() is not null ||
		    item.GetItemTypes<ITreatment>().Skip(1).Any() ||
		    supply.MaximumUses <= 0 || supply.UsesRemaining < 0 || supply.UsesRemaining > supply.MaximumUses)
			return "A finite treatment balance cannot be verified.";
		return $"Treatment stock {supply.UsesRemaining.ToString("N0", voyeur).ColourValue()} of {supply.MaximumUses.ToString("N0", voyeur).ColourValue()} uses.";
	}
}
