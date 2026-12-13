#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Groups;

namespace MudSharp_Unit_Tests.NPC;

[TestClass]
public class PeriodicAiDecisionTests
{
	private sealed class Clock : TimeProvider
	{
		public long Ticks { get; set; }
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;
		public override long GetTimestamp() => Ticks;
	}

	// Bypass the persistence constructor the same way as NPCAIEventSubscriptionTests.
	private sealed class TickReceiver : MudSharp.NPC.NPC
	{
		private TickReceiver() : base((MudSharp.Models.Npc)null!, null!, null!) { }
		internal HeartbeatManagerDelegate Subscription => FiveSecondHeartbeat;
		internal int Fired { get; private set; }
		public override bool HandleEvent(EventType type, params dynamic[] arguments)
		{
			Assert.AreEqual(EventType.FiveSecondTick, type);
			Assert.AreSame(this, arguments[0]);
			Fired++;
			return false;
		}
	}

	[TestMethod]
	public void AutomaticHeartbeat_UnsubscribingDuringDispatchCancelsWholeNpcEventEvenAfterReattach()
	{
		var world = new Mock<IFuturemud>();
		var scheduled = new Queue<ISchedule>();
		world.Setup(x => x.Scheduler.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(scheduled.Enqueue);
		var manager = new HeartbeatManager(world.Object);
		var actor = (TickReceiver)RuntimeHelpers.GetUninitializedObject(typeof(TickReceiver));
		// The first one-second heartbeat runs generation two. Put both receivers in it.
		HeartbeatManagerDelegate other = () => { };
		manager.FuzzyFiveSecondHeartbeat += other;
		manager.FuzzyFiveSecondHeartbeat += actor.Subscription;
		for (var i = 0; i < 4; i++) manager.FuzzyFiveSecondHeartbeat += other;
		var detached = false;
		manager.FuzzyFiveSecondHeartbeat += () =>
		{
			if (detached) return;
			detached = true;
			manager.FuzzyFiveSecondHeartbeat -= actor.Subscription;
			manager.FuzzyFiveSecondHeartbeat += actor.Subscription;
		};
		manager.StartHeartbeatTick();
		scheduled.Dequeue().Fire();
		Assert.IsTrue(detached);
		Assert.AreEqual(0, actor.Fired);
		scheduled.Dequeue().Fire();
		Assert.AreEqual(1, actor.Fired);
		manager.ManuallyFireHeartbeat5Second();
		Assert.AreEqual(2, actor.Fired);
	}

	[TestMethod]
	public void Queue_BoundsByCountCoalescesAndCancelsReattachedSubscribers()
	{
		var world = new Mock<IFuturemud>();
		var scheduled = new Queue<ISchedule>();
		world.Setup(x => x.Scheduler.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(scheduled.Enqueue);
		var fired = new List<int>();
		var queue = new AiHeartbeatQueue(world.Object, (callback, _) => callback(), new Clock());
		var ticks = Enumerable.Range(0, AiHeartbeatQueue.MaximumCallbacks + 3)
			.Select(i => new HeartbeatManagerDelegate(() => fired.Add(i))).ToArray();
		foreach (var tick in ticks) queue.Enqueue(tick, "Minute");
		queue.Dispatch();
		Assert.AreEqual(AiHeartbeatQueue.MaximumCallbacks, fired.Count);
		queue.Enqueue(ticks[^2], "Minute");
		queue.Cancel(ticks[^3]);
		queue.Enqueue(ticks[^3], "Minute");
		queue.Dispatch();
		Assert.AreEqual(1, scheduled.Count);
		scheduled.Dequeue().Fire();
		CollectionAssert.AreEqual(Enumerable.Range(0, ticks.Length - 3)
			.Concat([ticks.Length - 2, ticks.Length - 1, ticks.Length - 3]).ToArray(), fired);
		Assert.IsEmpty(scheduled);
	}

	[TestMethod]
	public void Queue_SlowCallbackFinishesBeforeYieldAndNextSliceCanBeCancelled()
	{
		var world = new Mock<IFuturemud>();
		var clock = new Clock();
		ISchedule? continuation = null;
		world.Setup(x => x.Scheduler.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(x => continuation = x);
		var queue = new AiHeartbeatQueue(world.Object, (callback, _) => callback(), clock);
		HeartbeatManagerDelegate stale = () => Assert.Fail("Removed actor ran");
		queue.Enqueue(() => clock.Ticks += AiHeartbeatQueue.MaximumElapsed.Ticks, "Minute");
		queue.Enqueue(stale, "FiveSecond");
		queue.Dispatch();
		Assert.IsNotNull(continuation);
		queue.Cancel(stale);
		continuation.Fire();
		world.Verify(x => x.Scheduler.AddSchedule(It.IsAny<ISchedule>()), Times.Once);
	}

	[TestMethod]
	public void PredicateBudget_ChargesCumulativeExecutionButExcludesNativeWorkBetweenCalls()
	{
		var world = new Mock<IFuturemud>();
		var clock = new Clock();
		var budget = new WorldProgCallback(clock);
		var prog = Predicate();
		prog.Setup(x => x.Execute(It.IsAny<object[]>())).Returns(() =>
		{
			clock.Ticks += WorldProgCallback.MaximumElapsed.Ticks / 2;
			return false;
		});
		clock.Ticks += TimeSpan.TicksPerDay;
		Assert.IsTrue(budget.TryPredicate(world.Object, RuntimeProgCallback.GroupDecision, prog.Object, out var value, []));
		Assert.AreEqual(false, value);
		clock.Ticks += TimeSpan.TicksPerDay;
		Assert.IsFalse(budget.TryPredicate(world.Object, RuntimeProgCallback.GroupDecision, prog.Object, out _, []));
		Assert.IsTrue(new WorldProgCallback(clock).TryPredicate(world.Object, RuntimeProgCallback.GroupDecision,
			prog.Object, out _, []));
	}

	[TestMethod]
	public void PredicateBudget_SharesStepsAcrossDifferentProgsAndResetsForAnotherGroup()
	{
		var world = new Mock<IFuturemud>();
		var first = Predicate();
		var second = Predicate();
		var clock = new Clock();
		foreach (var prog in new[] { first, second })
		{
			prog.Setup(x => x.Execute(It.IsAny<object[]>())).Returns(() =>
			{
				for (var i = 0; i < WorldProgCallback.MaximumSteps / 2; i++) WorldProgCallback.Checkpoint();
				return true;
			});
		}

		var budget = new WorldProgCallback(clock);
		Assert.IsTrue(budget.TryPredicate(world.Object, RuntimeProgCallback.GroupDecision, first.Object, out _, []));
		Assert.IsFalse(budget.TryPredicate(world.Object, RuntimeProgCallback.GroupDecision, second.Object, out _, []));
		Assert.IsTrue(new WorldProgCallback(clock).TryPredicate(world.Object, RuntimeProgCallback.GroupDecision,
			second.Object, out _, []));
	}

	[TestMethod]
	public void Group_RealInterpreterStopsCandidateScanAndCanRecoverOnNextTick()
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var prog = new FutureProg(FutureProgTestBootstrap.Gameworld, "DecisionBudget", ProgVariableTypes.Boolean, [],
			"""
			var total = 0
			for (i : 200000)
				total += 1
			end for
			return false
			""");
		Assert.IsTrue(prog.Compile(), prog.CompileError);
		var world = new Mock<IFuturemud>();
		var monitor = new Mock<IRuntimePerformanceMonitor>();
		world.As<IRuntimePerformanceMonitorProvider>().SetupGet(x => x.RuntimePerformanceMonitor).Returns(monitor.Object);
		var group = new Mock<IGroupAI>();
		var attempts = 0;
		var completed = 0;
		void Decide(IGroupAI _)
		{
			attempts++;
			if (!prog.ExecuteDecision()) completed++;
		}

		PeriodicAiDecision.Group(world.Object, group.Object, Decide);
		Assert.AreEqual(0, completed);
		monitor.Verify(x => x.RecordProgCallback(RuntimeProgCallback.GroupDecision, prog.Id, It.IsAny<long>(), false, true),
			Times.Once);
		prog.FunctionText = "return false";
		Assert.IsTrue(prog.Compile(), prog.CompileError);
		PeriodicAiDecision.Group(world.Object, group.Object, Decide);
		Assert.AreEqual(2, attempts);
		Assert.AreEqual(1, completed);
		Assert.IsNull(PeriodicAiDecision.Current);
	}

	[TestMethod]
	public void Group_TemplatePreservesAlertnessArgumentsAndFailureNeverAllowsRoom()
	{
		var world = new Mock<IFuturemud>();
		var threat = Predicate();
		var avoid = Predicate();
		threat.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>()))
			.Returns((IEnumerable<ProgVariableTypes> types) => types.SequenceEqual(
				[ProgVariableTypes.Character, ProgVariableTypes.Text, ProgVariableTypes.Number]));
		avoid.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>()))
			.Returns((IEnumerable<ProgVariableTypes> types) => types.SequenceEqual(
				[ProgVariableTypes.Location, ProgVariableTypes.Number, ProgVariableTypes.Text]));
		world.Setup(x => x.FutureProgs.Get(1)).Returns(avoid.Object);
		world.Setup(x => x.FutureProgs.Get(2)).Returns(threat.Object);
		var template = new GroupAITemplate(new MudSharp.Models.GroupAiTemplate
		{
			Definition = """
			             <Definition><AvoidCellProg>1</AvoidCellProg><ConsidersThreatProg>2</ConsidersThreatProg>
			             <Emotes/><GroupType typename="invalid"/></Definition>
			             """
		}, world.Object);
		var room = new Mock<IRoom>().Object;
		var actor = new Mock<ICharacter>().Object;
		var group = new Mock<IGroupAI>().Object;
		threat.Setup(x => x.Execute(actor, "Wary", 1)).Returns(true);
		avoid.Setup(x => x.Execute(room, 1, "Wary")).Throws<InvalidOperationException>();
		var entered = false;
		PeriodicAiDecision.Group(world.Object, group, _ =>
		{
			Assert.IsTrue(template.ConsidersThreat(actor, GroupAlertness.Wary));
			if (!template.AvoidRoom(room, GroupAlertness.Wary)) entered = true;
		});
		Assert.IsFalse(entered);
		avoid.Verify(x => x.Execute(room, 1, "Wary"), Times.Once);
		world.Verify(x => x.DebugMessage(It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void Tick_FailedObserverStillAllowsPrimaryButFailedPrimarySuppressesFallback()
	{
		var world = new Mock<IFuturemud>();
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		var bad = Predicate();
		bad.SetupGet(x => x.CompileError).Returns("broken");
		var observer = new Mock<IEventObserverAI>();
		var primary = new Mock<IArtificialIntelligence>();
		var fallback = new Mock<IArtificialIntelligence>();
		observer.Setup(x => x.HandlesEvent(EventType.MinuteTick)).Returns(true);
		observer.Setup(x => x.HandleEvent(EventType.MinuteTick, It.IsAny<object[]>())).Returns(() => bad.Object.ExecuteDecision());
		primary.Setup(x => x.HandleEvent(EventType.MinuteTick, It.IsAny<object[]>())).Returns(() => bad.Object.ExecuteDecision());
		Assert.IsTrue(AIEventDispatcher.HandleEvent([primary.Object, observer.Object, fallback.Object],
			EventType.MinuteTick, actor.Object));
		primary.Verify(x => x.HandleEvent(EventType.MinuteTick, It.IsAny<object[]>()), Times.Once);
		fallback.Verify(x => x.HandleEvent(It.IsAny<EventType>(), It.IsAny<object[]>()), Times.Never);
		world.Verify(x => x.DebugMessage(It.IsAny<string>()), Times.Once);
		Assert.IsNull(PeriodicAiDecision.Current);
	}

	[TestMethod]
	public void DelayedWander_RechecksAttachmentPauseAndStasisBeforeDecision()
	{
		var ai = new Mock<IArtificialIntelligence>().Object;
		var actor = new Mock<IArtificialIntelligenceControlledCharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(new Mock<IFuturemud>().Object);
		var calls = 0;
		void Expire() => PeriodicAiDecision.Wander(ai, actor.Object, _ => calls++);
		Expire();
		actor.SetupGet(x => x.AIs).Returns([ai]);
		actor.SetupGet(x => x.State).Returns(CharacterState.Stasis);
		Expire();
		actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		actor.Setup(x => x.EffectsOfType<IPauseAIEffect>(null)).Returns([new Mock<IPauseAIEffect>().Object]);
		Expire();
		Assert.AreEqual(0, calls);
		actor.Setup(x => x.EffectsOfType<IPauseAIEffect>(null)).Returns([]);
		actor.Setup(x => x.EffectsOfType<PerformanceClaimEffect>(null))
			.Returns([new PerformanceClaimEffect(actor.Object, Guid.NewGuid())]);
		Expire();
		Assert.AreEqual(0, calls);
		actor.Setup(x => x.EffectsOfType<PerformanceClaimEffect>(null)).Returns([]);
		Expire();
		Assert.AreEqual(1, calls);
	}

	private sealed class Walking(MudSharp.Models.ArtificialIntelligence model, IFuturemud world) : WandererAI(model, world)
	{
		internal string SaveDefinition() => SaveToXml();
	}

	private sealed class Flying(MudSharp.Models.ArtificialIntelligence model, IFuturemud world) : FlyingWanderer(model, world)
	{
		internal string SaveDefinition() => SaveToXml();
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void WandererXml_RoundTripsEnabledProgAndPreservesLegacyDefault(bool flying)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var enabled = Predicate();
		enabled.SetupGet(x => x.Id).Returns(42);
		var always = Predicate();
		always.SetupGet(x => x.Id).Returns(1);
		world.SetupGet(x => x.AlwaysTrueProg).Returns(always.Object);
		world.Setup(x => x.FutureProgs.Get(42)).Returns(enabled.Object);
		world.Setup(x => x.FutureProgs.Get(0)).Returns((IFutureProg)null!);
		var model = new MudSharp.Models.ArtificialIntelligence();
		string RoundTrip(string enabledElement)
		{
			model.Definition = $"<Definition>{enabledElement}<TargetFlyingLayer>1</TargetFlyingLayer>" +
			                   "<TargetRestingLayer>0</TargetRestingLayer><EmoteText/></Definition>";
			return XElement.Parse(flying ? new Flying(model, world.Object).SaveDefinition() :
				new Walking(model, world.Object).SaveDefinition()).Element("IsWanderingProg")!.Value;
		}
		Assert.AreEqual("42", RoundTrip("<IsWanderingProg>42</IsWanderingProg>"));
		Assert.AreEqual("1", RoundTrip(""));
	}

	private static Mock<IFutureProg> Predicate()
	{
		var prog = new Mock<IFutureProg>();
		prog.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		return prog;
	}
}
