#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Work.Crafts;

/// <summary>Resolves declared craft arguments once, then persists the resolved values on the workpiece.</summary>
internal static class CraftArgumentService
{
	internal delegate (string? Value, string? Error) Resolver(ICharacter actor, string text);
	private static readonly Dictionary<string, Resolver> Resolvers = new(StringComparer.OrdinalIgnoreCase)
	{
		["text"] = (_, text) => string.IsNullOrWhiteSpace(text) ? (null, "An argument cannot be empty.") : (text, null)
	};

	internal static void RegisterResolver(string name, Resolver resolver) => Resolvers.Add(name, resolver);

	private static IEnumerable<ICraftArgumentConsumer> Consumers(ICraft craft) =>
		new ICraftArgumentConsumer[] { craft }.Concat(craft.Inputs).Concat(craft.Products).Concat(craft.FailProducts);

	internal static bool TryDefinitions(ICraft craft, out IReadOnlyList<CraftArgumentDefinition> definitions, out string error)
	{
		var result = new List<CraftArgumentDefinition>();
		foreach (var definition in Consumers(craft).SelectMany(x => x.CraftArgumentDefinitions))
		{
			if (string.IsNullOrWhiteSpace(definition.Key) || string.IsNullOrWhiteSpace(definition.Keyword) ||
			    definition.Keyword.Any(char.IsWhiteSpace) || !Resolvers.ContainsKey(definition.Resolver))
			{
				definitions = [];
				error = "This craft has an invalid argument definition. Ask a builder to check it.";
				return false;
			}

			var previous = result.FirstOrDefault(x => x.Key.Equals(definition.Key, StringComparison.OrdinalIgnoreCase) ||
				x.Keyword.Equals(definition.Keyword, StringComparison.OrdinalIgnoreCase));
			if (previous is not null)
			{
				if (!previous.Key.Equals(definition.Key, StringComparison.OrdinalIgnoreCase) ||
				    !previous.Keyword.Equals(definition.Keyword, StringComparison.OrdinalIgnoreCase) ||
				    !previous.Resolver.Equals(definition.Resolver, StringComparison.OrdinalIgnoreCase) ||
				    previous.Required != definition.Required)
				{
					definitions = [];
					error = "This craft has conflicting argument definitions. Ask a builder to check it.";
					return false;
				}
				continue;
			}
			result.Add(definition);
		}
		definitions = result;
		error = string.Empty;
		return true;
	}

	// The lexer preserves whether a word was quoted, so a keyword inside a name is harmless.
	private static List<(string Text, bool Quoted)> Tokens(string text)
	{
		var tokens = new List<(string, bool)>();
		for (var i = 0; i < text.Length;)
		{
			if (char.IsWhiteSpace(text[i])) { i++; continue; }
			var start = i;
			var quoted = text[i] is '"' or '“';
			if (quoted)
			{
				i++;
				var content = i;
				while (i < text.Length && text[i] is not ('"' or '”')) i++;
				if (i == text.Length) throw new FormatException("A quoted argument is missing its closing quote.");
				var value = text[content..i];
				i++;
				if (i < text.Length && !char.IsWhiteSpace(text[i]))
				{
					throw new FormatException("Leave a space after a quoted name or argument.");
				}
				tokens.Add((value, true));
			}
			else
			{
				while (i < text.Length && !char.IsWhiteSpace(text[i])) i++;
				tokens.Add((text[start..i], false));
			}
		}
		return tokens;
	}

	internal static string Usage(ICraft craft, IReadOnlyList<CraftArgumentDefinition> definitions)
	{
		var syntax = definitions.Select(x => x.Required
			? $"{x.Keyword} <{x.Key}>" : $"[{x.Keyword} <{x.Key}>]");
		return $"craft begin \"{craft.Name}\" {string.Join(' ', syntax)}".TrimEnd();
	}

	/// <summary>Resolve an entire craft name or an unambiguous argument boundary before resolving any values.</summary>
	internal static ICraft? Resolve(ICharacter actor, IReadOnlyList<ICraft> crafts, string raw,
		out IReadOnlyDictionary<string, CraftArgumentValue> bindings, out string error)
	{
		bindings = new Dictionary<string, CraftArgumentValue>(StringComparer.OrdinalIgnoreCase);
		error = string.Empty;
		List<(string Text, bool Quoted)> tokens;
		try
		{
			tokens = Tokens(raw);
		}
		catch (FormatException e)
		{
			error = e.Message;
			return null;
		}

		if (tokens.Count == 0 || string.IsNullOrWhiteSpace(tokens[0].Text))
		{
			error = "Which craft did you mean?";
			return null;
		}

		// A quoted name ends at the closing quote. A whole unquoted exact name retains legacy priority.
		var quoted = tokens[0].Quoted;
		var wholeName = quoted ? tokens[0].Text : string.Join(' ', tokens.Select(x => x.Text));
		var exact = crafts.FirstOrDefault(x => x.Name.EqualTo(wholeName));
		var split = quoted ? 1 : tokens.Count;
		ICraft? craft = exact;
		if (quoted)
		{
			craft ??= crafts.GetByNameOrAbbreviation(wholeName);
		}
		else if (exact is null)
		{
			// Consider only declared, unquoted keywords. A partial name must not hide another valid split.
			for (var i = 1; i < tokens.Count; i++)
			{
				if (tokens[i].Quoted) continue;
				var name = string.Join(' ', tokens.Take(i).Select(x => x.Text));
				var matches = crafts.Where(x => x.Name.StartsWith(name, StringComparison.InvariantCultureIgnoreCase)).ToList();
				var named = matches.FirstOrDefault(x => x.Name.EqualTo(name));
				foreach (var candidate in named is null ? matches : [named])
				{
					if (!TryDefinitions(candidate, out var declarations, out _) ||
					    !declarations.Any(x => x.Keyword.EqualTo(tokens[i].Text))) continue;
					if (craft is not null)
					{
						error = "More than one craft matches those arguments. Put the exact craft name in quotes.";
						return null;
					}

					craft = candidate;
					split = i;
				}
			}

			var wholePrefix = crafts.GetByNameOrAbbreviation(wholeName);
			if (wholePrefix is not null && craft is not null && wholePrefix != craft)
			{
				error = "That could be a longer craft name. Put the exact craft name in quotes.";
				return null;
			}

			craft ??= wholePrefix;
		}

		if (craft is null || !TryDefinitions(craft, out var defs, out error)) return craft;
		if (split < tokens.Count && defs.Count == 0 && tokens[split].Text.EqualTo("at"))
		{
			return null; // Leave legacy grave targeting to the craft command.
		}

		var values = new Dictionary<string, CraftArgumentValue>(StringComparer.OrdinalIgnoreCase);
		for (var i = split; i < tokens.Count;)
		{
			var word = tokens[i++];
			var def = defs.FirstOrDefault(x => x.Keyword.EqualTo(word.Text));
			if (word.Quoted || def is null || values.ContainsKey(def.Key))
			{
				error = $"That craft argument is unknown or repeated. Use {Usage(craft, defs).ColourCommand()}.";
				return craft;
			}

			var start = i;
			if (i < tokens.Count && tokens[i].Quoted)
			{
				i++;
			}
			else
			{
				while (i < tokens.Count && !tokens[i].Quoted && !defs.Any(x => x.Keyword.EqualTo(tokens[i].Text))) i++;
			}

			if (start == i)
			{
				error = $"Supply a value after {def.Keyword}. {def.Help}";
				return craft;
			}

			var value = string.Join(' ', tokens.Skip(start).Take(i - start).Select(x => x.Text));
			var resolved = Resolvers[def.Resolver](actor, value);
			if (resolved.Value is null)
			{
				error = resolved.Error ?? "That argument is unavailable.";
				return craft;
			}

			values.Add(def.Key, new(def.Key, def.Resolver, resolved.Value));
		}

		var missing = defs.FirstOrDefault(x => x.Required && !values.ContainsKey(x.Key));
		if (missing is not null)
		{
			error = $"Use {Usage(craft, defs).ColourCommand()}. {missing.Help}";
			return craft;
		}

		bindings = values;
		return craft;
	}

	internal static bool Prepare(ICraft craft, ICharacter actor, IReadOnlyDictionary<string, CraftArgumentValue> bindings,
		bool preview, out IReadOnlyDictionary<string, CraftArgumentValue> prepared, out string error)
	{
		if (!Validate(craft, bindings, out error)) { prepared = bindings; return false; }
		var values = new Dictionary<string, CraftArgumentValue>(bindings, StringComparer.OrdinalIgnoreCase);
		foreach (var consumer in Consumers(craft))
		{
			if (consumer.PrepareCraftArguments(actor, values, preview, out error))
			{
				// Consumers may attach frozen data, but cannot change another argument's identity.
				if (values.Count != bindings.Count || values.Any(x => !bindings.TryGetValue(x.Key, out var original) ||
				    x.Value.Key != original.Key || x.Value.Resolver != original.Resolver || x.Value.Value != original.Value))
				{
					prepared = bindings;
					error = "This craft changed a resolved argument unexpectedly.";
					return false;
				}
				continue;
			}
			prepared = bindings;
			return false;
		}
		prepared = values;
		error = string.Empty;
		return true;
	}

	internal static bool Validate(ICraft craft, IReadOnlyDictionary<string, CraftArgumentValue> bindings, out string error)
	{
		if (!TryDefinitions(craft, out var definitions, out error)) return false;
		if (bindings.Any(x => !x.Key.Equals(x.Value.Key, StringComparison.OrdinalIgnoreCase) ||
		    string.IsNullOrWhiteSpace(x.Value.Value) || !definitions.Any(d => d.Key.Equals(x.Key, StringComparison.OrdinalIgnoreCase) &&
		    d.Resolver.Equals(x.Value.Resolver, StringComparison.OrdinalIgnoreCase))) ||
		    definitions.Any(d => d.Required && !bindings.ContainsKey(d.Key)))
		{
			error = "The craft's required arguments are missing or no longer match its definition.";
			return false;
		}
		error = string.Empty;
		return true;
	}

	internal static bool ValidatePrepared(ICraft craft, ICharacter actor,
		IReadOnlyDictionary<string, CraftArgumentValue> bindings, out string error)
	{
		if (!Validate(craft, bindings, out error)) return false;
		foreach (var consumer in Consumers(craft))
		{
			if (!consumer.ValidatePreparedCraftArguments(actor, bindings, out error)) return false;
		}
		error = string.Empty;
		return true;
	}

	internal static bool ValidateWorkpiece(ICraft craft, ICharacter actor, IActiveCraftGameItemComponent? work,
		out string error)
	{
		if (work?.HasInvalidCraftArguments == true ||
		    RequiresAuthor(craft) && work?.CraftArgumentAuthorId != actor.Id)
		{
			error = "The original author and valid craft arguments are required to continue this work.";
			return false;
		}

		// Legacy workpieces have no argument collection. Required declarations still fail validation.
		return ValidatePrepared(craft, actor, work?.CraftArguments ?? new Dictionary<string, CraftArgumentValue>(), out error);
	}

	internal static bool RequiresAuthor(ICraft craft) => Consumers(craft).Any(x => x.RequiresOriginalCraftAuthor);

	internal static XElement Save(IReadOnlyDictionary<string, CraftArgumentValue> arguments, long? author) =>
		new("CraftArguments", author.HasValue ? new XAttribute("author", author.Value) : null,
			arguments.Values.Select(x => new XElement("Argument", new XAttribute("key", x.Key),
				new XAttribute("resolver", x.Resolver), new XAttribute("value", x.Value),
				x.Data is null ? null : new XElement(x.Data))));

	internal static bool TryLoad(XElement? element, out IReadOnlyDictionary<string, CraftArgumentValue> arguments, out long? author)
	{
		var values = new Dictionary<string, CraftArgumentValue>(StringComparer.OrdinalIgnoreCase);
		author = null;
		arguments = values;
		if (element is null) return true; // Workpieces made before arguments were introduced.
		if (element.Attribute("invalid") is not null) return false;
		if (element.Attribute("author") is { } attr)
		{
			if (!long.TryParse(attr.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0) return false;
			author = id;
		}
		foreach (var arg in element.Elements("Argument"))
		{
			var key = (string?)arg.Attribute("key");
			var resolver = (string?)arg.Attribute("resolver");
			var value = (string?)arg.Attribute("value");
			if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(resolver) ||
			    !Resolvers.ContainsKey(resolver) || value is null || values.ContainsKey(key) || arg.Elements().Count() > 1)
				return false;
			values.Add(key, new(key, resolver, value, arg.Elements().SingleOrDefault() is { } data ? new XElement(data) : null));
		}
		return true;
	}
}
