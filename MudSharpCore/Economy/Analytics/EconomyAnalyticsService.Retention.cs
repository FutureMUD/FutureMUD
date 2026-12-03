#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.Server;

namespace MudSharp.Economy.Analytics;

public sealed partial class EconomyAnalyticsService
{
	private const int RetentionBatchSize = 500;
	private const string JournalStartKey = "EconomyJournalOriginalCoverageUtc";
	private static readonly string[] RetentionQueues = ["journal", "snapshots", "bank", "shop", "virtual cash"];
	private static readonly TimeSpan IdleRetentionInterval = TimeSpan.FromHours(1);
	private readonly string[] _retentionProgress = Enumerable.Repeat("awaiting first pass", 5).ToArray();
	private Task<List<RetentionBatch>>? _retentionTask;
	private DateTime _nextRetentionCheckUtc;

	internal sealed record RetentionBatch(int Queue, bool Worked, DateTime CheckedUtc, Action<IFuturemud>? AfterCommit, Exception? Failure);

	public string RetentionConfiguration => _gameworld.GetStaticConfiguration(EconomyRetentionPolicy.Setting);
	public string RetentionStatus => string.Join("; ", RetentionQueues.Select((name, index) => $"{name}: {_retentionProgress[index]}"));

	public void SetRetentionPolicy(EconomyRetentionPolicy policy)
	{
		var setting = policy.ToSetting();
		if (!EconomyRetentionPolicy.TryParse(setting, out _))
			throw new ArgumentOutOfRangeException(nameof(policy));
		SaveConfiguration(EconomyRetentionPolicy.Setting, setting);
		_nextRetentionCheckUtc = DateTime.MinValue;
	}

	private void InitialiseRetentionStatus(FuturemudDatabaseContext db)
	{
		var original = db.StaticConfigurations.Find(JournalStartKey);
		if (DateTime.TryParseExact(original?.Definition, "O", System.Globalization.CultureInfo.InvariantCulture,
		        System.Globalization.DateTimeStyles.RoundtripKind, out var start))
			ActivityCoverageStartUtc = start;
		foreach (var state in db.Set<EconomyRetentionRun>().AsNoTracking())
		{
			if (state.QueueId is >= 1 and <= 5 && state.LastSuccessUtc is { } last)
				_retentionProgress[state.QueueId - 1] = DescribeRetentionBatch(last, state.FoundWork);
		}
	}

	private static string DescribeRetentionBatch(DateTime checkedUtc, bool worked) =>
		$"{checkedUtc:u}, {(worked ? "compacted a batch, checking for more" : "caught up")}";

	private void CheckRetentionSchedule()
	{
		if (_retentionTask is { IsCompleted: false } || FMDB.WritesAreSuppressed) return;
		if (_retentionTask is not null)
		{
			var results = _retentionTask.GetAwaiter().GetResult();
			_retentionTask = null;
			foreach (var batch in results)
			{
				if (batch.Failure is not null)
				{
					_retentionProgress[batch.Queue] = $"failed at {batch.CheckedUtc:u}, retry scheduled";
					ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(batch.Failure,
						$"Economic history maintenance: {RetentionQueues[batch.Queue]}", false));
					continue;
				}

				batch.AfterCommit?.Invoke(_gameworld);
				_retentionProgress[batch.Queue] = DescribeRetentionBatch(batch.CheckedUtc, batch.Worked);
			}

			if (results.All(x => !x.Worked && x.Failure is null))
				_nextRetentionCheckUtc = DateTime.UtcNow + IdleRetentionInterval;
		}

		if (DateTime.UtcNow < _nextRetentionCheckUtc) return;
		if (!EconomyRetentionPolicy.TryParse(RetentionConfiguration, out var policy))
		{
			Array.Fill(_retentionProgress, "paused: invalid retention settings");
			return;
		}

		var now = DateTime.UtcNow;
		// Capture mutable game calendars on their owning thread. The worker only touches its DB session.
		policy = policy with
		{
			OpenWindows = _gameworld.EconomicZones.Select(zone =>
			{
				var calendar = zone.FinancialPeriodReferenceCalendar;
				var day = calendar?.CurrentDate;
				var period = zone.CurrentFinancialPeriod;
				return new EconomyRetentionWindow(zone.Id, period?.Id, calendar?.Id, day?.Year, day?.Month.NominalOrder,
					day is null ? null : day.DayNumberInYear() / 7, period?.FinancialPeriodStart);
			}).ToArray()
		};
		_retentionTask = Task.Run(() => RunRetentionPass(policy, now));
	}

	private static List<RetentionBatch> RunRetentionPass(EconomyRetentionPolicy policy, DateTime now)
	{
		var results = new List<RetentionBatch>(RetentionQueues.Length);
		for (var queue = 0; queue < RetentionQueues.Length; queue++)
		{
			try
			{
				using var independent = FMDB.BeginIndependentScope(requireWrites: true);
				using var scope = new FMDB();
				var db = FMDB.Context;
				using var tx = db.Database.BeginTransaction(IsolationLevel.ReadCommitted);
				var result = ProcessRetentionQueue(db, policy, now, queue, RetentionBatchSize);
				db.SaveChanges();
				tx.Commit();
				results.Add(result);
			}
			catch (Exception failure)
			{
				results.Add(new RetentionBatch(queue, false, now, null, failure));
			}
		}
		return results;
	}

	internal static RetentionBatch ProcessRetentionQueue(FuturemudDatabaseContext db, EconomyRetentionPolicy policy,
		DateTime now, int queue, int batchSize)
	{
		// Lock a preseeded row before selecting receipts. Two engine processes can never compact the same batch.
		var state = db.Set<EconomyRetentionRun>()
			.FromSqlInterpolated($"SELECT * FROM EconomyRetentionRuns WHERE QueueId = {queue + 1} FOR UPDATE")
			.AsEnumerable().Single();
		Action<IFuturemud>? afterCommit = null;
		bool worked;
		switch (queue)
		{
			case 0:
				if (db.StaticConfigurations.Find(JournalStartKey) is null &&
				    db.EconomicActivityRecords.Min(x => (DateTime?)x.RealDateTime) is { } first)
				{
					db.StaticConfigurations.Add(new StaticConfiguration { SettingName = JournalStartKey,
						Definition = DateTime.SpecifyKind(first, DateTimeKind.Utc).ToString("O") });
				}
				worked = EconomicJournalRetention.RunBatch(db, policy, now, batchSize);
				break;
			case 1:
				// A snapshot includes all its series, unlike a single ledger row.
				worked = EconomicSnapshotRetention.RunBatch(db, policy, now, Math.Min(batchSize, 8));
				break;
			default:
				var statement = EconomicStatementRetention.RunBatch(db, policy, now, batchSize, queue - 2);
				worked = statement.WorkPerformed;
				afterCommit = statement.ApplyTo;
				break;
		}
		state.LastSuccessUtc = now;
		state.FoundWork = worked;
		return new RetentionBatch(queue, worked, now, afterCommit, null);
	}
}
