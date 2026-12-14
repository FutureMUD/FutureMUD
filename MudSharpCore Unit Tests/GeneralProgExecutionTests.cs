#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Discord;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Statements;
using MudSharp.FutureProg.Variables;

namespace MudSharp_Unit_Tests;

[TestClass]
public class GeneralProgExecutionTests
{
	private sealed class Clock : TimeProvider
	{
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;
		public long Increment { get; set; }
		private long _ticks;
		public override long GetTimestamp() => _ticks += Increment;
	}

	private readonly Clock _clock = new();
	private readonly Mock<IFuturemud> _world = new();
	private readonly Mock<IDiscordConnection> _discord = new();
	private readonly RuntimePerformanceMonitor _monitor = new();
	private readonly List<IFutureProg> _progs = [];
	private readonly Queue<ISchedule> _scheduled = new();

	public GeneralProgExecutionTests()
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var repository = new Mock<IUneditableAll<IFutureProg>>();
		repository.Setup(x => x.GetEnumerator()).Returns(() => _progs.GetEnumerator());
		var scheduler = new Mock<IScheduler>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(_scheduled.Enqueue);
		_world.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		_world.SetupGet(x => x.FutureProgs).Returns(repository.Object);
		_world.SetupGet(x => x.DiscordConnection).Returns(_discord.Object);
		_world.As<IRuntimePerformanceMonitorProvider>().SetupGet(x => x.RuntimePerformanceMonitor).Returns(_monitor);
		_monitor.Enable();
	}

	private FutureProg Compile(string name, string source, ProgVariableTypes type,
		params Tuple<ProgVariableTypes, string>[] parameters)
	{
		var prog = new FutureProg(_world.Object, name, type, parameters, source);
		_progs.Add(prog);
		Assert.IsTrue(prog.Compile(), prog.CompileError);
		return prog;
	}

	private string Report()
	{
		var report = new StringBuilder();
		_monitor.AppendReport(report, CultureInfo.InvariantCulture);
		return report.ToString();
	}

	[TestMethod]
	public void Guarded_InterruptedStaticResultIsNeverPublishedAndNormalCacheHitsRemainFast()
	{
		var prog = Compile("GuardedStatic", "return @input", ProgVariableTypes.Number,
			Tuple.Create(ProgVariableTypes.Number, "input"));
		prog.StaticType = FutureProgStaticType.FullyStatic;
		_clock.Increment = WorldProgCallback.MaximumElapsed.Ticks;
		Assert.AreEqual(ProgRunOutcome.TimeLimit, WorldProgCallback.RunGuarded(_world.Object,
			RuntimeProgCallback.Manual, prog, out var result, [12M], _clock));
		Assert.IsNull(result);
		Assert.AreEqual(21M, prog.Execute(21M));
		Assert.AreEqual(21M, prog.Execute(22M));
		_clock.Increment = 0;
		Assert.AreEqual(ProgRunOutcome.Completed, WorldProgCallback.RunGuarded(_world.Object,
			RuntimeProgCallback.Manual, prog, out result, [23M], _clock));
		Assert.AreEqual(21M, result);
		StringAssert.Contains(Report(), "General prog #0: count 1,");
		StringAssert.Contains(Report(), "Manual prog #0: count 2,");
		StringAssert.Contains(Report(), "failures 1, budget exceeded 1");
	}

	[TestMethod]
	public void Guarded_ImmediateDelaySharesStepsWhileOrdinaryExecutionCompletes()
	{
		Compile("StepChild", """
			for (i : 15000)
				var copy = @i
			end for
			""", ProgVariableTypes.Void);
		var parent = Compile("StepParent", """
			delayprog StepChild 0
			delayprog StepChild 0
			return 42
			""", ProgVariableTypes.Number);
		Assert.AreEqual(ProgRunOutcome.StepLimit, WorldProgCallback.RunGuarded(_world.Object,
			RuntimeProgCallback.Manual, parent, out var result, [], _clock));
		Assert.IsNull(result);
		Assert.IsEmpty(_scheduled);
		Assert.IsFalse(Report().Contains("General prog"));
		Assert.AreEqual(42M, parent.Execute());
		StringAssert.Contains(Report(), "General prog #0: count 3,");
	}

	[TestMethod]
	public void DelayProg_NonPositiveRecursiveCallsUnwindAtExistingDepthLimit()
	{
		var recursive = Compile("ImmediateRecursion", "delayprog ImmediateRecursion 0", ProgVariableTypes.Void);
		recursive.Execute();
		_discord.Verify(x => x.NotifyProgError(It.IsAny<long>(), It.IsAny<string>(),
			It.Is<string>(text => text.Contains("excessive recursion"))), Times.Once);
		Assert.IsEmpty(_scheduled);
		Assert.AreEqual(42M, Compile("AfterRecursion", "return 42", ProgVariableTypes.Number)
			.ExecuteWithRecursionProtection());
	}

	[TestMethod]
	public void Inspection_DeclinesPredicatesThatScheduleWorkAndAlwaysRestoresExecution()
	{
		Compile("InspectionChild", "return", ProgVariableTypes.Void);
		var predicate = Compile("InspectionFilter", """
			delayprog InspectionChild 100
			return true
			""", ProgVariableTypes.Boolean);
		var literal = Compile("ConstantPermission", "return false", ProgVariableTypes.Boolean);
		Assert.IsTrue(FutureProgInspection.TryRead(() => literal.ExecuteBool(), out var allowed, out _));
		Assert.IsFalse(allowed);
		Assert.IsFalse(FutureProgInspection.TryRead(() => predicate.ExecuteBool(), out _, out _));
		Assert.IsFalse(FutureProgInspection.TryRead(() => predicate.ExecuteWithStatus(out _), out _, out _));
		Assert.IsFalse(FutureProgInspection.TryRead(() =>
		{
			try { predicate.ExecuteWithRecursionProtection(); }
			catch (Exception) { return true; }
			return false;
		}, out _, out _), "A caught exception must not make the partial view usable.");
		Assert.IsEmpty(_scheduled);
		Assert.IsTrue(predicate.ExecuteBool());
		Assert.HasCount(1, _scheduled);
	}

	[TestMethod]
	public void DelayProg_StoppedOneShotRetainsEarlierWorkAndDoesNotRetry()
	{
		Compile("LaterChild", """
			for (i : 60000)
				var copy = @i
			end for
			""", ProgVariableTypes.Void);
		var parent = Compile("LaterParent", """
			delayprog LaterChild 100
			for (i : 60000)
				var copy = @i
			end for
			""", ProgVariableTypes.Void);
		Assert.AreEqual(ProgRunOutcome.StepLimit, WorldProgCallback.RunGuarded(_world.Object,
			RuntimeProgCallback.Manual, parent, out _, [], _clock));
		Assert.HasCount(1, _scheduled);
		_scheduled.Dequeue().Fire();
		Assert.IsEmpty(_scheduled);
		_world.Verify(x => x.DebugMessage(It.Is<string>(s =>
			s.Contains("LaterChild") && s.Contains("will not be retried"))), Times.Once);
		StringAssert.Contains(Report(), "Delayed prog #0: count 1,");
		Assert.IsFalse(WorldProgCallback.IsActive);
	}

	[TestMethod]
	public void DelayProg_ArgumentsCapturedOnceAndNullResultIsSuccessful()
	{
		var target = new Mock<IFutureProg>();
		target.SetupGet(x => x.FunctionName).Returns("Later");
		var parameter = new Mock<IFunction>();
		parameter.Setup(x => x.Execute(It.IsAny<IVariableSpace>())).Returns(StatementResult.Normal);
		parameter.SetupGet(x => x.Result).Returns(new NumberVariable(7M));
		var statement = new DelayProg(new ConstantFunction(new NumberVariable(5M)), target.Object,
			[parameter.Object], _world.Object);
		Assert.AreEqual(StatementResult.Normal, statement.Execute(new VariableSpace()));
		parameter.SetupGet(x => x.Result).Returns(new NumberVariable(9M));
		_scheduled.Dequeue().Fire();
		target.Verify(x => x.Execute(It.Is<object[]>(args => args.Length == 1 && (decimal)args[0] == 7M)), Times.Once);
		_world.Verify(x => x.DebugMessage(It.IsAny<string>()), Times.Never);
	}

	[TestMethod]
	public void While_ErrorInConditionPropagatesInsteadOfContinuingAfterLoop()
	{
		var condition = new Mock<IFunction>();
		condition.Setup(x => x.Execute(It.IsAny<IVariableSpace>())).Returns(StatementResult.Error);
		condition.SetupGet(x => x.ErrorMessage).Returns("broken condition");
		var statement = new WhileLoop(condition.Object, []);
		Assert.AreEqual(StatementResult.Error, statement.Execute(new VariableSpace()));
		Assert.AreEqual("broken condition", statement.ErrorMessage);
	}

	[TestMethod]
	public void While_ExactlyTenThousandIterationsAreAllowedAndNextAttemptFails()
	{
		var prog = Compile("WhileBoundary", """
			var n = 0
			while (@n < @target)
				n += 1
			end while
			return @n
			""", ProgVariableTypes.Number, Tuple.Create(ProgVariableTypes.Number, "target"));
		Assert.AreEqual(10000M, prog.Execute(10000M));
		Assert.IsFalse(prog.ExecuteWithStatus(out _, 10001M));
		StringAssert.Contains(Report(), "failures 1, budget exceeded 0");
	}

	[TestMethod]
	public void For_MaximumCountPreservesOneBasedIndexAndEarlyReturn()
	{
		var prog = Compile("MaximumCount", """
			for (i : 2147483647)
				return @i
			end for
			return 0
			""", ProgVariableTypes.Number);
		Assert.AreEqual(1M, prog.Execute());
	}

	[TestMethod]
	public void GeneralTiming_CapacityAndResetKeepGuardedResultsIndependent()
	{
		for (var i = 1; i <= 66; i++)
			_monitor.RecordProgCallback(RuntimeProgCallback.General, i, 1, false, false);
		_monitor.RecordProgCallback(RuntimeProgCallback.General, 99, 10000, true, false);
		_monitor.RecordProgCallback(RuntimeProgCallback.Manual, 88, 100, false, true);
		var report = Report();
		StringAssert.Contains(report, "General prog #99:");
		StringAssert.Contains(report, "Manual prog #88:");
		StringAssert.Contains(report, "Other ordinary prog executions: count 3,");
		StringAssert.Contains(report, "failures 3, budget exceeded 0");
		_monitor.Reset();
		Assert.IsFalse(Report().Contains("prog #"));
		_monitor.Disable();
		Compile("Unmonitored", "return 42", ProgVariableTypes.Number).Execute();
		Assert.IsFalse(Report().Contains("prog #"));
	}
}
