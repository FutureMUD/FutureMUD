#nullable enable

using System.Diagnostics;
using System.Threading;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp.NPC.AI;

/// <summary>Fairness runs after eligibility. A busy body cannot queue a second simultaneous call.</summary>
internal sealed class NpcTurnOrder
{
	private readonly Dictionary<(char Scope, long Id), long> _last = [];
	private long _sequence;

	internal (bool Fresh, long Definition, long Body, long Visitor, int Kind, DateTime Due) Priority(
		long definition, long body, long? speaker, DateTime due, bool ambient, DateTime now) =>
		(now - due < TimeSpan.FromSeconds(3), _last.GetValueOrDefault(('d', definition)),
			_last.GetValueOrDefault(('b', body)), speaker.HasValue ? _last.GetValueOrDefault(('s', speaker.Value)) : 0,
			speaker is null ? 2 : ambient ? 1 : 0, due);

	internal void Admit(long definition, long body, long? speaker)
	{
		_last[('d', definition)] = ++_sequence;
		_last[('b', body)] = _sequence;
		if (speaker.HasValue) _last[('s', speaker.Value)] = _sequence;
		if (_last.Count <= 1024) return;
		foreach (var key in _last.Where(x => x.Value < _sequence - 256).Select(x => x.Key).ToArray())
			_last.Remove(key);
	}
}

internal sealed partial class NpcAgentRuntime
{
	private const int QueueLimit = 128;
	private const int PerBodyQueueLimit = 8;
	private const int SessionLimit = 512;
	private const int CallsPerTick = 2;
	private static readonly TimeSpan TickBudget = TimeSpan.FromMilliseconds(20);
	private readonly NpcTurnOrder _order = new();
	private readonly List<Task> _retired = [];
	private readonly Queue<Settlement> _unsettled = [];
	private DateTime _retrySettlementUtc;
	private long _expiries, _detached, _providerFailures, _settlementFailures, _overloadDrops, _tickFailures;
	private int _peakQueued, _peakActive;
	private readonly Queue<double> _queueDelays = [];
	private readonly Queue<double> _tickDurations = [];
	private readonly Queue<double> _tickDelay = [];
	private readonly Queue<double> _providerDurations = [];

	private sealed record Settlement(long Reservation, long? Input, long? Output, bool Submitted);

	private bool EnqueueTurn(Turn turn)
	{
		if (_queue.Count >= QueueLimit || _queue.Count(x => ReferenceEquals(x.Npc, turn.Npc)) >= PerBodyQueueLimit)
		{
			_overloadDrops++;
			Counts(turn.AI.Id).Dropped++;
			Trace(turn, "Dropped", "Queue full.");
			return false;
		}
		_queue.Add(turn);
		_peakQueued = Math.Max(_peakQueued, _queue.Count);
		return true;
	}

	private static void Sample(Queue<double> samples, double milliseconds)
	{
		while (samples.Count >= 512) samples.Dequeue();
		samples.Enqueue(Math.Max(0.0, milliseconds));
	}

	private void Settle(long reservation, long? input, long? output, bool submitted)
	{
		var record = new Settlement(reservation, input, output, submitted);
		if (!TrySettle(record)) _unsettled.Enqueue(record);
	}

	private bool TrySettle(Settlement record)
	{
		try
		{
			// A lost acknowledgement may leave an already settled record. Settlement is idempotent.
			NpcAgentStore.SettleReservation(record.Reservation, record.Input, record.Output, record.Submitted);
			return true;
		}
		catch (Exception)
		{
			_settlementFailures++;
			_retrySettlementUtc = Now.AddSeconds(5);
			return false;
		}
	}

	// This deliberately captures no turn, character, database context or game state.
	internal static Task<BinaryData> SendOffThread(IStorytellerRequestAdapter transport, string credential,
		BinaryData request, CancellationToken token)
	{
		using (ExecutionContext.SuppressFlow())
			return Task.Run(() => transport.SendAsync(credential, request, token), token);
	}

	internal static async Task ObserveRetired(Task<BinaryData> response, CancellationTokenSource cancel)
	{
		try { await response.ConfigureAwait(false); }
		catch (Exception) { /* A late result is never eligible for dispatch. */ }
		finally { cancel.Dispose(); }
	}

	private void Retire(Flight flight)
	{
		_running.Remove(flight);
		_detached++;
		Counts(flight.Turn.AI.Id).Dropped++;
		Trace(flight.Turn, "Retired", "No provider result after cancellation. Reserved tokens retained.");
		_retired.Add(ObserveRetired(flight.Response, flight.Cancel));
		Settle(flight.Reservation, null, null, true);
	}

	private void ProcessCalls()
	{
		var clock = Stopwatch.GetTimestamp();
		_retired.RemoveAll(t => t.IsCompleted);
		if (_unsettled.TryPeek(out var record) && Now >= _retrySettlementUtc && TrySettle(record))
			_unsettled.Dequeue();

		var count = 0;
		foreach (var flight in _running.ToArray())
		{
			if (!flight.Turn.Cancelled && Now >= flight.Turn.Deadline)
			{
				_expiries++;
				Trace(flight.Turn, "Expired", "Decision deadline passed.");
				Cancel(flight);
			}
			if (count >= CallsPerTick || count > 0 && Stopwatch.GetElapsedTime(clock) >= TickBudget) continue;
			if (flight.Response.IsCompleted)
			{
				Sample(_providerDurations, Stopwatch.GetElapsedTime(flight.Started).TotalMilliseconds);
				Finish(flight);
				count++;
			}
			else if (flight.Turn.Cancelled && Now >= flight.RetireAfter)
			{
				Retire(flight);
				count++;
			}
		}

		foreach (var key in _pendingQuestions.Where(x => x.Value.Expires <= Now).Select(x => x.Key).ToArray())
			_pendingQuestions.Remove(key);
		foreach (var key in _sessions.Where(x => x.Value.Expires < Now).Select(x => x.Key).ToArray())
		{
			_sessions.Remove(key);
			if (_lastSpeaker.GetValueOrDefault(key.Actor) == key.Speaker) _lastSpeaker.Remove(key.Actor);
		}
		_queue.RemoveAll(t =>
		{
			if (Eligible(t)) return false;
			if (Now >= t.Deadline) _expiries++;
			Counts(t.AI.Id).Dropped++;
			Trace(t, "Dropped", Now >= t.Deadline ? "Queued turn expired" : "Turn no longer eligible");
			return true;
		});

		// Never accumulate abandoned transports or unsettled writes during an outage. The
		// configured ceiling controls active requests. Late, non-cooperative I/O is quarantined.
		for (var started = 0; started < CallsPerTick && _queue.Count > 0 && _unsettled.Count == 0 &&
		     _running.Count < Policy.MaxConcurrentRequests && _retired.Count < Math.Clamp(Policy.MaxConcurrentRequests, 2, 16); started++)
		{
			if ((started > 0 || count > 0) && Stopwatch.GetElapsedTime(clock) >= TickBudget) break;
			var now = Now;
			var turn = _queue.Where(t => t.Due <= now && RecoveryComplete(t.Npc, t.Recovery) &&
			                           ReadyForConversation(t.Npc, t.Speaker) &&
			                           !_running.Any(f => ReferenceEquals(f.Turn.Npc, t.Npc)))
				.MinBy(t => _order.Priority(t.AI.Id, Id(t.Npc), t.Speaker is null ? null : Id(t.Speaker),
					t.Due, t.Attention || t.Wake == "ambient", now));
			if (turn is null) break;
			_queue.Remove(turn);
			turn.Recovery = null;
			_order.Admit(turn.AI.Id, Id(turn.Npc), turn.Speaker is null ? null : Id(turn.Speaker));
			Sample(_queueDelays, (now - turn.Due).TotalMilliseconds);
			try { Dispatch(turn); }
			catch (Exception ex) { Fail(turn, ex.GetType().Name); }
			_peakActive = Math.Max(_peakActive, _running.Count);
		}
	}
}
