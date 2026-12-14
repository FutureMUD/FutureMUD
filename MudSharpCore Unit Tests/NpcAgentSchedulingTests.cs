#nullable enable

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcAgentSchedulingTests
{
	[TestMethod]
	public void Periodic_EarlyHeartbeatWaitsForTheReservedInstantWithoutSkippingACycleOrAdvancingAnEntry()
	{
		var beat = DateTime.UtcNow;
		var due = beat.AddMilliseconds(125);
		Assert.AreEqual(due, NpcAgentRuntime.WakeAdmission("periodic", beat, due));
		Assert.AreEqual(beat, NpcAgentRuntime.WakeAdmission("periodic", beat, beat.AddSeconds(-10)));
		Assert.IsNull(NpcAgentRuntime.WakeAdmission("periodic", beat, beat.AddSeconds(30)));
		Assert.IsNull(NpcAgentRuntime.WakeAdmission("pc-entry", beat, due));
		Assert.AreEqual(beat, NpcAgentRuntime.WakeAdmission("review", beat, due));
		Assert.AreEqual(beat, NpcAgentRuntime.WakeAdmission("court", beat, due));
	}

	[TestMethod]
	public void Admission_RotatesDefinitionsBodiesAndSpeakersAndAgesBackgroundWork()
	{
		var order = new NpcTurnOrder();
		var now = DateTime.UtcNow;
		var rows = new[] { (1, 100, 10), (1, 100, 11), (1, 101, 10), (2, 102, 10) };
		(int, int, int) Pick() => rows.MinBy(x => order.Priority(x.Item1, x.Item2, x.Item3, now, false, now));
		Assert.AreEqual((1, 100, 10), Pick());
		order.Admit(1, 100, 10);
		Assert.AreEqual((2, 102, 10), Pick());
		order.Admit(2, 102, 10);
		Assert.AreEqual((1, 101, 10), Pick());
		order.Admit(1, 101, 10);
		order.Admit(2, 102, 10);
		Assert.AreEqual((1, 100, 11), Pick());
		var due = order.Priority(2, 102, null, now.AddSeconds(-4), false, now);
		Assert.IsTrue(due.CompareTo(order.Priority(3, 103, 12, now, false, now)) < 0);
	}

	[TestMethod]
	public void Admission_QuickLevelsGoFirstUntilOlderWorkAgesIntoTheSameQueue()
	{
		var order = new NpcTurnOrder();
		var now = DateTime.UtcNow;
		var fresh = now.AddMilliseconds(-500);
		order.Admit(1, 10, 5);
		var appraisal = order.Priority(1, 10, 5, fresh, true, now, "appraisal");
		var routine = order.Priority(2, 20, 6, fresh, false, now, "routine");
		var reasoning = order.Priority(3, 30, 7, fresh, false, now, "reasoning");
		Assert.IsTrue(appraisal.CompareTo(routine) < 0);
		Assert.IsTrue(routine.CompareTo(reasoning) < 0);
		var old = now.AddSeconds(-3);
		Assert.IsTrue(appraisal.CompareTo(order.Priority(1, 10, null, old, false, now, "reasoning")) < 0);
		order.Admit(1, 10, 5);
		var aged = order.Priority(1, 10, null, old, false, now, "reasoning");
		Assert.IsTrue(aged.CompareTo(order.Priority(1, 10, 5, fresh, true, now, "appraisal")) < 0);
		Assert.IsTrue(order.Priority(2, 20, 6, now.AddSeconds(-3), false, now, "routine").CompareTo(aged) < 0);
	}

	private sealed class UncooperativeProvider : IStorytellerRequestAdapter
	{
		internal readonly TaskCompletionSource<bool> Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
		internal readonly TaskCompletionSource<BinaryData> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);
		internal readonly AsyncLocal<int> Context = new();
		public Task<BinaryData> SendAsync(string apiKey, BinaryData request, CancellationToken cancellationToken)
		{
			Started.TrySetResult(Context.Value == 0);
			return Result.Task;
		}
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public async Task RetiredTransport_DoesNotInheritGameContextOrPublishLateResults(bool fail)
	{
		var provider = new UncooperativeProvider();
		provider.Context.Value = 1234;
		var cancel = new CancellationTokenSource();
		var task = NpcAgentRuntime.SendOffThread(provider, "", BinaryData.FromString("{}"), cancel.Token);
		Assert.IsTrue(await provider.Started.Task.WaitAsync(TimeSpan.FromSeconds(5)));
		await cancel.CancelAsync();
		Assert.IsFalse(task.IsCompleted);
		var observer = NpcAgentRuntime.ObserveRetired(task, cancel);
		if (fail) provider.Result.SetException(new InvalidOperationException());
		else provider.Result.SetResult(BinaryData.FromString("late result"));
		await observer.WaitAsync(TimeSpan.FromSeconds(5));
		Assert.IsTrue(observer.IsCompletedSuccessfully);
		Assert.AreEqual(1234, provider.Context.Value);
	}
}
