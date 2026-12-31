#nullable enable
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Appraisal;

internal static partial class MarketKnowledge
{
	internal static string BuilderSummary(ICharacter actor, IMarket market)
	{
		var world = actor.Gameworld;
		var rules = MarketKnowledgeRules.For(world);
		if (rules.Error is not null)
		{
			return $"Invalid MarketKnowledgeRules. {rules.Error}".ColourError();
		}

		var coverage = rules.Get(market);
		var sb = new StringBuilder($"Market knowledge: {coverage.Enabled.ToColouredString()} " +
		                           $"(game-wide {Enabled(world).ToColouredString()})");
		sb.AppendLine();
		sb.AppendLine($"Scouting zone: {coverage.Zone(market)?.Name.ColourName() ?? "Unavailable".ColourError()}" +
		              (coverage.ZoneId == 0 ? " (economic zone default)" : " (override)"));
		sb.AppendLine($"Scouting project: #{world.GetStaticLong("MarketScoutingProjectId").ToString(actor)} · " +
		              $"Decay: {world.GetStaticConfiguration("MarketKnowledgeDecayStagesPerDay")} stages per game day");
		if (coverage.Enabled && !MarketClock.TryGet(market, actor, out _))
		{
			sb.AppendLine("Check this market's clock and the global decay setting.".ColourError());
		}

		var index = new MarketPublicationIndex(actor, rules);
		foreach (var notice in coverage.Notices)
		{
			var name = notice.Kind switch
			{
				MarketNotice.Shop when world.Shops.Get(notice.Id) is IPermanentShop shop &&
				                       shop.MarketForPricingPurposes == market => shop.Name,
				MarketNotice.Room => world.Rooms.Get(notice.Id)?.Name,
				MarketNotice.Population when world.MarketPopulations.Get(notice.Id) is { } population &&
				                             population.Market == market => population.Name,
				MarketNotice.Influence when world.MarketInfluences.Get(notice.Id) is { } influence &&
				                            influence.Market == market => influence.Name,
				_ => null
			};
			sb.AppendLine($"  {notice.Kind.DescribeEnum()} #{notice.Id.ToString(actor)} " +
			              $"{name?.ColourName() ?? "Missing or unlinked".ColourError()} · " +
			              (notice.Local ? "local only" : "published") +
			              (notice.Label.Length == 0 ? "" : $" · {notice.Label}"));
		}

		if (coverage.Notices.Count == 0)
		{
			sb.AppendLine("No published shops, receiving sites or news.");
		}

		if (index.AmbiguousRooms.Any())
		{
			sb.AppendLine($"Receiving rooms assigned to multiple markets are excluded: {index.AmbiguousRooms.Select(x => x.ToString(actor)).ListToString()}".ColourError());
		}

		return sb.ToString().TrimEnd();
	}

	internal static bool Configure(ICharacter actor, IMarket market, string option, StringStack args)
	{
		var world = actor.Gameworld;
		var rules = MarketKnowledgeRules.For(world);
		if (rules.Error is not null)
		{
			actor.Send($"Repair the current MarketKnowledgeRules setting first. {rules.Error}");
			return false;
		}

		var coverage = rules.Get(market);
		switch (option)
		{
			case "knowledge":
				if (!args.SafeRemainingArgument.EqualToAny("on", "off"))
				{
					actor.Send("Use market set knowledge on or market set knowledge off.");
					return false;
				}

				coverage = coverage with { Enabled = args.SafeRemainingArgument.EqualTo("on") };
				if (coverage.Enabled && (coverage.Zone(market) is null || !MarketClock.TryGet(market, actor, out _)))
				{
					actor.Send("Check the market's scouting zone, reference clock, calendar and game-wide decay before enabling it.");
					return false;
				}

				break;
			case "scoutingzone":
				var reset = args.SafeRemainingArgument.EqualTo("default");
				var zone = reset ? market.EconomicZone.ZoneForTimePurposes : world.Zones.GetByIdOrName(args.SafeRemainingArgument);
				if (zone is null || args.IsFinished)
				{
					actor.Send("Which physical zone should scouts work in? Use default for the economic zone's timekeeping zone.");
					return false;
				}

				coverage = coverage with { ZoneId = reset ? 0 : zone.Id };
				break;
			case "publish":
				if (!TryPublication(actor, market, rules, coverage, args, out var updated, out var error))
				{
					actor.Send(error);
					return false;
				}

				coverage = updated;
				break;
			default:
				return false;
		}

		rules.Save(world, coverage);
		actor.Send(BuilderSummary(actor, market));
		return true;
	}

	private static bool TryPublication(ICharacter actor, IMarket market, MarketKnowledgeRules rules, MarketCoverage coverage,
		StringStack args, out MarketCoverage updated, out string error)
	{
		updated = coverage;
		error = "Use market set publish shop|room <id> remote|local|off or market set publish population|influence <id> <public wording>|off.";
		var word = args.PopSpeech();
		if (!Enum.TryParse<MarketNotice>(word, true, out var kind) || !kind.ToString().EqualTo(word) ||
		    !long.TryParse(args.PopSpeech(), out var id) || id <= 0 || args.IsFinished)
		{
			return false;
		}

		var label = args.SafeRemainingArgument.Trim();
		if (label.EqualTo("off"))
		{
			updated = coverage.Set(kind, id, null);
			return true;
		}

		var isSite = kind is MarketNotice.Room or MarketNotice.Shop;
		if (string.IsNullOrWhiteSpace(label) || isSite && !label.EqualToAny("local", "remote"))
		{
			return false;
		}

		var world = actor.Gameworld;
		switch (kind)
		{
			case MarketNotice.Shop:
				if (world.Shops.Get(id) is not IPermanentShop shop || shop.MarketForPricingPurposes != market ||
				    !shop.ShopfrontRooms.Any())
				{
					error = "Select a permanent shop with a public shopfront that uses this market for its prices.";
					return false;
				}

				break;
			case MarketNotice.Room:
				if (world.Rooms.Get(id) is null || rules.Published.Any(x => x.MarketId != market.Id &&
					    x.Notices.Any(n => n.Kind == MarketNotice.Room && n.Id == id)))
				{
					error = "Select a receiving room that exists and has no other published market.";
					return false;
				}

				break;
			case MarketNotice.Population:
				if (world.MarketPopulations.Get(id)?.Market != market)
				{
					error = "Select a population belonging to this market.";
					return false;
				}

				break;
			case MarketNotice.Influence:
				if (world.MarketInfluences.Get(id) is not { } influence || influence.Market != market ||
				    influence.CharacterKnowsAboutInfluenceProg is not { } prog || prog.ReturnType != ProgVariableTypes.Boolean ||
				    !string.IsNullOrWhiteSpace(prog.CompileError))
				{
					error = "Choose an influence in this market with a working visibility prog.";
					return false;
				}

				break;
		}

		updated = coverage.Set(kind, id, new MarketPublication(kind, id, isSite && label.EqualTo("local"), isSite ? "" : label));
		return true;
	}
}
