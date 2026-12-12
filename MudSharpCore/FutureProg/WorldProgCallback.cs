using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;

namespace MudSharp.FutureProg;

#nullable enable
internal sealed class WorldProgCallback
{
	internal const int MaximumSteps = 50_000;
	internal static readonly TimeSpan MaximumElapsed = TimeSpan.FromMilliseconds(50);

	[ThreadStatic]
	private static WorldProgCallback? _active;

	private readonly TimeProvider _clock;
	private long _started;
	private TimeSpan _spent;
	private int _steps;
	private bool _exhausted;
	private bool _failed;

	internal WorldProgCallback(TimeProvider clock)
	{
		_clock = clock;
	}

	// World progs run synchronously. Nested calls spend the same budget and cannot start a new one.
	public static bool TryExecute(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog,
		out object? result, params object[] arguments) =>
		TryExecute(world, kind, prog, TimeProvider.System, out result, arguments);

	internal static bool TryExecute(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog, TimeProvider clock,
		out object? result, params object[] arguments)
	{
		if (_active is not null)
		{
			Checkpoint();
			if (!prog.ExecuteWithStatus(out result, arguments))
			{
				FailActiveExecution();
			}
			return true;
		}

		return new WorldProgCallback(clock).TryRun(world, kind, prog, out result, arguments, false);
	}

	// Each candidate in a single decision spends the same budget. Only charge time inside progs.
	internal bool TryPredicate(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog,
		out object? result, object[] arguments)
	{
		if (_active is not null)
		{
			Checkpoint();
			if (!ExecutePredicate(prog, out result, arguments))
			{
				FailActiveExecution();
			}
			return true;
		}

		return TryRun(world, kind, prog, out result, arguments, true);
	}

	private static bool ExecutePredicate(IFutureProg prog, out object? result, object[] arguments)
	{
		result = null;
		if (!string.IsNullOrEmpty(prog.CompileError) || prog.ReturnType != ProgVariableTypes.Boolean)
		{
			return false;
		}

		// Preserve FullyStatic caching. Interpreter failures signal the active scope before returning.
		result = prog.Execute(arguments);
		return result is null or bool;
	}

	private bool TryRun(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog,
		out object? result, object[] arguments, bool predicate)
	{
		var started = Stopwatch.GetTimestamp();
		_started = _clock.GetTimestamp();
		_active = this;
		var succeeded = false;
		try
		{
			if (predicate) Checkpoint();
			var executed = predicate
				? ExecutePredicate(prog, out result, arguments)
				: prog.ExecuteWithStatus(out result, arguments);
			CheckElapsed();
			succeeded = executed;
			return succeeded;
		}
		catch (CallbackStoppedException)
		{
			result = null;
			return false;
		}
		finally
		{
			_active = null;
			if (predicate) _spent += _clock.GetElapsedTime(_started);
			(world as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor?.RecordProgCallback(
				kind, prog.Id, Stopwatch.GetTimestamp() - started, succeeded, _exhausted);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Checkpoint()
	{
		var scope = _active;
		if (scope is null)
		{
			return;
		}

		if (scope._failed)
		{
			throw new CallbackStoppedException("A nested FutureProg failed.");
		}

		if (scope._exhausted || ++scope._steps > MaximumSteps)
		{
			scope.Exhaust();
		}

		if ((scope._steps & 63) == 0)
		{
			scope.CheckElapsed();
		}
	}

	private void CheckElapsed()
	{
		if (_failed)
		{
			throw new CallbackStoppedException("A nested FutureProg failed.");
		}

		if (_exhausted || _spent + _clock.GetElapsedTime(_started) >= MaximumElapsed)
		{
			Exhaust();
		}
	}

	private void Exhaust()
	{
		_exhausted = true;
		throw new CallbackStoppedException("The world callback exceeded its FutureProg execution budget.");
	}

	internal static void FailActiveExecution()
	{
		if (_active is not { } scope) return;
		scope._failed = true;
		throw new CallbackStoppedException("A FutureProg failed during the world callback.");
	}

	internal sealed class CallbackStoppedException(string message) : Exception(message);
}
