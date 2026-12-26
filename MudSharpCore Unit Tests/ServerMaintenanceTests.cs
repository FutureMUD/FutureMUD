#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ServerMaintenanceTests
{
	private sealed class Clock : TimeProvider
	{
		public DateTime Now { get; set; } = new(2026, 12, 20, 4, 30, 0, DateTimeKind.Utc);
		public override DateTimeOffset GetUtcNow() => new(Now);
		public long Elapsed { get; set; }
		public override long GetTimestamp() => Elapsed;
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;
	}

	private static MaintenanceJob Job(string name = "test", int? minutes = null,
		Func<long, Task<MaintenanceResult>>? start = null) =>
		new(name, "Test job", minutes, task => $"Preview {task.Cursor}",
			task => start?.Invoke(task.Cursor) ?? Task.FromResult(new MaintenanceResult("Done", task.Cursor + 1)));

	private static ServerMaintenanceService Create(Clock clock, MaintenanceJob[] jobs,
		Action<MaintenanceTaskInfo>? save = null, params ServerMaintenanceTask[] rows)
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		return new ServerMaintenanceService(world.Object, clock, jobs, rows.ToDictionary(x => x.TaskKey), save ?? (_ => { }));
	}

	[TestMethod]
	public void Maintenance_CatalogueIsFixedAndOnlyEstablishedSchedulesAreEnabled()
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		var jobs = ServerMaintenanceJobs.Create(world.Object).ToArray();
		CollectionAssert.AreEquivalent(new[] { "economy", "tracks", "visits", "discord" },
			jobs.Where(x => x.DefaultMinutes.HasValue).Select(x => x.Key).ToArray());
		CollectionAssert.AreEquivalent(new[] { "corpses", "deadnpcs", "ordinarynpcs", "periods", "orphans",
			"shopperlogs", "playerlogs", "npclogs", "logfiles", "auctions", "restaurants", "hospitals" },
			jobs.Where(x => !x.DefaultMinutes.HasValue).Select(x => x.Key).ToArray());
		Assert.AreEqual("orphans", jobs.Single(x => x.ReportOnly).Key);
		var command = typeof(ImplementorModule).GetMethod("Maintenance", BindingFlags.NonPublic | BindingFlags.Static)!;
		Assert.AreEqual(PermissionLevel.Founder, command.GetCustomAttribute<CommandPermission>()!.PermissionLevel);
		Assert.IsNotNull(command.GetCustomAttribute<HelpInfo>());
		world.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void Retention_DefaultsAreOff_ChangingAgeAndResettingPreserveHoldsAndSchedule()
	{
		var world = new Mock<IFuturemud>();
		var jobs = ServerMaintenanceJobs.Create(world.Object).Where(x => x.DefaultRetention is not null).ToArray();
		var service = Create(new Clock(), jobs);
		Assert.HasCount(7, service.Tasks);
		Assert.IsTrue(service.Tasks.All(x => x.IntervalMinutes is null && x.NextRunUtc is null &&
		                                    x.Revision == 0 && x.DefaultRetention == x.Retention));
		MaintenanceTaskInfo State(string key) => service.Tasks.Single(x => x.Key == key);
		Assert.IsFalse(service.SetRetention("shopperlogs", 0, 7, 0, 0).Success);
		Assert.IsFalse(service.SetRetention("shopperlogs", 0, 7, 36501, 0).Success);
		Assert.IsFalse(service.SetRetention("shopperlogs", 0, 7, 1, 1001).Success);
		Assert.IsFalse(service.SetRetention("shopperlogs", 0, 7, 1, -1).Success);
		Assert.IsFalse(service.SetRetention("shopperlogs", 0, 7, null, 1).Success);
		Assert.IsFalse(service.SetAccountHold("shopperlogs", 0, 7, 2, true).Success);
		Assert.IsTrue(service.SetRetention("shopperlogs", 0, 7, 36500, 0).Success);
		Assert.IsNull(State("shopperlogs").IntervalMinutes);
		Assert.AreEqual(0, State("shopperlogs").Retention!.MinimumPerShopper);
		Assert.IsTrue(service.SetRetention("shopperlogs", 1, 7, 1, null).Success);
		Assert.AreEqual(0, State("shopperlogs").Retention!.MinimumPerShopper);
		Assert.IsTrue(service.SetRetention("shopperlogs", 2, 8, null, null).Success);
		Assert.AreEqual(50, State("shopperlogs").Retention!.MinimumPerShopper);
		Assert.IsFalse(service.SetAccountHold("playerlogs", 0, 0, 42, true).Success);
		Assert.IsFalse(service.SetAccountHold("playerlogs", 0, 7, -1, true).Success);
		Assert.IsTrue(service.SetAccountHold("playerlogs", 0, 7, 42, true).Success);
		Assert.IsFalse(service.SetAccountHold("playerlogs", 1, 7, 42, true).Success);
		Assert.IsFalse(service.SetRetention("playerlogs", 1, 7, 1, 0).Success);
		Assert.IsFalse(service.Run("playerlogs", 0, 7).Success, "A proposal predating the hold must expire.");
		Assert.IsTrue(service.Configure("playerlogs", 1, 7, 45, null).Success);
		var due = State("playerlogs").NextRunUtc;
		Assert.IsTrue(service.SetRetention("playerlogs", 2, 8, 3, null).Success);
		Assert.AreEqual(3, State("playerlogs").Retention!.Days);
		Assert.IsTrue(service.SetRetention("playerlogs", 3, 8, null, null).Success);
		var state = State("playerlogs");
		Assert.AreEqual(365, state.Retention!.Days);
		Assert.AreEqual(8, state.Retention.ChangedByAccountId);
		Assert.AreEqual(due, state.NextRunUtc);
		Assert.AreEqual(42, state.Retention.HeldAccountIds!.Single());
		Assert.IsEmpty(State("npclogs").Retention!.HeldAccountIds!);
		Assert.IsTrue(service.Configure("playerlogs", 4, 7, null, null, true).Success);
		Assert.IsNull(State("playerlogs").IntervalMinutes);
		Assert.IsTrue(service.SetAccountHold("playerlogs", 5, 7, 42, false).Success);
		Assert.IsEmpty(State("playerlogs").Retention!.HeldAccountIds!);
	}

	[TestMethod]
	public void Retention_RejectsBrokenSettingsWithoutDroppingHoldsOrClearingFailedState()
	{
		var job = Job(minutes: 1) with { DefaultRetention = new(30, null, [], null) };
		var clock = new Clock();
		var policy = new MaintenanceRetention(10, null, [7, 9], 11);
		var good = JsonSerializer.Serialize(policy);
		var row = new ServerMaintenanceTask
		{
			TaskKey = "test", IntervalMinutes = 1, NextRunUtc = clock.Now, Revision = 1,
			LastOutcome = "Failed", Retention = good, Cursor = 71
		};
		var service = Create(clock, [job], null, row);
		Assert.AreEqual(71L, service.Tasks.Single().Cursor);
		Assert.IsTrue(service.SetRetention("test", 1, 7, 45, null).Success);
		Assert.AreEqual(0L, service.Tasks.Single().Cursor);
		var withHold = Create(clock, [job], null, row);
		Assert.IsTrue(withHold.SetAccountHold("test", 1, 7, 9, false).Success);
		Assert.AreEqual(0L, withHold.Tasks.Single().Cursor);
		Assert.IsTrue(service.Tasks.Single().Paused);
		Assert.AreEqual("Failed", service.Tasks.Single().Outcome);
		CollectionAssert.AreEqual(new long[] { 7, 9 }, service.Tasks.Single().Retention!.HeldAccountIds!.ToArray());
		foreach (var invalid in new[]
		         {
			         "{", "null", "{}", null, good.Replace("HeldAccountIds", "Hold"),
			         good.Replace("[7,9]", "[7,7]"), good.Replace("[7,9]", "null"),
			         good.Replace("[7,9]", "[7,-1]"), good.Replace("{", "{\"Days\":1,"),
			         JsonSerializer.Serialize(policy with { Days = 0 }),
			         JsonSerializer.Serialize(policy with { MinimumPerShopper = 0 }),
			         JsonSerializer.Serialize(policy with { HeldAccountIds = Enumerable.Range(1, 501).Select(x => (long)x).ToArray() })
		         })
		{
			row.LastOutcome = "Succeeded";
			row.Retention = invalid;
			var refused = Create(clock, [job], null, row);
			refused.Tick();
			Assert.AreEqual("Invalid", refused.Tasks.Single().Outcome, invalid ?? "<missing>");
			Assert.IsFalse(refused.Preview("test").Success);
			Assert.IsFalse(refused.Run("test", 1, 7).Success);
			Assert.IsFalse(refused.SetAccountHold("test", 1, 7, 9, false).Success);
		}
	}

	[TestMethod]
	[DataRow("1", 1)]
	[DataRow("90D", 90)]
	[DataRow("36500d", 36500)]
	[DataRow("36501", 0)]
	[DataRow("-4d", 0)]
	[DataRow("1.5d", 0)]
	[DataRow("0d", 0)]
	[DataRow("10h", 0)]
	[DataRow("1dd", 0)]
	[DataRow("", 0)]
	public void RetentionParser_OnlyWholeDays(string text, int expected)
	{
		Assert.AreEqual(expected > 0, ImplementorModule.TryMaintenanceDays(text, out var days));
		if (expected > 0) Assert.AreEqual(expected, days);
	}

	[TestMethod]
	[DataRow("1m", 1)]
	[DataRow("23H", 1380)]
	[DataRow("365d", 525600)]
	[DataRow("525601m", 0)]
	[DataRow("366d", 0)]
	[DataRow("2147483647d", 0)]
	[DataRow("999999999999999m", 0)]
	[DataRow("1.5h", 0)]
	[DataRow("1w", 0)]
	[DataRow("0d", 0)]
	[DataRow("-1m", 0)]
	[DataRow("30", 0)]
	[DataRow("", 0)]
	public void TryMaintenanceInterval_OnlyAcceptsWholeBoundedIntervals(string text, int expected)
	{
		Assert.AreEqual(expected > 0, ImplementorModule.TryMaintenanceInterval(text, out var minutes));
		Assert.AreEqual(expected, minutes);
	}

	[TestMethod]
	public void Run_ManualDisabledTaskRecordsClaimAndCursorWithoutEnablingIt()
	{
		var clock = new Clock();
		var saves = new List<MaintenanceTaskInfo>();
		var service = Create(clock, [Job()], saves.Add);
		Assert.IsFalse(service.Run("test", 0, 0).Success);
		Assert.IsFalse(service.Run("bogus", 0, 1).Success);
		Assert.IsFalse(service.Configure("test", 0, 1, 0, null).Success);
		Assert.IsFalse(service.Configure("test", 0, 1, null, TimeOnly.MinValue).Success);
		Assert.AreEqual("Preview 0", service.Preview("test").Message);
		Assert.AreEqual(0, saves.Count);
		Assert.IsTrue(service.Run("test", 0, 7).Success);
		CollectionAssert.AreEqual(new[] { "Running", "Succeeded" }, saves.Select(x => x.Outcome).ToArray());
		Assert.AreEqual(7L, saves[1].LastRunByAccountId);
		Assert.IsNull(saves[1].NextRunUtc);
		Assert.AreEqual("Preview 1", service.Preview("test").Message);
		Assert.IsFalse(service.Run("test", 0, 7).Success);
		Assert.IsFalse(service.Configure("test", 1, 7, 5, null).Success);
		clock.Now = clock.Now.AddYears(10);
		service.Tick();
		Assert.AreEqual(2, saves.Count);
	}

	[TestMethod]
	public void History_BoundsReceiptsAndKeepsPositiveReportsAcrossEmptyPagesAndConfiguration()
	{
		var clock = new Clock();
		var service = Create(clock, [Job(start: cursor =>
			Task.FromResult(new MaintenanceResult($"Page {cursor}", cursor + 1, KeepReceipt: cursor < 15)))]);
		for (var i = 0; i < 18; i++)
		{
			Assert.IsTrue(service.Run("test", service.Tasks.Single().Revision, i + 1).Success);
			clock.Now = clock.Now.AddMinutes(1);
		}
		Assert.IsTrue(service.Configure("test", service.Tasks.Single().Revision, 19, 15, null).Success);
		var last = service.Tasks.Single();
		Assert.AreEqual("Page 17", last.Result);
		Assert.AreEqual(10, last.History.Count);
		Assert.AreEqual("Page 14", last.History[0].Result);
		Assert.AreEqual("Page 5", last.History[^1].Result);
		Assert.AreEqual(15L, last.History[0].AccountId);
		Assert.AreEqual(clock.Now.AddMinutes(-4), last.History[0].StartedUtc);
	}

	[TestMethod]
	public void History_MalformedReceiptCannotBeSilentlyOverwritten()
	{
		var clock = new Clock();
		var service = Create(clock, [Job()], null, new ServerMaintenanceTask
		{
			TaskKey = "test", Revision = 8, LastOutcome = "Succeeded", RecentRuns = "[invalid",
			IntervalMinutes = 5, NextRunUtc = clock.Now.AddMinutes(-5)
		});
		service.Tick();
		Assert.IsTrue(service.Tasks.Single().Paused);
		Assert.IsFalse(service.Run("test", 8, 1).Success);
	}

	[TestMethod]
	public void Tick_AnchorIsUtcAndMissedIntervalsCoalesceWithoutDriftAcrossRestart()
	{
		var clock = new Clock();
		var service = Create(clock, [Job()]);
		Assert.IsTrue(service.Configure("test", 0, 9, 90, new TimeOnly(4, 30)).Success);
		var first = service.Tasks.Single().NextRunUtc!.Value;
		Assert.AreEqual(clock.Now.AddDays(1), first);
		var row = new ServerMaintenanceTask
		{
			TaskKey = "test", Revision = 1, ConfiguredByAccountId = 9, Cursor = 82, IntervalMinutes = 90,
			NextRunUtc = DateTime.SpecifyKind(first, DateTimeKind.Unspecified), LastOutcome = "Never"
		};
		service = Create(clock, [Job()], null, row);
		Assert.AreEqual(DateTimeKind.Utc, service.Tasks.Single().NextRunUtc!.Value.Kind);
		clock.Now = first.AddDays(5).AddMinutes(21);
		service.Tick();
		service.Tick();
		var after = service.Tasks.Single();
		Assert.AreEqual(83L, after.Cursor);
		Assert.AreEqual(first.AddDays(5).AddMinutes(90), after.NextRunUtc);
		Assert.IsNull(after.LastRunByAccountId);
		Assert.IsTrue(service.Run("test", after.Revision, 5).Success);
		Assert.AreEqual(after.NextRunUtc, service.Tasks.Single().NextRunUtc);
		Assert.IsTrue(service.Configure("test", service.Tasks.Single().Revision, 9, null, null).Success);
		Assert.IsNull(service.Tasks.Single().NextRunUtc);
	}

	[TestMethod]
	public void Tick_SerialisesManualAndAutomaticWorkAndAppliesOnlyOnGameThread()
	{
		var clock = new Clock();
		var completion = new TaskCompletionSource<MaintenanceResult>();
		var applied = 0;
		var started = 0;
		var service = Create(clock, [Job("first", 1, _ => { started++; return completion.Task; }), Job("second", 1)]);
		clock.Now = clock.Now.AddMinutes(1);
		service.Tick();
		service.Tick();
		Assert.AreEqual(1, started);
		Assert.IsFalse(service.Run("second", 0, 1).Success);
		Assert.IsFalse(service.Configure("first", 1, 1, null, null).Success);
		Assert.IsFalse(service.Preview("first").Success);
		completion.SetResult(new MaintenanceResult("Committed", 2, () => applied = Environment.CurrentManagedThreadId));
		Assert.AreEqual(0, applied);
		service.Tick();
		Assert.AreEqual(Environment.CurrentManagedThreadId, applied);
		Assert.AreEqual(0L, service.Tasks.Single(x => x.Key == "second").Revision);
		service.Tick();
		Assert.AreEqual(2L, service.Tasks.Single(x => x.Key == "second").Revision);
	}

	[TestMethod]
	public void Stop_DrainsPendingCommitOnceAndRefusesNewActivity()
	{
		var clock = new Clock();
		var completion = new TaskCompletionSource<MaintenanceResult>();
		var count = 0;
		var service = Create(clock, [Job(start: _ => completion.Task)]);
		Assert.IsTrue(service.Run("test", 0, 1).Success);
		completion.SetResult(new MaintenanceResult("Applied", Apply: () => count++));
		service.Stop();
		service.Stop();
		Assert.AreEqual(1, count);
		Assert.AreEqual("Succeeded", service.Tasks.Single().Outcome);
		Assert.IsFalse(service.Run("test", 2, 1).Success);
	}

	[TestMethod]
	[DataRow("Running", "Interrupted", true)]
	[DataRow("Failed", "Failed", true)]
	[DataRow("garbage", "Invalid", false)]
	public void Tick_InterruptedAndMalformedStateRequiresReview(string saved, string expected, bool canResume)
	{
		var clock = new Clock();
		var service = Create(clock, [Job()], null, new ServerMaintenanceTask
		{
			TaskKey = "test", Revision = 4, LastOutcome = saved, IntervalMinutes = 1,
			NextRunUtc = clock.Now.AddDays(-1), Cursor = 13
		});
		service.Tick();
		var held = service.Tasks.Single();
		Assert.AreEqual(expected, held.Outcome);
		Assert.IsTrue(held.Paused);
		Assert.AreEqual(4L, held.Revision);
		Assert.AreEqual(canResume, service.Configure("test", 4, 42, 1, null).Success);
		clock.Now = clock.Now.AddMinutes(1);
		service.Tick();
		Assert.AreEqual(canResume ? 14L : 13L, service.Tasks.Single().Cursor);
	}

	[TestMethod]
	[DataRow(1, 0)]
	[DataRow(2, 1)]
	public void Run_LostClaimOrReceiptHoldsUntilReload(int failAt, int expected)
	{
		var clock = new Clock();
		var executions = 0;
		var service = Create(clock, [Job("test", 1, _ =>
		{
			executions++;
			return Task.FromResult(new MaintenanceResult("Done"));
		})], task => { if (task.Revision == failAt) throw new InvalidOperationException("commit reply lost"); });
		Assert.IsFalse(service.Run("test", 0, 1).Success);
		clock.Now = clock.Now.AddHours(1);
		service.Tick();
		var state = service.Tasks.Single();
		Assert.AreEqual("Uncertain", state.Outcome);
		Assert.IsFalse(service.Run("test", state.Revision, 1).Success);
		Assert.IsFalse(service.Configure("test", state.Revision, 1, 1, null).Success);
		Assert.AreEqual(expected, executions);
	}

	[TestMethod]
	[DataRow("startup")]
	[DataRow("worker")]
	[DataRow("callback")]
	public void Run_PassFailurePausesOnlyThatJobAndDoesNotAdvanceCursor(string phase)
	{
		var clock = new Clock();
		var error = new InvalidOperationException("deliberate failure");
		var service = Create(clock, [Job("bad", 1, _ => phase switch
		{
			"startup" => throw error,
			"worker" => Task.FromException<MaintenanceResult>(error),
			_ => Task.FromResult(new MaintenanceResult("Committed", 33, () => throw error))
		}), Job("ok", 1)]);
		Assert.IsFalse(service.Run("bad", 0, 10).Success);
		clock.Now = clock.Now.AddHours(1);
		service.Tick();
		var bad = service.Tasks.Single(x => x.Key == "bad");
		Assert.AreEqual("Failed", bad.Outcome);
		Assert.AreEqual("Failed", bad.History.Single().Outcome);
		Assert.IsTrue(bad.Paused);
		Assert.AreEqual(0L, bad.Cursor);
		Assert.AreEqual("Succeeded", service.Tasks.Single(x => x.Key == "ok").Outcome);
	}

	[TestMethod]
	public void Tick_StockTrackScheduleDrainsFasterThanMinuteIntervalsAndLetsOtherTasksRun()
	{
		var clock = new Clock();
		var backlog = 1250;
		var batches = 0;
		var service = Create(clock, [Job("tracks", 60, _ =>
		{
			var removed = Math.Min(ServerMaintenanceJobs.BatchSize, backlog);
			backlog -= removed;
			batches++;
			return Task.FromResult(new MaintenanceResult("Trimmed",
				DefaultDelayMinutes: ServerMaintenanceJobs.TrackBacklogDelay(removed, backlog)));
		}), Job("other", 60)]);
		clock.Now = clock.Now.AddHours(1);
		for (var i = 0; i < 10 && backlog > 0; i++)
		{
			// 600 net new tracks per minute exceeds one batch per minute.
			backlog += 10;
			service.Tick();
			clock.Now = clock.Now.AddSeconds(1);
		}
		Assert.AreEqual(0, backlog);
		Assert.AreEqual(3, batches);
		Assert.AreEqual("Succeeded", service.Tasks.Single(x => x.Key == "other").Outcome);
		Assert.IsTrue(service.Tasks.Single(x => x.Key == "tracks").NextRunUtc > clock.Now.AddMinutes(59));
		Assert.AreEqual(1, ServerMaintenanceJobs.TrackBacklogDelay(0, 2));
	}

	[TestMethod]
	public void Backlog_ContinuesOverHeldPagesAndCursorlessBatchesWithoutChangingTheScheduleOrHolds()
	{
		var clock = new Clock();
		var visited = new List<long>();
		var job = Job("log", start: cursor =>
		{
			visited.Add(cursor);
			return Task.FromResult(visited.Count switch
			{
				1 => new MaintenanceResult("All held", 500),
				2 => new MaintenanceResult("Removed", MoreWork: true),
				_ => new MaintenanceResult("Done")
			});
		}) with { DefaultRetention = new(15, null, [], null) };
		var service = Create(clock, [job, Job("other")]);
		MaintenanceTaskInfo State() => service.Tasks.Single(x => x.Key == job.Key);
		Assert.IsTrue(service.SetAccountHold("log", 0, 42, 56, true).Success);
		Assert.IsFalse(service.StartBacklog("log", 0, 42, 10).Success);
		Assert.IsFalse(service.StartBacklog("log", 1, 0, 10).Success);
		Assert.IsFalse(service.StartBacklog("log", 1, 42, 0).Success);
		Assert.IsFalse(service.StartBacklog("log", 1, 42, 10001).Success);
		Assert.IsTrue(service.StartBacklog("LOG", 1, 42, 10).Success);
		Assert.AreEqual(1, visited.Count);
		Assert.AreEqual(500L, State().Cursor);
		Assert.AreEqual(1, service.Backlog!.CompletedPasses);
		Assert.IsNull(service.Backlog.StopReason);
		Assert.IsFalse(service.StartBacklog("other", 0, 42, 10).Success);
		Assert.IsFalse(service.CancelBacklog("other", 42).Success);
		Assert.IsFalse(service.CancelBacklog("log", 0).Success);
		Assert.IsFalse(service.Configure("log", State().Revision, 42, 10, null).Success);
		Assert.IsFalse(service.SetAccountHold("log", State().Revision, 42, 56, false).Success);
		Assert.IsFalse(service.SetRetention("log", State().Revision, 42, 1, null).Success);
		Assert.IsFalse(service.Run("log", State().Revision, 42).Success);
		service.Tick();
		Assert.AreEqual(2, visited.Count);
		Assert.IsNull(service.Backlog.StopReason);
		service.Tick();
		service.Tick();
		CollectionAssert.AreEqual(new long[] { 0, 500, 0 }, visited);
		Assert.AreEqual(3, service.Backlog.CompletedPasses);
		StringAssert.Contains(service.Backlog.StopReason!, "end");
		Assert.AreEqual(7L, State().Revision);
		Assert.AreEqual(56L, State().Retention!.HeldAccountIds!.Single());
		Assert.IsNull(State().NextRunUtc);
		Assert.IsTrue(State().History.All(x => x.AccountId == 42));
		Assert.IsFalse(service.CancelBacklog("log", 42).Success);
	}

	[TestMethod]
	public void Backlog_FinishesBusyOwnerWhileOneOffPassesRotate()
	{
		var job = Job(start: _ => Task.FromResult(new MaintenanceResult("More", Cursor: 51,
			MoreWork: true, BacklogCursor: 30)));
		var service = Create(new Clock(), [job]);
		Assert.IsTrue(service.StartBacklog("test", 0, 7, 1).Success);
		Assert.AreEqual(30L, service.Tasks.Single().Cursor);
		Assert.IsTrue(service.Run("test", 2, 7).Success);
		Assert.AreEqual(51L, service.Tasks.Single().Cursor);
	}

	[TestMethod]
	public void Backlog_SharesTurnsWithOverdueWorkAndKeepsAnchoredDueTime()
	{
		var clock = new Clock();
		var jobs = new[] { Job("manual", 60), Job("due", 1, _ =>
			Task.FromResult(new MaintenanceResult("Still due", DefaultDelayMinutes: 0))) };
		var service = Create(clock, jobs);
		var due = service.Tasks.First(x => x.Key == "manual").NextRunUtc;
		clock.Now = clock.Now.AddMinutes(1);
		Assert.IsTrue(service.StartBacklog("manual", 0, 41, 3).Success);
		service.Tick();
		Assert.AreEqual(1, service.Backlog!.CompletedPasses);
		service.Tick();
		Assert.AreEqual(2, service.Backlog.CompletedPasses);
		service.Tick();
		service.Tick();
		Assert.AreEqual(3, service.Backlog.CompletedPasses);
		StringAssert.Contains(service.Backlog.StopReason!, "Pass limit");
		Assert.AreEqual(2, service.Tasks.Single(x => x.Key == "due").History.Count);
		var task = service.Tasks.Single(x => x.Key == "manual");
		Assert.AreEqual(due, task.NextRunUtc);
		Assert.AreEqual(3L, task.Cursor);
		Assert.IsTrue(service.StartBacklog("manual", task.Revision, 41, 10).Success);
		Assert.AreEqual(4L, service.Tasks.Single(x => x.Key == "manual").Cursor);
		clock.Now = clock.Now.Add(ServerMaintenanceService.BacklogBudget);
		service.Tick();
		StringAssert.Contains(service.Backlog.StopReason!, "Time limit");
		Assert.AreEqual(1, service.Backlog.CompletedPasses);
	}

	[TestMethod]
	public void Backlog_MonotonicLimitStopsNewPassesAfterUtcClockMovesBack()
	{
		var clock = new Clock();
		var service = Create(clock, [Job()]);
		Assert.IsTrue(service.StartBacklog("test", 0, 7, 10).Success);
		clock.Now = clock.Now.AddDays(-1);
		clock.Elapsed += ServerMaintenanceService.BacklogBudget.Ticks;
		service.Tick();
		Assert.AreEqual(1, service.Backlog!.CompletedPasses);
		StringAssert.Contains(service.Backlog.StopReason!, "Time limit");
		Assert.AreEqual(2L, service.Tasks.Single().Revision);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Backlog_CancellationAndShutdownFinishAnInFlightPassExactlyOnce(bool shutdown)
	{
		var clock = new Clock();
		var pending = new TaskCompletionSource<MaintenanceResult>();
		var started = 0;
		var applied = 0;
		var service = Create(clock, [Job(start: _ => { started++; return pending.Task; })]);
		Assert.IsTrue(service.StartBacklog("test", 0, 7, 50).Success);
		Assert.AreEqual("Running", service.Tasks.Single().Outcome);
		Assert.AreEqual(0, service.Backlog!.CompletedPasses);
		if (!shutdown)
		{
			Assert.IsTrue(service.CancelBacklog("test", 9).Success);
			Assert.IsFalse(service.StartBacklog("test", 1, 9, 50).Success);
		}
		pending.SetResult(new MaintenanceResult("More", 17, () => applied++));
		if (shutdown) service.Stop();
		service.Tick();
		service.Tick();
		Assert.AreEqual(1, started);
		Assert.AreEqual(1, applied);
		Assert.AreEqual(1, service.Backlog.CompletedPasses);
		StringAssert.Contains(service.Backlog.StopReason!, shutdown ? "stopping" : "#9");
		Assert.AreEqual(17L, service.Tasks.Single().Cursor);
		Assert.AreEqual(7L, service.Tasks.Single().LastRunByAccountId);
	}

	[TestMethod]
	[DataRow("partial", "Partial")]
	[DataRow("fail", "Failed")]
	[DataRow("claim", "Uncertain")]
	[DataRow("receipt", "Uncertain")]
	public void Backlog_StopsAfterPartialFailureAndUncertainCommit(string mode, string outcome)
	{
		var clock = new Clock();
		var calls = 0;
		var service = Create(clock, [Job(start: _ =>
		{
			calls++;
			if (mode == "fail") throw new InvalidOperationException("deliberate failure");
			return Task.FromResult(new MaintenanceResult("More", 5, Retry: mode == "partial"));
		})], task =>
		{
			if (mode == "claim" && task.Revision == 1 || mode == "receipt" && task.Revision == 2)
				throw new InvalidOperationException("lost reply");
		});
		Assert.IsFalse(service.StartBacklog("test", 0, 7, 10).Success);
		service.Tick();
		service.Tick();
		Assert.AreEqual(outcome, service.Tasks.Single().Outcome);
		Assert.IsNotNull(service.Backlog!.StopReason);
		Assert.AreEqual(mode == "claim" ? 0 : 1, calls);
		if (outcome != "Partial")
			Assert.IsFalse(service.StartBacklog("test", service.Tasks.Single().Revision, 7, 3).Success);
	}

	[TestMethod]
	public void OrphanReport_SeparatesReceiptSamplesFromScanPositionAndCapsCompletePages()
	{
		var clock = new Clock();
		var service = Create(clock, [Job("orphans", start: after =>
		{
			var ids = Enumerable.Range((int)after + 1, 500).Select(x => (long)x).ToArray();
			return Task.FromResult(new MaintenanceResult("Sample", after + 500,
				Report: new ItemReportPage(ids[^1], ids, after == 500)));
		}) with { ReportOnly = true }]);
		Assert.IsTrue(service.StartBacklog("orphans", 0, 42, 300).Success);
		var actor = Mock.Of<ICharacter>();
		service.Tick();
		var report = service.OrphanReport!;
		Assert.AreEqual(1000, report.Candidates.Count);
		Assert.AreEqual(0L, report.AfterId);
		Assert.AreEqual(1000L, report.ThroughId);
		Assert.IsTrue(report.Incomplete);
		StringAssert.Contains(ImplementorModule.DescribeOrphanReport(report, 2, actor), "#51");
		StringAssert.Contains(ImplementorModule.DescribeOrphanReport(report, int.MaxValue, actor), "Choose a page");
		for (var i = 0; i < 300; i++) service.Tick();
		Assert.AreEqual(ServerMaintenanceService.ReportCapacity, service.OrphanReport!.Candidates.Count);
		Assert.AreEqual(200, service.Backlog!.CompletedPasses);
		StringAssert.Contains(service.Backlog.StopReason!, "Report full");
		var cursor = service.Tasks.Single().Cursor;
		Assert.AreEqual(ServerMaintenanceService.ReportCapacity, cursor);
		Assert.IsTrue(service.Run("orphans", service.Tasks.Single().Revision, 7).Success);
		Assert.AreEqual(cursor, service.OrphanReport.AfterId);
		Assert.AreEqual(cursor + 1, service.OrphanReport.Candidates[0]);
		Assert.AreEqual(500, service.OrphanReport.Candidates.Count);
		Assert.IsFalse(service.OrphanReport.Incomplete);
	}

	[TestMethod]
	public void Backlog_AuthorisationDoesNotSurviveAServiceRestart()
	{
		var row = new ServerMaintenanceTask { TaskKey = "test", Revision = 2, LastOutcome = "Succeeded", Cursor = 1 };
		var clock = new Clock();
		var service = Create(clock, [Job()], null, row);
		service.Tick();
		Assert.IsNull(service.Backlog);
		Assert.AreEqual(1L, service.Tasks.Single().Cursor);
		Assert.IsTrue(service.StartBacklog("test", 2, 7, 10).Success);
		Assert.IsTrue(service.CancelBacklog("test", 7).Success);
		service.Tick();
		Assert.AreEqual(2L, service.Tasks.Single().Cursor);
		Assert.IsTrue(service.Configure("test", 4, 7, 60, null).Success);
		row.LastOutcome = "Running";
		service = Create(clock, [Job()], null, row);
		Assert.IsFalse(service.StartBacklog("test", 2, 7, 10).Success);
		Assert.AreEqual("Interrupted", service.Tasks.Single().Outcome);
	}

	[TestMethod]
	public void WakeEconomy_HonoursExplicitDisableAndScheduleUntilReset()
	{
		var clock = new Clock();
		var service = Create(clock, [Job("economy", 1, _ =>
			Task.FromResult(new MaintenanceResult("Caught up", DefaultDelayMinutes: 60)))]);
		service.WakeEconomy();
		service.Tick();
		Assert.AreEqual(clock.Now.AddHours(1), service.Tasks.Single().NextRunUtc);
		Assert.IsTrue(service.Configure("economy", 2, 7, null, null).Success);
		service.WakeEconomy();
		clock.Now = clock.Now.AddHours(2);
		service.Tick();
		Assert.AreEqual(3L, service.Tasks.Single().Revision);
		Assert.IsTrue(service.Configure("economy", 3, 7, 120, null).Success);
		service.WakeEconomy();
		service.Tick();
		Assert.AreEqual(4L, service.Tasks.Single().Revision);
		clock.Now = clock.Now.AddHours(2);
		service.Tick();
		Assert.AreEqual(clock.Now.AddHours(2), service.Tasks.Single().NextRunUtc);
		Assert.IsTrue(service.Configure("economy", 6, 7, null, null, true).Success);
		Assert.IsNull(service.Tasks.Single().ConfiguredByAccountId);
		service.WakeEconomy();
		service.Tick();
		Assert.AreEqual(clock.Now.AddHours(1), service.Tasks.Single().NextRunUtc);
	}
}
