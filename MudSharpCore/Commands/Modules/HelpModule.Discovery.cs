#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Character;
using MudSharp.Commands;
using MudSharp.Framework;
using MudSharp.Help;

namespace MudSharp.Commands.Modules;

internal partial class HelpModule
{
	private static readonly StringComparer HelpComparer = StringComparer.InvariantCultureIgnoreCase;

	internal static bool HelpExactMatch(ICharacter actor, string name)
	{
		var topic = actor.Gameworld.Helpfiles.FirstOrDefault(x => x.Name.EqualTo(name) && x.CanView(actor));
		if (topic is null)
		{
			return false;
		}

		actor.OutputHandler.Send(topic.DisplayHelpFile(actor));
		return true;
	}

	[PlayerCommand("Help", "help")]
	[HelpInfo("help", @"Find topics and built-in command help.

	#3help#0 or #3help on#0 shows the available categories and subcategories.
	#3help <topic>#0 opens a help topic or command, including command aliases.
	#3help <category> <topic>#0 looks up a topic within a category.
	#3help on <category> [<subcategory>]#0 lists topics and their summaries.
	#3help search <words>#0 finds topics by name, keyword, category, or summary. Each word must appear somewhere in those details.

Quote multi-word category names when specifying a subcategory. For example, #3help on ""Market Services"" Notices#0.", AutoHelp.HelpArg)]
	protected static void Help(ICharacter actor, string command)
	{
		var input = new StringStack(command.RemoveFirstWord());
		var topics = VisibleHelpTopics(actor).ToList();
		var query = input.SafeRemainingArgument;
		var exact = topics.FirstOrDefault(x => x.HelpName.EqualTo(query));
		if (exact is not null)
		{
			actor.OutputHandler.Send(exact.DisplayHelpFile(actor));
			return;
		}

		var first = input.PopSpeech();
		if (string.IsNullOrWhiteSpace(first) || first.EqualTo("on"))
		{
			BrowseHelp(actor, topics, input);
			return;
		}

		if (first.EqualTo("search"))
		{
			if (input.IsFinished || string.IsNullOrWhiteSpace(input.SafeRemainingArgument))
			{
				actor.OutputHandler.Send($"What words would you like to search for? Use {"help search <words>".ColourCommand()}.");
				return;
			}

			ShowHelpTopics(actor, SearchHelpTopics(topics, input.SafeRemainingArgument), "Matching Help Topics");
			return;
		}

		var matches = input.IsFinished ? MatchHelpTopics(topics, "", first) :
			MatchHelpTopics(topics, first, input.SafeRemainingArgument);
		if (matches.Count == 0 && !input.IsFinished)
		{
			matches = MatchHelpTopics(topics, "", query);
		}

		if (matches.Count == 1)
		{
			actor.OutputHandler.Send(matches[0].DisplayHelpFile(actor));
			return;
		}

		ShowHelpTopics(actor, matches.OrderBy(x => x.HelpName, HelpComparer), "Matching Help Topics");
	}

	private static IEnumerable<IHelpInformation> VisibleHelpTopics(ICharacter actor)
	{
		var commands = actor.Gameworld.RetrieveAppropriateCommandTree(actor).Commands.CommandHelpInfos.Distinct();
		// An authored topic takes precedence over built-in help for the same name in the same category.
		return actor.Gameworld.Helpfiles.Cast<IHelpInformation>().Concat(commands)
			.Where(x => x.CanView(actor))
			.DistinctBy(x => (x.Category.ToUpperInvariant(), x.HelpName.ToUpperInvariant()));
	}

	internal static List<IHelpInformation> FindHelpMatches(IEnumerable<IHelpInformation> topics, ICharacter actor,
		string category, string query) => MatchHelpTopics(topics.Where(x => x.CanView(actor)), category, query);

	private static List<IHelpInformation> MatchHelpTopics(IEnumerable<IHelpInformation> topics, string category, string query)
	{
		var candidates = topics.Where(x => string.IsNullOrEmpty(category) || HelpStartsWith(x.Category, category)).ToList();
		var exact = candidates.FirstOrDefault(x => x.HelpName.EqualTo(query));
		if (exact is not null) return [exact];
		var aliases = candidates.OfType<CommandHelpInfo>()
			.Where(x => x.Aliases.Any(alias => alias.EqualTo(query))).Cast<IHelpInformation>().ToList();
		if (aliases.Count > 0) return aliases;
		var names = candidates.Where(x => HelpStartsWith(x.HelpName, query)).ToList();
		if (names.Count > 0) return names;
		return candidates.Where(x => x.Keywords.Any(keyword => HelpStartsWith(keyword, query))).ToList();
	}

	private static bool HelpStartsWith(string value, string query) =>
		value.StartsWith(query, StringComparison.InvariantCultureIgnoreCase);

	private static IEnumerable<IHelpInformation> SearchHelpTopics(IEnumerable<IHelpInformation> topics, string query)
	{
		var terms = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Distinct(HelpComparer).ToArray();
		return topics.Where(topic =>
		{
			var fields = topic.Keywords.Concat([topic.HelpName, topic.Category, topic.Subcategory, topic.TagLine]);
			return terms.All(term => fields.Any(field =>
				field.Contains(term, StringComparison.InvariantCultureIgnoreCase)));
		})
			.OrderByDescending(x => x.HelpName.EqualTo(query))
			.ThenByDescending(x => HelpStartsWith(x.HelpName, query))
			.ThenBy(x => x.HelpName, HelpComparer)
			.ThenBy(x => x.Category, HelpComparer);
	}

	private static void BrowseHelp(ICharacter actor, List<IHelpInformation> topics, StringStack input)
	{
		if (input.IsFinished)
		{
			ShowHelpCategories(actor, topics, "Help Categories",
				$"Use {"help on <category>".ColourCommand()} to browse or {"help search <words>".ColourCommand()} to search.");
			return;
		}

		var full = input.SafeRemainingArgument;
		var categoryMatches = MatchHelpCategory(topics, full);
		if (categoryMatches.Count == 0)
		{
			var category = input.PopSpeech();
			var subcategory = input.SafeRemainingArgument;
			categoryMatches = MatchHelpCategory(topics, category);
			if (!string.IsNullOrEmpty(subcategory))
			{
				categoryMatches = categoryMatches.Where(x => HelpStartsWith(x.Subcategory, subcategory)).ToList();
			}
		}

		ShowHelpTopics(actor, categoryMatches.OrderBy(x => x.Category, HelpComparer)
			.ThenBy(x => x.Subcategory, HelpComparer).ThenBy(x => x.HelpName, HelpComparer), "Help Topics by Category");
	}

	private static List<IHelpInformation> MatchHelpCategory(IEnumerable<IHelpInformation> topics, string category)
	{
		var exact = topics.Where(x => x.Category.EqualTo(category)).ToList();
		return exact.Count > 0 ? exact : topics.Where(x => HelpStartsWith(x.Category, category)).ToList();
	}

	private static void ShowHelpCategories(ICharacter actor, IEnumerable<IHelpInformation> topics, string title, string hint)
	{
		var categories = topics.GroupBy(x => x.Category, HelpComparer).OrderBy(x => x.Key, HelpComparer).ToList();
		if (categories.Count == 0)
		{
			actor.OutputHandler.Send("There are no help categories to browse.");
			return;
		}

		var sections = categories.Select(category =>
		{
			var subcategories = string.Join(", ", category.GroupBy(x => x.Subcategory, HelpComparer)
				.OrderBy(x => x.Key, HelpComparer)
				.Select(group => $"{group.Key.TitleCase()} ({group.Count().ToString("N0", actor)})"));
			return $"{category.Key.TitleCase().ColourName()} ({category.Count().ToString("N0", actor)})\n" +
				subcategories.Wrap(actor.InnerLineFormatLength, "  ");
		});
		actor.OutputHandler.Send($"{title.ColourName()}\n\n{hint}\n\n{string.Join("\n\n", sections)}");
	}

	private static void ShowHelpTopics(ICharacter actor, IEnumerable<IHelpInformation> topics, string title)
	{
		var rows = topics.Select(x => new[]
		{
			x.HelpName, x.Category.TitleCase(), x.Subcategory.TitleCase(), x.TagLine
		}).ToList();
		if (rows.Count == 0)
		{
			actor.OutputHandler.Send("No help files matched your query.");
			return;
		}

		actor.OutputHandler.Send($"{title.ColourName()}\n\n" +
			StringUtilities.GetTextTable(rows, ["Topic", "Category", "Subcategory", "Synopsis"], actor, Telnet.Cyan));
	}
}
