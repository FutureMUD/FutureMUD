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
	private readonly long _started;
	private int _steps;
	private bool _exhausted;
	private bool _failed;

	private WorldProgCallback(TimeProvider clock)
	{
		_clock = clock;
		_started = clock.GetTimestamp();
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

		var scope = new WorldProgCallback(clock);
		var started = Stopwatch.GetTimestamp();
		_active = scope;
		var succeeded = false;
		try
		{
			var executed = prog.ExecuteWithStatus(out result, arguments);
			scope.CheckElapsed();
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
			(world as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor?.RecordProgCallback(
				kind, prog.Id, Stopwatch.GetTimestamp() - started, succeeded, scope._exhausted);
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

		if (_exhausted || _clock.GetElapsedTime(_started) >= MaximumElapsed)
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
