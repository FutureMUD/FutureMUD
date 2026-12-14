#nullable enable

using System.Diagnostics;
using System.Threading;
using MudSharp.Database;
using static MudSharp.NPC.AI.NpcAgentStore;

namespace MudSharp.NPC.AI;

/// <summary>
/// A single serial writer per world. Only the game thread queues work and reads
/// receipts. Neither characters, request bodies nor credentials cross this boundary.
/// The scheduler bounds the queue by the number of occupied and settling slots.
/// </summary>
internal sealed class NpcAgentAccounting
{
	internal sealed record Settlement(long Reservation, long? Input, long? Output, bool Submitted);
	internal readonly record struct Receipt<T>(T Value, double Milliseconds);

	private readonly Func<ReservationRequest, TimeProvider, CancellationToken, Admission> _reserve;
	private readonly Action<Settlement> _settle;
	private readonly Action _recover;
	private Task _tail = Task.CompletedTask;
	// Accessed serially, including the initial recovery before the game loop starts.
	private bool _recovered;
	private readonly HashSet<long> _failedSettlements = [];

	internal NpcAgentAccounting() : this(new Admissions().Reserve,
		x => SettleReservation(x.Reservation, x.Input, x.Output, x.Submitted),
		() => RecoverAbandonedReservations())
	{
	}

	internal NpcAgentAccounting(Func<ReservationRequest, TimeProvider, CancellationToken, Admission> reserve,
		Action<Settlement> settle, Action recover)
	{
		_reserve = reserve;
		_settle = settle;
		_recover = recover;
	}

	internal void Recover()
	{
		if (_recovered) return;
		_recover();
		_recovered = true;
	}

	// A null result leaves the draft with the owner for retry. A failed settlement
	// can precede a reservation in the same tick, before the owner sees the failure.
	internal Task<Receipt<Admission?>> Reserve(ReservationRequest request, TimeProvider clock, CancellationToken token)
	{
		if (FMDB.WritesAreSuppressed)
			return Task.FromResult(new Receipt<Admission?>(new(0, "Accounting writes suppressed"), 0));

		return Enqueue<Admission?>(() =>
		{
			if (_failedSettlements.Count != 0) return null;
			if (token.IsCancellationRequested || clock.GetUtcNow().UtcDateTime >= request.Deadline)
				return new(0, "Cancelled or expired before reservation");
			try
			{
				Recover();
				return _reserve(request, clock, token);
			}
			catch (Exception ex)
			{
				return new(0, $"Accounting unavailable ({ex.GetType().Name})", Faulted: true);
			}
		});
	}

	internal Task<Receipt<bool>> Settle(Settlement settlement)
	{
		var suppressed = FMDB.WritesAreSuppressed;
		return Enqueue(() =>
		{
			try
			{
				if (suppressed) throw new InvalidOperationException();
				_settle(settlement);
				_failedSettlements.Remove(settlement.Reservation);
				return true;
			}
			catch (Exception)
			{
				_failedSettlements.Add(settlement.Reservation);
				return false;
			}
		});
	}

	private Task<Receipt<T>> Enqueue<T>(Func<T> operation)
	{
		// No idle thread, per-body connection, or inherited FMDB session. A continuation
		// on Default without ExecuteSynchronously never runs inline on the game loop.
		var queued = Stopwatch.GetTimestamp();
		using (ExecutionContext.SuppressFlow())
		{
			var next = _tail.ContinueWith(_ =>
			{
				var value = operation();
				return new Receipt<T>(value, Stopwatch.GetElapsedTime(queued).TotalMilliseconds);
			}, CancellationToken.None, TaskContinuationOptions.DenyChildAttach, TaskScheduler.Default);
			_tail = next;
			return next;
		}
	}

	// Called only after the game loop has stopped. Unconfirmed writes are recovered
	// from the durable ledger at next startup, never by replaying a provider call.
	internal bool Drain(TimeSpan remaining) => _tail.IsCompleted || remaining > TimeSpan.Zero && _tail.Wait(remaining);
}
