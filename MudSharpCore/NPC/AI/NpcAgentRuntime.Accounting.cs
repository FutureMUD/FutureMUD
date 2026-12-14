#nullable enable

using System.Diagnostics;
using System.Threading;
using static MudSharp.NPC.AI.NpcAgentAccounting;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	private sealed class PendingAdmission(Turn turn, RequestDraft draft, NpcAgentStore.ReservationRequest request)
	{
		internal Turn Turn { get; } = turn;
		internal RequestDraft Draft { get; } = draft;
		internal NpcAgentStore.ReservationRequest Request { get; } = request;
		internal CancellationTokenSource Cancel { get; } = new();
		internal Task<Receipt<NpcAgentStore.Admission?>>? Write;
		internal long Started { get; } = Stopwatch.GetTimestamp();

		internal void Invalidate()
		{
			Turn.Cancelled = true;
			Cancel.Cancel();
		}
	}

	private sealed class PendingSettlement(Settlement charge, Task<Receipt<bool>> write)
	{
		internal Settlement Charge { get; } = charge;
		internal Task<Receipt<bool>>? Write = write;
		internal DateTime RetryAfter;
	}

	private readonly NpcAgentAccounting _accounting = new();
	private readonly List<PendingAdmission> _admitting = [];
	private readonly List<PendingSettlement> _unsettled = [];
	private readonly Queue<double> _approvalDelays = [];
	private long _admissionFailures;
	private int _handoffsLeft;
	private bool SettlementPaused => _unsettled.Any(x => x.RetryAfter != default ||
		x.Write is { IsCompletedSuccessfully: true } completed && !completed.GetAwaiter().GetResult().Value);
	private int Occupied => _running.Count + _admitting.Count;

	private bool HasActiveTurn(Predicate<Turn> matches) =>
		_admitting.Any(x => matches(x.Turn)) || _running.Any(x => matches(x.Turn));

	private void Settle(long reservation, long? input, long? output, bool submitted)
	{
		var charge = new Settlement(reservation, input, output, submitted);
		_unsettled.Add(new PendingSettlement(charge, _accounting.Settle(charge)));
	}

	private void CollectSettlements(bool finalRetry = false)
	{
		for (var i = _unsettled.Count - 1; i >= 0; i--)
		{
			var pending = _unsettled[i];
			if (pending.Write is { } write)
			{
				if (!write.IsCompleted) continue;
				var receipt = write.GetAwaiter().GetResult();
				Sample(_settlementDurations, receipt.Milliseconds);
				if (receipt.Value)
				{
					_unsettled.RemoveAt(i);
					continue;
				}
				_settlementFailures++;
				pending.Write = null;
				pending.RetryAfter = Now.AddSeconds(5);
			}
			if (finalRetry || Now >= pending.RetryAfter)
				pending.Write = _accounting.Settle(pending.Charge);
		}
	}

	// Only pick up completed writes. Cancelled turns keep their slot until we
	// know whether a commit raced cancellation and needs an explicit release.
	private void CollectAdmissions(long started, bool stopping = false)
	{
		var count = 0;
		foreach (var pending in _admitting.ToArray())
		{
			var turn = pending.Turn;
			if (!turn.Cancelled && Now >= turn.Deadline)
			{
				_expiries++;
				Trace(turn, "Expired", "Decision deadline passed during reservation.");
				pending.Invalidate();
			}
			if (pending.Write is { IsCompleted: false }) continue;
			if (!stopping && (_handoffsLeft <= 0 || count != 0 && Stopwatch.GetElapsedTime(started) >= TickBudget))
				continue;

			var result = pending.Write?.GetAwaiter().GetResult();
			if (result?.Value is null && !turn.Cancelled)
			{
				// Park a deferred result until a later visit has collected its
				// failed predecessor. Never spin resubmitting it during idle time.
				pending.Write = pending.Write is null && !SettlementPaused
					? _accounting.Reserve(pending.Request, Clock, pending.Cancel.Token)
					: null;
				continue;
			}
			if (!turn.Cancelled && SettlementPaused && result?.Value?.Approved == true) continue;

			_admitting.Remove(pending);
			pending.Cancel.Dispose();
			count++;
			_handoffsLeft--;
			if (result is { } receipt)
			{
				Sample(_admissionDurations, receipt.Milliseconds);
				Sample(_approvalDelays, Stopwatch.GetElapsedTime(pending.Started).TotalMilliseconds);
			}
			try
			{
				if (result?.Value is { } decision) CompleteAdmission(pending, decision);
				else Counts(turn.AI.Id).Dropped++;
			}
			catch (Exception ex)
			{
				_tickFailures++;
				if (!turn.Cancelled) Fail(turn, ex.GetType().Name);
			}
		}
	}

	// Use the existing inter-tick sleep as an interruptible idle period. The
	// wait handle only signals completion. It cannot inline a writer task, and
	// the next game tick never depends on a DB acknowledgement. Return only
	// sleep ticks so the engine still measures the cost of the owner callbacks.
	internal static long ProcessIdle(IFuturemud world, int milliseconds)
	{
		if (milliseconds <= 0 || !Worlds.TryGetValue(world, out var runtime) || runtime._admitting.Count == 0)
			return 0;

		var started = Stopwatch.GetTimestamp();
		var slept = 0L;
		try
		{
			// The writer is serial, so the oldest outstanding receipt also
			// serves as the wake signal. Never process provider replies here.
			while (runtime._handoffsLeft > 0 && !runtime.SettlementPaused &&
			       runtime._admitting.FirstOrDefault(x => x.Write is not null)?.Write is { } next)
			{
				var remaining = milliseconds - (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
				if (remaining <= 0) break;
				if (!next.IsCompleted)
				{
					var signal = ((IAsyncResult)next).AsyncWaitHandle;
					var before = Stopwatch.GetTimestamp();
					var ready = signal.WaitOne(remaining);
					slept += Stopwatch.GetTimestamp() - before;
					if (!ready || Stopwatch.GetElapsedTime(started).TotalMilliseconds >= milliseconds) break;
				}

				var pickup = Stopwatch.GetTimestamp();
				runtime.CollectAdmissions(pickup);
				Sample(runtime._pickupDurations, Stopwatch.GetElapsedTime(pickup).TotalMilliseconds);
			}
		}
		catch (Exception ex)
		{
			runtime.ProcessingFailure(world, ex);
		}
		return slept;
	}

	// Graceful shutdown is the only place that joins the writer. The game loop
	// has exited. Ignore late model actions and retain uncertain provider usage.
	internal static void Stop(IFuturemud world)
	{
		if (!Worlds.TryGetValue(world, out var runtime)) return;
		try
		{
			if (!runtime.DrainAccounting(TimeSpan.FromSeconds(5)))
				world.DebugMessage("AI NPC accounting drain incomplete. Remaining charges will be recovered at startup.");
		}
		catch (Exception ex)
		{
			world.DebugMessage($"AI NPC accounting drain deferred ({ex.GetType().Name}). Startup will recover outstanding charges.");
		}
	}

	private bool DrainAccounting(TimeSpan budget)
	{
		var started = Stopwatch.GetTimestamp();
		_queue.Clear();
		foreach (var pending in _admitting) pending.Invalidate();
		foreach (var flight in _running.ToArray())
		{
			Cancel(flight);
			if (flight.Response.IsCompleted) Finish(flight);
			else Retire(flight);
		}
		if (!_accounting.Drain(budget - Stopwatch.GetElapsedTime(started))) return false;
		CollectSettlements(finalRetry: true);
		CollectAdmissions(started, stopping: true);
		if (!_accounting.Drain(budget - Stopwatch.GetElapsedTime(started))) return false;
		CollectSettlements();
		return _unsettled.Count == 0 && _admitting.Count == 0;
	}
}
