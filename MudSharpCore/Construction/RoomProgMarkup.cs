#nullable enable

using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace MudSharp.Construction;

/// <summary>Only the structure of immutable authored source is shared between readers.</summary>
internal sealed class RoomProgMarkup
{
	private const string Prefix = "prog{";
	private const int MaximumOccurrences = 32;
	private static readonly ConditionalWeakTable<string, RoomProgMarkup> Parsed = new();
	private static readonly Regex OtherMarkup = new(
		@"(?:environment|check|writing|sign)(?:\{[^{}]*\})+|@shop|#[0-9a-o#]",
		RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

	internal readonly record struct Branch(string Text, bool IsReference)
	{
		internal static Branch Parse(string text) => text switch
		{
			['@', '@', ..] => new(text[1..], false),
			['@', ..] => new(text[1..].Trim(), true),
			_ => new(text, false)
		};
	}

	internal readonly record struct Token(string Condition, Branch WhenTrue, Branch WhenFalse);
	private readonly record struct Occurrence(int Start, int End, Token Token);
	private readonly List<Occurrence> _occurrences = [];
	private readonly string _source;
	private readonly string? _error;

	internal static bool Contains(string? source) => source?.Contains(Prefix, StringComparison.OrdinalIgnoreCase) == true;

	internal static RoomProgMarkup Parse(string source) => Parsed.GetValue(source, static text => new(text));

	// Some records historically print a raw title without the observer's current
	// terrain or plane. Never publish either branch of a conditional name that way.
	internal static string ReportTitle(IRoom? room, IPerceiver? reader)
	{
		if (room is null) return "";
		var overlay = reader is null ? room.CurrentOverlay : room.GetOverlayFor(reader) ?? room.CurrentOverlay;
		var source = overlay?.RoomName ?? room.Name;
		if (!Contains(source)) return source;
		return reader is null
			? room.PublicLandmarkDescription(nameOnly: true)
			: room.HowSeen(reader, colour: false, flags: PerceiveIgnoreFlags.IgnoreCanSee |
				PerceiveIgnoreFlags.IgnoreLayers | PerceiveIgnoreFlags.IgnorePlanes).RawText();
	}

	private RoomProgMarkup(string source)
	{
		_source = source;
		var depth = 0;
		for (var i = 0; i < source.Length;)
		{
			if (!source.AsSpan(i).StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
			{
				if (source[i] == '{') depth++;
				if (source[i] == '}' && depth > 0) depth--;
				i++;
				continue;
			}

			var start = i;
			i += Prefix.Length - 1;
			var nested = depth != 0;
			var condition = ReadGroup(source, ref i, ref nested);
			var whenTrue = ReadGroup(source, ref i, ref nested);
			var whenFalse = i < source.Length && source[i] == '{' ? ReadGroup(source, ref i, ref nested) : "";
			if (nested || condition is null || whenTrue is null || whenFalse is null ||
			    i < source.Length && source[i] is '{' or '}')
			{
				// Leave malformed legacy text in place. Never run a prefix or a nested call.
				_error ??= $"Use two or three balanced, top-level groups without nesting near {source[start..Math.Min(i, start + 64)].ColourCommand()}.";
				continue;
			}

			if (_occurrences.Count >= MaximumOccurrences)
			{
				_error ??= $"Use at most {MaximumOccurrences} prog blocks per field.";
				// Keep the span so legacy over-limit source cannot publish both branches.
				_occurrences.Add(new(start, i, default));
				continue;
			}

			_occurrences.Add(new(start, i, new(condition.Trim(), Branch.Parse(whenTrue), Branch.Parse(whenFalse))));
		}
	}

	// Read through nested braces for recovery only. A nested group is never executable.
	private static string? ReadGroup(string source, ref int position, ref bool nested)
	{
		if (position == source.Length || source[position] != '{') return null;
		var start = ++position;
		var depth = 1;
		while (position < source.Length)
		{
			switch (source[position++])
			{
				case '{':
					nested = true;
					depth++;
					break;
				case '}' when --depth == 0:
					return source[start..(position - 1)];
			}
		}

		return null;
	}

	internal static string? ValidationError(ICharacter actor, string source, string field)
	{
		if (!Contains(source)) return null;
		var parsed = Parse(source);
		if (parsed._error is not null) return $"Invalid room {field}. {parsed._error}";
		foreach (var occurrence in parsed._occurrences)
		{
			var token = occurrence.Token;
			var condition = RoomProgExecution.Resolve(actor.Gameworld, token.Condition, ProgVariableTypes.Boolean);
			if (condition.Error(actor) is { } issue)
			{
				return $"Invalid room {field} condition {token.Condition.ColourCommand()} ({issue}). Expected Boolean (Location) or Boolean (Location, Character).";
			}

			foreach (var branch in new[] { token.WhenTrue, token.WhenFalse })
			{
				if (!branch.IsReference) continue;
				var text = RoomProgExecution.Resolve(actor.Gameworld, branch.Text, ProgVariableTypes.Text, condition.Arity);
				if (text.Error(actor) is not { } problem) continue;
				var parameters = condition.Arity == 1 ? "Location" : "Location, Character";
				return $"Invalid room {field} reference {("@" + branch.Text).ColourCommand()} ({problem}). Expected Text ({parameters}), matching {token.Condition.ColourCommand()}.";
			}
		}

		return null;
	}

	internal static bool Validate(ICharacter actor, string source, string field, IOutputHandler? handler = null)
	{
		if (ValidationError(actor, source, field) is not { } error) return true;
		(handler ?? actor.OutputHandler).Send(error.ColourError());
		return false;
	}

	internal static string TitleCase(string source)
	{
		// Preserve identifiers, literal branches and the case-sensitive environment keyword.
		var result = source.TitleCase().ToCharArray();
		foreach (Match match in OtherMarkup.Matches(source))
			source.CopyTo(match.Index, result, match.Index, match.Length);
		if (Contains(source))
		{
			foreach (var occurrence in Parse(source)._occurrences)
				source.CopyTo(occurrence.Start, result, occurrence.Start, occurrence.End - occurrence.Start);
		}

		return new string(result);
	}

	internal string Render(IRoom room, string field, ICharacter? reader, Func<string, string> renderOrdinary)
	{
		if (_error is not null) RoomProgExecution.Report(room, field, "prog", "malformed markup");
		return TransformOrdinary(renderOrdinary, token => RoomProgExecution.Evaluate(room, field, reader, token));
	}

	// Template substitutions must pass the actual authored groups through to the overlay.
	internal static string TransformOrdinary(string source, Func<string, string> transform) =>
		Contains(source) ? Parse(source).TransformOrdinary(transform, null) : transform(source);

	private string TransformOrdinary(Func<string, string> renderOrdinary, Func<Token, string>? renderToken)
	{
		if (_occurrences.Count == 0) return renderOrdinary(_source);

		var result = new StringBuilder(_source.Length);
		var start = 0;
		for (var index = 0; index < _occurrences.Count; index++)
		{
			var occurrence = _occurrences[index];
			if (occurrence.Start > start) result.Append(renderOrdinary(_source[start..occurrence.Start]));
			if (renderToken is null)
				result.Append(_source, occurrence.Start, occurrence.End - occurrence.Start);
			else if (index < MaximumOccurrences)
				result.Append(renderToken(occurrence.Token));
			start = occurrence.End;
		}

		if (start < _source.Length) result.Append(renderOrdinary(_source[start..]));
		return result.ToString();
	}
}
