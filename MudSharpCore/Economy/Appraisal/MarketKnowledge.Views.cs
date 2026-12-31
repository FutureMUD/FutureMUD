#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Appraisal;

internal static partial class MarketKnowledge
{
	internal static string AgeText(ICharacter reader, IMarket market)
	{
		if (Memory(reader)?.Get(market.Id) is not { } known || !MarketClock.TryGet(market, reader, out var clock) ||
		    !clock.Compatible(known.Survey))
		{
			return "Unsurveyed";
		}

		var days = clock.DaysSince(known.Survey);
		var when = days < 0.01m ? "just now" : $"{days.ToString("N2", reader)} game days ago";
		return $"{known.Source.DescribeEnum()} · {when}";
	}

	internal static string Known(ICharacter actor)
	{
		var markets = VisibleMarkets(actor);
		var sb = new StringBuilder("Your market knowledge".ColourName());
		var memory = Memory(actor);
		foreach (var market in markets)
		{
			var survey = memory?.Get(market.Id)?.Survey;
			var grade = MarketClock.TryGet(market, actor, out var clock)
				? clock.Base(survey) : Difficulty.Impossible;
			sb.AppendLine();
			sb.Append($"{market.Name.ColourName()} · {AgeText(actor, market)} · {grade.DescribeEnum(true).ColourValue()}");
			if (survey is { } stamp && clock.Compatible(stamp) &&
			    MarketClock.SurveyDate(stamp, market.EconomicZone.FinancialPeriodReferenceCalendar,
				    market.EconomicZone.FinancialPeriodReferenceClock) is { } date)
			{
				sb.Append($" ({stamp.Stage.DescribeEnum(true)} on {date})");
			}

			if (memory?.Scouting is { } work && work.MarketId == market.Id)
			{
				sb.AppendLine();
				sb.Append(ScoutingStatus(actor, market, work));
			}
			else if (MarketKnowledgeRules.For(actor.Gameworld).Get(market).Local(actor, market))
			{
				sb.Append($" · {$"appraise market scout \"{market.Name}\"".ColourCommand()}");
			}
		}

		if (markets.Count == 0)
		{
			sb.AppendLine();
			sb.Append("Visit a participating market and use " + "appraise market scout <market>".ColourCommand() +
			          ", or read a market report.");
		}

		return sb.ToString();
	}

	internal static string Outlook(ICharacter viewer, IMarket market)
	{
		var now = market.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		var coverage = MarketKnowledgeRules.For(viewer.Gameworld).Get(market);
		var text = new StringBuilder($"Conditions in {market.Name.ColourName()} · {AgeText(viewer, market)}");
		var count = 0;
		foreach (var entry in coverage.Notices)
		{
			if (entry.Local && !coverage.Local(viewer, market))
			{
				continue;
			}

			switch (entry.Kind)
			{
				case MarketNotice.Influence:
					var influence = viewer.Gameworld.MarketInfluences.Get(entry.Id);
					if (influence?.Market?.Id != market.Id ||
					    influence.CharacterKnowsAboutInfluenceProg is not { } visibility ||
					    !string.IsNullOrWhiteSpace(visibility.CompileError) ||
					    visibility.ReturnType != ProgVariableTypes.Boolean ||
					    !influence.Applies(null, now) || !influence.CharacterKnowsAboutInfluence(viewer))
					{
						continue;
					}

					text.AppendLine();
					text.Append(entry.Label);
					count++;
					break;
				case MarketNotice.Population:
					var population = viewer.Gameworld.MarketPopulations.Get(entry.Id);
					if (population?.Market?.Id != market.Id)
					{
						continue;
					}

					var band = population.CurrentStressPoint?.Name ?? "No active stress band";
					text.AppendLine();
					text.Append($"{entry.Label.ColourName()} · {band} ({population.CurrentStress.ToString("P1", viewer).ColourValue()} stress)");
					count++;
					break;
			}
		}

		if (count == 0)
		{
			text.AppendLine();
			text.Append("There is no public news you can discern here.");
		}

		return text.ToString();
	}

	internal static string Prices(ICharacter viewer, IMarket market, string category)
	{
		var lines = market.MarketCategories
			.Where(x => string.IsNullOrWhiteSpace(category) || x.Name.Contains(category, StringComparison.OrdinalIgnoreCase) ||
			            x.Id.ToString(viewer) == category)
			.OrderBy(x => x.Name)
			.Select(x =>
			{
				var factor = market.PriceMultiplierForCategory(x);
				var difference = factor - 1m;
				var relative = difference == 0m ? "at base" :
					$"{Math.Abs(difference).ToString("P1", viewer)} {(difference > 0m ? "above" : "below")} base";
				return new List<string> { x.Name, $"×{factor.ToString("N3", viewer)}", relative };
			}).ToList();
		if (lines.Count == 0)
		{
			return "There are no matching market categories.";
		}

		return $"Price trends in {market.Name.ColourName()} · {AgeText(viewer, market)}\n" +
		       StringUtilities.GetTextTable(lines, new[] { "Category", "Factor", "Compared to base" }, viewer,
			       Telnet.Green) + "\nIndividual shops may set different terms.";
	}
}
