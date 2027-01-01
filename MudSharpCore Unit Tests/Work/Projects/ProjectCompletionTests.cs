#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.RPG.Influences;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.Actions;
using MudSharp.Work.Projects.ConcreteTypes;

namespace MudSharp_Unit_Tests.Work.Projects;

[TestClass]
public class ProjectCompletionTests
{
	private readonly All<IActiveProject> _projects = new();
	private readonly All<IFutureProg> _progs = new();
	private readonly Mock<IProjectPhase> _phase = new();
	private readonly Mock<IProject> _definition = new();
	private readonly Mock<IFuturemud> _world = new();
	private readonly ICharacter _staff = Mock.Of<ICharacter>(x => x.IsAdministrator(PermissionLevel.JuniorAdmin));
	private readonly List<IProjectAction> _actions = [];
	private readonly List<string> _events = [];

	public ProjectCompletionTests()
	{
		_world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		_world.SetupGet(x => x.ActiveProjects).Returns(_projects);
		_world.SetupGet(x => x.FutureProgs).Returns(_progs);
		_phase.SetupGet(x => x.Id).Returns(2);
		_phase.SetupGet(x => x.CompletionActions).Returns(_actions);
		_definition.SetupGet(x => x.Phases).Returns([_phase.Object]);
		_definition.SetupGet(x => x.Gameworld).Returns(_world.Object);
	}

	private sealed class Personal : ActivePersonalProject
	{
		public readonly List<string> Writes = [];
		public string? Reason;

		public Personal(IProject definition, string? saved) : base(definition, Mock.Of<ICharacter>())
		{
			Id = 10;
			IdInitialised = true;
			LoadCompletion(saved);
		}

		internal override void WriteCompletion(string json, ICharacter? staff, string? reason)
		{
			Writes.Add(json);
			if (staff is not null) Reason = reason;
		}

		public bool RefuseDelete;
		public int DeleteAttempts;

		internal override void CommitCompletedProject()
		{
			DeleteAttempts++;
			if (RefuseDelete) throw new InvalidOperationException("Deletion refused");
		}

		public bool Run() => TryCompleteActions(true);
		protected override bool CheckForProjectCompletion(IEnumerable<ICharacter> workers, bool refundSettled = false)
		{
			Assert.IsTrue(refundSettled);
			return Run();
		}
	}

	private sealed class Local : ActiveLocalProject
	{
		public readonly List<string> Writes = [];
		public bool RefuseDelete;
		public int DeleteAttempts;

		public Local(IProject definition, string? saved, MudSharp.Models.AgricultureProjectContext? plot = null) : base(definition,
			Mock.Of<ICharacter>(x => x.Id == 1 && x.Location == Mock.Of<IRoom>(r => r.Id == 3)), plot)
		{
			Id = 11;
			IdInitialised = true;
			LoadCompletion(saved);
		}

		public bool Run() => TryCompleteActions(true);
		internal override void WriteCompletion(string json, ICharacter? staff, string? reason) => Writes.Add(json);
		internal override void CommitCompletedProject()
		{
			DeleteAttempts++;
			if (RefuseDelete) throw new InvalidOperationException("Deletion refused");
		}

		protected override bool CheckForProjectCompletion(IEnumerable<ICharacter> workers, bool refundSettled = false)
		{
			Assert.IsTrue(refundSettled);
			return Run();
		}
	}

	private Local RevokedPlot(string? receipt)
	{
		_world.SetupGet(x => x.AgricultureFields).Returns(new All<IAgricultureField>());
		var local = new Local(_definition.Object, receipt, new MudSharp.Models.AgricultureProjectContext
		{
			ActorId = 1, AgricultureFieldId = 8, Definition = "<Context><PlotWork labour='0.1' /></Context>"
		});
		_projects.Clear();
		_projects.Add(local);
		Assert.IsFalse(local.CheckPlotAccess().Allowed);
		return local;
	}

	[TestMethod]
	[DataRow("_completionAwaitingRefund")]
	[DataRow("_resumePaidMaterialPhaseCompletion")]
	public void RevokedPlot_CancellableBeforeActionsOnly(string flag)
	{
		var project = RevokedPlot(null);
		Assert.IsFalse(project.CanCancelRevokedPlot);
		typeof(ActiveProject).GetField(flag, System.Reflection.BindingFlags.NonPublic |
			System.Reflection.BindingFlags.Instance)!.SetValue(project, true);
		Assert.IsTrue(project.CompletionInProgress);
		Assert.IsTrue(project.CanCancelRevokedPlot);
		project.LoadCompletion(JsonSerializer.Serialize(ProjectCompletionCheckpoint.Start(2, ["step"]).Begin()));
		Assert.IsFalse(project.CanCancelRevokedPlot);
	}

	[TestMethod]
	public void RevokedPlot_StaffCanRetireAConfirmedReceiptWithoutReplayingOrSkippingOtherActions()
	{
		Native(1);
		Native(2);
		var first = Load();
		Assert.IsTrue(first.Run());
		var pending = RevokedPlot(first.Writes.First());
		StringAssert.Contains(pending.Recover(_staff, null), "unsafe");
		StringAssert.Contains(pending.Recover(_staff, "first step confirmed"), "paused");
		Assert.AreEqual(0, pending.DeleteAttempts);
		Assert.IsFalse(pending.CanCancelRevokedPlot);
		var complete = RevokedPlot(first.Writes.Last());
		Assert.IsFalse(complete.Run());
		StringAssert.Contains(complete.Recover(Mock.Of<ICharacter>(), null), "refused");
		StringAssert.Contains(complete.Recover(_staff, null), "resumed");
		Assert.AreEqual(1, complete.DeleteAttempts);
		Assert.IsFalse(complete.CheckInfluence().Allowed);
		CollectionAssert.AreEqual(new[] { "native 1", "native 2" }, _events);
	}

	private Personal Load(string? saved = null)
	{
		var project = new Personal(_definition.Object, saved);
		_projects.Clear();
		_projects.Add(project);
		return project;
	}

	private void Native(long id, int order = 1)
	{
		var action = new Mock<IProjectAction>();
		action.SetupGet(x => x.Id).Returns(id);
		action.SetupGet(x => x.SortOrder).Returns(order);
		action.Setup(x => x.CompleteAction(It.IsAny<IActiveProject>())).Callback<IActiveProject>(project =>
		{
			var receipt = ProjectCompletionCheckpoint.Parse(((Personal)project).Writes.Last());
			Assert.IsTrue(receipt.Pending);
			StringAssert.EndsWith(receipt.Step, $"#{id}");
			_events.Add($"native {id}");
		});
		_actions.Add(action.Object);
	}

	private Mock<IFutureProg> Prog(long id, bool success)
	{
		var prog = new Mock<IFutureProg>();
		prog.SetupGet(x => x.Id).Returns(id);
		object result = null!;
		prog.Setup(x => x.ExecuteWithStatus(out result, It.IsAny<object[]>()))
			.Callback(() => _events.Add($"prog {id}")).Returns(success);
		_progs.Add(prog.Object);
		return prog;
	}

	[TestMethod]
	public void InterruptedPhase_ReloadBlocksTicksAndUnsafeRetry_AcknowledgementSkipsOnlyUncertainStep()
	{
		Native(4, 3);
		Native(3);
		Native(1);
		Prog(42, false);
		_actions.Add(new ProgAction(new MudSharp.Models.ProjectAction
		{
			Id = 2, SortOrder = 2, Definition = "<Action>42</Action>"
		}, _world.Object));
		_definition.SetupGet(x => x.OnFinishProg).Returns(Prog(43, true).Object);
		var first = Load();
		Assert.IsFalse(first.Run());
		CollectionAssert.AreEqual(new[] { "native 1", "native 3", "prog 42" }, _events);
		var cold = Load(first.Writes.Last());
		cold.DoProjectsTick();
		Assert.IsTrue(cold.CompletionInProgress);
		Assert.IsFalse(cold.HasFreeLabourSlot(Mock.Of<IProjectLabourRequirement>()));
		Assert.IsFalse(cold.DepositFunds(_staff, 1, out _));
		Assert.IsFalse(cold.WithdrawFunds(_staff, 1, out _));
		Assert.IsFalse(cold.TrySupplyMaterial(_staff, null!, null!, out _));
		StringAssert.Contains(cold.Recover(Mock.Of<ICharacter>(), "skip"), "refused");
		StringAssert.Contains(cold.Recover(_staff, null), "unsafe");
		StringAssert.Contains(cold.Recover(_staff, " "), "unsafe");
		Assert.AreEqual(0, cold.Writes.Count);
		StringAssert.Contains(cold.Recover(_staff, "reward checked"), "resumed");
		Assert.AreEqual("reward checked", cold.Reason);
		CollectionAssert.AreEqual(new[] { "native 1", "native 3", "prog 42", "native 4", "prog 43" }, _events);
		Assert.AreEqual(5, cold.Completion!.Next);
		var afterFinish = Load(cold.Writes.Last());
		StringAssert.Contains(afterFinish.Recover(_staff, null), "resumed");
		Assert.AreEqual(5, _events.Count);
	}

	[TestMethod]
	public void FinishProg_CompileFailureIsRetryable_ExecutionFailureRequiresReview()
	{
		Native(1);
		var prog = Prog(12, false);
		prog.SetupGet(x => x.CompileError).Returns("invalid");
		_definition.SetupGet(x => x.OnFinishProg).Returns(prog.Object);
		var project = Load();
		Assert.IsFalse(project.Run());
		Assert.IsFalse(project.Completion!.Pending);
		StringAssert.Contains(project.Recover(_staff, "skip"), "No uncertain");
		prog.SetupGet(x => x.CompileError).Returns("");
		StringAssert.Contains(project.Recover(_staff, null), "paused");
		Assert.IsTrue(project.Completion!.Pending);
		var cold = Load(project.Writes.Last());
		StringAssert.Contains(cold.Recover(_staff, "checked"), "resumed");
		CollectionAssert.AreEqual(new[] { "native 1", "prog 12" }, _events);
	}

	[TestMethod]
	public void ColdReceipt_ChangedPlanOrCorruptDataCannotExecute()
	{
		Native(1);
		var project = Load();
		Assert.IsTrue(project.Run());
		Native(2);
		foreach (var saved in new[] { project.Writes.First(), project.Writes.Last(), "{", "null" })
		{
			var cold = Load(saved);
			cold.DoProjectsTick();
			StringAssert.Contains(cold.Recover(_staff, null), "refused");
			StringAssert.Contains(cold.Recover(_staff, "reason"), "refused");
		}

		Assert.AreEqual(1, _events.Count);
	}

	[TestMethod]
	public void RefusedDeletion_RetainsLiveProjectForRetryWithoutReplayingRewards()
	{
		Native(1);
		var project = Load();
		project.RefuseDelete = true;
		Assert.IsFalse(project.Run());
		Assert.AreSame(project, _projects.Get(10));
		Assert.IsFalse(project.Completion!.Pending);
		Assert.AreEqual("phase transition", project.Completion.Step);
		project.DoProjectsTick();
		Assert.AreEqual(1, project.DeleteAttempts);
		project.RefuseDelete = false;
		StringAssert.Contains(project.Recover(_staff, null), "resumed");
		Assert.AreEqual(2, project.DeleteAttempts);
		Assert.AreEqual(1, _events.Count);
	}

	[TestMethod]
	public void InfluenceOnlyProject_ResumesAStoredOutcomeWithoutRepeatingItAfterDeletionFails()
	{
		_definition.SetupGet(x => x.Id).Returns(12);
		var service = new Mock<IInfluenceService>();
		_world.SetupGet(x => x.Influences).Returns(service.Object);
		service.Setup(x => x.CheckWork(It.IsAny<InfluenceWork>())).Returns(InfluenceCheck.Pass);
		service.Setup(x => x.HasProjectOutcome(12)).Returns(true);
		var calls = 0;
		service.Setup(x => x.FinishProject(It.IsAny<IActiveProject>())).Returns((IActiveProject job) =>
		{
			var saved = ProjectCompletionCheckpoint.Parse(((Local)job).Writes.Last());
			Assert.IsFalse(saved.Pending);
			Assert.AreEqual("influence outcome", saved.Step);
			if (++calls == 1) throw new InvalidOperationException("Unable to confirm the receipt");
			return InfluenceCheck.Pass;
		});

		Local Reload(string? saved)
		{
			var project = new Local(_definition.Object, saved);
			_projects.Clear();
			_projects.Add(project);
			return project;
		}

		var first = Reload(null);
		Assert.IsFalse(first.Run());
		Assert.AreEqual(0, first.DeleteAttempts);
		Assert.IsTrue(first.CompletionInProgress);
		var retry = Reload(first.Writes.Last());
		retry.DoProjectsTick();
		Assert.AreEqual(1, calls);
		retry.RefuseDelete = true;
		StringAssert.Contains(retry.Recover(_staff, null), "paused");
		Assert.AreEqual(1, retry.DeleteAttempts);
		Assert.AreEqual("phase transition", retry.Completion!.Step);
		var final = Reload(retry.Writes.Last());
		StringAssert.Contains(final.Recover(_staff, null), "resumed");
		Assert.AreEqual(1, final.DeleteAttempts);
		Assert.AreEqual(2, calls);
	}

	[TestMethod]
	public void ResourceMarkers_RoundTripRetainsOnlyConfirmedDiscoveries()
	{
		var pending = ProjectCompletionCheckpoint.Start(2, ["discover", "other", "output"])
			.Begin().Advance([44]).Begin();
		var saved = JsonSerializer.Serialize(pending);
		Assert.ThrowsExactly<JsonException>(() => ProjectCompletionCheckpoint.Parse(
			saved.Replace("\"Pending\":true,", "")));
		var cold = ProjectCompletionCheckpoint.Parse(saved);
		var resumed = cold.Advance(cold.ResourceMarkers);
		CollectionAssert.AreEqual(new long[] { 44 }, resumed.ResourceMarkers);
		Assert.AreEqual("output", resumed.Step);
		Assert.IsFalse(resumed.Matches(3, pending.Plan));
		Assert.ThrowsExactly<JsonException>(() => ProjectCompletionCheckpoint.Parse(
			JsonSerializer.Serialize(pending with { Next = 3 })));
	}
}
