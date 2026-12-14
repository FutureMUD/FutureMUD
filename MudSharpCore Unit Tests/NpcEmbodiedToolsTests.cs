#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Needs;
using MudSharp.Body.Traits;
using MudSharp.Movement;
using MudSharp.RPG.Checks;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.GameItems.Prototypes;
using MudSharp.Work.Foraging;
using MudSharp.Combat;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.NPC;
using MudSharp.Form.Shape;
using MudSharp.Form.Material;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Knowledge;
using MudSharp.RPG.Law;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed partial class NpcEmbodiedToolsTests
{
	[TestMethod]
	public void LessonResponse_IsTeacherVisibleAndDoesNotReadPupilKnowledge()
	{
		var (ai, teacher, _) = ReadyFixture(true);
		typeof(FrameworkItem).GetField("_id", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(ai, 29L);
		teacher.As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
		teacher.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
		var intent = new NpcEmbodiedIntentEffect(teacher.Object, ai.Id);
		teacher.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		var subject = new Mock<IKnowledge>();
		subject.SetupGet(x => x.Id).Returns(14);
		subject.SetupGet(x => x.Name).Returns("Archive law");
		var pupil = new Mock<ICharacter>();
		SetField(ai, "<EmbodiedEnabled>k__BackingField", true);
		typeof(AIControlledAI).GetProperty(nameof(ai.PlanningEnabled))!.SetValue(ai, true);
		ai.Thinking.Enabled = true;
		ConfiguredToolSet(ai).Add("lesson");
		((HashSet<long>)typeof(AIControlledAI).GetField("_embodiedLessons", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(ai)!).Add(14);
		NpcAgentRuntime.ObserveLessonResponse(teacher.Object, pupil.Object, subject.Object, 29, "accepted");
		SetField(ai, "_isActive", false);
		NpcAgentRuntime.ObserveLessonResponse(teacher.Object, pupil.Object, subject.Object, 29, "expired");
		var receipt = intent.RecentExperience(DateTime.UtcNow, TimeSpan.FromMinutes(1)).Single();
		Assert.AreEqual("Archive law for the student. Offer accepted.", receipt.Result);
		pupil.VerifyGet(x => x.Knowledges, Times.Never);
	}

	[TestMethod]
	[DataRow(true, false, true)]
	[DataRow(false, true, true)]
	[DataRow(false, false, false)]
	public void InspectContainer_ReportsOnlyVisibleEvidenceAndNeverMovesContents(bool open, bool transparent, bool visible)
	{
		var (ai, npc, room) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["inspect", "get"]);
		ai.Thinking.SetRoutineTools(["inspect", "get"]);
		var box = new Mock<IGameItem>();
		var cargo = new Mock<IGameItem>();
		var hidden = new Mock<IGameItem>();
		var container = new Mock<IContainer>();
		var lid = new Mock<IOpenable>();
		var body = Mock.Get(npc.Object.Body);
		void Describe(Mock<IGameItem> item, string name) =>
			item.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
				It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(name);
		Describe(box, "a cedar box");
		Describe(cargo, "a spool of thread");
		Describe(hidden, "a hidden token");
		room.SetupGet(x => x.GameItems).Returns([box.Object]);
		box.SetupGet(x => x.Location).Returns(room.Object);
		box.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		box.Setup(x => x.GetItemType<IOpenable>()).Returns(lid.Object);
		box.Setup(x => x.GetItemType<ILiquidContainer>()).Returns((ILiquidContainer)null!);
		lid.SetupGet(x => x.IsOpen).Returns(open);
		container.SetupGet(x => x.Transparent).Returns(transparent);
		container.SetupGet(x => x.Contents).Returns([cargo.Object, hidden.Object]);
		cargo.SetupGet(x => x.ContainedIn).Returns(box.Object);
		hidden.SetupGet(x => x.ContainedIn).Returns(box.Object);
		npc.Setup(x => x.CanSee(hidden.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		room.Setup(x => x.CanGet(cargo.Object, npc.Object)).Returns(true);
		body.Setup(x => x.CanGet(cargo.Object, box.Object, 0, ItemCanGetIgnore.None)).Returns(true);
		var tools = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences(), true);
		var scene = JsonSerializer.SerializeToElement(tools.View);
		var targets = scene.GetProperty("targets").EnumerateArray().ToArray();
		var boxHandle = targets.Single(x => x.GetProperty("name").GetString() == "a cedar box").GetProperty("handle").GetString()!;
		var result = tools.Execute("inspect", boxHandle, "");
		Assert.IsTrue(result.Succeeded);
		Assert.AreEqual(visible, result.Message.Contains("spool"));
		Assert.AreEqual(visible, scene.ToString().Contains("spool"));
		Assert.IsFalse(result.Message.Contains("hidden token") || scene.ToString().Contains("hidden token"));
		if (visible)
		{
			var spool = targets.Single(x => x.GetProperty("name").GetString() == "a spool of thread");
			var context = spool.GetProperty("context").GetString()!;
			StringAssert.Contains(context, "a cedar box");
			StringAssert.Contains(context, boxHandle);
			container.SetupGet(x => x.Transparent).Returns(false);
			lid.SetupGet(x => x.IsOpen).Returns(false);
			Assert.IsFalse(tools.Execute("inspect", boxHandle, "").Message.Contains("spool"));
			// Moving to another accessible location invalidates an earlier pickup decision.
			cargo.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
			cargo.SetupGet(x => x.Location).Returns(room.Object);
			body.Setup(x => x.CanGet(cargo.Object, 0, ItemCanGetIgnore.None)).Returns(true);
			var stale = tools.Execute("get", spool.GetProperty("handle").GetString()!, "");
			Assert.IsFalse(stale.Succeeded);
			StringAssert.Contains(stale.Message, "changed location");
		}
		Assert.IsFalse(body.Invocations.Any(x => x.Method.Name is "Get" or "Put" or "Drop" or "Give"));
	}

	[TestMethod]
	[DataRow(false, true)]
	[DataRow(true, true)]
	[DataRow(false, false)]
	[DataRow(true, false)]
	public void Pickup_UsesNativeSurvivingStackAndVerifiesFinalCustody(bool fromContainer, bool retained)
	{
		var (_, actor, _) = ReadyFixture();
		var body = Mock.Get(actor.Object.Body);
		var item = Mock.Of<IGameItem>();
		var box = Mock.Of<IGameItem>();
		var stack = new Mock<IGameItem>();
		stack.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
			It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("two sticks");
		stack.SetupGet(x => x.InInventoryOf).Returns(retained ? body.Object : null!);
		body.SetupGet(x => x.AllItems).Returns([stack.Object]);
		if (fromContainer)
			body.Setup(x => x.Get(item, box, 0, null, false, ItemCanGetIgnore.None, null!)).Returns(stack.Object);
		else
			body.Setup(x => x.Get(item, 0, null, false, ItemCanGetIgnore.None, null!)).Returns(stack.Object);
		var result = NpcEmbodiedTools.PickUp(actor.Object, item, fromContainer ? box : null);
		Assert.AreEqual(retained, result.Succeeded, result.Message);
		if (retained) StringAssert.Contains(result.Message, "two sticks");
	}

	[TestMethod]
	public void CourtDocket_ObservesOnlyAtAnAuthorisedBenchAndKeepsOtherHearingsPrivate()
	{
		var (ai, judge, room) = ReadyFixture(embodiedNpc: true);
		ConfiguredToolSet(ai).UnionWith(["court_docket", "court_case", "court_advance"]);
		judge.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		var rank = new Mock<IEnforcementAuthority>();
		var court = new Mock<ILegalAuthority>();
		court.SetupGet(x => x.Id).Returns(72);
		court.SetupGet(x => x.CourtLocation).Returns(room.Object);
		court.Setup(x => x.GetEnforcementAuthority(judge.Object)).Returns(rank.Object);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority> { court.Object });
		judge.SetupGet(x => x.Gameworld).Returns(world.Object);
		NpcEmbodiedTools Observe() => NpcEmbodiedTools.Observe(ai, judge.Object, null, new NpcAgentReferences());
		Assert.DoesNotContain("court_docket", Observe().Available);
		court.VerifyGet(x => x.KnownCrimes, Times.Never);
		rank.SetupGet(x => x.CanConvict).Returns(true);
		Assert.Contains("court_docket", Observe().Available);
		var accused = new Mock<ICharacter>();
		accused.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		accused.SetupGet(x => x.Location).Returns(room.Object);
		accused.SetupGet(x => x.State).Returns(CharacterState.Awake);
		accused.SetupGet(x => x.Identity).Returns(Mock.Of<ICharacterIdentity>());
		accused.SetupGet(x => x.PersonalName).Returns(Mock.Of<MudSharp.Character.Name.IPersonalName>());
		accused.Setup(x => x.ColocatedWith(judge.Object)).Returns(true);
		var legalClass = Mock.Of<ILegalClass>();
		court.Setup(x => x.GetLegalClass(accused.Object)).Returns(legalClass);
		rank.SetupGet(x => x.AccusableClasses).Returns([legalClass]);
		accused.Setup(x => x.AffectedBy<AwaitingSentencing>(court.Object)).Returns(true);
		court.Setup(x => x.KnownCrimesForIndividual(accused.Object)).Returns([Mock.Of<ICrime>(x => x.IsKnownCrime && x.Name == "Littering")]);
		room.SetupGet(x => x.Characters).Returns([accused.Object]);
		ConfiguredToolSet(ai).Add("court_summon");
		var callable = Observe();
		Assert.Contains("court_summon", callable.Available);
		// A change in native custody invalidates a previously offered summons.
		accused.Setup(x => x.AffectedBy<OnBail>(court.Object)).Returns(true);
		Assert.DoesNotContain("court_summon", callable.Available);
		var otherHearing = new OnTrial(accused.Object, court.Object, DateTime.UtcNow, [], true) { PresidingInstance = 99 };
		accused.Setup(x => x.EffectsOfType<OnTrial>(It.IsAny<Predicate<OnTrial>>())).Returns([otherHearing]);
		room.SetupGet(x => x.Characters).Returns([accused.Object]);
		var occupied = Observe();
		Assert.IsFalse(occupied.HasHearing);
		Assert.IsFalse(occupied.HasStockCounsel);
		Assert.IsFalse(occupied.TargetChoices("court_advance")!.Any());
		Assert.AreEqual(0, JsonSerializer.SerializeToElement(occupied.View).GetProperty("court").GetArrayLength());

		var hearing = new OnTrial(accused.Object, court.Object, DateTime.UtcNow, [], true) { PresidingInstance = judge.Object.InstanceId };
		accused.Setup(x => x.EffectsOfType<OnTrial>(It.IsAny<Predicate<OnTrial>>())).Returns([hearing]);
		var lawyer = new Mock<INPC>();
		lawyer.SetupGet(x => x.State).Returns(CharacterState.Awake);
		lawyer.Setup(x => x.ColocatedWith(accused.Object)).Returns(true);
		lawyer.SetupGet(x => x.AIs).Returns([(LawyerAI)Activator.CreateInstance(typeof(LawyerAI), nonPublic: true)!]);
		lawyer.Setup(x => x.EffectsOfType<Lawyering>(null)).Returns([new Lawyering(lawyer.Object, court.Object) { EngagedByCharacter = accused.Object }]);
		var player = new Mock<ICharacter>();
		player.SetupGet(x => x.State).Returns(CharacterState.Awake);
		player.Setup(x => x.ColocatedWith(accused.Object)).Returns(true);
		hearing.Prosecutor = lawyer.Object;
		hearing.Defender = player.Object;
		var mixed = Observe();
		Assert.IsTrue(mixed.HasHearing);
		Assert.IsTrue(mixed.HasStockCounsel);
		var delivery = JsonSerializer.SerializeToElement(mixed.View).GetProperty("court")[0].GetProperty("counsel_delivery");
		StringAssert.Contains(delivery.GetProperty("prosecution").GetString(), "Automatic arguments only");
		StringAssert.Contains(delivery.GetProperty("defence").GetString(), "may speak");
		lawyer.Setup(x => x.AffectedBy<IPossessedBodyEffect>()).Returns(true);
		Assert.IsFalse(Observe().HasStockCounsel);
		Assert.IsTrue(Observe().HasHearing);
		lawyer.Setup(x => x.AffectedBy<IPossessedBodyEffect>()).Returns(false);
		lawyer.Setup(x => x.EffectsOfType<Lawyering>(null)).Returns([]);
		Assert.IsFalse(Observe().HasStockCounsel);
		court.SetupGet(x => x.CourtLocation).Returns(Mock.Of<IRoom>());
		Assert.DoesNotContain("court_docket", Observe().Available);
	}

	[TestMethod]
	public void AdvocateTools_RequireTheLiveSeatAndOfferOnlyUnheardChargesToArgue()
	{
		var (ai, actor, room) = ReadyFixture(embodiedNpc: true);
		actor.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		actor.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		var accused = new Mock<ICharacter>();
		accused.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		accused.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
			It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("the porter");
		actor.Setup(x => x.ColocatedWith(accused.Object)).Returns(true);
		room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([accused.Object]);
		var court = Mock.Of<ILegalAuthority>(x => x.CourtLocation == room.Object);
		var charge = Mock.Of<ICrime>(x => x.Id == 40 && x.Name == "Theft" && x.IsKnownCrime);
		var other = Mock.Of<ICharacter>();
		var trial = new OnTrial(accused.Object, court, DateTime.UtcNow, [charge], true)
			{ Prosecutor = other, Defender = actor.Object, Phase = TrialPhase.Plea };
		accused.Setup(x => x.EffectsOfType<OnTrial>(null)).Returns([trial]);
		ConfiguredToolSet(ai).UnionWith(["advocate_case", "advocate_argue"]);
		NpcEmbodiedTools Observe() => NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences());
		var plea = Observe();
		Assert.Contains("advocate_case", plea.Available);
		Assert.DoesNotContain("advocate_argue", plea.Available);
		trial.Phase = TrialPhase.Case;
		var arguments = Observe();
		Assert.Contains("advocate_argue", arguments.Available);
		Assert.DoesNotContain("court_rule", arguments.Available);
		Assert.AreEqual("defence", JsonSerializer.SerializeToElement(arguments.View).GetProperty("court")[0].GetProperty("your_side").GetString());
		trial.Defender = other;
		Assert.IsFalse(Observe().HasAdvocacy);
		trial.Prosecutor = actor.Object;
		Assert.AreEqual("prosecution", JsonSerializer.SerializeToElement(Observe().View).GetProperty("court")[0].GetProperty("your_side").GetString());
		actor.Setup(x => x.ColocatedWith(accused.Object)).Returns(false);
		Assert.IsFalse(Observe().HasAdvocacy);
	}

	[TestMethod]
	public void FiledCharge_UsesRecordedParticularsAndKeepsIdentificationSeparate()
	{
		var courtLaw = Mock.Of<ILaw>(x => x.CrimeType == CrimeTypes.Theft);
		var charge = new Mock<ICrime>();
		charge.SetupGet(x => x.Name).Returns("Theft");
		charge.SetupGet(x => x.Law).Returns(courtLaw);
		charge.SetupGet(x => x.AccuserId).Returns(31);
		charge.SetupGet(x => x.CriminalIdentityIsKnown).Returns(true);
		var judge = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var reporter = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		reporter.Setup(x => x.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)).Returns("Japheth");
		judge.Setup(x => x.Gameworld.TryGetCharacter(31, true)).Returns(reporter.Object);
		Assert.AreEqual("Filed charge: Theft. The report accuses the defendant of committing this offence and identifies them as the offender. Reporting party: Japheth.",
			NpcEmbodiedTools.FiledCharge(charge.Object, judge.Object));

		var property = new Mock<IGameItem>();
		property.Setup(x => x.HowSeen(judge.Object, false, DescriptionType.Short, false, PerceiveIgnoreFlags.IgnoreCanSee)).Returns("a blue lantern");
		charge.SetupGet(x => x.ThirdParty).Returns(property.Object);
		charge.SetupGet(x => x.CrimeLocation!.CurrentOverlay.RoomName).Returns("Bridge");
		charge.SetupGet(x => x.VictimId).Returns(42);
		var victim = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		victim.Setup(x => x.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)).Returns("Mira Holt");
		charge.SetupGet(x => x.Victim).Returns(victim.Object);
		charge.SetupGet(x => x.CriminalIdentityIsKnown).Returns(false);
		var file = NpcEmbodiedTools.FiledCharge(charge.Object, judge.Object);
		StringAssert.Contains(file, "does not establish the offender's identity");
		StringAssert.Contains(file, "Recorded victim: Mira Holt");
		StringAssert.Contains(file, "Related person or object: a blue lantern");
		StringAssert.Contains(file, "Place: Bridge");
		charge.VerifyGet(x => x.WitnessIds, Times.Never);
	}

	[TestMethod]
	public void ArgumentWeight_DistinguishesPendingWeakTiedAndOpposingSubmissions()
	{
		static NpcEmbodiedTools.ChargeAdvocacy Compare(Outcome prosecution, Outcome defence) =>
			NpcEmbodiedTools.DescribeAdvocacy(CheckOutcome.SimpleOutcome(CheckType.ProsecuteLegalCase, prosecution),
				CheckOutcome.SimpleOutcome(CheckType.DefendLegalCase, defence));
		var oneSide = Compare(Outcome.MajorFail, Outcome.NotTested);
		StringAssert.Contains(oneSide.Prosecution, "weak");
		StringAssert.Contains(oneSide.Defence, "Not yet heard");
		StringAssert.Contains(oneSide.Balance, "pending");
		StringAssert.Contains(Compare(Outcome.MinorFail, Outcome.MinorFail).Balance, "equally persuasive");
		StringAssert.Contains(Compare(Outcome.Pass, Outcome.MinorFail).Balance, "prosecution");
		StringAssert.Contains(Compare(Outcome.Fail, Outcome.MajorPass).Balance, "defence");
	}

	[TestMethod]
	public void RoomInspection_RechecksRememberedSourceBeyondThePromptItemLimit()
	{
		var (ai, npc, room) = ReadyFixture();
		typeof(FrameworkItem).GetField("_id", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(ai, 29L);
		typeof(AIControlledAI).GetProperty(nameof(AIControlledAI.ResourceMemoryLimit))!.SetValue(ai, 4);
		ConfiguredToolSet(ai).Add("inspect");
		var intent = new NpcEmbodiedIntentEffect(npc.Object, 29);
		npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		intent.Resources.Observe(17, "Test room", "drinking vessel", "a bowl", true, 4, DateTime.UtcNow, 77);
		var bowl = new Mock<IGameItem>();
		bowl.SetupGet(x => x.Id).Returns(77);
		bowl.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		bowl.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(Mock.Of<ILiquidContainer>());
		var clutter = Enumerable.Range(0, 16).Select(_ =>
		{
			var item = new Mock<IGameItem>();
			item.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
			item.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
				It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("small stone");
			return item.Object;
		}).ToList();
		clutter.Add(bowl.Object);
		room.SetupGet(x => x.GameItems).Returns(clutter);
		var tools = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences(), routine: false);
		var handle = JsonSerializer.SerializeToElement(tools.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("type").GetString() == "room").GetProperty("handle").GetString()!;
		Assert.IsTrue(tools.Execute("inspect", handle, "").Succeeded);
		Assert.IsFalse(intent.Resources.Recall([17], 4, DateTime.UtcNow).Single().Missing);
		Assert.AreSame(bowl.Object, clutter[^1]);
		clutter.RemoveAt(clutter.Count - 1);
		Assert.IsTrue(tools.Execute("inspect", handle, "").Succeeded);
		Assert.IsTrue(intent.Resources.Recall([17], 4, DateTime.UtcNow).Single().Missing);
	}

	[TestMethod]
	public void RoutineExplorer_CanTakeTheFifthVisibleOpeningAfterTryingTheOthers()
	{
		var (ai, npc, room) = ReadyFixture();
		typeof(AIControlledAI).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.SetValue(ai, 29L);
		typeof(AIControlledAI).GetProperty(nameof(AIControlledAI.ResourceMemoryLimit))!.SetValue(ai, 4);
		ConfiguredToolSet(ai).Add("move");
		ai.Thinking.SetRoutineTools(["move"]);
		var intent = new NpcEmbodiedIntentEffect(npc.Object, 29);
		npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		var exits = new List<IRoomExit>();
		for (var i = 1; i <= 5; i++)
		{
			var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
			var direction = $"passage {i}";
			exit.SetupGet(x => x.Exit.Id).Returns(i);
			exit.SetupGet(x => x.Destination.Id).Returns(20 + i);
			exit.Setup(x => x.DescribeFor(npc.Object, It.IsAny<bool>())).Returns(direction);
			AllowedRoomSet(ai).Add(20 + i);
			if (i < 5) intent.Resources.Cross(17, 20 + i, direction, i);
			exits.Add(exit.Object);
		}
		room.Setup(x => x.ExitsFor(npc.Object, false)).Returns(exits);
		npc.Setup(x => x.CanSee(room.Object, It.IsAny<IRoomExit>(), PerceiveIgnoreFlags.None)).Returns(true);
		var references = new NpcAgentReferences();
		NpcEmbodiedTools.Observe(ai, npc.Object, null, references);
		var routine = NpcEmbodiedTools.Observe(ai, npc.Object, null, references, routine: true);
		var view = JsonSerializer.SerializeToElement(routine.View);
		var remaining = view.GetProperty("exploration").GetProperty("seen_openings_without_a_remembered_journey")[0];
		Assert.AreEqual("passage 5", remaining.GetProperty("openings").EnumerateArray().Single().GetString());
		var cue = JsonSerializer.SerializeToElement(NpcEmbodiedTools.AppraisalExploration(ai, npc.Object, intent.Resources));
		Assert.AreEqual("passage 5", cue.GetProperty("visible_untried_openings").EnumerateArray().Single().GetString());
		Assert.AreEqual(2, cue.EnumerateObject().Count());
		var handle = view.GetProperty("targets").EnumerateArray().Single(x => x.GetProperty("name").GetString() == "passage 5").GetProperty("handle").GetString()!;
		Assert.Contains(handle, routine.TargetChoices("move")!.ToList());
	}

	[TestMethod]
	public void StopActivity_RevalidatesTheExactOwnedSearchAndItsGrants()
	{
		var (ai, npc, room) = ReadyFixture(embodiedNpc: true);
		var world = new Mock<IFuturemud>();
		npc.SetupGet(x => x.Gameworld).Returns(world.Object);
		var (_, other, _) = ReadyFixture(embodiedNpc: true);
		RegisterCombatBodies(ai, npc, other, room);
		room.SetupGet(x => x.Characters).Returns([npc.Object]);
		typeof(FrameworkItem).GetField("_id", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(ai, 29L);
		SetField(ai, "<PlanningEnabled>k__BackingField", true);
		ai.Thinking.Enabled = true;
		ConfiguredToolSet(ai).UnionWith(["stop_activity", "forage"]);
		var intent = new NpcEmbodiedIntentEffect(npc.Object, 29);
		npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		var search = new SimpleCharacterAction(npc.Object, _ => Assert.Fail(), "search", "general", "searching");
		var replacement = new SimpleCharacterAction(npc.Object, _ => Assert.Fail(), "search", "general", "searching");
		var effects = new List<IEffect> { search, replacement };
		npc.SetupGet(x => x.Effects).Returns(effects);
		npc.Setup(x => x.RemoveEffect(replacement, true)).Callback(() => effects.Remove(replacement));
		NpcEmbodiedTools Observe() => NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.IsFalse(Observe().Offered.Contains("stop_activity"));
		intent.BeginActivity("forage", DateTime.UtcNow, search);
		var old = Observe();
		Assert.IsTrue(old.Offered.Contains("stop_activity"));
		intent.BeginActivity("forage", DateTime.UtcNow, replacement);
		Assert.IsFalse(old.Execute("stop_activity", "", "").Succeeded);
		var fresh = Observe();
		ConfiguredToolSet(ai).Remove("forage");
		Assert.IsFalse(fresh.Execute("stop_activity", "", "").Succeeded);
		ConfiguredToolSet(ai).Add("forage");
		Assert.IsTrue(Observe().Execute("stop_activity", "", "").Succeeded);
		Assert.AreEqual("interrupted", intent.Activity!.State);
		Assert.AreSame(search, effects.Single());
		Assert.IsFalse(fresh.Execute("stop_activity", "", "").Succeeded);
	}

	[TestMethod]
	public void NativeMovementBlock_LeavesExitVisibleAndWithholdsMoveUntilTheActivityFinishes()
	{
		var (ai, npc, room) = ReadyFixture();
		ConfiguredToolSet(ai).Add("move");
		var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
		exit.SetupGet(x => x.Destination.Id).Returns(18);
		exit.SetupGet(x => x.Origin).Returns(room.Object);
		npc.Setup(x => x.CanSee(room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
		exit.Setup(x => x.DescribeFor(npc.Object, true)).Returns("east");
		room.Setup(x => x.ExitsFor(npc.Object, false)).Returns([exit.Object]);
		AllowedRoomSet(ai).Add(18);
		var activity = new Mock<IEffect>();
		activity.Setup(x => x.IsBlockingEffect("movement")).Returns(true);
		npc.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns([activity.Object]);
		var observation = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		var scene = JsonSerializer.SerializeToElement(observation.View);
		Assert.IsTrue(scene.GetProperty("movement_blocked_by_activity").GetBoolean());
		Assert.IsTrue(scene.GetProperty("targets").EnumerateArray().Any(x => x.GetProperty("type").GetString() == "exit"));
		Assert.DoesNotContain("move", observation.Available);
		npc.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns([]);
		Assert.Contains("move", observation.Available);
		npc.Setup(x => x.CanSee(room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsFalse(observation.Execute("move", observation.TargetChoices("move")!.Single(), "").Succeeded);
		var unseen = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.DoesNotContain("move", unseen.Available);
	}

	[TestMethod]
	public void GrazingOffer_UsesLocalRaceYieldAndRefusesADepletedBite()
	{
		var (ai, npc, room) = ReadyFixture();
		ConfiguredToolSet(ai).Add("graze");
		var race = new Mock<IRace>();
		race.SetupGet(x => x.EdibleForagableYields).Returns([new EdibleForagableYield { YieldType = "grass" }]);
		race.Setup(x => x.CanEatForagableYield("grass")).Returns(true);
		race.Setup(x => x.BiteYield("grass")).Returns(0.5);
		npc.SetupGet(x => x.Race).Returns(race.Object);
		room.SetupGet(x => x.ForagableProfile).Returns(Mock.Of<IForagableProfile>());
		double stock = 1.0;
		room.Setup(x => x.TryPeekForagableYield("grass", out stock)).Returns(true);
		var tools = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.Contains("graze", tools.Available);
		var target = JsonSerializer.SerializeToElement(tools.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("type").GetString() == "graze").GetProperty("handle").GetString()!;
		double depleted = 0;
		room.Setup(x => x.TryPeekForagableYield("grass", out depleted)).Returns(true);
		Assert.IsFalse(tools.Execute("graze", target, "").Succeeded);
		npc.Verify(x => x.Eat("grass", 1.0, null), Times.Never);
	}

	[TestMethod]
	public void ForagingOffer_IncludesPreparedFoodAndRechecksBodyDiet()
	{
		var (ai, npc, room) = ReadyFixture();
		PhysicalManipulationTestHelper.SetUpUsableHands(npc, Mock.Get(npc.Object.Body));
		ConfiguredToolSet(ai).Add("forage");
		var material = Mock.Of<ISolid>();
		var proto = new Mock<IGameItemProto>();
		proto.SetupGet(x => x.Material).Returns(material);
		proto.Setup(x => x.IsItemType<IEdiblePrototype>()).Returns(true);
		var output = new Mock<IForagable>();
		output.SetupGet(x => x.ItemProto).Returns(proto.Object);
		output.SetupGet(x => x.ForagableTypes).Returns(["fruit"]);
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.MaximumYieldPoints).Returns(new Dictionary<string, double> { ["fruit"] = 2 });
		profile.SetupGet(x => x.Foragables).Returns([output.Object]);
		room.SetupGet(x => x.ForagableProfile).Returns(profile.Object);
		var permitted = true;
		var race = new Mock<IRace>();
		race.Setup(x => x.CanEatFoodMaterial(material)).Returns(() => permitted);
		npc.SetupGet(x => x.Race).Returns(race.Object);
		var tools = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.Contains("forage", tools.Available);
		var target = JsonSerializer.SerializeToElement(tools.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("type").GetString() == "forage").GetProperty("handle").GetString()!;
		permitted = false;
		Assert.IsFalse(tools.Execute("forage", target, "").Succeeded);
		npc.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	public void GrantedMemoryTools_AreNeverOfferedAsPhysicalWorldActions()
	{
		var (ai, actor, _) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["recall_memory", "remember_impression"]);
		var world = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences());
		Assert.IsFalse(world.Available.Contains("recall_memory"));
		Assert.IsFalse(world.Available.Contains("remember_impression"));
	}

	[TestMethod]
	[DataRow("return true")]
	[DataRow("return false")]
	[DataRow("return @target.iscontainer")]
	[DataRow("return @target.isopenable")]
	[DataRow("return @target.iscontainer and @target.isopenable or @target.iswearable")]
	public void SafeCallbackAcceptsOnlyCuratedBooleanPredicates(string source)
	{
		Assert.IsTrue(NpcEmbodiedTools.IsSafeCallback(Callback(source)));
	}

	[TestMethod]
	[DataRow("return @target.iscontainer or @actor.isadministrator")]
	[DataRow("return @target.iscontainer; return true")]
	[DataRow("return @actor.isadministrator")]
	[DataRow("return @target.iscontainer\nreturn @target.isopenable")]
	[DataRow("return @target.iscontainer or lookup(@target)")]
	public void SafeCallbackRejectsEditedOrAuthorityEscalatingScripts(string source)
	{
		Assert.IsFalse(NpcEmbodiedTools.IsSafeCallback(Callback(source)));
	}

	[TestMethod]
	public void SafeCallbackRequiresExactActorItemSignatureAndBooleanReturn()
	{
		Assert.IsFalse(NpcEmbodiedTools.IsSafeCallback(Callback("return true", ProgVariableTypes.Text)));
		Assert.IsFalse(NpcEmbodiedTools.IsSafeCallback(Callback("return true", parameterTypes: [ProgVariableTypes.Item, ProgVariableTypes.Character])));
		Assert.IsFalse(NpcEmbodiedTools.IsSafeCallback(Callback("return true", parameterNames: ["actor", "item"])));
	}

	[TestMethod]
	[DataRow(FutureProgStaticType.FullyStatic, false)]
	[DataRow(FutureProgStaticType.StaticByParameters, false)]
	[DataRow(FutureProgStaticType.NotStatic, true)]
	public void CallbackCannotSubstituteCachedOrUntypedTargets(FutureProgStaticType cacheMode, bool variadic)
	{
		var prog = Mock.Get(Callback("return @target.iscontainer"));
		prog.SetupGet(x => x.StaticType).Returns(cacheMode);
		prog.SetupGet(x => x.AcceptsAnyParameters).Returns(variadic);
		Assert.IsFalse(NpcEmbodiedTools.IsSafeCallback(prog.Object));
	}

	[TestMethod]
	public void ObservationModules_RespectLayerGrantsAndDoNotRunSpecialistsForSimpleActors()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["inspect", "study", "court_case", "hide", "move"]);
		ai.Thinking.SetRoutineTools(["inspect"]);
		var references = new NpcAgentReferences();
		var routine = NpcEmbodiedTools.Observe(ai, npc.Object, null, references, routine: true);
		var fields = JsonSerializer.SerializeToElement(routine.View).EnumerateObject().Select(x => x.Name).ToArray();
		CollectionAssert.AreEquivalent(new[] { "room", "targets", "available" }, fields);
		CollectionAssert.AreEqual(new[] { "inspect" }, routine.Available.ToArray());
		npc.VerifyGet(x => x.Knowledges, Times.Never);
		npc.VerifyGet(x => x.Gameworld, Times.Never);

		var appraisal = NpcEmbodiedTools.AppraisalView(ai, npc.Object, new NpcResourceRecollections(), true);
		Assert.IsTrue(appraisal.ContainsKey("stealth_and_tracking"));
		foreach (var field in new[] { "targets", "available", "court", "patrol", "known_study_subjects_sample" })
			Assert.IsFalse(appraisal.ContainsKey(field));

		ConfiguredToolSet(ai).Clear();
		ConfiguredToolSet(ai).Add("study");
		var full = NpcEmbodiedTools.Observe(ai, npc.Object, null, references);
		Assert.IsTrue(JsonSerializer.SerializeToElement(full.View).TryGetProperty("known_study_subjects_sample", out _));
		Assert.IsFalse(routine.Execute("inspect", "old-handle", "").Succeeded);
	}

	[TestMethod]
	public void Registry_ObservedTargetsSurviveASchemaRoundTripButCannotCrossBodiesOrOutliveRevocation()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).Add("inspect");
		var scene = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		var handle = JsonSerializer.SerializeToElement(scene.View).GetProperty("targets")[0].GetProperty("handle").GetString()!;
		var protocol = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "", "",
			scene.Offered, false, false, "reasoning", targetChoices: scene.TargetChoices).ToMemory().Span);
		var inspect = request.GetProperty("tools").EnumerateArray().Single(x => x.GetProperty("name").GetString() == "inspect");
		var properties = inspect.GetProperty("parameters").GetProperty("properties");
		var ticket = properties.GetProperty("ticket").GetProperty("enum")[0].GetString();
		var arguments = JsonSerializer.Serialize(new { ticket, target = handle, goal = "", next_step = "" });
		var call = protocol.Consume(JsonSerializer.SerializeToElement(new
		{
			status = "completed",
			output = new[] { new { type = "function_call", name = "inspect", call_id = "read", arguments } }
		}));
		Assert.IsNotNull(call);
		var input = NpcActionInput.Read(call.Capability.Native!, call.Args);
		Assert.IsTrue(scene.Execute(call.Name, input).Succeeded);
		var (otherAi, otherNpc, _) = ReadyFixture();
		ConfiguredToolSet(otherAi).Add("inspect");
		var other = NpcEmbodiedTools.Observe(otherAi, otherNpc.Object, null, new NpcAgentReferences());
		Assert.IsFalse(other.Execute(call.Name, input).Succeeded);
		ConfiguredToolSet(ai).Clear();
		Assert.IsFalse(scene.Execute(call.Name, input).Succeeded);
	}

	private static Mock<ICharacter> SetUpRecruit(ActionWorld world)
	{
		var (ai, leader, room) = (world.Mind, world.Npc, world.Room);
		var recruit = new Mock<ICharacter>();
		recruit.As<INPC>().SetupGet(x => x.IsPrimaryInstance).Returns(true);
		recruit.As<INPC>().SetupGet(x => x.AIs).Returns([]);
		recruit.As<ICharacterInstance>();
		recruit.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		recruit.SetupGet(x => x.Gameworld).Returns(leader.Object.Gameworld);
		recruit.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		recruit.SetupGet(x => x.InstanceId).Returns(20);
		recruit.SetupGet(x => x.State).Returns(CharacterState.Awake);
		recruit.SetupGet(x => x.Location).Returns(room.Object);
		recruit.SetupGet(x => x.RoomLayer).Returns(leader.Object.RoomLayer);
		recruit.Setup(x => x.ColocatedWith(leader.Object)).Returns(true);
		RegisterCombatBodies(ai, leader, recruit, room);
		Assert.IsTrue(NpcAgentRuntime.OrdinaryRecruit(recruit.Object));
		return recruit;
	}

	[TestMethod]
	public void Rehearsal_ExplainsMusterWithoutExposingHiddenRecruitsOrGivingRoutineAuthority()
	{
		var world = new ActionWorld("patrol_status", "patrol_begin", "patrol_cross", "patrol_finish");
		var (ai, leader, room) = (world.Mind, world.Npc, world.Room);
		var recruit = SetUpRecruit(world);
		leader.As<INPC>().SetupGet(x => x.IsPrimaryInstance).Returns(true);
		SetField(ai, "<PatrolAssignment>k__BackingField", Guid.NewGuid());
		SetField(ai, "<DiscretionaryMuster>k__BackingField", room.Object.Id);
		SetField(ai, "<RecruitLimit>k__BackingField", 2);
		Assert.Contains("roster add", ai.PatrolSetupProblem!);
		((HashSet<long>)ai.PatrolRoster).Add(recruit.Object.Id);
		Assert.IsNull(ai.PatrolSetupProblem);
		ai.Thinking.SetRoutineTools(["patrol_status", "patrol_cross"]);
		NpcEmbodiedTools Observe(bool routine = false) =>
			NpcEmbodiedTools.Observe(ai, leader.Object, null, new NpcAgentReferences(), routine, preview: true);
		static bool MayStart(NpcEmbodiedTools scene) =>
			JsonSerializer.SerializeToElement(scene.View).GetProperty("patrol").GetProperty("may_start_another").GetBoolean();

		room.Setup(x => x.LayerCharacters(leader.Object.RoomLayer)).Returns([leader.Object, recruit.Object]);
		leader.Setup(x => x.CanSee(recruit.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		var hidden = Observe();
		Assert.IsFalse(MayStart(hidden));
		Assert.Contains("visible, available recruit", hidden.MusterAdvice()!);
		room.Setup(x => x.LayerCharacters(leader.Object.RoomLayer)).Returns([leader.Object]);
		Assert.AreEqual(hidden.MusterAdvice(), Observe().MusterAdvice());

		room.Setup(x => x.LayerCharacters(leader.Object.RoomLayer)).Returns([leader.Object, recruit.Object]);
		recruit.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
			It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a volunteer");
		leader.Setup(x => x.CanSee(recruit.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		var present = Observe();
		Assert.IsTrue(present.Offered.Contains("patrol_begin"));
		Assert.IsTrue(MayStart(present));
		Assert.IsNull(present.MusterAdvice());
		Assert.IsFalse(MayStart(Observe(true)));
		world.Tools.Remove("patrol_finish");
		var noDismissal = Observe();
		Assert.IsFalse(MayStart(noDismissal));
		Assert.Contains("patrol_finish", noDismissal.MusterAdvice()!);
		Assert.IsNull(leader.Object.Party);
	}

	[TestMethod]
	public void Rehearsal_ExplainsLessonPreparationWithoutCheckingAPlayersPrivateLearning()
	{
		var world = new ActionWorld("lesson");
		var (ai, teacher, pupil) = (world.Mind, world.Npc, world.Other);
		pupil.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		NpcEmbodiedTools Preview(ICharacter? speaker) =>
			NpcEmbodiedTools.Observe(ai, teacher.Object, speaker, new NpcAgentReferences(), preview: true);
		Assert.Contains("lessons add", Preview(pupil.Object).LessonAdvice!);
		((HashSet<long>)ai.EmbodiedLessons).Add(14);
		Assert.Contains("teachable", Preview(pupil.Object).LessonAdvice!);
		var knowledge = Mock.Of<IKnowledge>(x => x.Id == 14 && x.Name == "A subject" &&
			x.Learnable == LearnableType.LearnableFromTeacher);
		teacher.SetupGet(x => x.Knowledges).Returns([knowledge]);
		Assert.Contains("visible, idle pupil", Preview(null).LessonAdvice!);
		var eligible = Preview(pupil.Object);
		Assert.IsNull(eligible.LessonAdvice);
		Assert.IsTrue(eligible.Offered.Contains("lesson"));
		pupil.VerifyGet(x => x.Knowledges, Times.Never);
	}

	[TestMethod]
	[DataRow("pause")]
	[DataRow("pause-and-resume")]
	[DataRow("replaced body")]
	[DataRow("lost grant")]
	[DataRow("left party")]
	public void PatrolMovement_TheSameCompanyMustStillBeAuthorisedAtTheNativeCrossing(string interruption)
	{
		var world = new ActionWorld("patrol_cross", "patrol_status", "move");
		var (ai, leader, room) = (world.Mind, world.Npc, world.Room);
		var recruit = SetUpRecruit(world);
		var party = new Mock<IParty>();
		party.SetupGet(x => x.Leader).Returns(leader.Object);
		party.SetupGet(x => x.CharacterMembers).Returns([leader.Object, recruit.Object]);
		leader.SetupGet(x => x.Party).Returns(party.Object);
		recruit.SetupGet(x => x.Party).Returns(party.Object);
		var exit = world.Exit().Object;
		var intent = new NpcEmbodiedIntentEffect(leader.Object, ai.Id) { PatrolParty = party.Object };
		var pending = NpcPatrolProgress.Begin(Guid.NewGuid(), DateTime.UtcNow.AddMinutes(10), room.Object.Id,
			recruit.Object.Id, "Check the road.", "Return when tired.").Depart(exit.Destination.Id, "east");
		SetField(intent, "<Patrol>k__BackingField", pending);
		SetField(ai, "<PatrolAssignment>k__BackingField", pending.Assignment);
		((HashSet<long>)ai.PatrolRoster).Add(recruit.Object.Id);
		var crossing = new Movement(leader.Object, party.Object, [], [], [leader.Object, recruit.Object], [], [], [], exit);
		leader.SetupProperty(x => x.Movement);
		recruit.SetupProperty(x => x.Movement);
		leader.Setup(x => x.Move(exit, null, false)).Returns(() =>
		{
			leader.Object.Movement = recruit.Object.Movement = crossing;
			leader.Raise(x => x.OnStartMove += null, new MoveEventArgs(leader.Object, crossing));
			return true;
		});
		Assert.IsFalse(NpcEmbodiedTools.StartCrossing(leader.Object, ai, false, exit),
			"An ordinary move cannot silently use a party.");
		Assert.IsTrue(NpcEmbodiedTools.StartCrossing(leader.Object, ai, false, exit, intent, pending));
		var check = (Func<bool>)typeof(Movement).GetField("_continuedConsent",
			BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(crossing)!;
		Assert.IsTrue(check(), "The original crossing must be permitted.");
		switch (interruption)
		{
			case "pause": recruit.Setup(x => x.AffectedBy<IPauseAIEffect>()).Returns(true); break;
			case "pause-and-resume": NpcAgentRuntime.Invalidate(recruit.Object); break;
			case "replaced body": recruit.SetupGet(x => x.Body).Returns(Mock.Of<IBody>()); break;
			case "lost grant": world.Tools.Remove("patrol_cross"); break;
			case "left party": recruit.SetupGet(x => x.Party).Returns((IParty)null!); break;
		}
		crossing.IntermediateStep();
		Assert.IsTrue(crossing.Cancelled);
		leader.Verify(x => x.ExecuteMove(It.IsAny<IMovement>(), null!), Times.Never);
		recruit.Verify(x => x.ExecuteMove(It.IsAny<IMovement>(), null!), Times.Never);
	}

	[TestMethod]
	public void RoutineMove_CannotBypassAnActivePatrolWhenTheStatusCardIsHidden()
	{
		var (ai, npc, room) = ReadyFixture(embodiedNpc: true);
		ConfiguredToolSet(ai).UnionWith(["move", "patrol_status"]);
		ai.Thinking.SetRoutineTools(["move"]);
		var id = Guid.NewGuid();
		typeof(AIControlledAI).GetProperty("PatrolAssignment", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(ai, id);
		typeof(AIControlledAI).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.SetValue(ai, 29L);
		var intent = new NpcEmbodiedIntentEffect(npc.Object, ai.Id);
		npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
		exit.SetupGet(x => x.Destination.Id).Returns(18);
		exit.SetupGet(x => x.Origin).Returns(room.Object);
		exit.Setup(x => x.DescribeFor(npc.Object, true)).Returns("east");
		npc.Setup(x => x.CanSee(room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
		room.Setup(x => x.ExitsFor(npc.Object, false)).Returns([exit.Object]);
		AllowedRoomSet(ai).Add(18);
		var scene = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences(), true);
		var handle = scene.TargetChoices("move")!.Single();
		Assert.Contains("move", scene.Available);
		Assert.IsFalse(JsonSerializer.SerializeToElement(scene.View).TryGetProperty("patrol", out _));
		var patrol = new NpcPatrolProgress(id, DateTime.UtcNow.AddMinutes(10), "main", [17, 18, 17], 0, false, [9], false, "");
		typeof(NpcEmbodiedIntentEffect).GetProperty("Patrol", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(intent, patrol);
		Assert.DoesNotContain("move", scene.Available);
		Assert.IsFalse(scene.Execute("move", handle, "").Succeeded);
	}

	[TestMethod]
	public void AvailableActionsRespectTwoDifferentConfiguredNonTeacherCapabilitySets()
	{
		var (ai, npc, _) = ReadyFixture();
		var configured = ConfiguredToolSet(ai);
		configured.UnionWith(["inspect", "emote"]);

		var first = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		CollectionAssert.AreEquivalent(new[] { "inspect", "emote" }, first.Available.ToArray());

		configured.Clear();
		configured.Add("inspect");
		var second = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		CollectionAssert.AreEquivalent(new[] { "inspect" }, second.Available.ToArray());
	}

	[TestMethod]
	public void AutonomousLesson_BindsTheSubjectToAnOptedInPupil_AndRechecksConsent()
	{
		var (ai, teacher, room) = ReadyFixture();
		ConfiguredToolSet(ai).Add("lesson");
		SetField(ai, "<AttendPeerSpeech>k__BackingField", true);
		((HashSet<long>)typeof(AIControlledAI).GetField("_embodiedLessons", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(ai)!).Add(14);
		var subject = new Mock<IKnowledge>();
		subject.SetupGet(x => x.Id).Returns(14);
		subject.SetupGet(x => x.Name).Returns("Archive law");
		subject.SetupGet(x => x.Learnable).Returns(LearnableType.LearnableFromTeacher);
		teacher.SetupGet(x => x.Knowledges).Returns([subject.Object]);
		var (studentAI, _, _) = ReadyFixture();
		ConfiguredToolSet(studentAI).Add("study");
		SetField(studentAI, "<AttendPeerSpeech>k__BackingField", true);
		SetField(studentAI, "<EmbodiedEnabled>k__BackingField", true);
		SetField(studentAI, "<AttendDirectSpeech>k__BackingField", true);
		var pupil = new Mock<INPC>();
		pupil.SetupGet(x => x.AIs).Returns([studentAI]);
		pupil.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		pupil.SetupGet(x => x.Location).Returns(room.Object);
		pupil.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		pupil.SetupGet(x => x.State).Returns(CharacterState.Awake);
		pupil.Setup(x => x.CanSee(teacher.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		pupil.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a ledger clerk");
		var visitor = new Mock<ICharacter>();
		visitor.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a visitor");
		room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([pupil.Object, visitor.Object]);

		var view = NpcEmbodiedTools.Observe(ai, teacher.Object, null, new NpcAgentReferences());
		Assert.IsTrue(view.Available.Contains("lesson"));
		var offer = JsonSerializer.SerializeToElement(view.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("type").GetString() == "lesson");
		Assert.AreEqual("offer to a ledger clerk", offer.GetProperty("context").GetString());
		pupil.SetupGet(x => x.Knowledges).Returns([subject.Object]);
		Assert.IsFalse(view.Execute("lesson", offer.GetProperty("handle").GetString()!, "").Succeeded);
		var afterMastery = NpcEmbodiedTools.Observe(ai, teacher.Object, pupil.Object, new NpcAgentReferences());
		Assert.IsFalse(afterMastery.Available.Contains("lesson"));
		pupil.SetupGet(x => x.Knowledges).Returns(Array.Empty<IKnowledge>());
		SetField(studentAI, "<AttendPeerSpeech>k__BackingField", false);
		Assert.IsFalse(view.Execute("lesson", offer.GetProperty("handle").GetString()!, "").Succeeded);
		Assert.IsNull(view.SuccessfulLessonOffer);

		SetField(studentAI, "<AttendPeerSpeech>k__BackingField", true);
		teacher.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var offered = view.Execute("lesson", offer.GetProperty("handle").GetString()!, "");
		Assert.IsTrue(offered.Succeeded, offered.Message);
		Assert.AreSame(pupil.Object, offered.Recipient);
		var attempt = JsonSerializer.SerializeToElement(new { approach = "Offer a lesson in archive law" });
		var memory = new NpcExchangeMemory(512, [], null, "");
		Assert.IsNotNull(memory.AfterAction(attempt, offered, pupil.Object, 240));
		Assert.IsNull(memory.AfterAction(attempt, offered, visitor.Object, 240));
	}

	[TestMethod]
	[DataRow("accept")]
	[DataRow("decline")]
	public void StudyActsOnTheObservedOfferOnce_AndRefusesIfTheTeacherLeaves(string decision)
	{
		var (ai, pupil, room) = ReadyFixture();
		ConfiguredToolSet(ai).Add("study");
		var teacher = new Mock<ICharacter>();
		teacher.SetupGet(x => x.Location).Returns(room.Object);
		teacher.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		teacher.SetupGet(x => x.State).Returns(CharacterState.Awake);
		var knowledge = new Mock<IKnowledge>();
		knowledge.SetupGet(x => x.Name).Returns("Archive law");
		knowledge.SetupGet(x => x.Learnable).Returns(LearnableType.LearnableFromTeacher);
		var lesson = new Mock<KnowledgeLessonProposal>(teacher.Object, pupil.Object, knowledge.Object);
		var offer = new Accept(pupil.Object, lesson.Object);
		var pending = new List<Accept> { offer };
		pupil.Setup(x => x.EffectsOfType<Accept>(null)).Returns(pending);
		pupil.Setup(x => x.RemoveEffect(offer, false)).Callback(() => pending.Remove(offer));
		var observation = NpcEmbodiedTools.Observe(ai, pupil.Object, teacher.Object, new NpcAgentReferences());
		var handle = JsonSerializer.SerializeToElement(observation.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("type").GetString() == "study").GetProperty("handle").GetString()!;
		teacher.SetupGet(x => x.Location).Returns((IRoom)null!);
		Assert.IsFalse(observation.Execute("study", handle, decision).Succeeded);
		teacher.SetupGet(x => x.Location).Returns(room.Object);
		var outcome = observation.Execute("study", handle, decision);
		if (decision == "accept")
		{
			// The mocked native proposal did not actually teach anything.
			Assert.IsFalse(outcome.Succeeded);
			Assert.Contains("no lesson took place", outcome.Message);
		}
		else Assert.IsTrue(outcome.Succeeded);
		pending.Add(new Accept(pupil.Object, lesson.Object));
		Assert.IsFalse(observation.Execute("study", handle, decision).Succeeded);
		lesson.Verify(x => x.Accept(""), decision == "accept" ? Times.Once() : Times.Never());
		lesson.Verify(x => x.Reject(""), decision == "decline" ? Times.Once() : Times.Never());
	}

	[TestMethod]
	public void StudyCapabilityIsQuietUntilAnOfferExists()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).Add("study");
		var observation = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());

		Assert.IsFalse(observation.Available.Contains("study"));
		Assert.IsFalse(observation.Execute("study", "stale-offer", "accept").Succeeded);
	}

	[TestMethod]
	public void RoutineToolsMustBeGrantedByBothTheDefinitionAndTheLevel()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["inspect", "emote", "callback", "curriculum"]);
		ai.Thinking.SetRoutineTools(["inspect", "move", "curriculum"]);
		var view = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences(), routine: true);
		CollectionAssert.AreEquivalent(new[] { "inspect" }, view.Available.ToArray());
		Assert.IsFalse(view.Execute("emote", "", "waves").Succeeded);
		Assert.IsFalse(view.Execute("curriculum", "", "charters").Succeeded);
		ai.Thinking.SetRoutineTools(["emote"]);
		Assert.IsFalse(view.Execute("inspect", "old-target", "").Succeeded);
	}

	[TestMethod]
	public void EscalationIsStrictlyUpwardWithinTheSameTurn()
	{
		Assert.IsTrue(NpcAgentRuntime.MayEscalate("appraisal", "reasoning"));
		Assert.IsTrue(NpcAgentRuntime.MayEscalate("appraisal", "routine"));
		Assert.IsTrue(NpcAgentRuntime.MayEscalate("routine", "reasoning"));
		Assert.IsFalse(NpcAgentRuntime.MayEscalate("routine", "routine"));
		Assert.IsFalse(NpcAgentRuntime.MayEscalate("reasoning", "routine"));
		Assert.IsFalse(NpcAgentRuntime.MayEscalate("reasoning", "reasoning"));
	}

	[TestMethod]
	public void ActorInStasisCannotExecuteAnAlreadyOfferedAction()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).Add("emote");
		var view = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.IsTrue(view.Available.Contains("emote"));
		npc.SetupGet(x => x.State).Returns(CharacterState.Stasis);
		Assert.IsFalse(view.Execute("emote", "", "waves").Succeeded);
	}

	[TestMethod]
	public void CharacterAppearanceRequestsScenicPositionWithoutPlayerInterfaceTags()
	{
		var observer = Mock.Of<ICharacter>();
		var visitor = new Mock<ICharacter>(MockBehavior.Strict);
		const string pose = "A visitor is standing by the bucket.";
		visitor.Setup(x => x.HowSeen(observer, false, DescriptionType.Long, false, PerceiveIgnoreFlags.IgnoreInterfaceTags))
			.Returns(pose);
		Assert.AreEqual(pose, NpcEmbodiedTools.Appearance(observer, visitor.Object));
	}

	[TestMethod]
	public void AppraisalShowsOnlyABoundedSampleOfVisibleItems()
	{
		var (_, npc, room) = ReadyFixture();
		var items = Enumerable.Range(0, 8).Select(_ => Mock.Of<IGameItem>()).ToArray();
		room.Setup(x => x.LayerGameItems(RoomLayer.GroundLevel)).Returns(items);
		npc.Setup(x => x.CanSee(items[1], It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		CollectionAssert.AreEqual(new[] { items[0], items[2], items[3], items[4] }, NpcAgentRuntime.AppraisalItems(npc.Object).ToArray());
	}

	[TestMethod]
	public void HungerAndThirstUsePhysicalStatusAndOmitUntrackedNeeds()
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.NeedsModel).Returns(new NoNeedsModel());
		Assert.IsNull(NpcEmbodiedTools.PerceivedNeeds(actor.Object));
		var needs = new Mock<INeedsModel>();
		needs.SetupGet(x => x.NeedsSave).Returns(true);
		needs.SetupGet(x => x.Status).Returns(NeedsResult.Starving | NeedsResult.Thirsty | NeedsResult.Sober);
		actor.SetupGet(x => x.NeedsModel).Returns(needs.Object);
		var observed = JsonSerializer.SerializeToElement(NpcEmbodiedTools.PerceivedNeeds(actor.Object));
		Assert.AreEqual("Starving", observed.GetProperty("hunger").GetString());
		Assert.AreEqual("Thirsty", observed.GetProperty("thirst").GetString());
		needs.SetupGet(x => x.ModelName).Returns(ActiveNoThirstNeedsModel.ModelNameValue);
		Assert.AreEqual(JsonValueKind.Null, JsonSerializer.SerializeToElement(NpcEmbodiedTools.PerceivedNeeds(actor.Object)).GetProperty("thirst").ValueKind);
	}

	[TestMethod]
	public void ConsumptionPreview_ShowsOnlyTheGrantedVisibleRefusalWithoutPuttingPrivateDetailsInTheScene()
	{
		var (ai, actor, room) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["eat", "drink"]);
		ai.Thinking.SetRoutineTools(["eat"]);
		var remains = VisiblePortionItem(room, "old remains");
		var corpse = new Mock<ICorpse>();
		corpse.SetupGet(x => x.RemainingEdibleWeight).Returns(1);
		remains.Setup(x => x.GetItemType<ICorpse>()).Returns(corpse.Object);
		actor.Setup(x => x.Race.BiteWeight).Returns(0.1);
		actor.Setup(x => x.CanEat(corpse.Object, 1.0)).Returns((false, "Your body cannot digest this material."));
		var flask = VisiblePortionItem(room, "empty flask");
		flask.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(Mock.Of<ILiquidContainer>());
		room.SetupGet(x => x.GameItems).Returns([remains.Object, flask.Object]);
		var test = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences(), routine: true, preview: true);
		StringAssert.Contains(test.ConsumptionExclusions().Single(), "cannot digest");
		Assert.DoesNotContain("cannot digest", JsonSerializer.Serialize(test.View));
		Assert.DoesNotContain("eat", test.Offered);
		actor.Setup(x => x.CanSee(remains.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsEmpty(NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences(), routine: true, preview: true).ConsumptionExclusions());
	}

	[TestMethod]
	public void RoutineConsumptionUsesNativePortionsAndRechecksSourceAndPermissions()
	{
		var (ai, actor, room) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["eat", "drink"]);
		ai.Thinking.SetRoutineTools(["eat", "drink"]);
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticDouble("DefaultAnimalDrinkAmount")).Returns(1.0);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		var ration = VisiblePortionItem(room, "ration");
		var food = new Mock<IEdible>();
		food.SetupGet(x => x.BitesRemaining).Returns(0.5);
		ration.Setup(x => x.GetItemType<IEdible>()).Returns(food.Object);
		actor.Setup(x => x.CanEat(food.Object, null, null, 0.5)).Returns(true);
		actor.Setup(x => x.Eat(food.Object, null, null, 0.5, null)).Returns(true);
		var bowl = VisiblePortionItem(room, "bowl");
		var water = new Mock<ILiquidContainer>();
		water.SetupGet(x => x.IsOpen).Returns(true);
		water.SetupGet(x => x.LiquidMixture).Returns(new LiquidMixture(Mock.Of<ILiquid>(), 0.25, world.Object));
		bowl.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(water.Object);
		actor.Setup(x => x.CanDrink(water.Object, null, 0.25)).Returns(true);
		actor.Setup(x => x.Drink(water.Object, null, 0.25, null)).Returns(true);
		room.SetupGet(x => x.GameItems).Returns([ration.Object, bowl.Object]);
		var view = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences(), routine: true);
		var handles = JsonSerializer.SerializeToElement(view.View).GetProperty("targets").EnumerateArray()
			.Where(x => x.TryGetProperty("uses", out _)).ToDictionary(x => x.GetProperty("uses")[0].GetString()!, x => x.GetProperty("handle").GetString()!);
		var supplies = JsonSerializer.SerializeToElement(view.View).GetProperty("immediate_supplies");
		Assert.AreEqual("You can take a bite now.", supplies.GetProperty("food").GetString());
		Assert.AreEqual("You can take a drink now.", supplies.GetProperty("drink").GetString());
		Assert.IsFalse(view.Execute("eat", handles["drink"], "").Succeeded);
		Assert.IsTrue(view.Execute("eat", handles["eat"], "").Succeeded);
		var needs = new Mock<INeedsModel>();
		needs.SetupGet(x => x.NeedsSave).Returns(true);
		needs.SetupGet(x => x.Status).Returns(NeedsResult.Starving | NeedsResult.Thirsty);
		actor.SetupGet(x => x.NeedsModel).Returns(needs.Object);
		actor.Setup(x => x.Drink(water.Object, null, 0.25, null))
			.Callback(() => needs.SetupGet(x => x.Status).Returns(NeedsResult.Starving | NeedsResult.NotThirsty))
			.Returns(true);
		var afterDrink = view.Execute("drink", handles["drink"], "");
		Assert.IsTrue(afterDrink.Succeeded);
		Assert.AreEqual("Took a drink. Hunger: Starving. Thirst: Not Thirsty.", afterDrink.Message);
		water.SetupGet(x => x.IsOpen).Returns(false);
		actor.Setup(x => x.CanEat(food.Object, null, null, 0.5)).Returns(false);
		Assert.IsFalse(view.Execute("drink", handles["drink"], "").Succeeded);
		Assert.IsFalse(view.Execute("eat", handles["eat"], "").Succeeded);
		var later = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences(), routine: true);
		var unavailable = JsonSerializer.SerializeToElement(later.View).GetProperty("immediate_supplies");
		StringAssert.StartsWith(unavailable.GetProperty("food").GetString()!, "No bite");
		StringAssert.StartsWith(unavailable.GetProperty("drink").GetString()!, "No drink");
		actor.Verify(x => x.Eat(food.Object, null, null, 0.5, null), Times.Once);
		actor.Verify(x => x.Drink(water.Object, null, 0.25, null), Times.Once);
	}

	private static Mock<IGameItem> VisiblePortionItem(Mock<IRoom> room, string name)
	{
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Location).Returns(room.Object);
		item.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		item.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(name);
		return item;
	}

	[TestMethod]
	public void Inspection_SeparatesSceneProseFromPhysicalAccessAndRetainsOnlyTheFact()
	{
		var (ai, actor, room) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["inspect", "eat", "drink"]);
		ai.Thinking.SetRoutineTools(["inspect", "eat"]);
		room.Setup(x => x.HowSeen(actor.Object, It.IsAny<bool>(), DescriptionType.Full, false, PerceiveIgnoreFlags.None))
			.Returns("This pantry is usually full of fresh bread.");
		var view = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences(), routine: true);
		var handle = JsonSerializer.SerializeToElement(view.View).GetProperty("targets")[0].GetProperty("handle").GetString()!;
		var inspected = view.Execute("inspect", handle, "");
		Assert.IsTrue(inspected.Succeeded);
		StringAssert.Contains(inspected.Message, "fresh bread");
		Assert.AreEqual("You looked around and saw no ready food within reach.",
			NpcAgentRuntime.ReceiptAfterTool("inspect", inspected, ""));
		actor.Setup(x => x.CanSee(room.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsNull(view.Execute("inspect", handle, "").InspectionFact);
	}

	[TestMethod]
	public void TerritorialPosture_RechecksNativePermissionWhenUsingAPreviouslyOfferedRoom()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).Add("position");
		var lying = PositionLyingDown.Instance;
		npc.SetupGet(x => x.ValidPositions).Returns([PositionStanding.Instance, lying]);
		npc.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		var permitted = true;
		npc.Setup(x => x.CanMovePosition(lying, PositionModifier.None, null!, false, false)).Returns(() => permitted);
		npc.Setup(x => x.MovePosition(lying, PositionModifier.None, null, null, null, false, false))
			.Callback(() => npc.Object.PositionState = lying);
		var observation = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		var target = JsonSerializer.SerializeToElement(observation.View).GetProperty("targets")[0].GetProperty("handle").GetString()!;
		permitted = false;
		Assert.IsFalse(observation.Execute("position", target, "lie").Succeeded);
		permitted = true;
		Assert.IsTrue(observation.Execute("position", target, "lie").Succeeded);
		var repeated = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		var here = JsonSerializer.SerializeToElement(repeated.View).GetProperty("targets")[0].GetProperty("handle").GetString()!;
		Assert.IsFalse(repeated.Execute("position", here, "lie").Succeeded);
		npc.Verify(x => x.MovePosition(lying, PositionModifier.None, null, null, null, false, false), Times.Once);
	}

	[TestMethod]
	public void Watch_RechecksDoorOpacityBeforeOpeningARemoteObservation()
	{
		var (ai, npc, room) = ReadyFixture();
		var remote = new Mock<IRoom>();
		remote.SetupGet(x => x.Id).Returns(18);
		var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
		exit.SetupGet(x => x.Origin).Returns(room.Object);
		exit.SetupGet(x => x.Destination).Returns(remote.Object);
		exit.Setup(x => x.DescribeFor(npc.Object, true)).Returns("east");
		var door = new Mock<IDoor>();
		var open = true;
		door.SetupGet(x => x.IsOpen).Returns(() => open);
		exit.SetupGet(x => x.Exit.Door).Returns(door.Object);
		room.Setup(x => x.ExitsFor(npc.Object, false)).Returns([exit.Object]);
		room.Setup(x => x.GetExitTo(remote.Object, npc.Object, false)).Returns(exit.Object);
		npc.Setup(x => x.CanSee(room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
		npc.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		ConfiguredToolSet(ai).Add("watch");
		AllowedRoomSet(ai).Add(18);
		var view = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.Contains("watch", view.Available);
		var handle = JsonSerializer.SerializeToElement(view.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("type").GetString() == "exit").GetProperty("handle").GetString()!;
		open = false;
		Assert.IsFalse(view.Execute("watch", handle, "").Succeeded);
		npc.Verify(x => x.AddEffect(It.IsAny<WatchMaster>()), Times.Never);
	}

	[TestMethod]
	public void StoppingANativeWatchDetachesItsRemoteRoomEffect()
	{
		var actor = new Mock<ICharacter>();
		var origin = new Mock<IRoom>();
		var remote = new Mock<IRoom>();
		var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
		exit.SetupGet(x => x.Origin).Returns(origin.Object);
		exit.SetupGet(x => x.Destination).Returns(remote.Object);
		exit.SetupGet(x => x.OutboundDirectionDescription).Returns("east");
		origin.Setup(x => x.GetExitTo(remote.Object, actor.Object, false)).Returns(exit.Object);
		actor.SetupGet(x => x.Location).Returns(origin.Object);
		var master = new WatchMaster(actor.Object);
		master.AddSpiedRoom(remote.Object);
		var watch = master.WatchEffects.Single();
		actor.Setup(x => x.CanSee(origin.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
		exit.SetupGet(x => x.Exit.Door).Returns((IDoor)null!);
		Assert.IsTrue(watch.CanObserveThroughExit());
		exit.SetupGet(x => x.Exit.Door).Returns(Mock.Of<IDoor>());
		Assert.IsFalse(watch.CanObserveThroughExit());
		remote.Setup(x => x.RemoveEffect(watch, true)).Callback(watch.RemovalEffect);
		master.RemovalEffect();
		master.RemovalEffect();
		remote.Verify(x => x.RemoveEffect(watch, true), Times.Once);
		Assert.IsEmpty(master.WatchEffects);
		Assert.IsEmpty(master.SpiedRooms);
	}

	[TestMethod]
	public void PreviouslyObservedHandleCannotBeUsedAfterRoomAdmissionIsRevoked()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).Add("inspect");
		var observation = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		using var view = JsonDocument.Parse(JsonSerializer.Serialize(observation.View));
		var handle = view.RootElement.GetProperty("targets")[0].GetProperty("handle").GetString()!;

		AllowedRoomSet(ai).Clear();

		var refusal = observation.Execute("inspect", handle, "");
		Assert.IsFalse(refusal.Succeeded);
		Assert.AreEqual("That action is not currently available.", refusal.Message);
		const string prior = "Unconfirmed get. Inspect the current world before acting again.";
		Assert.AreEqual(prior, NpcAgentRuntime.ReceiptAfterTool("inspect", refusal, prior));
		Assert.AreEqual(refusal.Message, NpcAgentRuntime.ReceiptAfterTool("get", refusal, prior));
		var refreshed = NpcToolOutcome.Success("Private inventory description");
		Assert.AreEqual("inspect completed", NpcAgentRuntime.ReceiptAfterTool("inspect", refreshed, prior));
	}

	[TestMethod]
	public void LostCombatReceipt_RequiresObservationOfTheAffectedState()
	{
		const string target = "Unconfirmed switch_target. Inspect the current world before acting again.";
		const string stance = "Unconfirmed set_strategy. Inspect the current world before acting again.";
		Assert.IsTrue(NpcAgentRuntime.CanReconcileAction("combat_status", target));
		Assert.IsTrue(NpcAgentRuntime.CanReconcileAction("list_strategies", stance));
		Assert.IsFalse(NpcAgentRuntime.CanReconcileAction("list_strategies", target));
		Assert.IsFalse(NpcAgentRuntime.CanReconcileAction("switch_target", target));
		Assert.IsFalse(NpcAgentRuntime.CanReconcileAction("combat_status", "Unconfirmed give."));
		Assert.AreEqual(target, NpcAgentRuntime.ReceiptAfterTool("combat_status", NpcToolOutcome.Refused("Fight ended."), target));
		Assert.AreEqual("combat_status completed", NpcAgentRuntime.ReceiptAfterTool("combat_status",
			NpcToolOutcome.Success("Your opponent is still here."), target));
	}

	private sealed class EncounterClock : TimeProvider
	{
		internal DateTimeOffset Time = DateTimeOffset.UnixEpoch;
		public override DateTimeOffset GetUtcNow() => Time;
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void EngagementRequiresSameWarnedVisitorAfterGraceAndRechecksBoundaryAndNativeRules(bool roomBoundary)
	{
		var (ai, npc, room) = ReadyFixture(embodiedNpc: true);
		ai.Id = 29;
		var world = Mock.Of<IFuturemud>();
		npc.SetupGet(x => x.Gameworld).Returns(world);
		var runtime = NpcAgentRuntime.For(world);
		var clock = new EncounterClock();
		runtime.Clock = clock;
		ai.Thinking.Enabled = true;
		ai.Thinking.SetRoute("combat", "routine");
		SetField(ai, "<WarnToLeaveRoom>k__BackingField", roomBoundary);
		ConfiguredToolSet(ai).UnionWith(["warn", "engage"]);
		var prototypes = (HashSet<long>)typeof(AIControlledAI).GetField("_watchedItemPrototypeIds",
			BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(ai)!;
		if (!roomBoundary) prototypes.Add(57);
		var food = new Mock<IGameItem> { DefaultValue = DefaultValue.Mock };
		food.SetupGet(x => x.Prototype.Id).Returns(57);
		var held = new List<IGameItem>();
		if (!roomBoundary) held.Add(food.Object);
		Mock<ICharacter> Visitor(string name)
		{
			var visitor = new Mock<ICharacter> { DefaultValue = DefaultValue.Empty };
			visitor.As<ICharacterInstance>();
			visitor.SetupGet(x => x.Gameworld).Returns(world);
			visitor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
			visitor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			visitor.SetupGet(x => x.Location).Returns(room.Object);
			visitor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
			visitor.Setup(x => x.CanSee(npc.Object, PerceiveIgnoreFlags.None)).Returns(true);
			var body = new Mock<IBody>();
			body.SetupGet(x => x.ItemsInHands).Returns(() => held);
			visitor.SetupGet(x => x.Body).Returns(body.Object);
			visitor.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(name);
			return visitor;
		}
		var raven = Visitor("Raven");
		var bystander = Visitor("Bystander");
		room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([raven.Object, bystander.Object]);
		npc.Setup(x => x.CanEngage(raven.Object)).Returns(true);
		NpcEmbodiedTools Observe() => NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		Assert.DoesNotContain("engage", Observe().Available);
		runtime.Warned(npc.Object, raven.Object, ai);
		clock.Time = clock.Time.AddSeconds(9);
		Assert.DoesNotContain("engage", Observe().Available);
		clock.Time = clock.Time.AddSeconds(1);
		var view = Observe();
		Assert.Contains("engage", view.Available);
		var handles = JsonSerializer.SerializeToElement(view.View).GetProperty("targets").EnumerateArray()
			.Where(x => x.GetProperty("type").GetString() == "character")
			.ToDictionary(x => x.GetProperty("name").GetString()!, x => x.GetProperty("handle").GetString()!);
		Assert.IsFalse(view.Execute("engage", handles["Bystander"], "").Succeeded);
		held.Clear();
		Assert.AreEqual(roomBoundary, view.Available.Contains("engage"));
		if (!roomBoundary)
		{
			Assert.IsFalse(view.Execute("engage", handles["Raven"], "").Succeeded);
			held.Add(food.Object);
		}
		npc.Setup(x => x.CanEngage(raven.Object)).Returns(false);
		Assert.IsFalse(view.Execute("engage", handles["Raven"], "").Succeeded);
		npc.Setup(x => x.CanEngage(raven.Object)).Returns(true);
		NpcAgentRuntime.Invalidate(raven.Object); // A new visit by the same body requires a fresh warning.
		Assert.IsFalse(view.Execute("engage", handles["Raven"], "").Succeeded);
		npc.Verify(x => x.Engage(It.IsAny<IPerceiver>(), false, false), Times.Never);

		// Exercise native callback checkpoints with both registered physical bodies.
		RegisterCombatBodies(ai, npc, raven, room);
		runtime.Warned(npc.Object, raven.Object, ai);
		clock.Time = clock.Time.AddSeconds(10);
		var fresh = Observe();
		var target = JsonSerializer.SerializeToElement(fresh.View).GetProperty("targets").EnumerateArray()
			.Single(x => x.GetProperty("name").GetString() == "Raven").GetProperty("handle").GetString()!;
		npc.Setup(x => x.Engage(raven.Object, false, false)).Returns(() =>
		{
			NpcAgentRuntime.Invalidate(npc.Object, preserveOutgoingWarning: true);
			Assert.IsTrue(CommandExecutionScope.TryContinue(npc.Object));
			raven.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
			return CommandExecutionScope.TryContinue(npc.Object);
		});
		Assert.IsFalse(fresh.Execute("engage", target, "").Succeeded);
		npc.Verify(x => x.Engage(raven.Object, false, false), Times.Once);
	}

	private static void RegisterCombatBodies(AIControlledAI ai, Mock<ICharacter> npc, Mock<ICharacter> other, Mock<IRoom> room)
	{
		var world = npc.Object.Gameworld;
		var runtime = NpcAgentRuntime.For(world);
		SetField(ai, "<EmbodiedEnabled>k__BackingField", true);
		SetField(runtime, "_policy", new NpcAgentWorldPolicy { IsActive = true });
		npc.As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
		npc.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		var members = new All<ICharacter>();
		foreach (var (character, id) in new[] { (npc, 10L), (other, 20L) })
		{
			character.SetupGet(x => x.Id).Returns(id);
			character.SetupGet(x => x.Identity).Returns(Mock.Of<ICharacterIdentity>(x => x.Id == id &&
				x.Instances == new[] { (ICharacterInstance)character.Object }));
			Mock.Get(character.Object.Body).SetupGet(x => x.Actor).Returns(character.Object);
			members.Add(character.Object);
		}
		var game = Mock.Get(world);
		game.SetupGet(x => x.Actors).Returns(members);
		game.SetupGet(x => x.Characters).Returns(members);
		game.SetupGet(x => x.NPCs).Returns(new All<ICharacter>());
		game.SetupGet(x => x.CachedActors).Returns(new All<ICharacter>());
		game.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority>());
		room.SetupGet(x => x.Characters).Returns([npc.Object, other.Object]);
	}

	[TestMethod]
	public void FightReview_UsesNativeStanceAndRevalidatesTheFightAndTier()
	{
		var (ai, npc, _) = ReadyFixture();
		ai.Thinking.Enabled = true;
		ai.Thinking.SetRoute("combat", "routine");
		ConfiguredToolSet(ai).UnionWith(["combat_status", "list_strategies", "set_strategy"]);
		ai.Thinking.SetRoutineTools(["combat_status", "list_strategies"]);
		var fight = new Mock<ICombat>();
		fight.SetupGet(x => x.Combatants).Returns([npc.Object]);
		npc.SetupGet(x => x.Combat).Returns(fight.Object);
		npc.SetupGet(x => x.MeleeRange).Returns(true);
		npc.SetupGet(x => x.CombatSettings).Returns(Mock.Of<ICharacterCombatSettings>());
		npc.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		npc.SetupProperty(x => x.CombatStrategyMode, CombatStrategyMode.StandardMelee);
		NpcEmbodiedTools Observe(bool routine = false) => NpcEmbodiedTools.Observe(ai, npc.Object, null, new(), routine);
		var routine = Observe(true);
		Assert.DoesNotContain("set_strategy", routine.Available);
		StringAssert.Contains(routine.Execute("list_strategies", "", "").Message, "defend");
		StringAssert.Contains(routine.Execute("combat_status", "", "").Message, "in melee");
		var old = Observe();
		Assert.IsFalse(old.Execute("set_strategy", "", "999").Succeeded);
		Assert.IsTrue(old.Execute("set_strategy", "", "defend").Succeeded);
		Assert.AreEqual(CombatStrategyMode.FullDefense, npc.Object.CombatStrategyMode);
		Assert.IsFalse(old.Execute("set_strategy", "", "defend").Succeeded);
		Assert.IsTrue(Observe().Execute("set_strategy", "", "standard").Succeeded);
		npc.SetupGet(x => x.MeleeRange).Returns(false);
		Assert.DoesNotContain("set_strategy", Observe().Available);
		npc.SetupGet(x => x.MeleeRange).Returns(true);
		npc.Object.CombatStrategyMode = CombatStrategyMode.Flee;
		Assert.DoesNotContain("set_strategy", Observe().Available);
		npc.SetupGet(x => x.Combat).Returns((ICombat)null!);
		Assert.IsFalse(old.Execute("combat_status", "", "").Succeeded);
		Assert.DoesNotContain("list_strategies", Observe().Available);
	}

	[TestMethod]
	public void SwitchingTargets_RequiresAnObservedVisibleNonAllyStillOpposingThisBody()
	{
		var (ai, npc, room) = ReadyFixture(embodiedNpc: true);
		ai.Thinking.Enabled = true;
		ai.Thinking.SetRoute("combat", "routine");
		ConfiguredToolSet(ai).Add("switch_target");
		var fight = new Mock<ICombat>();
		var foe = new Mock<ICharacter>();
		var other = new Mock<ICharacter>();
		other.As<ICharacterInstance>();
		var world = Mock.Of<IFuturemud>();
		npc.SetupGet(x => x.Gameworld).Returns(world);
		other.SetupGet(x => x.Gameworld).Returns(world);
		other.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		RegisterCombatBodies(ai, npc, other, room);
		fight.SetupGet(x => x.Friendly).Returns(true);
		foreach (var actor in new[] { foe, other })
		{
			actor.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
				It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a sparring partner");
			actor.SetupGet(x => x.Combat).Returns(fight.Object);
			actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			actor.SetupGet(x => x.Location).Returns(room.Object);
			actor.SetupGet(x => x.CombatTarget).Returns(npc.Object);
			npc.Setup(x => x.CanEngage(actor.Object)).Returns(true);
		}
		npc.SetupGet(x => x.Combat).Returns(fight.Object);
		npc.SetupGet(x => x.CombatSettings).Returns(Mock.Of<ICharacterCombatSettings>());
		npc.SetupGet(x => x.CombatTarget).Returns(foe.Object);
		fight.SetupGet(x => x.Combatants).Returns([npc.Object, foe.Object, other.Object]);
		room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([foe.Object, other.Object]);
		NpcEmbodiedTools Observe() => NpcEmbodiedTools.Observe(ai, npc.Object, null, new());
		var original = Observe();
		var handle = original.CharacterHandle(other.Object)!;
		Assert.Contains("switch_target", original.Available);
		Assert.IsFalse(original.Execute("switch_target", original.CharacterHandle(foe.Object)!, "").Succeeded);
		Assert.IsFalse(Observe().Execute("switch_target", handle, "").Succeeded);
		other.SetupGet(x => x.CombatTarget).Returns(foe.Object);
		Assert.IsFalse(original.Execute("switch_target", handle, "").Succeeded);
		var bystanderView = Observe();
		other.SetupGet(x => x.CombatTarget).Returns(npc.Object);
		Assert.IsFalse(bystanderView.Execute("switch_target", bystanderView.CharacterHandle(other.Object)!, "").Succeeded);
		npc.Setup(x => x.IsAlly(other.Object)).Returns(true);
		Assert.IsFalse(original.Execute("switch_target", handle, "").Succeeded);
		npc.Setup(x => x.IsAlly(other.Object)).Returns(false);
		npc.Setup(x => x.CanSee(other.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsFalse(original.Execute("switch_target", handle, "").Succeeded);
		npc.Verify(x => x.Engage(other.Object, false, false), Times.Never);

		npc.Setup(x => x.CanSee(other.Object, PerceiveIgnoreFlags.None)).Returns(true);
		var revokeDuringEngagement = true;
		npc.Setup(x => x.Engage(other.Object, false, false)).Returns(() =>
		{
			if (revokeDuringEngagement) SetField(ai, "<EmbodiedEnabled>k__BackingField", false);
			if (!CommandExecutionScope.TryContinue(npc.Object)) return false;
			CommandExecutionScope.MarkCommitted(npc.Object);
			npc.SetupGet(x => x.CombatTarget).Returns(other.Object);
			return CommandExecutionScope.TryContinue(npc.Object);
		});
		Assert.IsFalse(original.Execute("switch_target", handle, "").Succeeded);
		Assert.AreSame(foe.Object, npc.Object.CombatTarget);
		SetField(ai, "<EmbodiedEnabled>k__BackingField", true);
		revokeDuringEngagement = false;
		var refreshed = Observe();
		var freshHandle = refreshed.CharacterHandle(other.Object)!;
		Assert.IsTrue(refreshed.Execute("switch_target", freshHandle, "").Succeeded);
		Assert.AreSame(other.Object, npc.Object.CombatTarget);
		Assert.IsFalse(refreshed.Execute("switch_target", freshHandle, "").Succeeded);
		npc.Verify(x => x.Engage(other.Object, false, false), Times.Exactly(2));
	}

	[TestMethod]
	public void CombatOnlyOffersTruceAndRejectsChangedFightOrOpponent()
	{
		var (ai, npc, _) = ReadyFixture();
		ConfiguredToolSet(ai).UnionWith(["truce", "emote"]);
		ai.Thinking.Enabled = true;
		ai.Thinking.SetRoute("combat", "routine");
		var foe = Mock.Of<ICharacter>();
		Mock.Get(foe).Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("the visitor");
		var fight = new Mock<ICombat>();
		npc.SetupGet(x => x.CombatTarget).Returns(foe);
		npc.SetupGet(x => x.Combat).Returns(fight.Object);
		npc.Setup(x => x.CanTruce()).Returns(true);
		var view = NpcEmbodiedTools.Observe(ai, npc.Object, null, new NpcAgentReferences());
		CollectionAssert.AreEquivalent(new[] { "truce" }, view.Available.ToArray());
		npc.SetupGet(x => x.CombatTarget).Returns(Mock.Of<ICharacter>());
		Assert.IsFalse(view.Execute("truce", "", "").Succeeded);
		npc.SetupGet(x => x.CombatTarget).Returns(foe);
		npc.SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
		Assert.IsFalse(view.Execute("truce", "", "").Succeeded);
		npc.SetupGet(x => x.Combat).Returns(fight.Object);
		fight.Setup(x => x.TruceRequested(npc.Object)).Callback(() => npc.SetupGet(x => x.Combat).Returns((ICombat)null!));
		Assert.IsTrue(view.Execute("truce", "", "").Succeeded);
		Assert.IsFalse(view.Execute("truce", "", "").Succeeded);
		fight.Verify(x => x.TruceRequested(npc.Object), Times.Once);
	}

	private sealed class OpposedDuel(IFuturemud world, ICharacter guard, ICharacter opponent) : SimpleMeleeCombat(world)
	{
		public void AdmitParticipants() => _combatants.AddRange([guard, opponent]);
		public override bool CanFreelyLeaveCombat(IPerceiver who) => false;
	}

	[TestMethod]
	public void StandDown_RequiresTheOpponentsWitnessedReturnAndRevalidatesAnOutstandingOffer()
	{
		var (ai, guardian, room) = ReadyFixture(embodiedNpc: true);
		ai.Id = 29;
		var visitor = new Mock<ICharacter>();
		var world = Mock.Of<IFuturemud>();
		guardian.SetupGet(x => x.Gameworld).Returns(world);
		guardian.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		guardian.As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
		var held = new List<IGameItem>();
		var body = new Mock<IBody>();
		body.SetupGet(x => x.ItemsInHands).Returns(() => held);
		visitor.SetupGet(x => x.Body).Returns(body.Object);
		visitor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		visitor.SetupGet(x => x.Location).Returns(room.Object);
		visitor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		visitor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		visitor.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a visitor");
		var rabbit = new Mock<IGameItem> { DefaultValue = DefaultValue.Mock };
		rabbit.SetupGet(x => x.Prototype.Id).Returns(57);
		rabbit.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		rabbit.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("the rabbit");
		held.Add(rabbit.Object);
		var duel = new OpposedDuel(world, guardian.Object, visitor.Object);
		duel.AdmitParticipants();
		guardian.SetupGet(x => x.Combat).Returns(duel);
		guardian.SetupGet(x => x.CombatTarget).Returns(visitor.Object);
		guardian.Setup(x => x.CanTruce()).Returns(true);
		visitor.SetupGet(x => x.Combat).Returns(duel);
		var offers = new List<ICombatTruceEffect> { Mock.Of<ICombatTruceEffect>() };
		visitor.Setup(x => x.EffectsOfType<ICombatTruceEffect>(null)).Returns(() => offers);
		var runtime = NpcAgentRuntime.For(world);
		SetField(runtime, "_policy", new NpcAgentWorldPolicy { IsActive = true });
		SetField(ai, "<EmbodiedEnabled>k__BackingField", true);
		ai.Thinking.Enabled = true;
		ai.Thinking.SetRoute("combat", "routine");
		ai.Thinking.SetRoute("item", "appraisal");
		ConfiguredToolSet(ai).Add("stand_down");
		((HashSet<long>)typeof(AIControlledAI).GetField("_watchedItemPrototypeIds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(ai)!).Add(57);
		runtime.MetInCombat(ai, guardian.Object, visitor.Object, null);
		var secondAttacker = new Mock<ICharacter>();
		secondAttacker.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		secondAttacker.SetupGet(x => x.Location).Returns(room.Object);
		secondAttacker.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		secondAttacker.SetupGet(x => x.Combat).Returns(duel);
		runtime.MetInCombat(ai, guardian.Object, secondAttacker.Object, null);
		secondAttacker.SetupGet(x => x.Combat).Returns((ICombat)null!);
		NpcEmbodiedTools Observe() => NpcEmbodiedTools.Observe(ai, guardian.Object, null, new NpcAgentReferences());
		Assert.DoesNotContain("stand_down", Observe().Available); // STOP while retaining the rabbit.
		held.Clear();
		rabbit.SetupGet(x => x.Location).Returns(room.Object);
		NpcAgentRuntime.ObservedItem(ai, guardian.Object, visitor.Object, rabbit.Object, false);
		var afterReturn = Observe();
		Assert.Contains("stand_down", afterReturn.Available);
		offers.Clear();
		Assert.IsFalse(afterReturn.Execute("stand_down", "", "").Succeeded);
		offers.Add(Mock.Of<ICombatTruceEffect>());
		held.Add(rabbit.Object);
		Assert.IsFalse(afterReturn.Execute("stand_down", "", "").Succeeded);
	}

	private static IFutureProg Callback(string source,
		ProgVariableTypes returnType = default,
		IReadOnlyList<ProgVariableTypes>? parameterTypes = null,
		IReadOnlyList<string>? parameterNames = null)
	{
		var prog = new Mock<IFutureProg>();
		prog.SetupGet(x => x.ReturnType).Returns(returnType == default ? ProgVariableTypes.Boolean : returnType);
		prog.SetupGet(x => x.Parameters).Returns(parameterTypes ?? new[] { ProgVariableTypes.Character, ProgVariableTypes.Item });
		prog.SetupGet(x => x.NamedParameters).Returns((parameterTypes ?? new[] { ProgVariableTypes.Character, ProgVariableTypes.Item })
			.Select((type, index) => Tuple.Create(type, (parameterNames ?? new[] { "actor", "target" })[index])).ToList());
		prog.SetupGet(x => x.CompileError).Returns("");
		prog.SetupGet(x => x.FunctionText).Returns(source);
		return prog.Object;
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HideExpiryReleasesOwnMovementVetoBeforeRecheckingOtherBlockers(bool otherVeto)
	{
		var (_, actor, _) = ReadyFixture();
		var finished = false;
		actor.Object.OnWantsToMove += (_, request) => request.Rejected = otherVeto;
		var action = new StealthModule.SeekingHidingPlace(actor.Object, _ =>
		{
			var request = new PerceivableRejectionResponse();
			actor.Raise(x => x.OnWantsToMove += null, actor.Object, request);
			finished = !request.Rejected;
		});
		action.ExpireEffect();
		Assert.AreEqual(!otherVeto, finished);
	}

	[TestMethod]
	public void HideActivity_RegistersNativeActionAndWithholdsCompletionWhenAuthorityIsLost()
	{
		var (_, actor, _) = ReadyFixture();
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var finished = false;
		var action = StealthModule.BeginSelfHide(actor.Object, () => false, () => finished = true);
		actor.Verify(x => x.AddEffect(action, TimeSpan.FromSeconds(15)), Times.Once);
		action.ExpireEffect();
		Assert.IsFalse(finished);
	}

	[TestMethod]
	public void StealthToolsObserveNativeStateAndCannotToggleTwiceOrFromAnOldScene()
	{
		var (ai, actor, room) = ReadyFixture();
		Assert.IsNull(NpcEmbodiedTools.StealthView(ai, actor.Object));
		ConfiguredToolSet(ai).UnionWith(["sneak", "unhide", "stop_sneaking"]);
		var sneaking = false;
		actor.Setup(x => x.AffectedBy<ISneakEffect>()).Returns(() => sneaking);
		actor.Setup(x => x.EffectsOfType<ISneakEffect>(null)).Returns(() => sneaking ? [Mock.Of<ISneakEffect>()] : []);
		actor.Setup(x => x.ExecuteCommand("sneak")).Returns(() => { sneaking = !sneaking; return true; });
		actor.Setup(x => x.AffectedBy<IHideEffect>()).Returns(true);
		actor.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(room.Object, RoomLayer.GroundLevel));
		var scene = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences());
		Assert.IsTrue(scene.Execute("sneak", "", "").Succeeded);
		Assert.IsFalse(scene.Execute("sneak", "", "").Succeeded);
		var state = JsonSerializer.SerializeToElement(NpcEmbodiedTools.StealthView(ai, actor.Object));
		Assert.AreEqual("hidden", state.GetProperty("hiding").GetString());
		Assert.IsTrue(state.GetProperty("sneaking").GetBoolean());
		Assert.AreEqual("ordinary", state.GetProperty("sneak_mode").GetString());
		Assert.IsTrue(scene.Available.Contains("stop_sneaking"));
		Assert.IsTrue(scene.Available.Contains("unhide"));
		actor.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(room.Object, RoomLayer.GroundLevel, 30));
		Assert.IsFalse(scene.Execute("stop_sneaking", "", "").Succeeded);
		var fresh = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences());
		Assert.IsTrue(fresh.Execute("stop_sneaking", "", "").Succeeded);
		Assert.IsFalse(fresh.Execute("stop_sneaking", "", "").Succeeded);
		state = JsonSerializer.SerializeToElement(NpcEmbodiedTools.StealthView(ai, actor.Object));
		Assert.IsFalse(state.GetProperty("sneaking").GetBoolean());
		Assert.AreEqual(JsonValueKind.Null, state.GetProperty("sneak_mode").ValueKind);
		actor.Verify(x => x.ExecuteCommand("sneak"), Times.Exactly(2));
	}

	[TestMethod]
	public void TrackSearchDependsOnNativeSensesAndWorldSettingWithoutRollingAtDiscovery()
	{
		var (ai, actor, _) = ReadyFixture();
		var world = new Mock<IFuturemud>();
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		ConfiguredToolSet(ai).Add("search_tracks");
		var view = NpcEmbodiedTools.Observe(ai, actor.Object, null, new NpcAgentReferences());
		Assert.IsFalse(view.Available.Contains("search_tracks"));
		world.Setup(x => x.GetStaticBool("TrackingEnabled")).Returns(true);
		Assert.IsFalse(view.Available.Contains("search_tracks"));
		actor.SetupGet(x => x.TrackingAbilityVisual).Returns(1.0);
		actor.Setup(x => x.GetPerception(It.IsAny<PerceptionTypes>())).Returns(PerceptionTypes.All);
		Assert.IsFalse(view.Available.Contains("search_tracks"), "This creature cannot see with its eyes covered.");
		actor.SetupGet(x => x.VisionPercentage).Returns(1.0);
		actor.Setup(x => x.IlluminationSightDifficulty()).Returns(Difficulty.Impossible);
		Assert.IsFalse(view.Available.Contains("search_tracks"));
		actor.SetupGet(x => x.TrackingAbilityOlfactory).Returns(1.0);
		Assert.IsTrue(view.Available.Contains("search_tracks"));
		var senses = JsonSerializer.SerializeToElement(NpcEmbodiedTools.StealthView(ai, actor.Object)).GetProperty("tracking");
		Assert.IsFalse(senses.GetProperty("visual").GetBoolean());
		Assert.IsTrue(senses.GetProperty("scent").GetBoolean());
		world.Verify(x => x.GetCheck(It.IsAny<CheckType>()), Times.Never);
		ConfiguredToolSet(ai).Clear();
		Assert.IsFalse(view.Execute("search_tracks", "", "").Succeeded);
	}

	[TestMethod]
	public void TrackSearchOnlyReturnsALocalSignThatAnAvailableSenseDetected()
	{
		var (_, actor, room) = ReadyFixture();
		var world = new Mock<IFuturemud>();
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		var vision = new Mock<ICheck>();
		var smell = new Mock<ICheck>();
		world.Setup(x => x.GetCheck(CheckType.SearchForTracksCheck)).Returns(vision.Object);
		world.Setup(x => x.GetCheck(CheckType.SearchForTracksByScentScheck)).Returns(smell.Object);
		var roll = Outcome.Fail;
		vision.Setup(x => x.CheckAgainstAllDifficulties(actor.Object, Difficulty.Normal,
			null, null, 0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
			.Returns(() => Enum.GetValues<Difficulty>().ToDictionary(d => d, _ => CheckOutcome.SimpleOutcome(CheckType.SearchForTracksCheck, roll)));
		var local = Mock.Of<ITrack>(x => x.RoomLayer == RoomLayer.GroundLevel);
		var above = Mock.Of<ITrack>(x => x.RoomLayer == RoomLayer.InAir);
		room.SetupGet(x => x.Tracks).Returns([above, local]);
		Assert.IsNull(LookingForTracks.FindSign(actor.Object, [], [], true, false));
		roll = Outcome.Pass;
		var found = LookingForTracks.FindSign(actor.Object, [], [], true, false);
		Assert.AreSame(local, found.Track);
		Assert.AreEqual(Outcome.NotTested, found.Smell);
		StringAssert.StartsWith(NpcEmbodiedTools.DescribeEvidence(found), "Saw tracks");
		Assert.IsNull(LookingForTracks.FindSign(actor.Object, [local], [], true, false));
		Assert.IsFalse(smell.Invocations.Any());
	}

	[TestMethod]
	public void OlfactorySearchOnARouteRequiresAPassingScentCheckAndNearbySigns()
	{
		var (_, actor, room) = ReadyFixture();
		room.SetupGet(x => x.RouteDefinition).Returns(Mock.Of<IRouteRoomDefinition>());
		actor.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(room.Object, RoomLayer.GroundLevel, 10));
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticDouble("RouteCellProximateDistanceMetres")).Returns(5);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		var smell = new Mock<ICheck>();
		world.Setup(x => x.GetCheck(CheckType.SearchForTracksByScentScheck)).Returns(smell.Object);
		var roll = Outcome.Fail;
		smell.Setup(x => x.CheckAgainstAllDifficulties(actor.Object, Difficulty.Normal,
			null, null, 0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
			.Returns(() => Enum.GetValues<Difficulty>().ToDictionary(d => d, _ => CheckOutcome.SimpleOutcome(CheckType.SearchForTracksByScentScheck, roll)));
		ITrack At(double coordinate) => Mock.Of<ITrack>(x => x.RoomLayer == RoomLayer.GroundLevel && x.RoutePositionMetres == coordinate);
		var near = At(14);
		room.SetupGet(x => x.Tracks).Returns([near, At(30)]);
		Assert.IsNull(LookingForTracks.FindSign(actor.Object, [], [], false, true));
		roll = Outcome.MinorPass;
		var sign = LookingForTracks.FindSign(actor.Object, [], [], false, true);
		Assert.AreSame(near, sign.Track);
		Assert.AreEqual(Outcome.NotTested, sign.Vision);
		StringAssert.StartsWith(NpcEmbodiedTools.DescribeEvidence(sign), "Smelled tracks");
		Assert.IsNull(LookingForTracks.FindSign(actor.Object, [near], [], false, true));
	}

	[TestMethod]
	[DataRow("give", false)]
	[DataRow("give", true)]
	[DataRow("put", false)]
	[DataRow("put", true)]
	[DataRow("drop", false)]
	[DataRow("drop", true)]
	public void WholeItemTransfersRequireOfferedPairAndCurrentPermission(string tool, bool revoke)
	{
		var (ai, npc, room) = ReadyFixture(embodiedNpc: true);
		ConfiguredToolSet(ai).Add(tool);
		SetField(ai, "<EmbodiedEnabled>k__BackingField", true);
		npc.As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
		npc.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		npc.SetupGet(x => x.Id).Returns(10);
		npc.SetupGet(x => x.Identity).Returns(Mock.Of<ICharacterIdentity>(x => x.Id == 10 &&
			x.Instances == new[] { (ICharacterInstance)npc.Object }));
		var world = new Mock<IFuturemud>();
		npc.SetupGet(x => x.Gameworld).Returns(world.Object);
		var members = new All<ICharacter>();
		members.Add(npc.Object);
		world.SetupGet(x => x.Actors).Returns(members);
		world.SetupGet(x => x.Characters).Returns(members);
		world.SetupGet(x => x.NPCs).Returns(new All<ICharacter>());
		world.SetupGet(x => x.CachedActors).Returns(new All<ICharacter>());
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority>());
		SetField(NpcAgentRuntime.For(world.Object), "_policy", new NpcAgentWorldPolicy { IsActive = true });
		var visitor = new Mock<ICharacter>();
		visitor.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		visitor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		visitor.SetupGet(x => x.Location).Returns(room.Object);
		visitor.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a visitor");
		npc.Setup(x => x.ColocatedWith(visitor.Object)).Returns(true);
		room.SetupGet(x => x.Characters).Returns([npc.Object, visitor.Object]);
		room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([npc.Object, visitor.Object]);
		var body = Mock.Get(npc.Object.Body);
		body.SetupGet(x => x.Actor).Returns(npc.Object);
		var held = true;
		var transferred = 0;
		Mock<IGameItem> Item(string label)
		{
			var it = new Mock<IGameItem>();
			it.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns<IGameItem>(other => ReferenceEquals(it.Object, other));
			it.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(label);
			return it;
		}
		var lamp = Item("a lantern");
		lamp.SetupGet(x => x.InInventoryOf).Returns(() => held ? body.Object : null!);
		lamp.SetupGet(x => x.Location).Returns(() => held ? null! : room.Object);
		var chest = Item("a chest");
		chest.SetupGet(x => x.Location).Returns(room.Object);
		chest.Setup(x => x.GetItemType<IContainer>()).Returns(Mock.Of<IContainer>());
		npc.Setup(x => x.CanManipulateItem(chest.Object)).Returns((true, ""));
		room.SetupGet(x => x.GameItems).Returns([chest.Object]);
		body.SetupGet(x => x.ItemsInHands).Returns(() => held ? [lamp.Object] : []);
		body.SetupGet(x => x.ExternalItems).Returns(() => held ? [lamp.Object] : []);
		var revokeNow = false;
		bool Allowed()
		{
			if (revokeNow) ConfiguredToolSet(ai).Remove(tool);
			return true;
		}
		body.Setup(x => x.CanDrop(lamp.Object, 0)).Returns(Allowed);
		body.Setup(x => x.CanGive(lamp.Object, visitor.Object.Body, 0)).Returns(Allowed);
		body.Setup(x => x.CanPut(lamp.Object, chest.Object, null, 0, false)).Returns(Allowed);
		IGameItem Transfer() { held = false; transferred++; return lamp.Object; }
		body.Setup(x => x.GiveWithoutMerge(lamp.Object, visitor.Object.Body, null)).Returns(Transfer);
		body.Setup(x => x.Put(lamp.Object, chest.Object, null, 0, null, false, false, null!)).Returns(Transfer);
		body.Setup(x => x.Drop(lamp.Object, 0, true, null, false)).Callback(() => Transfer());
		ICharacter? speaker = null;
		if (tool == "give")
		{
			var full = new Mock<ICharacter>();
			speaker = full.Object;
			full.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
			full.SetupGet(x => x.State).Returns(CharacterState.Awake);
			full.SetupGet(x => x.Location).Returns(room.Object);
			full.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a laden visitor");
			npc.Setup(x => x.ColocatedWith(full.Object)).Returns(true);
			room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([npc.Object, visitor.Object, full.Object]);
			body.Setup(x => x.CanGive(lamp.Object, full.Object.Body, 0)).Returns(false);
			body.Setup(x => x.WhyCannotGive(lamp.Object, full.Object.Body, 0)).Returns("They have no free hands.");
		}
		var scene = NpcEmbodiedTools.Observe(ai, npc.Object, speaker, new NpcAgentReferences());
		var data = JsonSerializer.SerializeToElement(scene.View);
		Assert.AreEqual(JsonValueKind.Array, data.GetProperty("inventory_transfers").ValueKind,
			$"Expected a {tool} choice in {data}. Instance {npc.Object.InstanceId}, active {ai.IsActive}, held {npc.Object.Body.ItemsInHands.Count()}, seen {npc.Object.CanSee(lamp.Object)}.");
		var pair = data.GetProperty("inventory_transfers").EnumerateArray().Single();
		var source = pair.GetProperty("target").GetString()!;
		var dest = pair.GetProperty("destination").GetString() ?? "";
		var refusal = scene.Execute(tool, source, "unoffered");
		Assert.IsFalse(refusal.Succeeded);
		Assert.AreEqual(0, transferred);
		if (tool == "give")
		{
			Assert.Contains("Do not substitute a bystander", refusal.Message);
			var blocked = data.GetProperty("targets").EnumerateArray()
				.Single(t => t.GetProperty("name").GetString() == "a laden visitor").GetProperty("handle").GetString()!;
			var block = data.GetProperty("cannot_give_to_speaker").EnumerateArray().Single();
			Assert.AreEqual(source, block.GetProperty("held_by_you").GetString());
			Assert.AreEqual(blocked, block.GetProperty("recipient").GetString());
			Assert.Contains("no free hands", block.GetProperty("reason").GetString()!);
			var attempt = scene.Execute(tool, source, blocked);
			Assert.IsFalse(attempt.Succeeded);
			Assert.IsNull(attempt.Recipient);
			Assert.Contains("no free hands", attempt.Message);
			Assert.AreEqual(0, transferred);
		}
		revokeNow = revoke;
		var outcome = scene.Execute(tool, source, dest);
		Assert.AreEqual(!revoke, outcome.Succeeded, outcome.Message);
		Assert.AreSame(!revoke && tool == "give" ? visitor.Object : null, outcome.Recipient);
		Assert.AreEqual(revoke ? 0 : 1, transferred);
		Assert.IsFalse(scene.Execute(tool, source, dest).Succeeded, "A stale view must not repeat a transfer.");
	}

	[TestMethod]
	public void WatchedItemReceivedIsOnlyAReturnWithPriorEvidenceOfGivingThatInstance()
	{
		Assert.AreEqual("Given", NpcAgentRuntime.HandoffNote(false, "a lantern", null).Title);
		Assert.AreEqual("Received", NpcAgentRuntime.HandoffNote(true, "another lantern", null).Title);
		Assert.AreEqual("Returned", NpcAgentRuntime.HandoffNote(true, "a lantern", "Given").Title);
		Assert.AreEqual("Given", NpcAgentRuntime.HandoffNote(false, "a lantern", "Returned").Title);
	}

	[TestMethod]
	public void EmbodiedHuntMayContinueOnlyInItsCurrentPreyCombat()
	{
		var (ai, npc, _) = ReadyFixture(embodiedNpc: true);
		ConfiguredToolSet(ai).Add("hunt");
		SetField(ai, "<EmbodiedEnabled>k__BackingField", true);
		npc.As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
		npc.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		npc.SetupGet(x => x.Id).Returns(10);
		var world = new Mock<IFuturemud>();
		npc.SetupGet(x => x.Gameworld).Returns(world.Object);
		var members = new All<ICharacter>(); members.Add(npc.Object);
		world.SetupGet(x => x.Actors).Returns(members);
		world.SetupGet(x => x.Characters).Returns(members);
		world.SetupGet(x => x.NPCs).Returns(new All<ICharacter>());
		world.SetupGet(x => x.CachedActors).Returns(new All<ICharacter>());
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority>());
		SetField(NpcAgentRuntime.For(world.Object), "_policy", new NpcAgentWorldPolicy { IsActive = true });
		var prey = new Mock<ICharacter>();
		prey.SetupGet(x => x.State).Returns(CharacterState.Awake);
		prey.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>(x => x.Id == 999));
		var combat = new Mock<ICombat>();
		combat.SetupGet(x => x.Combatants).Returns([npc.Object, prey.Object]);
		npc.SetupGet(x => x.Combat).Returns(combat.Object);
		prey.SetupGet(x => x.Combat).Returns(combat.Object);

		Assert.IsFalse(NpcAgentRuntime.MayUseEmbodiedTool(npc.Object, ai, "hunt", false),
			"Ordinary embodied tool permission remains unavailable during combat.");
		Assert.IsTrue(NpcAgentRuntime.MayContinueEmbodiedHunt(npc.Object, ai, prey.Object),
			"The narrow ongoing-hunt grant survives its own combat even if the prey is no longer visible in territory.");
		prey.SetupGet(x => x.Combat).Returns((ICombat)null!);
		Assert.IsFalse(NpcAgentRuntime.MayContinueEmbodiedHunt(npc.Object, ai, prey.Object),
			"An unrelated fight does not inherit the hunt exception.");
	}

	private static (AIControlledAI AI, Mock<ICharacter> Npc, Mock<IRoom> Room) ReadyFixture(bool embodiedNpc = false)
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		SetField(ai, "_isActive", true);
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(17);
		room.SetupGet(x => x.Characters).Returns(Array.Empty<ICharacter>());
		room.SetupGet(x => x.GameItems).Returns(Array.Empty<IGameItem>());
		room.Setup(x => x.LayerCharacters(It.IsAny<RoomLayer>())).Returns(Array.Empty<ICharacter>());
		room.Setup(x => x.ExitsFor(It.IsAny<IPerceiver>(), It.IsAny<bool>())).Returns(Array.Empty<MudSharp.Construction.Boundary.IRoomExit>());
		room.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(), It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("test room");
		AllowedRoomSet(ai).Add(room.Object.Id);

		var body = new Mock<IBody>();
		body.SetupGet(x => x.ItemsInHands).Returns(Array.Empty<IGameItem>());
		body.SetupGet(x => x.ExternalItems).Returns(Array.Empty<IGameItem>());
		body.SetupGet(x => x.WornItems).Returns(Array.Empty<IGameItem>());
		var npc = new Mock<ICharacter>();
		if (embodiedNpc)
		{
			npc.As<INPC>();
			npc.As<ICharacterInstance>();
		}
		npc.SetupGet(x => x.InstanceId).Returns(1);
		npc.SetupGet(x => x.State).Returns(CharacterState.Awake);
		npc.SetupGet(x => x.Location).Returns(room.Object);
		npc.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		npc.SetupGet(x => x.Body).Returns(body.Object);
		npc.Setup(x => x.CanSee(It.IsAny<IPerceivable>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		return (ai, npc, room);
	}

	private static HashSet<string> ConfiguredToolSet(AIControlledAI ai) =>
		(HashSet<string>)typeof(AIControlledAI).GetField("_embodiedTools", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(ai)!;

	private static HashSet<long> AllowedRoomSet(AIControlledAI ai) =>
		(HashSet<long>)typeof(AIControlledAI).GetField("_allowedRoomIds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(ai)!;

	private static void SetField(object target, string name, object value) =>
		target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(target, value);
}
