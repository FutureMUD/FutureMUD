#nullable enable

using System.Runtime.CompilerServices;
using CompiledProg = MudSharp.FutureProg.FutureProg;

namespace MudSharp.Construction;

internal static class RoomProgExecution
{
	private const string InvalidText = "**Invalid Text**";
	private const int MaximumTextLength = 8192;
	private const int MaximumDepth = 8;
	private static readonly ConditionalWeakTable<IRoom, Dictionary<string, long>> Diagnostics = new();

	[ThreadStatic] private static Invocation? _active;

	private sealed class Invocation(IFutureProg prog, Invocation? parent)
	{
		internal readonly IFutureProg Prog = prog;
		internal readonly Invocation? Parent = parent;
		internal readonly int Depth = (parent?.Depth ?? 0) + 1;
		internal bool Recursive;
	}

	internal readonly record struct Match(IFutureProg? Prog, int Arity, bool Ambiguous = false)
	{
		internal string? Error(ICharacter? builder = null)
		{
			if (Ambiguous) return "ambiguous overloads";
			if (Prog is null || builder is not null && !builder.IsAdministrator() && !Prog.Public)
				return "no accessible exact match";
			if (!string.IsNullOrEmpty(Prog.CompileError)) return "not compiled";
			return (Prog as CompiledProg)?.DisplayError;
		}
	}

	internal static Match Resolve(IFuturemud world, string name, ProgVariableTypes type, int requiredArity = 0)
	{
		if (name.Length == 0) return default;
		Match match = default;
		foreach (var prog in world.FutureProgs)
		{
			if (!name.Equals(prog.FunctionName, StringComparison.OrdinalIgnoreCase) ||
			    prog.AcceptsAnyParameters || prog.ReturnType != type) continue;

			using var parameters = prog.Parameters.GetEnumerator();
			if (!parameters.MoveNext() || parameters.Current != ProgVariableTypes.Location) continue;
			var arity = 1;
			if (parameters.MoveNext())
			{
				if (parameters.Current != ProgVariableTypes.Character || parameters.MoveNext()) continue;
				arity++;
			}

			if (requiredArity != 0 && requiredArity != arity) continue;
			if (match.Prog is not null) return new(null, 0, true);
			match = new(prog, arity);
		}

		return match;
	}

	internal static string Evaluate(IRoom room, string field, ICharacter? reader, RoomProgMarkup.Token token)
	{
		var condition = Resolve(room.Gameworld, token.Condition, ProgVariableTypes.Boolean);
		var branch = Run(room, field, reader, token.Condition, condition) is true ? token.WhenTrue : token.WhenFalse;
		if (!branch.IsReference) return branch.Text;

		var text = Resolve(room.Gameworld, branch.Text, ProgVariableTypes.Text, condition.Arity);
		return Run(room, field, reader, branch.Text, text) is string value ? PlainText(value) : InvalidText;
	}

	private static object? Run(IRoom room, string field, ICharacter? reader, string name, Match match)
	{
		if (match.Error() is { } error)
		{
			Report(room, field, name, error);
			return null;
		}

		var prog = match.Prog!;
		var parent = _active;
		for (var frame = parent; frame is not null; frame = frame.Parent)
		{
			if (!ReferenceEquals(frame.Prog, prog) && frame.Depth < MaximumDepth) continue;
			// Reject the originating result too, even if a helper ignores the failed inner rendering.
			for (var caller = parent; caller is not null; caller = caller.Parent) caller.Recursive = true;
			Report(room, field, name, "recursive room display");
			return null;
		}

		var invocation = _active = new(prog, parent);
		try
		{
			object[] arguments = match.Arity == 1 ? [room] : [room, reader!];
			using var display = new CompiledProg.DisplayScope();
			if (WorldProgCallback.TryExecuteDisplay(room.Gameworld, prog, out var result, arguments)
			    && !invocation.Recursive &&
			    (prog.ReturnType == ProgVariableTypes.Boolean ? result is bool : result is string { Length: <= MaximumTextLength }))
				return result;

			Report(room, field, name, "execution failed or returned an invalid value");
		}
		catch (Exception ex)
		{
			Report(room, field, name, ex.GetType().Name);
		}
		finally
		{
			_active = parent;
		}

		return null;
	}

	private static string PlainText(string value)
	{
		var text = value.RawText();
		if (!text.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t'))) return text;
		return new string(text.Where(c => !char.IsControl(c) || c is '\r' or '\n' or '\t').ToArray());
	}

	internal static void Report(IRoom room, string field, string name, string reason)
	{
		if (FutureProgInspection.Current is not null) return;
		var last = Diagnostics.GetValue(room, static _ => new(StringComparer.OrdinalIgnoreCase));
		var key = $"{field}/{name}";
		var now = Environment.TickCount64;
		if (last.TryGetValue(key, out var previous) && now - previous < 60_000) return;
		if (last.Count >= 128)
		{
			foreach (var expired in last.Where(x => now - x.Value >= 60_000).Select(x => x.Key).ToList())
				last.Remove(expired);
			if (last.Count >= 128) return;
		}

		last[key] = now;
		var label = PlainText(name[..Math.Min(name.Length, 100)]).ReplaceLineEndings(" ");
		room.Gameworld.SystemMessage($"Room #{room.Id} {field} prog '{label}': {reason}.", true);
	}
}
