#nullable enable

using System.Diagnostics.CodeAnalysis;
using MudSharp.FutureProg.Statements;

namespace MudSharp.FutureProg;

/// <summary>
/// Synchronous, game-thread inspection. A predicate may itself execute commands,
/// write data or schedule work. Read only a compiled literal, never run a script
/// to find out whether it is safe. Do not publish any partial observation.
/// </summary>
internal sealed class FutureProgInspection
{
	[ThreadStatic]
	private static FutureProgInspection? _current;

	private sealed class DeferredCheck : Exception { }
	private long? _deferred;

	internal static FutureProgInspection? Current => _current;

	internal object? Read(FutureProg prog)
	{
		if (string.IsNullOrEmpty(prog.CompileError) &&
		    prog.Statements is [Return { Constant: { } literal }] &&
		    (literal.Type == ProgVariableTypes.Boolean || literal.Type == ProgVariableTypes.Number || literal.Type == ProgVariableTypes.Text))
			return literal.GetObject;

		_deferred ??= prog.Id;
		throw new DeferredCheck();
	}

	internal static bool TryRead<T>(Func<T> observe, [MaybeNullWhen(false)] out T result, out long deferred)
	{
		var parent = _current;
		var inspection = new FutureProgInspection();
		_current = inspection;
		try
		{
			result = observe();
			// A native query can catch errors and continue with a default.
			// Such an observation cannot prove which actions are available.
			if (inspection._deferred is null)
			{
				deferred = 0;
				return true;
			}
		}
		catch (DeferredCheck)
		{
			// Report the deferred check to the caller after restoring the outer scope.
		}
		finally
		{
			_current = parent;
		}

		result = default;
		deferred = inspection._deferred.GetValueOrDefault();
		return false;
	}
}
