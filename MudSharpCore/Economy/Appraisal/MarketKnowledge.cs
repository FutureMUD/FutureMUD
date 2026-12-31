#nullable enable
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using MudSharp.Body.Traits;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Appraisal;

internal enum MarketQuestion
{
	Outlook,
	Author,
	Offer,
	Route
}

/// <summary>Common rules for player queries, scouting, staff, FutureProg and transferable reports.</summary>
internal static partial class MarketKnowledge
{
	internal static bool Enabled(IFuturemud world) => world.GetStaticBool("MarketKnowledgeEnabled");

	internal static MarketKnowledgeEffect? Memory(ICharacter actor) =>
		(actor.Identity as ICharacter ?? actor).EffectsOfType<MarketKnowledgeEffect>().FirstOrDefault();

	private static MarketKnowledgeEffect Remember(ICharacter actor)
	{
		var owner = actor.Identity as ICharacter ?? actor;
		var memory = Memory(actor);
		if (memory is not null)
		{
			return memory;
		}

		memory = new MarketKnowledgeEffect(owner);
		owner.AddEffect(memory);
		return memory;
	}

	internal static IReadOnlyList<IMarket> VisibleMarkets(ICharacter actor)
	{
		var rules = MarketKnowledgeRules.For(actor.Gameworld);
		var memory = Memory(actor);
		return actor.Gameworld.Markets
			.Where(x => rules.Includes(x) &&
			            (memory?.Get(x.Id) is not null || memory?.Scouting?.MarketId == x.Id || rules.Get(x).Local(actor, x)))
			.OrderBy(x => x.Name)
			.ToArray();
	}

	internal static bool TryResolve(IEnumerable<IMarket> markets, string text, [NotNullWhen(true)] out IMarket? market,
		out string error)
	{
		market = null;
		if (string.IsNullOrWhiteSpace(text))
		{
			error = "Specify a market. Try 'appraise market known'.";
			return false;
		}

		var numeric = long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var id);
		var matches = markets.Where(x => numeric ? x.Id == id : x.Name.EqualTo(text)).ToArray();
		if (!numeric && matches.Length == 0)
		{
			matches = markets.Where(x => x.Name.StartsWith(text, StringComparison.InvariantCultureIgnoreCase)).ToArray();
		}

		if (matches.Length != 1)
		{
			error = matches.Length == 0
				? "You know of no such market. Try 'appraise market known'."
				: $"Which market do you mean? {matches.Take(8).Select(x => x.Name.ColourName()).ListToString()}" +
				  (matches.Length > 8 ? " (and others, narrow the name or use an ID)" : string.Empty);
			return false;
		}

		market = matches[0];
		error = string.Empty;
		return true;
	}

	internal static bool TryDifficulty(string? text, out Difficulty stage)
	{
		stage = Difficulty.Impossible;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}

		var name = text.Trim();
		foreach (var difficulty in Enum.GetValues<Difficulty>())
		{
			if (difficulty.ToString().EqualTo(name) || difficulty.DescribeEnum(true).EqualTo(name) ||
			    ((int)difficulty).ToString(CultureInfo.InvariantCulture) == name)
			{
				stage = difficulty;
				return true;
			}
		}

		return false;
	}

	// Null timestamp is reserved for the explicit "now" command and the short prog overload.
	internal static bool TrySet(ICharacter? target, IMarket? market, MudDateTime? timestamp, Difficulty difficulty,
		out Difficulty effective, out string error)
	{
		effective = Difficulty.Impossible;
		error = "The character, market or difficulty is invalid.";
		if (target is null || market is null || !Enum.IsDefined(difficulty) ||
		    CharacterInstanceIdentityComparer.IdentityId(target) <= 0 || target.Gameworld.Markets.Get(market.Id) != market)
		{
			return false;
		}

		if (!Enabled(target.Gameworld) || !MarketKnowledgeRules.For(target.Gameworld).Includes(market))
		{
			error = "Market knowledge is disabled for that market.";
			return false;
		}

		if (!MarketClock.TryGet(market, target, out var clock))
		{
			error = "Check the market's calendar, clock and game-wide decay setting.";
			return false;
		}

		var survey = clock.Stamp(difficulty);
		if (timestamp is not null)
		{
			error = "Use a valid time on this market's calendar and clock, no later than now.";
			if (timestamp.Calendar?.Id != clock.CalendarId || timestamp.Clock?.Id != clock.ClockId)
			{
				return false;
			}

			try
			{
				var instant = MudInstant.FromMudDateTime(timestamp);
				if (instant.IsNever || instant.Ticks > clock.Now)
				{
					return false;
				}

				survey = survey with { Ticks = instant.Ticks };
			}
			catch (Exception e) when (e is ArgumentException or OverflowException)
			{
				return false;
			}
		}

		effective = clock.Base(survey);
		Remember(target).Record(survey, SurveySource.Assigned);
		error = string.Empty;
		return true;
	}

	internal static bool CanTrade(ICharacter actor, out string error) =>
		CheckFor(actor, true, out _, out _, out error);

	private static bool CheckFor(ICharacter actor, bool requireTraining, [NotNullWhen(true)] out ICheck? check,
		out ITraitDefinition? skill, out string error)
	{
		check = null;
		skill = CommercialAppraisal.Skill(actor);
		if (skill is null)
		{
			error = "The Appraisal skill has not been configured.";
			return false;
		}

		if (!actor.HasTrait(skill))
		{
			if (requireTraining)
			{
				error = $"You need training in {skill.Name.ColourName()} to do that.";
				return false;
			}

			skill = null;
		}
		else if (!(actor.TraitValue(skill) > 0.0))
		{
			// Suppressing a possessed skill cannot buy a second attempt through the untrained check.
			error = $"You cannot use your training in {skill.Name.ColourName()} right now.";
			return false;
		}

		var type = skill is null ? CheckType.MarketOutlookCheck : CheckType.MarketAppraisalCheck;
		check = actor.Gameworld.GetCheck(type);
		var requiredMode = skill is null ? FailIfTraitMissingType.DoNotFail : FailIfTraitMissingType.FailIfAnyMissing;
		if (check is null || check.Type != type || check.ImproveTraits || check.CanTraitBranchIfMissing ||
		    check.FailIfTraitMissing != requiredMode || string.IsNullOrEmpty(check.StandardRollProfile) ||
		    string.IsNullOrWhiteSpace(check.TargetNumberExpression?.OriginalFormulaText))
		{
			error = "This market check has not been configured correctly.";
			return false;
		}

		if (check.WouldBeAbjectFailure(actor, skill))
		{
			error = "You lack the skills to make this assessment.";
			return false;
		}

		error = string.Empty;
		return true;
	}

	internal static bool Assess(ICharacter actor, IMarket market, MarketQuestion question, out string error,
		bool preview = false)
	{
		error = $"You need more recent news of {market.Name.ColourName()}. Scout there or read a better report.";
		if (!Enabled(actor.Gameworld) || !MarketKnowledgeRules.For(actor.Gameworld).Includes(market) ||
		    Memory(actor) is not { } memory || memory.Get(market.Id) is not { } known ||
		    !MarketClock.TryGet(market, actor, out var clock))
		{
			return false;
		}

		var basic = clock.Base(known.Survey);
		var stage = basic.StageUp(question switch { MarketQuestion.Offer => 1, MarketQuestion.Route => 2, _ => 0 });
		if (stage == Difficulty.Impossible || !CheckFor(actor, question != MarketQuestion.Outlook,
			    out var check, out var skill, out error))
		{
			return false;
		}

		if (preview)
		{
			return true;
		}

		var attempt = skill is null ? known.Outlook : known.Merchant;
		var definition = $"{(int)check.Type}/{check.Id}/{skill?.Id}/{check.CheckTemplateName}/{check.StandardRollProfile}/{check.TargetNumberExpression.OriginalFormulaText}";
		if (attempt is null || !attempt.ValidAt(clock.Now, definition))
		{
			var outcomes = check.CheckAgainstAllDifficulties(actor, basic, skill);
			var passes = 0;
			foreach (var (level, result) in outcomes)
			{
				if (level is >= Difficulty.Automatic and < Difficulty.Impossible &&
				    result is { IsAbjectFailure: false } && result.IsPass())
				{
					passes |= 1 << (int)level;
				}
			}

			var until = clock.Now > long.MaxValue - clock.Hour ? long.MaxValue : clock.Now + clock.Hour;
			attempt = new MarketAttempt(clock.Now, until, definition, passes);
			if (skill is null)
			{
				known.Outlook = attempt;
			}
			else
			{
				known.Merchant = attempt;
			}

			memory.Changed = true;
		}

		if (!attempt.Passed(stage) || question == MarketQuestion.Route && !attempt.Passed(basic.StageUp(1)))
		{
			var minutes = Math.Ceiling((attempt.Until - clock.Now) / (decimal)market.EconomicZone.FinancialPeriodReferenceClock.SecondsPerMinute);
			error = $"You cannot make that assessment of {market.Name.ColourName()} yet. Scout there, read a better report or reconsider in {minutes.ToString("N0", actor)} game minutes.";
			return false;
		}

		error = string.Empty;
		return true;
	}

	internal static bool TrySurveyForReport(ICharacter author, string marketName, bool preview, out MarketSurvey survey,
		out string error)
	{
		survey = default;
		error = "You have no usable survey of that market.";
		if (!Enabled(author.Gameworld) || string.IsNullOrWhiteSpace(marketName) ||
		    !TryResolve(VisibleMarkets(author), marketName, out var market, out error) ||
		    !Assess(author, market, MarketQuestion.Author, out error, preview) ||
		    Memory(author)?.Get(market.Id) is not { } known)
		{
			return false;
		}

		survey = known.Survey;
		return true;
	}

	internal static bool CanFinishReport(ICharacter author, MarketSurvey survey, out string error)
	{
		error = "The original survey is no longer usable.";
		if (!Enabled(author.Gameworld) || author.Gameworld.Markets.Get(survey.MarketId) is not { } market ||
		    !MarketKnowledgeRules.For(author.Gameworld).Includes(market) ||
		    !MarketClock.TryGet(market, author, out var clock) || clock.Base(survey) == Difficulty.Impossible)
		{
			return false;
		}

		return CheckFor(author, true, out _, out _, out error);
	}

	internal static bool ReadReport(ICharacter reader, MarketSurvey survey)
	{
		if (!Enabled(reader.Gameworld) || reader.Gameworld.Markets.Get(survey.MarketId) is not { } market ||
		    !MarketKnowledgeRules.For(reader.Gameworld).Includes(market) ||
		    !MarketClock.TryGet(market, reader, out var clock) ||
		    !clock.Improves(survey, Memory(reader)?.Get(market.Id)?.Survey))
		{
			return false;
		}

		Remember(reader).Record(survey, SurveySource.Report);
		return true;
	}
}
