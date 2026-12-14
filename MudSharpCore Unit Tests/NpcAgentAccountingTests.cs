#nullable enable

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcAgentAccountingTests
{
	private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
	private static readonly NpcAgentStore.ReservationRequest Request =
		new(new(1, 2, false, 100, 50, 3, 1, 1000), null, DateTime.MaxValue);

	[TestMethod]
	public async Task Writer_SerialisesWorkWithoutBlockingOwnerOrInheritingAmbientContext()
	{
		var ambient = new AsyncLocal<int> { Value = 7 };
		var started = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
		using var release = new ManualResetEventSlim();
		using var cancel = new CancellationTokenSource();
		var sequence = new List<string>();
		var worker = new NpcAgentAccounting((request, _, _) =>
		{
			sequence.Add("reserve");
			started.TrySetResult(ambient.Value);
			if (!release.Wait(Timeout)) throw new TimeoutException();
			return new(request.Allowance.Body);
		}, _ => sequence.Add("settle"), () => sequence.Add("recover"));

		var first = worker.Reserve(Request, TimeProvider.System, CancellationToken.None);
		try
		{
			Assert.AreEqual(0, await started.Task.WaitAsync(Timeout));
			Assert.AreEqual(7, ambient.Value);
			Assert.IsFalse(first.IsCompleted);
			var settlement = worker.Settle(new(2, 10, 4, true));
			var cancelled = worker.Reserve(Request, TimeProvider.System, cancel.Token);
			Assert.IsFalse(settlement.IsCompleted);
			Assert.IsFalse(worker.Drain(TimeSpan.Zero));
			cancel.Cancel();
			release.Set();
			Assert.IsTrue((await first.WaitAsync(Timeout)).Value!.Approved);
			Assert.IsTrue((await settlement.WaitAsync(Timeout)).Value);
			Assert.IsFalse((await cancelled.WaitAsync(Timeout)).Value!.Approved);
			Assert.IsTrue(worker.Drain(TimeSpan.Zero));
			CollectionAssert.AreEqual(new[] { "recover", "reserve", "settle" }, sequence);
		}
		finally { release.Set(); }
	}

	[TestMethod]
	public async Task SettlementFailure_BlocksEvenAlreadyQueuedAdmissionsUntilEveryFailedChargeIsSaved()
	{
		var fail = true;
		var admissions = 0;
		var worker = new NpcAgentAccounting((_, _, _) => new(++admissions), _ =>
		{
			if (fail) throw new InvalidOperationException();
		}, () => { });

		var first = new NpcAgentAccounting.Settlement(12, null, null, true);
		var second = new NpcAgentAccounting.Settlement(13, null, null, false);
		var one = worker.Settle(first);
		var two = worker.Settle(second);
		var next = worker.Reserve(Request, TimeProvider.System, CancellationToken.None);
		Assert.IsFalse((await one.WaitAsync(Timeout)).Value);
		Assert.IsFalse((await two.WaitAsync(Timeout)).Value);
		Assert.IsNull((await next.WaitAsync(Timeout)).Value);
		fail = false;
		Assert.IsTrue((await worker.Settle(first).WaitAsync(Timeout)).Value);
		Assert.IsNull((await worker.Reserve(Request, TimeProvider.System, CancellationToken.None).WaitAsync(Timeout)).Value);
		Assert.AreEqual(0, admissions);
		Assert.IsTrue((await worker.Settle(second).WaitAsync(Timeout)).Value);
		Assert.IsTrue((await worker.Reserve(Request, TimeProvider.System, CancellationToken.None).WaitAsync(Timeout)).Value!.Approved);
		Assert.AreEqual(1, admissions);
	}

	[TestMethod]
	public async Task Recovery_FailsClosedRetriesBeforeAdmissionAndDoesNotEchoSecrets()
	{
		var recoveryAttempts = 0;
		var admitted = 0;
		var worker = new NpcAgentAccounting((_, _, _) => new(++admitted), _ => { }, () =>
		{
			if (++recoveryAttempts == 1) throw new InvalidOperationException("fake-private-data");
		});

		var clock = TimeProvider.System;
		var expired = await worker.Reserve(Request with { Deadline = DateTime.MinValue }, clock, default).WaitAsync(Timeout);
		Assert.IsFalse(expired.Value!.Approved);
		Assert.AreEqual(0, recoveryAttempts);
		var failed = await worker.Reserve(Request, clock, default).WaitAsync(Timeout);
		Assert.IsTrue(failed.Value!.Faulted);
		Assert.IsFalse(failed.Value.Approved);
		Assert.IsFalse(failed.Value.Refusal!.Contains("fake-private-data", StringComparison.Ordinal));
		Assert.AreEqual(0, admitted);
		for (var i = 0; i < 2; i++)
			Assert.IsTrue((await worker.Reserve(Request, clock, default).WaitAsync(Timeout)).Value!.Approved);
		Assert.AreEqual(2, recoveryAttempts);
		Assert.AreEqual(2, admitted);
	}
}
