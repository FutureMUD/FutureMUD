#nullable enable

using System;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Performances;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcSceneTests
{
	private static PerformanceWork Scene() => new()
	{
		Name = "Gate conversation",
		RestrictedScene = true,
		Places = ["gate"],
		Roles = [new PerformanceRole { Key = "guard", Mark = "gate", Mode = PerformanceMode.Npc, Required = true }],
		Cues =
		[
			new PerformanceCue { Role = "guard", Place = "gate", Verb = PerformanceVerb.Speak, Text = "Who goes there?" },
			new PerformanceCue
			{
				Place = "gate", Verb = PerformanceVerb.Ask, Text = "What do you say?", Seconds = 30,
				TimeoutCue = -1,
				Answers =
				[
					new SceneAnswer { Key = "peace", Text = "Ask for peace", NextCue = 2 },
					new SceneAnswer { Key = "leave", Text = "Leave", NextCue = -1 }
				]
			},
			new PerformanceCue { Role = "guard", Place = "gate", Verb = PerformanceVerb.Speak, Text = "Very well." },
			new PerformanceCue { Verb = PerformanceVerb.EndScene }
		]
	};

	[TestMethod]
	[DataRow(11, PerformanceVerb.Wait)]
	[DataRow(12, PerformanceVerb.Trigger)]
	[DataRow(20, PerformanceVerb.Ask)]
	[DataRow(21, PerformanceVerb.EndScene)]
	public void SavedWork_CueUsesStableVerbNumbers(int number, PerformanceVerb verb)
	{
		var cue = System.Text.Json.JsonSerializer.Deserialize<PerformanceCue>($"{{\"Verb\":{number}}}");
		Assert.AreEqual(verb, cue!.Verb);
	}

	[TestMethod, TestCategory("Integration"), DoNotParallelize]
	[DataRow(false, true, false)]
	[DataRow(true, true, false)]
	[DataRow(true, false, false)]
	[DataRow(true, true, true)]
	[DataRow(true, false, true)]
	public void Ask_ChecksRequiredCastBeforeFollowingTheBranch(bool prompted, bool required, bool reply)
	{
		StoryTestDatabase.Run(db =>
		{
			var world = new Mock<IFuturemud>();
			var heartbeat = new Mock<IHeartbeatManager>();
			var organiser = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
			organiser.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.HighAdmin);
			organiser.SetupGet(x => x.Account.Authority.Level).Returns(PermissionLevel.HighAdmin);
			world.Setup(x => x.TryGetCharacter(22, true)).Returns(organiser.Object);
			world.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
			world.SetupGet(x => x.Rooms).Returns(new All<IRoom>());
			world.SetupGet(x => x.Actors).Returns(new All<ICharacter>());
			world.SetupGet(x => x.CachedActors).Returns(new All<ICharacter>());
			var service = new PerformanceService(world.Object);
			service.Initialise();
			var work = Scene();
			work.Roles[0].Required = required;
			work.StaffAuthored = work.Published = true;
			service.SaveWork(work);
			// The guard was present at the first cue, but is no longer available.
			var plan = new PerformancePlan
			{
				WorkId = work.Id, BookedAsStaff = true, BookedBy = 22,
				State = PerformanceState.Performing, RunId = Guid.NewGuid(),
				Cue = 1, Prompted = prompted, DueUtc = DateTime.UtcNow.AddMinutes(-1),
				LiveCast = { ["guard"] = new CastMember(99, null) },
				CurrentMarks = { ["guard"] = "gate" }
			};
			var record = new MudSharp.Models.StagedPerformanceRecord { Kind = "plan", Definition = JsonSerializer.Serialize(plan) };
			db.StagedPerformanceRecords.Add(record);
			db.SaveChanges();
			plan.Id = record.Id;
			service.Plans.Add(plan);
			if (reply)
			{
				var visitor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
				visitor.SetupGet(x => x.Id).Returns(7);
				visitor.SetupGet(x => x.InstanceId).Returns(101);
				visitor.SetupGet(x => x.Identity.FocusedInstance!.InstanceId).Returns(101);
				visitor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
				visitor.SetupGet(x => x.State).Returns(CharacterState.Awake);
				visitor.SetupGet(x => x.Combat).Returns(() => null!);
				visitor.SetupGet(x => x.Location.Id).Returns(42);
				plan.Places["gate"] = new PerformanceMark(42, visitor.Object.RoomLayer);
				plan.SceneVisitor = CastMember.From(visitor.Object);
				plan.DueUtc = DateTime.UtcNow.AddMinutes(1);
				service.Command(visitor.Object, new StringStack($"reply {PerformanceService.SceneReplyCode(plan)} leave"));
				Assert.AreEqual(required ? 1 : work.Cues.Count, plan.Cue);
				plan.DueUtc = DateTime.UtcNow.AddMinutes(-1);
			}

			heartbeat.Raise(x => x.SecondHeartbeat += null, Array.Empty<object>());
			heartbeat.Raise(x => x.SecondHeartbeat += null, Array.Empty<object>());

			db.ChangeTracker.Clear();
			var saved = JsonSerializer.Deserialize<PerformancePlan>(db.StagedPerformanceRecords.Single(x => x.Id == plan.Id).Definition)!;
			Assert.AreEqual(required ? PerformanceState.Cancelled : PerformanceState.Completed, saved.State);
			Assert.AreEqual(required ? "" : reply ? "leave" : "timeout", saved.SceneOutcome);
			Assert.AreEqual(0, saved.LiveCast.Count);
			Assert.IsFalse(saved.Prompted);
			if (required) StringAssert.Contains(saved.Reason, "guard");
		});
	}

	[TestMethod]
	public void SceneValidation_RequiresRestrictedWorkAndForwardOnlyBranches()
	{
		var work = Scene();
		Assert.IsNull(PerformanceAuthoring.ValidateDefinition(work));
		work.RestrictedScene = false;
		StringAssert.Contains(PerformanceAuthoring.ValidateDefinition(work), "restricted");
		work.RestrictedScene = true;
		work.Cues[1].Answers[0].NextCue = 1;
		StringAssert.Contains(PerformanceAuthoring.ValidateDefinition(work), "forward-only");
		work.Cues[1].Answers[0].NextCue = 2;
		work.Cues[1].TimeoutCue = 0;
		StringAssert.Contains(PerformanceAuthoring.ValidateDefinition(work), "forward-only");
	}

	[TestMethod]
	public void SceneValidation_RejectsDuplicateOptionsAndUnboundedWaits()
	{
		var work = Scene();
		work.Cues[1].Answers[1].Key = "peace";
		StringAssert.Contains(PerformanceAuthoring.ValidateDefinition(work), "distinct");
		work.Cues[1].Answers[1].Key = "leave";
		work.Cues[0].Label = "reply";
		work.Cues[2].Label = "reply";
		StringAssert.Contains(PerformanceAuthoring.ValidateDefinition(work), "labels");
		work.Cues[2].Label = "";
		work.Cues[1].Seconds = 3601;
		StringAssert.Contains(PerformanceAuthoring.ValidateDefinition(work), "timeout");
	}

	[TestMethod]
	public void SceneEditing_ReviseQuestionAndRetargetOptionPreserveLabelsAndOrder()
	{
		var work = Scene();
		string? Edit(string command) => PerformanceAuthoring.EditScene(work, new StringStack(command));
		Assert.IsNull(Edit("label 2 hearing"));
		Assert.IsNull(Edit("label 3 invitation"));
		Assert.IsNull(Edit("revise 2 gate 40 invitation What do you ask?"));
		var cue = work.Cues[1];
		Assert.AreEqual("hearing", cue.Label);
		Assert.AreEqual(40, cue.Seconds);
		Assert.AreEqual("What do you ask?", cue.Text);
		Assert.AreEqual(2, cue.TimeoutCue);
		Assert.AreEqual(2, cue.Answers.Count);
		Assert.IsNull(Edit("option 2 PEACE end Return later"));
		Assert.AreEqual(2, cue.Answers.Count);
		Assert.AreEqual("peace", cue.Answers[0].Key);
		Assert.AreEqual(-1, cue.Answers[0].NextCue);
		Assert.AreEqual("Return later", cue.Answers[0].Text);
		Assert.AreEqual("leave", cue.Answers[1].Key);
		Assert.IsNull(Edit("removeoption 2 leave"));
		Assert.IsNotNull(PerformanceAuthoring.ValidateDefinition(work));
		Assert.IsNull(Edit("option 2 meet invitation Ask to enter"));
		Assert.AreEqual(2, cue.Answers[1].NextCue);
		Assert.IsNull(PerformanceAuthoring.ValidateDefinition(work));
	}

	[TestMethod]
	public void SceneEditing_RejectsReservedOutcomesAndBackwardReferencesBeforeMutatingTheDraft()
	{
		var work = Scene();
		foreach (var command in new[]
		         {
			         "option 2 timeout end Time out", "option 2 complete end Finish",
			         "option 2 peace 2 Ask again", "timeout 2 1", "revise 2 gate 5 2 Invalid",
			         "revise 3 gate 9 end Invalid", "removeoption 2 gone", "removeoption 2 leave extra"
		         })
			Assert.IsNotNull(PerformanceAuthoring.EditScene(work, new StringStack(command)), command);
		Assert.AreEqual("What do you say?", work.Cues[1].Text);
		Assert.AreEqual(-1, work.Cues[1].TimeoutCue);
		Assert.AreEqual(2, work.Cues[1].Answers.Count);
		Assert.AreEqual(2, work.Cues[1].Answers[0].NextCue);
		Assert.IsNull(PerformanceAuthoring.ValidateDefinition(work));
		work.Cues[1].Answers[0].Key = "timeout";
		Assert.IsNotNull(PerformanceAuthoring.ValidateDefinition(work));
	}

	[TestMethod]
	public void SceneCopy_DeepCopiesBranchesAndKeepsRestriction()
	{
		var source = Scene();
		source.Published = source.StaffAuthored = true;
		source.Cues[2].Label = "reply";
		var copy = PerformanceAuthoring.CloneForEdit(source, 2, true);
		Assert.IsTrue(copy.RestrictedScene);
		Assert.IsFalse(copy.StaffAuthored);
		Assert.AreEqual("reply", copy.Cues[2].Label);
		copy.Cues[1].Answers[0].Text = "Changed";
		Assert.AreEqual("Ask for peace", source.Cues[1].Answers[0].Text);
	}

	[TestMethod]
	public void RestrictedWork_IsHiddenEvenFromItsOriginalPlayerOwner()
	{
		var player = new Mock<ICharacter>();
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.Id).Returns(1);
		player.SetupGet(x => x.Account).Returns(account.Object);
		player.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(false);
		var work = Scene();
		work.OwnerId = 1;
		work.Published = true;
		Assert.IsFalse(PerformanceAuthoring.CanView(player.Object, work));
		Assert.IsFalse(PerformanceAuthoring.CanEdit(player.Object, work));
		Assert.IsNull(PerformanceAuthoring.CreateCopy(player.Object, work, "Copy"));
	}

	private static PerformancePlan AddAnnouncement(PerformanceService service, long id)
	{
		var work = Scene();
		work.Id = id;
		work.Cues.RemoveRange(1, 3);
		work.Published = work.StaffAuthored = true;
		service.Works.Add(work);
		var plan = new PerformancePlan { Id = id, WorkId = id, SceneArmed = true, SceneAmbient = true, SceneToken = "key" };
		service.Plans.Add(plan);
		return plan;
	}

	[TestMethod]
	public void RestrictedScene_CastingRejectsOverBudgetRulesAndRechecksOnNextAttempt()
	{
		var world = new Mock<IFuturemud>();
		var service = new PerformanceService(world.Object);
		var plan = AddAnnouncement(service, 42);
		var role = service.Works[0].Roles[0];
		role.EligibilityProgId = 78;
		var prog = new Mock<IFutureProg>();
		world.Setup(x => x.FutureProgs.Get(78)).Returns(prog.Object);
		prog.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		prog.Setup(x => x.MatchesParameters(It.IsAny<System.Collections.Generic.IEnumerable<ProgVariableTypes>>())).Returns(true);
		var actor = new Mock<ICharacter>().Object;
		var overBudget = true;
		object yes = true;
		prog.Setup(x => x.ExecuteWithStatus(out yes, It.IsAny<object[]>())).Returns(() =>
		{
			if (overBudget)
				for (var i = 0; i <= WorldProgCallback.MaximumSteps; i++) WorldProgCallback.Checkpoint();
			return true;
		});

		Assert.IsFalse(service.Eligible(plan, role, actor, false));
		prog.Verify(x => x.ExecuteWithStatus(out yes, It.IsAny<object[]>()), Times.Never);
		Assert.IsFalse(service.Eligible(plan, role, actor, true));
		Assert.IsFalse(WorldProgCallback.IsActive);
		overBudget = false;
		Assert.IsTrue(service.Eligible(plan, role, actor, true));
		Assert.IsFalse(WorldProgCallback.IsActive);
		prog.Verify(x => x.ExecuteWithStatus(out yes, It.IsAny<object[]>()), Times.Exactly(2));
	}

	[TestMethod]
	public void StoryScene_RequiresAnEffectAndRechecksTheCapabilityBeforeStarting()
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		var service = new PerformanceService(world.Object);
		var plan = AddAnnouncement(service, 42);
		Assert.IsFalse(service.QueueStoryScene(42, "key"));
		var finished = false;
		world.Setup(x => x.SystemMessage(It.Is<string>(s => s.Contains("#42") && !s.Contains("key")), true))
			.Callback(() => Assert.IsTrue(finished));
		service.RunStoryEffect(() =>
		{
			Assert.IsFalse(service.QueueStoryScene(42, "old"));
			plan.SceneAmbient = false;
			Assert.IsFalse(service.QueueStoryScene(42, "key"));
			plan.SceneAmbient = true;
			plan.SceneUsed = true;
			Assert.IsFalse(service.QueueStoryScene(42, "key"));
			plan.SceneUsed = false;
			Assert.IsTrue(service.QueueStoryScene(42, "key"));
			Assert.IsFalse(service.QueueStoryScene(42, "key"));
			plan.SceneToken = "rotated";
			finished = true;
		});
		world.Verify(x => x.SystemMessage(It.IsAny<string>(), true), Times.Once);
		Assert.IsFalse(plan.SceneUsed);
		Assert.IsFalse(service.QueueStoryScene(42, "rotated"));
	}

	[TestMethod]
	public void StoryScene_FailedEffectDropsEveryRequestWithoutLeakingIntoTheNextStep()
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		var service = new PerformanceService(world.Object);
		Assert.ThrowsExactly<System.InvalidOperationException>(() => service.RunStoryEffect(() =>
		{
			for (var i = 1; i <= PerformanceService.MaxStoryScenesPerEffect + 1; i++)
			{
				AddAnnouncement(service, i);
				Assert.AreEqual(i <= PerformanceService.MaxStoryScenesPerEffect, service.QueueStoryScene(i, "key"));
			}
			throw new System.InvalidOperationException("Interrupted effect");
		}));
		service.RunStoryEffect(() => { });
		Assert.IsFalse(service.QueueStoryScene(1, "key"));
		Assert.IsTrue(service.Plans.TrueForAll(x => !x.SceneUsed));
		world.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void ShortRepliesChangeWithTheCueAndRunAndCannotMoveToAnotherBody()
	{
		var plan = new PerformancePlan { RunId = System.Guid.Parse("eefef012-0000-0000-0000-000000000000"), Cue = 1 };
		var code = PerformanceService.SceneReplyCode(plan);
		Assert.AreEqual("eefef012-2", code);
		plan.Cue++;
		Assert.AreNotEqual(code, PerformanceService.SceneReplyCode(plan));
		plan.Cue--;
		plan.RunId = System.Guid.Parse("ab12cd34-0000-0000-0000-000000000000");
		Assert.AreNotEqual(code, PerformanceService.SceneReplyCode(plan));

		var world = new Mock<IFuturemud>();
		var service = new PerformanceService(world.Object);
		plan.SceneVisitor = new CastMember(7, 101);
		plan.State = PerformanceState.Performing;
		plan.Prompted = true;
		service.Plans.Add(plan);
		var player = new Mock<ICharacter>();
		player.SetupGet(x => x.Id).Returns(7);
		player.SetupGet(x => x.InstanceId).Returns(102);
		var output = new Mock<IOutputHandler>();
		player.SetupGet(x => x.OutputHandler).Returns(output.Object);
		service.Command(player.Object, new StringStack("reply ab12cd34-2 peace"));
		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("no longer available")), true, false));
		Assert.AreEqual(1, plan.Cue);
	}

	[TestMethod]
	public void SceneCommands_RejectUnprivilegedConfigurationAndStaleResponses()
	{
		var world = new Mock<IFuturemud>();
		var service = new PerformanceService(world.Object);
		var work = Scene();
		work.Id = 1;
		service.Works.Add(work);
		service.Plans.Add(new PerformancePlan
		{
			Id = 2, WorkId = 1, Name = "Gate run", SceneArmed = true,
			State = PerformanceState.Performing, RunId = System.Guid.NewGuid()
		});
		var account = new Mock<IAccount>();
		var player = new Mock<ICharacter>();
		var output = new Mock<IOutputHandler>();
		player.SetupGet(x => x.Account).Returns(account.Object);
		player.SetupGet(x => x.OutputHandler).Returns(output.Object);
		player.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(false);

		service.Command(player.Object, new StringStack("scene token \"Gate run\""));
		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("Only staff")), true, false));
		service.Command(player.Object, new StringStack("scene arm \"Gate run\" once 0"));
		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("Only staff")), true, false), Times.Exactly(2));
		service.Command(player.Object, new StringStack("scene answer \"Gate run\" 00000000-0000-0000-0000-000000000000 2 peace"));
		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("no longer available")), true, false));
	}
}
