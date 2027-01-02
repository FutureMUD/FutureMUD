using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;

namespace MudSharp.FutureProg;

#nullable enable
internal enum ProgRunOutcome
{
	Completed,
	Failed,
	StepLimit,
	TimeLimit
}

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
	private ProgRunOutcome _limit;
	private bool Exhausted => _limit is ProgRunOutcome.StepLimit or ProgRunOutcome.TimeLimit;
	internal static bool IsActive => _active is not null;

	// A late first result must not be published to the static cache before the guard rejects it.
	internal static void BeforeCachePublication() => _active?.CheckElapsed();

	private enum Invocation { Uncached, Predicate, Cached }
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
		out object? result, params object[] arguments) =>
		(_active ?? new WorldProgCallback(clock)).TryRun(world, kind, prog, out result, arguments, Invocation.Uncached);

	// A room can be rendered from inside another guarded prog (e.g. howseensdesc).
	// The display call owns its failure and fallback, but still spends the caller's
	// time and steps. Never clear a pre-existing failure or reset an exhausted limit.
	internal static bool TryExecuteDisplay(IFuturemud world, IFutureProg prog, out object? result, object?[] arguments)
	{
		if (_active is not { } outer)
			return TryExecute(world, RuntimeProgCallback.General, prog, out result, arguments!);

		Checkpoint();
		try
		{
			var succeeded = prog.ExecuteWithStatus(out result, arguments);
			outer.CheckElapsed();
			return succeeded;
		}
		finally
		{
			outer._failed = false;
		}
	}

	// Preserve the normal Execute cache contract for manual, delayed and recurring calls.
	internal static ProgRunOutcome RunGuarded(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog,
		out object? result, object[] arguments, TimeProvider? clock = null)
	{
		var scope = _active ?? new WorldProgCallback(clock ?? TimeProvider.System);
		if (scope.TryRun(world, kind, prog, out result, arguments, Invocation.Cached))
			return ProgRunOutcome.Completed;
		return scope.Exhausted ? scope._limit : ProgRunOutcome.Failed;
	}

	// Each candidate in a single decision spends the same budget. Only charge time inside progs.
	internal bool TryPredicate(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog,
		out object? result, object[] arguments) =>
		TryRun(world, kind, prog, out result, arguments, Invocation.Predicate);

	private static bool Invoke(IFutureProg prog, out object? result, object[] arguments, Invocation mode)
	{
		if (mode == Invocation.Uncached) return prog.ExecuteWithStatus(out result, arguments);
		result = null;
		if (!string.IsNullOrEmpty(prog.CompileError) ||
		    mode == Invocation.Predicate && prog.ReturnType != ProgVariableTypes.Boolean)
			return false;

		// Interpreter failures signal the active scope before returning. A successful null is legitimate.
		result = prog.Execute(arguments);
		return mode != Invocation.Predicate || result is null or bool;
	}

	private bool TryRun(IFuturemud world, RuntimeProgCallback kind, IFutureProg prog,
		out object? result, object[] arguments, Invocation mode)
	{
		if (_active is not null)
		{
			Checkpoint();
			if (!Invoke(prog, out result, arguments, mode)) FailActiveExecution();
			return true;
		}

		var started = Stopwatch.GetTimestamp();
		_started = _clock.GetTimestamp();
		_active = this;
		var succeeded = false;
		try
		{
			if (mode == Invocation.Predicate) Checkpoint();
			var executed = Invoke(prog, out result, arguments, mode);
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
			if (mode == Invocation.Predicate) _spent += _clock.GetElapsedTime(_started);
			(world as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor?.RecordProgCallback(
				kind, prog.Id, Stopwatch.GetTimestamp() - started, succeeded, Exhausted);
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

		if (scope.Exhausted || ++scope._steps > MaximumSteps)
		{
			scope.Exhaust(ProgRunOutcome.StepLimit);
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

		if (Exhausted || _spent + _clock.GetElapsedTime(_started) >= MaximumElapsed)
		{
			Exhaust(ProgRunOutcome.TimeLimit);
		}
	}

	private void Exhaust(ProgRunOutcome limit)
	{
		if (!Exhausted) _limit = limit;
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
