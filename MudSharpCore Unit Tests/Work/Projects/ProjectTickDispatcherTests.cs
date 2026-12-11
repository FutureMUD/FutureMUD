#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.Work.Projects;

namespace MudSharp_Unit_Tests.Work.Projects;

[TestClass]
public class ProjectTickDispatcherTests
{
	private sealed class Clock : TimeProvider
	{
		public long Milliseconds { get; set; }
		public override long TimestampFrequency => 1000;
		public override long GetTimestamp() => Milliseconds;
	}

	private readonly Clock _clock = new();
	private readonly All<IActiveProject> _projects = new();
	private readonly Queue<ISchedule> _continuations = new();
	private readonly List<long> _fired = [];
	private readonly ProjectTickDispatcher _dispatcher;

	public ProjectTickDispatcherTests()
	{
		var scheduler = new Mock<IScheduler>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(_continuations.Enqueue);
		var world = Mock.Of<IFuturemud>(x => x.ActiveProjects == _projects && x.Scheduler == scheduler.Object);
		_dispatcher = new ProjectTickDispatcher(world, _clock);
	}

	private Mock<IActiveProject> Add(long id, int duration = 0)
	{
		var project = new Mock<IActiveProject>();
		project.SetupGet(x => x.Id).Returns(id);
		project.SetupGet(x => x.CurrentPhase).Returns(Mock.Of<IProjectPhase>());
		project.Setup(x => x.DoProjectsTick()).Callback(() =>
		{
			_fired.Add(id);
			_clock.Milliseconds += duration;
		});
		_projects.Add(project.Object);
		return project;
	}

	[TestMethod]
	public void Tick_StopsAtCountAndRechecksIdentityAndPhaseBeforeContinuing()
	{
		for (var i = 1; i <= 33; i++) Add(i);
		var changed = Add(34);
		Add(35);
		Add(36);
		_dispatcher.Tick();
		Assert.AreEqual(32, _fired.Count);
		_projects.Remove(33);
		changed.SetupGet(x => x.CurrentPhase).Returns(Mock.Of<IProjectPhase>());
		_projects.Remove(35);
		Add(35);
		Add(37);
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(Enumerable.Range(1, 32).Select(x => (long)x).Append(36L).ToArray(), _fired);
		Assert.AreEqual(0, _continuations.Count);
	}

	[TestMethod]
	public void Tick_OneExpensiveProjectYieldsThenCoalescesOverlappingTicks()
	{
		Add(1, 20);
		Add(2);
		_dispatcher.Tick();
		_dispatcher.Tick();
		_dispatcher.Tick();
		CollectionAssert.AreEqual(new long[] { 1 }, _fired);
		Assert.AreEqual(1, _continuations.Count);
		_continuations.Dequeue().Fire();
		_continuations.Dequeue().Fire();
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new long[] { 1, 2, 1, 2 }, _fired);
		Assert.AreEqual(0, _continuations.Count);
	}
}
