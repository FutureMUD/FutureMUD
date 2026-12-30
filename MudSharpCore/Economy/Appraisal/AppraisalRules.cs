#nullable enable
using System.Runtime.CompilerServices;
using System.Xml;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Appraisal;

/// <summary>Prices are global base units. Merchandise-specific rules take precedence over shop defaults.</summary>
internal sealed class AppraisalRules
{
	private sealed class Cache
	{
		public string? Source;
		public AppraisalRules? Rules;
	}

	private static readonly ConditionalWeakTable<IFuturemud, Cache> _cache = new();
	private readonly Dictionary<(long Material, long Tag), decimal> _commodities = [];
	private readonly Dictionary<long, decimal?> _references = [];
	private readonly List<(long Trait, long Prototype, long Material, long Tag, long Tool)> _specialists = [];
	private readonly Dictionary<(long Shop, long Merchandise), PurchasingRule> _shops = [];
	public long Intelligence { get; private init; }
	public double Ceiling { get; private init; } = 85.0;
	public double ExpertiseCap { get; private init; } = 5.0;
	public decimal QualityStep { get; private init; } = 0.1m;
	public decimal ConditionEffect { get; private init; } = 1m;
	public TimeSpan Retention { get; private init; } = TimeSpan.FromHours(6);
	public string? Error { get; private init; }
	public int CommodityCount => _commodities.Count;
	public int ReferenceCount => _references.Count;
	public int SpecialistCount => _specialists.Count;
	public int ShopCount => _shops.Count;

	public static AppraisalRules For(IFuturemud world)
	{
		var entry = _cache.GetOrCreateValue(world);
		var source = world.GetStaticConfiguration("AppraisalRules");
		lock (entry)
		{
			if (entry.Rules is not null && entry.Source == source) return entry.Rules;
			entry.Source = source;
			return entry.Rules = Parse(source);
		}
	}

	internal static AppraisalRules Parse(string? source)
	{
		try
		{
			var root = XElement.Parse(source ?? "");
			if (root.Name != "Appraisal") throw new FormatException("Expected an Appraisal root.");
			var rules = new AppraisalRules
			{
				Intelligence = Id(root, "intelligence", true),
				Ceiling = (double)Number(root, "ceiling", 85m, 0m, 100m),
				ExpertiseCap = (double)Number(root, "expertise", 5m, 0m, 15m),
				QualityStep = Number(root, "step", 0.1m, 0m, 1m),
				ConditionEffect = Number(root, "condition", 1m, 0m, 1m),
				Retention = TimeSpan.FromHours((double)Number(root, "hours", 6m, 0.05m, 720m))
			};

			foreach (var row in root.Elements())
			{
				switch (row.Name.LocalName)
				{
					case "Commodity":
						var basis = Number(row, "mass", 1000m, 0.000001m, 1e12m);
						var price = Number(row, "value", -1m, 0m, 1e12m);
						rules._commodities.Add((Id(row, "material"), Id(row, "tag", true)), price / basis);
						break;
					case "Item":
						rules._references.Add(Id(row, "prototype"), (bool?)row.Attribute("exclude") == true
							? null : Number(row, "value", -1m, 0m, 1e12m));
						break;
					case "Expertise":
						var proto = Id(row, "prototype", true);
						var material = Id(row, "material", true);
						var tag = Id(row, "tag", true);
						if (proto == 0 && material == 0 && tag == 0)
							throw new FormatException("Expertise needs a prototype, material or tag.");
						rules._specialists.Add((Id(row, "trait"), proto, material, tag, Id(row, "tool", true)));
						break;
					case "Shop":
						rules._shops.Add((Id(row, "id"), Id(row, "merchandise", true)), new PurchasingRule(
							Grade(row, "minimum", ItemQuality.Terrible), Grade(row, "reference", ItemQuality.Standard),
							Number(row, "step", 0.1m, 0m, 1m), (int)Number(row, "inspection", 0m, 0m, 100m),
							(bool?)row.Attribute("refuse") ?? true));
						break;
					default: throw new FormatException($"Unknown appraisal rule {row.Name}.");
				}
			}

			return rules;
		}
		catch (Exception ex) when (ex is XmlException or FormatException or ArgumentException or OverflowException)
		{
			return new AppraisalRules { Error = ex.Message };
		}
	}

	private static ItemQuality Grade(XElement row, string key, ItemQuality fallback) =>
		row.Attribute(key) is not { } attr ? fallback :
		Enum.TryParse<ItemQuality>(attr.Value, true, out var grade) && Enum.IsDefined(grade)
			? grade : throw new FormatException($"Invalid {key} quality.");

	private static long Id(XElement row, string key, bool optional = false) =>
		row.Attribute(key) is null && optional ? 0 : (long?)row.Attribute(key) is > 0 and var id
			? id : throw new FormatException($"Invalid or missing {key} in {row.Name}.");

	private static decimal Number(XElement row, string key, decimal fallback, decimal min, decimal max)
	{
		var number = (decimal?)row.Attribute(key) ?? fallback;
		return number >= min && number <= max ? number : throw new FormatException($"Invalid {key} in {row.Name}.");
	}

	internal string Describe(ICharacter actor)
	{
		var world = actor.Gameworld;
		var skill = CommercialAppraisal.Skill(actor);
		var progId = world.GetStaticLong("AppraisalDiscoveryProg");
		var prog = progId > 0 ? world.FutureProgs.Get(progId) : null;
		var sb = new StringBuilder();
		sb.AppendLine($"Commercial appraisal enabled {world.GetStaticBool("AppraisalEnabled").ToColouredString()}");
		sb.AppendLine($"Skill {skill?.Name.ColourName() ?? "Unbound".ColourError()}, training required {world.GetStaticBool("AppraiseCommandRequiresSkill").ToColouredString()}");
		sb.AppendLine(progId == 0 ? "Purchase reporting is disabled." :
			prog is not null && prog.ReturnType == ProgVariableTypes.Boolean && prog.MatchesParameters(CommercialDiscovery.Signature)
				? $"Purchase reports go to {prog.FunctionName.ColourName()} (#{progId.ToString("N0", actor)})."
				: $"The discovery prog #{progId.ToString("N0", actor)} is missing or has the wrong signature.".ColourError());
		if (Error is not null)
		{
			sb.AppendLine($"Invalid AppraisalRules. {Error}".ColourError());
			return sb.ToString();
		}

		sb.AppendLine($"Assessments last {Retention.Describe(actor).ColourValue()}. Base ceiling {Ceiling.ToString("N2", actor).ColourValue()}, expertise cap {ExpertiseCap.ToString("N2", actor).ColourValue()}.");
		sb.AppendLine($"Item overrides {ReferenceCount.ToString("N0", actor).ColourValue()}, commodity rates {CommodityCount.ToString("N0", actor).ColourValue()}, expertise rules {SpecialistCount.ToString("N0", actor).ColourValue()}, purchasing rules {ShopCount.ToString("N0", actor).ColourValue()}.");
		return sb.ToString();
	}

	public decimal? UnitPrice(IGameItem item)
	{
		if (Error is not null) return null;
		if (item.GetItemType<ICommodity>() is { } pile)
		{
			if (_commodities.TryGetValue((pile.Material.Id, pile.Tag?.Id ?? 0), out var price)) return price;
			return _commodities.TryGetValue((pile.Material.Id, 0), out price) ? price : null;
		}

		if (_references.TryGetValue(item.Prototype.Id, out var basis)) return basis;
		var cost = item.Prototype.CostInBaseCurrency;
		return cost > 0m ? cost : null;
	}

	public double Expertise(ICharacter actor, IGameItem item)
	{
		var best = 0.0;
		foreach (var rule in _specialists)
		{
			if (rule.Prototype != 0 && rule.Prototype != item.Prototype.Id ||
			    rule.Material != 0 && rule.Material != (item.GetItemType<ICommodity>()?.Material ?? item.Material)?.Id ||
			    rule.Tag != 0 && rule.Tag != item.GetItemType<ICommodity>()?.Tag?.Id &&
			    (actor.Gameworld.Tags.Get(rule.Tag) is not { } tag || !item.IsA(tag)) ||
			    rule.Tool != 0 && !actor.Body.HeldItems.Any(x => x.Prototype.Id == rule.Tool))
				continue;
			var skill = actor.Gameworld.Traits.Get(rule.Trait);
			if (skill is not null && actor.HasTrait(skill)) best = Math.Max(best, actor.TraitValue(skill));
		}

		return Math.Min(ExpertiseCap, best / 4.0);
	}

	public PurchasingRule? Purchasing(long shop, long merchandise) =>
		_shops.GetValueOrDefault((shop, merchandise)) ?? _shops.GetValueOrDefault((shop, 0));
}

internal sealed record PurchasingRule(ItemQuality Minimum, ItemQuality Reference, decimal Step, int Inspection, bool Refuse)
{
	// A buyer examining the same dressing gets the same answer across payment methods, sellers and restarts.
	public bool Detects(Guid impression, long shopId, Difficulty difficulty, int gap)
	{
		if (Inspection == 0 || difficulty == Difficulty.Impossible) return false;
		if (difficulty == Difficulty.Automatic) return true;
		var chance = Math.Clamp(Inspection + ((int)Difficulty.Normal - (int)difficulty) * 10 +
		                        Math.Max(0, gap - 1) * 5, 0, 100);
		var sample = BitConverter.ToUInt32(impression.ToByteArray()) ^ unchecked((uint)shopId * 2654435761u);
		return sample % 100 < chance;
	}

	public decimal Multiplier(ItemQuality quality) =>
		Math.Clamp(1m + ((int)quality - (int)Reference) * Step, 0m, 2m);
}
