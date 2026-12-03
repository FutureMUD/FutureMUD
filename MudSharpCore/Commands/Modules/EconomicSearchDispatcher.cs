#nullable enable

using System.Threading;

namespace MudSharp.Commands.Modules;

/// <summary>Owned by the game thread. Workers have private read contexts and return materialised results.</summary>
internal sealed class EconomicSearchDispatcher(IHeartbeatManager heartbeat, TimeProvider? clock = null)
{
	private const int Capacity = 2;
	// Return a usable answer inside the Discord bridge's 45-second response window, even on a slow connection.
	private static readonly TimeSpan ResponseBudget = TimeSpan.FromSeconds(30);
	private readonly TimeProvider _clock = clock ?? TimeProvider.System;
	private readonly Dictionary<long, Job> _running = new(Capacity);
	private sealed class Job(Task<EconomyModule.SearchResult> task, Action<EconomyModule.SearchResult> deliver, long started)
	{
		public Task<EconomyModule.SearchResult> Task { get; } = task;
		public Action<EconomyModule.SearchResult>? Deliver { get; set; } = deliver;
		public long Started { get; } = started;
	}

	internal string? TrySubmit(long accountId, Func<EconomyModule.SearchResult> search, Action<EconomyModule.SearchResult> deliver)
	{
		if (_running.ContainsKey(accountId)) return "A transaction search for your account is already running.";
		if (_running.Count >= Capacity) return "Both transaction search slots are busy. Try again shortly.";
		// Do not inherit the game thread's ambient database session.
		Task<EconomyModule.SearchResult> task;
		using (ExecutionContext.SuppressFlow())
		{
			task = Task.Run(search);
		}
		_running.Add(accountId, new Job(task, deliver, _clock.GetTimestamp()));
		if (_running.Count == 1) heartbeat.SecondHeartbeat += DeliverCompleted;
		return null;
	}

	internal void DeliverCompleted()
	{
		foreach (var (account, job) in _running.ToArray())
		{
			EconomyModule.SearchResult result;
			if (job.Task.IsCompleted)
			{
				_running.Remove(account);
				try
				{
					result = job.Task.GetAwaiter().GetResult();
				}
				catch (Exception error)
				{
					Console.WriteLine($"Economic transaction search failed for account {account} ({error.GetType().Name}).");
					result = new EconomyModule.SearchResult("The transaction search could not complete. Try a shorter date range or a single ledger.");
				}
			}
			else
			{
				if (job.Deliver is null || _clock.GetElapsedTime(job.Started) < ResponseBudget) continue;
				// Keep the slot until SQL actually stops. Forget the recipient after the single timeout reply.
				result = new EconomyModule.SearchResult("The transaction search timed out. Narrow the date range or select a single ledger.");
			}

			var deliver = job.Deliver;
			job.Deliver = null;
			try
			{
				deliver?.Invoke(result);
			}
			catch (Exception error)
			{
				Console.WriteLine($"Economic transaction search delivery failed for account {account} ({error.GetType().Name}).");
			}
		}
		if (_running.Count == 0) heartbeat.SecondHeartbeat -= DeliverCompleted;
	}
}
