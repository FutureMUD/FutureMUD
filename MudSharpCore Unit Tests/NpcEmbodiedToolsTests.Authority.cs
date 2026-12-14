#nullable enable
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Form.Shape;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Knowledge;
using MudSharp.RPG.Law;

namespace MudSharp_Unit_Tests;

public sealed partial class NpcEmbodiedToolsTests
{
	[TestMethod]
	[DataRow("gesture")]
	[DataRow("pc-exit")]
	public void NonverbalNotice_RequiresVisiblePlayerAndOptInAndCoalescesOneBurst(string signal)
	{
		var f = new ActionWorld("inspect");
		var npc = (INPC)f.Npc.Object;
		var mind = f.Mind;
		typeof(AIControlledAI).GetProperty("Gameworld")!.SetValue(mind, npc.Gameworld);
		mind.Thinking.Enabled = true;
		var visitor = f.Other.Object;
		var runtime = NpcAgentRuntime.For(npc.Gameworld);
		var queue = (System.Collections.IList)typeof(NpcAgentRuntime)
			.GetField("_queue", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(runtime)!;
		var gesture = signal == "gesture" ? Mock.Of<MudSharp.Commands.Socials.ISocial>(x => x.Name == "wave") : null;
		void Observe() => NpcAgentRuntime.ObservedGesture(mind, npc, visitor, gesture);
		Observe();
		Assert.AreEqual(0, queue.Count);
		mind.Thinking.SetRoute(signal, "appraisal");
		f.Other.SetupGet(x => x.IsPlayerCharacter).Returns(false);
		Observe();
		Assert.AreEqual(0, queue.Count);
		f.Other.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		f.Npc.Setup(x => x.CanSee(visitor, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		Observe();
		Assert.AreEqual(0, queue.Count);
		f.Npc.Setup(x => x.CanSee(visitor, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		Observe();
		Observe();
		Assert.AreEqual(1, queue.Count);
		Assert.IsNull(NpcEmbodiedIntentEffect.For(npc, mind.Id));
		NpcAgentRuntime.Invalidate(mind);
		Assert.AreEqual(0, queue.Count);
	}

	[TestMethod]
	public void Rehearsal_DeclinesDynamicCourtRulesForBothExamplesAndDetailedInspection()
	{
		FutureProgTestBootstrap.EnsureInitialised();
		using var database = new InMemoryDatabaseTestScope();
		var scene = new ActionWorld("court_docket", "wait");
		scene.Npc.Setup(x => x.CurrentName.GetName(MudSharp.Character.Name.NameStyle.FullWithNickname)).Returns("Ada");
		var judge = (INPC)scene.Npc.Object;
		var viewer = scene.Other.Object;
		var world = judge.Gameworld;
		NpcAgentRuntime.WorldPolicy(world).Model = "gpt-5-mini";
		typeof(AIControlledAI).GetProperty("Gameworld")!.SetValue(scene.Mind, world);
		SetField(scene.Mind, "<WakeInterval>k__BackingField", TimeSpan.FromMinutes(2));
		SetField(scene.Mind, "<WaitEnabled>k__BackingField", true);
		SetField(scene.Mind, "<GroundedKnowledge>k__BackingField", false);
		scene.Other.SetupGet(x => x.Account.Authority.Level).Returns(PermissionLevel.SeniorAdmin);
		scene.Other.SetupGet(x => x.LineFormatLength).Returns(80);
		scene.Other.SetupGet(x => x.InnerLineFormatLength).Returns(75);
		var filter = new FutureProg(world, "CourtFilter", ProgVariableTypes.Boolean, [],
			"var allowed = true\nreturn @allowed");
		Assert.IsTrue(filter.Compile(), filter.CompileError);
		var rank = Mock.Of<IEnforcementAuthority>(x => x.CanConvict);
		var court = new Mock<ILegalAuthority>();
		court.SetupGet(x => x.Id).Returns(39);
		court.SetupGet(x => x.CourtLocation).Returns(scene.Room.Object);
		court.Setup(x => x.GetEnforcementAuthority(judge)).Returns(() => filter.ExecuteBool() ? rank : null!);
		Mock.Get(world).SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority> { court.Object });
		foreach (var wake in new[] { "", "periodic" })
		{
			var output = NpcAgentRuntime.Simulate(viewer, judge, wake, null, null, "", wake.Length > 0);
			Assert.Contains("FutureProg", output, output);
			Assert.Contains("Judicial authority deferred", string.Join(" ", output.RawText().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)));
			Assert.Contains("gpt-5-mini", output, "Keep unrelated draft details visible.");
			Assert.DoesNotContain("Loaded tools: court_docket", output);
		}
		scene.Other.SetupGet(x => x.Account.Authority.Level).Returns(PermissionLevel.Admin);
		var summary = NpcAgentRuntime.Simulate(viewer, judge, "periodic", null, null, "", false);
		Assert.Contains("a game script", summary);
		Assert.DoesNotContain("FutureProg #", summary);
		Assert.Contains("Granted but unavailable here", summary);
		Assert.Contains("Only senior administrators", NpcAgentRuntime.Simulate(viewer, judge, "periodic", null, null, "", true));
		scene.Other.SetupGet(x => x.Account.Authority.Level).Returns(PermissionLevel.SeniorAdmin);
		var report = new System.Text.StringBuilder();
		NpcEmbodiedTools.DescribeLocalCourt(report, viewer, judge, scene.Mind);
		Assert.Contains("FutureProg", report.ToString());
		Assert.IsNull(NpcEmbodiedIntentEffect.For(judge, scene.Mind.Id));
		Assert.Contains("court_docket", scene.Observe().Available);
	}

	[TestMethod]
	public void Preview_IsReadOnlyEvenWithAValidTargetAndGrant()
	{
		var scene = new ActionWorld("drop");
		var book = scene.Item("a manual", held: true);
		book.SetupGet(x => x.Prototype.Id).Returns(41);
		scene.Body.Setup(x => x.CanDrop(book.Object, 0)).Returns(true);
		var preview = NpcEmbodiedTools.Observe(scene.Mind, scene.Npc.Object, null, new NpcAgentReferences(), preview: true);
		var outcome = preview.Execute("drop", OnlyChoice(preview, "drop"), "");
		Assert.IsFalse(outcome.Succeeded);
		Assert.Contains("preview", outcome.Message);
		Assert.AreSame(scene.Body.Object, book.Object.InInventoryOf);
		Assert.IsNull(NpcEmbodiedIntentEffect.For(scene.Npc.Object, scene.Mind.Id));
	}

	[TestMethod]
	[DataRow("current")]
	[DataRow("detached")]
	[DataRow("reattached")]
	[DataRow("replaced")]
	[DataRow("visitor moved")]
	[DataRow("world off")]
	[DataRow("world restarted")]
	[DataRow("grant removed")]
	[DataRow("expired")]
	[DataRow("declined")]
	[DataRow("different party")]
	[DataRow("assignment changed")]
	public void PatrolInvitation_OnlyJoinsOnceDuringTheOriginalGrant(string change)
	{
		var f = new ActionWorld("patrol_status", "patrol_invite");
		var actor = f.Npc.Object;
		var visitor = f.Other.Object;
		var ai = f.Mind;
		var id = Guid.NewGuid();
		SetField(ai, "<PatrolAssignment>k__BackingField", id);
		((HashSet<long>)ai.PatrolRoster).Add(7);
		((Dictionary<string, long[]>)ai.PatrolRoutes).Add("main", [17, 18, 17]);
		AllowedRoomSet(ai).Add(18);
		var intent = new NpcEmbodiedIntentEffect(actor, ai.Id);
		var issued = new NpcPatrolProgress(id, DateTime.UtcNow.AddMinutes(5), "main", [17, 18, 17],
			0, false, [7], true, "");
		typeof(NpcEmbodiedIntentEffect).GetProperty("Patrol", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(intent, issued);
		f.Npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		f.Npc.Setup(x => x.ApparentGender(visitor)).Returns(Gendering.Get(Gender.Indeterminate));
		var party = new Party(actor);
		intent.PatrolParty = party;
		f.Npc.SetupGet(x => x.Party).Returns(party);
		f.Other.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		f.Other.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var invite = new NpcEmbodiedTools.PatrolInvite(actor, visitor, ai, intent, issued, party);
		switch (change)
		{
			case "detached": f.Npc.As<INPC>().SetupGet(x => x.AIs).Returns([]); break;
			case "reattached": NpcAgentRuntime.Invalidate(actor); break;
			case "replaced": f.Npc.SetupGet(x => x.Body).Returns(Mock.Of<IBody>()); break;
			case "visitor moved": NpcAgentRuntime.Invalidate(visitor, moved: true); break;
			case "world off": NpcAgentRuntime.WorldPolicy(actor.Gameworld).IsActive = false; break;
			case "world restarted":
				NpcAgentRuntime.Invalidate(actor.Gameworld);
				SetField(NpcAgentRuntime.For(actor.Gameworld), "_policy", new NpcAgentWorldPolicy { IsActive = true });
				break;
			case "grant removed": f.Tools.Remove("patrol_invite"); break;
			case "declined": invite.Reject(); break;
			case "expired": invite.Expire(); break;
			case "different party": f.Npc.SetupGet(x => x.Party).Returns(new Party(actor)); break;
			case "assignment changed": SetField(ai, "<PatrolAssignment>k__BackingField", Guid.NewGuid()); break;
		}

		invite.Accept();
		invite.Accept();
		f.Other.Verify(x => x.JoinParty(It.IsAny<IParty>()), change == "current" ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow("world")]
	[DataRow("definition")]
	[DataRow("leader")]
	[DataRow("replacement")]
	[DataRow("leadership")]
	public void PatrolParty_AuthorityEndsOnlyItsOwnParty(string reason)
	{
		var world = new ActionWorld("patrol_status");
		var leader = world.Npc.Object;
		var intent = new NpcEmbodiedIntentEffect(leader, world.Mind.Id);
		typeof(AIControlledAI).GetProperty("Gameworld")!.SetValue(world.Mind, leader.Gameworld);
		var original = new Party(leader);
		world.Npc.SetupGet(x => x.Party).Returns(original);
		NpcAgentRuntime.RegisterPatrol(leader, intent, original);
		NpcAgentRuntime.Invalidate(leader, moved: true);
		Assert.AreSame(original, intent.PatrolParty);
		NpcAgentRuntime.ReleasePatrol(intent, new Party(leader));
		Assert.AreSame(original, intent.PatrolParty);
		switch (reason)
		{
			case "world": NpcAgentRuntime.Invalidate(leader.Gameworld); break;
			case "definition": NpcAgentRuntime.Invalidate(world.Mind); break;
			case "replacement":
				world.Npc.SetupGet(x => x.Party).Returns(new Party(leader));
				NpcAgentRuntime.Invalidate(leader);
				break;
			case "leadership":
				original.SetLeader(world.Other.Object);
				NpcAgentRuntime.Invalidate(leader);
				break;
			default: NpcAgentRuntime.Invalidate(leader); break;
		}
		Assert.IsNull(intent.PatrolParty);
		Assert.AreEqual(reason is "world" or "definition" or "leader", original.Leader is null);
	}

	[TestMethod]
	public void LessonOffer_RechecksTheSubjectAndCannotReviveAfterTheTeacherIsPaused()
	{
		var f = new ActionWorld("lesson");
		var subject = Mock.Of<IKnowledge>(x => x.Id == 41);
		var grants = (HashSet<long>)f.Mind.EmbodiedLessons;
		grants.Add(41);
		var offer = new NpcEmbodiedTools.ObservedLesson(f.Npc.Object, f.Other.Object, subject, f.Mind, false);
		Assert.IsTrue(offer.Current);
		grants.Clear();
		Assert.IsFalse(offer.Current);
		grants.Add(41);
		NpcAgentRuntime.Invalidate(f.Npc.Object);
		Assert.IsFalse(offer.Current);
		Assert.IsTrue(new NpcEmbodiedTools.ObservedLesson(f.Npc.Object, f.Other.Object, subject, f.Mind, false).Current);
	}

	[TestMethod]
	public void Transfers_ARestrictedBundleChecksContentsAndAttachmentsThroughCycles()
	{
		var outer = new Mock<IGameItem>();
		var inner = new Mock<IGameItem>();
		var key = new Mock<IGameItem>();
		outer.SetupGet(x => x.Prototype.Id).Returns(1);
		inner.SetupGet(x => x.Prototype.Id).Returns(2);
		key.SetupGet(x => x.Prototype.Id).Returns(3);
		outer.SetupGet(x => x.ShallowItems).Returns([outer.Object, inner.Object]);
		inner.SetupGet(x => x.AttachedAndConnectedItems).Returns([outer.Object, key.Object]);
		var policy = new NpcTransferPolicy([1, 2, 3], [3], "any");
		Assert.IsFalse(policy.AllowsItem(outer.Object));
		Assert.IsFalse((policy with { Protected = [], Items = [1, 2] }).AllowsItem(outer.Object));
		Assert.IsTrue((policy with { Protected = [] }).AllowsItem(outer.Object));
		Assert.IsFalse(NpcTransferPolicy.Load(policy.Save()).AllowsItem(outer.Object));
		Assert.IsTrue(NpcTransferPolicy.Load(null).AllowsItem(outer.Object));
		var broken = policy.Save();
		broken.Element("Protect")!.Value = "invalid";
		Assert.IsFalse(NpcTransferPolicy.Load(broken).AllowsItem(outer.Object));
	}

	[TestMethod]
	public void Transfers_RecipientLimitsConstrainGiftsAndIndirectPublicPlacement()
	{
		var f = new ActionWorld("give", "drop", "put");
		var actor = f.Npc.Object;
		var visitor = f.Other.Object;
		var policy = new NpcTransferPolicy(null, [], "speaker");
		Assert.IsFalse(policy.AllowsDestination(actor, null, "give", visitor));
		Assert.IsTrue(policy.AllowsDestination(actor, visitor, "give", visitor));
		Assert.IsFalse(policy.AllowsDestination(actor, visitor, "drop", null));
		Assert.IsFalse(policy.AllowsDestination(actor, visitor, "put", f.Item("chest").Object));
		Assert.IsTrue(policy.AllowsDestination(actor, visitor, "put", f.Item("bag", true).Object));
	}

	[TestMethod]
	public void Transfers_ChangedContentsRevokeThePreviouslyOfferedAction()
	{
		var f = new ActionWorld("drop");
		var item = f.Item("satchel", true);
		item.SetupGet(x => x.Prototype.Id).Returns(41);
		f.Body.Setup(x => x.CanDrop(item.Object, 0)).Returns(true);
		SetField(f.Mind, "<Transfers>k__BackingField", new NpcTransferPolicy([41], [42], "any"));
		var view = f.Observe();
		var handle = OnlyChoice(view, "drop");
		var other = new Mock<IGameItem>();
		other.SetupGet(x => x.Prototype.Id).Returns(42);
		item.SetupGet(x => x.ShallowItems).Returns([item.Object, other.Object]);
		Assert.DoesNotContain("drop", view.Available);
		Assert.DoesNotContain("drop", f.Observe().Available);
		Assert.IsFalse(view.Execute("drop", handle, "").Succeeded);
		f.Body.Verify(x => x.Drop(item.Object, 0, true, null, false), Times.Never);
	}
}
