#nullable enable
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.TimeAndDate;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string MarketAppraisalHelp = @"Use a dated survey or read a market report. A literal item named market can be appraised with #3appraise ""market""#0.

	#3appraise market known#0 - show your surveys, their age and current scouting work
	#3appraise market scout <market>#0 - use your personal project slot to scout in this zone
	#3appraise market <market>#0 - assess current influences and population stress
	#3appraise market prices <market> [category]#0 - compare category prices to base

With Appraisal training you can also use
	#3appraise market work <market|all>#0 - look for public supply work
	#3appraise market ware <market|all> item <item>#0 - find sources and outlets for a sample
	#3appraise market ware <market|all> [quantity or weight] <ware>#0 - look for a particular lot
	#3appraise market routes <market> <market> [quantity or weight] [ware]#0 - compare trade in both directions
	#3craft begin ""market report"" for <market>#0 - write a report from a survey

Use quotes for multiword names. Add #3page <number>#0 to work, ware and routes to see more results.
Reading a report preserves the survey date. Repeating an assessment reuses the same rolls for one game hour.";

	private static void AppraiseMarket(ICharacter actor, StringStack args)
	{
		var verb = args.Peek().ToLowerInvariant();
		switch (verb)
		{
			case "":
			case "help":
				actor.Send(MarketAppraisalHelp.SubstituteANSIColour());
				return;
			case "known":
				actor.Send(MarketKnowledge.Known(actor));
				return;
			case "work":
			case "ware":
			case "routes":
				args.PopSpeech();
				if (!MarketKnowledge.CanTrade(actor, out var reason))
				{
					actor.Send(reason);
					return;
				}

				MarketTradeDiscovery.Execute(actor, verb, args, MarketKnowledge.VisibleMarkets(actor),
					m => MarketKnowledge.Assess(actor, m, MarketQuestion.Offer, out _),
					m => MarketKnowledge.Assess(actor, m, MarketQuestion.Route, out _),
					m => MarketKnowledge.AgeText(actor, m),
					() => new MarketPublicationIndex(actor, MarketKnowledgeRules.For(actor.Gameworld)));
				return;
			case "prices":
			case "scout":
			case "outlook":
				args.PopSpeech();
				break;
		}

		var name = verb == "prices" ? args.PopSpeech() : args.SafeRemainingArgument;
		if (!MarketKnowledge.TryResolve(MarketKnowledge.VisibleMarkets(actor), name, out var market, out var error))
		{
			actor.Send(error);
			return;
		}

		if (verb == "scout")
		{
			actor.Send(MarketKnowledge.StartScouting(actor, market));
			return;
		}

		if (!MarketKnowledge.Assess(actor, market, MarketQuestion.Outlook, out error))
		{
			actor.Send(error);
			return;
		}

		actor.Send(verb == "prices"
			? MarketKnowledge.Prices(actor, market, args.SafeRemainingArgument)
			: MarketKnowledge.Outlook(actor, market));
	}

	private static ICharacter? MarketKnowledgeTarget(ICharacter actor, string name)
	{
		if (long.TryParse(name, out var id))
		{
			return id > 0 ? actor.Gameworld.TryGetCharacter(id, true) : null;
		}

		if (string.IsNullOrWhiteSpace(name))
		{
			return null;
		}

		var matches = actor.Gameworld.Characters
			.Where(x => x.Name.EqualTo(name) || x.PersonalName?.GetName(NameStyle.FullName).EqualTo(name) == true)
			.Select(CharacterInstanceIdentityComparer.IdentityId).ToHashSet();
		using (new FMDB())
		{
			matches.UnionWith(FMDB.Context.Characters.Where(x => x.Name == name).Select(x => x.Id).Take(2));
		}

		return matches.Count == 1 ? actor.Gameworld.TryGetCharacter(matches.Single(), true) : null;
	}

	private static void MarketKnowledgeAdmin(ICharacter actor, StringStack args, bool preview)
	{
		var market = actor.CombinedEffectsOfType<BuilderEditingEffect<IMarket>>().FirstOrDefault()?.EditingItem;
		if (market is null)
		{
			actor.Send("First select the market with " + "market edit <market>".ColourCommand() + ".");
			return;
		}

		var name = args.PopSpeech();
		var target = MarketKnowledgeTarget(actor, name);
		if (target is null)
		{
			actor.Send("Specify a unique character name or ID. Use an ID for an ambiguous name or an offline character.");
			return;
		}

		if (preview)
		{
			if (!args.IsFinished || !MarketKnowledge.Enabled(actor.Gameworld) ||
			    !MarketKnowledgeRules.For(actor.Gameworld).Includes(market) ||
			    !MarketClock.TryGet(market, target, out _))
			{
				actor.Send("Use market preview <character> with an enabled market and a working calendar and clock.");
				return;
			}

			actor.Send($"Preview for {target.Name.ColourName()} after a successful assessment. No knowledge or rolls awarded.\n" +
			           MarketKnowledge.Outlook(target, market) + "\n" + MarketKnowledge.Prices(target, market, string.Empty));
			return;
		}

		var time = args.PopSpeech();
		if (!MarketKnowledge.TryDifficulty(args.SafeRemainingArgument, out var grade) || string.IsNullOrWhiteSpace(time))
		{
			actor.Send("Use market knowledge <character> now|\"date and time\" <difficulty>. Use Automatic through Impossible or 0 to 10.");
			return;
		}

		var zone = market.EconomicZone;
		MudDateTime? stamp = null;
		if (!time.EqualTo("now"))
		{
			if (zone?.FinancialPeriodReferenceCalendar is not { } calendar || zone.FinancialPeriodReferenceClock is not { } clock ||
			    !MudDateTime.TryParse(time, calendar, clock, actor, out stamp, out _) || stamp?.Date is null)
			{
				actor.Send("Enter a valid quoted date and time on the market's calendar and clock, or use now.");
				return;
			}
		}

		if (!MarketKnowledge.TrySet(target, market, stamp, grade, out var effective, out var error))
		{
			actor.Send(error);
			return;
		}

		actor.Send($"Set {target.Name.ColourName()} (#{target.Id.ToString(actor)}) in {market.Name.ColourName()} to " +
		           $"{grade.DescribeEnum(true).ColourValue()} as of {stamp ?? zone.FinancialPeriodReferenceCalendar.CurrentDateTime}. " +
		           $"Current difficulty is {effective.DescribeEnum(true).ColourValue()}.");
	}
}
