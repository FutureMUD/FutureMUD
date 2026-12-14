#nullable enable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp_Unit_Tests;

public sealed partial class NpcEmbodiedToolsTests
{
	private sealed class HeldProvider : IStorytellerRequestAdapter
	{
		internal int Sends;
		internal readonly TaskCompletionSource<bool> Sent = new(TaskCreationOptions.RunContinuationsAsynchronously);
		internal readonly TaskCompletionSource<BinaryData> Reply = new(TaskCreationOptions.RunContinuationsAsynchronously);

		public Task<BinaryData> SendAsync(string apiKey, BinaryData request, CancellationToken cancellationToken)
		{
			Interlocked.Increment(ref Sends);
			Sent.TrySetResult(true);
			return Reply.Task;
		}
	}

	private sealed class AdmissionScene
	{
		internal readonly ActionWorld Scene = new("wait");
		internal readonly EncounterClock Clock = new();
		internal readonly HeldProvider Provider = new();
		internal readonly NpcAgentRuntime Runtime;
		internal readonly NpcEmbodiedIntentEffect Intent;
		internal readonly List<NpcAgentAccounting.Settlement> Charges = [];
		internal readonly NpcAgentAccounting Worker;
		internal int Reservations;

		internal AdmissionScene(Action<CancellationToken>? beforeCommit = null,
			Action<NpcAgentAccounting.Settlement>? settle = null, bool uncertain = false)
		{
			var mind = Scene.Mind;
			var npc = Scene.Npc.Object;
			var world = npc.Gameworld;
			Runtime = NpcAgentRuntime.For(world);
			Runtime.Clock = Clock;
			Runtime.Transport = Provider;
			Worker = new NpcAgentAccounting((_, _, token) =>
			{
				beforeCommit?.Invoke(token);
				return uncertain ? new(++Reservations, "Lost acknowledgement", Faulted: true) : new(++Reservations);
			}, settle ?? Charges.Add, () => { });
			SetField(Runtime, "_accounting", Worker);
			var game = Mock.Get(world);
			game.SetupGet(x => x.Rooms).Returns(new All<IRoom> { Scene.Room.Object });
			game.Setup(x => x.GetStaticConfiguration("GPT_Secret_Key")).Returns("fixture");
			Scene.Npc.Setup(x => x.CurrentName.GetName(NameStyle.FullWithNickname)).Returns("Kosta");
			Scene.Other.SetupGet(x => x.IsPlayerCharacter).Returns(true);
			typeof(AIControlledAI).GetProperty("Gameworld")!.SetValue(mind, world);
			var policy = NpcAgentRuntime.WorldPolicy(world);
			policy.MaxConcurrentRequests = 1;
			policy.WorldDailyTokenLimit = 1000000;
			policy.Standard.MaxInputTokens = 32000;
			policy.Standard.MaxOutputTokens = 1024;
			var profile = new NpcThinkingProfile { Name = "brief" };
			profile.Levels["appraisal"] = new NpcThinkingLevelProfile
			{
				Enabled = true, Model = "gpt-5-mini", Effort = "low", Input = 16000, Output = 512, Hourly = 20
			};
			policy.ThinkingProfiles = new Dictionary<string, NpcThinkingProfile> { [profile.Name] = profile };
			mind.Thinking.Enabled = true;
			mind.Thinking.Baseline = "quiet";
			mind.Thinking.SetMood("quiet", "Quiet");
			mind.Thinking.ProfileName = profile.Name;
			mind.Thinking.SetRoute("pc-exit", "appraisal");
			Intent = new NpcEmbodiedIntentEffect(npc, mind.Id);
			Scene.Npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([Intent]);
			Assert.IsTrue(mind.IsReadyToBeUsed, string.Join(", ", mind.ConfigurationErrors(policy)));
		}

		internal int Count(string list) => ((ICollection)typeof(NpcAgentRuntime)
			.GetField(list, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(Runtime)!).Count;

		internal void Tick()
		{
			Clock.Time += TimeSpan.FromSeconds(1);
			NpcAgentRuntime.Process(Scene.Npc.Object.Gameworld);
		}

		internal void Begin()
		{
			NpcAgentRuntime.ObservedGesture(Scene.Mind, (INPC)Scene.Npc.Object, Scene.Other.Object, null);
			Assert.AreEqual(1, PendingTurns(Scene.Npc.Object).Count);
			Clock.Time += Scene.Mind.DebounceWindow;
			Tick();
			Assert.AreEqual(1, Count("_admitting"));
			Assert.AreEqual(0, Count("_running"));
			Assert.IsFalse(Provider.Sent.Task.IsCompleted);
		}

		internal void QueueSettlement() => typeof(NpcAgentRuntime).GetMethod("Settle",
			BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(Runtime, new object[] { 9L, 10L, 5L, true });

		internal void Drain() => Assert.IsTrue(Worker.Drain(TimeSpan.FromSeconds(5)));
	}

	[TestMethod]
	[DataRow("invalidation")]
	[DataRow("expiry")]
	[DataRow("plan")]
	[DataRow("shutdown")]
	public void Admission_CommitThenLossOfEligibility_ReleasesOnceWithoutTransport(string change)
	{
		var f = new AdmissionScene();
		f.Begin();
		f.Drain();
		var npc = f.Scene.Npc.Object;
		switch (change)
		{
			case "invalidation":
				NpcAgentRuntime.Invalidate(npc);
				Assert.AreEqual(1, f.Count("_admitting"), "A revoked body still owes its accounting receipt.");
				break;
			case "expiry":
				f.Clock.Time += f.Scene.Mind.DecisionDeadline;
				break;
			case "plan":
				SetField(f.Intent, "<PlanRevision>k__BackingField", f.Intent.PlanRevision + 1);
				break;
			case "shutdown":
				NpcAgentRuntime.Stop(npc.Gameworld);
				Assert.AreEqual(0, f.Count("_admitting"));
				break;
		}
		f.Tick();
		f.Drain();
		f.Tick();
		Assert.AreEqual(0, f.Count("_admitting"));
		Assert.AreEqual(0, f.Count("_unsettled"));
		Assert.AreEqual(1, f.Reservations);
		Assert.IsFalse(f.Provider.Sent.Task.IsCompleted);
		CollectionAssert.AreEqual(new[] { new NpcAgentAccounting.Settlement(1, null, null, false) }, f.Charges);
	}

	[TestMethod]
	public void Admission_StalledWriter_UsesOnlyIdleTimeAndKeepsRevokedBodyUntilReceipt()
	{
		using var release = new ManualResetEventSlim();
		using var started = new ManualResetEventSlim();
		var f = new AdmissionScene(_ =>
		{
			started.Set();
			if (!release.Wait(TimeSpan.FromSeconds(5))) throw new TimeoutException();
		});
		try
		{
			f.Begin();
			Assert.IsTrue(started.Wait(TimeSpan.FromSeconds(5)));
			var npc = f.Scene.Npc.Object;
			NpcAgentRuntime.ProcessIdle(npc.Gameworld, 2);
			Assert.AreEqual(1, f.Count("_admitting"));
			Assert.IsFalse(f.Provider.Sent.Task.IsCompleted);
			NpcAgentRuntime.Invalidate(npc);
			f.Tick();
			Assert.AreEqual(1, f.Count("_admitting"));
		}
		finally { release.Set(); }
		f.Drain();
		f.Tick();
		f.Drain();
		Assert.IsFalse(f.Provider.Sent.Task.IsCompleted);
		CollectionAssert.AreEqual(new[] { new NpcAgentAccounting.Settlement(1, null, null, false) }, f.Charges);
	}

	[TestMethod]
	public void Admission_LostCommitAcknowledgement_ReleasesPossibleChargeWithoutSending()
	{
		var f = new AdmissionScene(uncertain: true);
		f.Begin();
		f.Drain();
		f.Tick();
		f.Drain();
		Assert.IsFalse(f.Provider.Sent.Task.IsCompleted);
		CollectionAssert.AreEqual(new[] { new NpcAgentAccounting.Settlement(1, null, null, false) }, f.Charges);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public async Task Admission_FailedSettlementParksBothCommittedAndWaitingRequestsUntilRecovery(bool alreadyCommitted)
	{
		using var release = new ManualResetEventSlim();
		var attempts = 0;
		var f = new AdmissionScene(settle: x =>
		{
			if (x.Reservation != 9 || ++attempts != 1) return;
			if (!release.Wait(TimeSpan.FromSeconds(5))) throw new TimeoutException();
			throw new InvalidOperationException();
		});
		var world = f.Scene.Npc.Object.Gameworld;
		try
		{
			if (!alreadyCommitted) f.QueueSettlement();
			f.Begin();
			if (alreadyCommitted) f.QueueSettlement();
		}
		finally { release.Set(); }
		f.Drain();
		NpcAgentRuntime.ProcessIdle(world, 50);
		f.Tick();
		f.Drain();
		Assert.AreEqual(alreadyCommitted ? 1 : 0, f.Reservations);
		Assert.AreEqual(1, f.Count("_admitting"));
		Assert.AreEqual(1, f.Count("_unsettled"));
		Assert.IsFalse(f.Provider.Sent.Task.IsCompleted);
		f.Clock.Time += TimeSpan.FromSeconds(5);
		f.Tick();
		f.Drain();
		f.Tick();
		f.Drain();
		NpcAgentRuntime.ProcessIdle(world, 50);
		await f.Provider.Sent.Task.WaitAsync(TimeSpan.FromSeconds(5));
		Assert.AreEqual(2, attempts);
		Assert.AreEqual(1, f.Reservations);
		Assert.AreEqual(1, f.Provider.Sends);
		NpcAgentRuntime.Stop(world);
		f.Provider.Reply.TrySetResult(BinaryData.FromString("{}"));
	}

	[TestMethod]
	public async Task Admission_IdlePickupSendsOnceThenShutdownChargesUncertainAndIgnoresLateReply()
	{
		var f = new AdmissionScene();
		f.Begin();
		f.Drain();
		var world = f.Scene.Npc.Object.Gameworld;
		NpcAgentRuntime.ProcessIdle(world, 50);
		Assert.IsTrue(await f.Provider.Sent.Task.WaitAsync(TimeSpan.FromSeconds(5)));
		NpcAgentRuntime.ProcessIdle(world, 50);
		Assert.AreEqual(0, f.Count("_admitting"));
		Assert.AreEqual(1, f.Count("_running"));
		NpcAgentRuntime.Stop(world);
		f.Provider.Reply.SetResult(BinaryData.FromString("{}"));
		f.Tick();
		Assert.AreEqual(0, f.Count("_running"));
		Assert.AreEqual(0, f.Count("_unsettled"));
		Assert.AreEqual(1, f.Reservations);
		Assert.AreEqual(1, f.Provider.Sends);
		CollectionAssert.AreEqual(new[] { new NpcAgentAccounting.Settlement(1, null, null, true) }, f.Charges);
	}
}
