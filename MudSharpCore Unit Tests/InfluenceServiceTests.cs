#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.RPG.Influences;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Crafts;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceServiceTests
{
	private sealed class Clock : TimeProvider
	{
		public DateTimeOffset Now = new(2026, 12, 18, 12, 0, 0, TimeSpan.Zero);
		public override DateTimeOffset GetUtcNow() => Now;
	}

	private sealed class Fixture : IDisposable
	{
		private readonly Clock _clock = new();
		private readonly IDisposable _time;
		private readonly All<ICharacter> _actors = new();
		private readonly All<IRoom> _sites = new();
		private readonly Mock<IHeartbeatManager> _pulse = new();
		private readonly DbContextOptions<FuturemudDatabaseContext> _options =
			new DbContextOptionsBuilder<FuturemudDatabaseContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

		public readonly Mock<IFuturemud> World = new();
		public readonly IRoom Room;
		public readonly ICharacter Subject;
		public InfluenceService Runtime { get; private set; } = null!;
		public InfluenceService.Scale Scale => Runtime.Find("test")!;
		public FuturemudDatabaseContext Open() => new(_options);

		public Fixture()
		{
			_time = RuntimeClock.Push(_clock);
			World.SetupGet(x => x.HeartbeatManager).Returns(_pulse.Object);
			World.SetupGet(x => x.Actors).Returns(_actors);
			World.SetupGet(x => x.Rooms).Returns(_sites);
			World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
			Room = AddSite(1);
			Subject = AddActor(101);
			Restart();
		}

		public void Restart()
		{
			Runtime?.Dispose();
			Runtime = new InfluenceService(World.Object, new InfluenceStore(Open));
			World.SetupGet(x => x.Influences).Returns(() => Runtime.Configured ? Runtime : null);
			Runtime.Initialise();
		}

		public void Dispose()
		{
			Runtime.Dispose();
			_time.Dispose();
		}

		public IRoom AddSite(long id)
		{
			var site = new Mock<IRoom>();
			site.SetupGet(x => x.Id).Returns(id);
			site.SetupGet(x => x.Gameworld).Returns(World.Object);
			site.SetupGet(x => x.Characters).Returns(() => _actors.Where(x => x.Location == site.Object));
			_sites.Add(site.Object);
			return site.Object;
		}

		public ICharacter AddActor(long id, bool player = true)
		{
			var actor = new Mock<ICharacter>();
			actor.SetupGet(x => x.Id).Returns(id);
			actor.SetupGet(x => x.Gameworld).Returns(World.Object);
			actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			actor.SetupGet(x => x.IsEmbodied).Returns(true);
			actor.SetupGet(x => x.IsPrimaryInstance).Returns(true);
			actor.SetupGet(x => x.IsPlayerCharacter).Returns(player);
			actor.SetupGet(x => x.Body).Returns(Mock.Of<IBody>(x => x.Id == 1000 + id));
			actor.SetupGet(x => x.Location).Returns(Room);
			actor.SetupGet(x => x.SpatialLocation).Returns(() => new SpatialLocation(actor.Object.Location, actor.Object.RoomLayer));
			_actors.Add(actor.Object);
			Runtime?.Enter(actor.Object, Room);
			return actor.Object;
		}

		public void Move(ICharacter actor, IRoom site)
		{
			Runtime.Leave(actor, actor.Location);
			Mock.Get(actor).SetupGet(x => x.Location).Returns(site);
			Runtime.Enter(actor, site);
		}

		public void Elapse(TimeSpan time, bool pulse = true)
		{
			_clock.Now += time;
			if (pulse) _pulse.Raise(x => x.SecondHeartbeat += null, Array.Empty<object>());
		}

		public void Start(InfluenceDefinition? rules = null)
		{
			Runtime.Create("test", rules ?? InfluenceTemplates.Load("sanctity"), Subject.Id);
			Change(Scale.Rules);
		}

		public void Change(InfluenceDefinition rules, bool enabled = true)
		{
			var result = Runtime.Revise(Scale, Scale.Row.Revision, rules, enabled, false, Subject.Id, "authoring");
			Assert.IsTrue(result.Success, result.Message);
		}

		public void Assign(IRoom site, decimal ground, bool locked = false)
		{
			var result = Runtime.Bind(Scale, [(site, Scale.Sites.GetValueOrDefault(site.Id)?.Revision ?? 0)],
				new InfluenceSite(SiteBinding.Override, ground, locked), Subject.Id, "test");
			Assert.IsTrue(result.Success, result.Message);
		}

		public void Set(ICharacter actor, decimal earned, decimal exposure, string? profile = null)
		{
			var version = Runtime.Snapshot(Scale, actor).Changes;
			var result = Runtime.Adjust(Scale, actor, profile, earned, exposure, version, Subject.Id, "test");
			Assert.IsTrue(result.Success, result.Message);
		}

		public InfluenceReading Read(ICharacter? actor = null) => Runtime.Inspect(actor ?? Subject, "test")!.Value;

		public InfluenceResult Act(string cause, string incident, ICharacter? actor = null) =>
			Runtime.Apply(Scale, actor ?? Subject, cause, incident, Subject.Id, "test");

		public IProject Local(long definition)
		{
			var item = new LocalProject(new MudSharp.Models.Project
			{
				Id = definition, Name = "Service", EditableItem = new MudSharp.Models.EditableItem(),
				Definition = """
					<Definition>
						<Tagline>Service</Tagline>
						<AppearInProjectListProg>0</AppearInProjectListProg>
						<CanInitiateProg>0</CanInitiateProg>
						<WhyCannotInitiateProg>0</WhyCannotInitiateProg>
					</Definition>
					"""
			}, World.Object);
			World.Setup(x => x.Projects.Get(definition)).Returns(item);
			return item;
		}

		public IActiveProject Job(long id, IProject definition) =>
			Mock.Of<IActiveProject>(x => x.Id == id && x.ProjectDefinition == definition &&
				x.Location == Room && x.CharacterOwner == Subject);
	}

	[TestMethod]
	public void EmptyAndPausedWorld_HasNoPresenceSubscriptionOrSimulation()
	{
		using var f = new Fixture();
		Assert.IsNull(f.World.Object.Influences);
		Assert.IsFalse(f.Runtime.Configured);
		f.Runtime.Create("test", InfluenceTemplates.Load("sanctity"), 101);
		Assert.AreEqual(0, f.Runtime.Occupied);
		Assert.AreEqual(0, f.Runtime.Scheduled);
		Assert.IsNull(f.Runtime.Inspect(f.Subject, "test"));
		f.Change(f.Scale.Rules);
		f.Assign(f.Room, -90);
		f.Elapse(TimeSpan.FromMinutes(20));
		Assert.AreEqual(-15m, f.Read().Exposure);
		f.Change(f.Scale.Rules, false);
		Assert.AreEqual(0, f.Runtime.Occupied);
		f.Elapse(TimeSpan.FromHours(5));
		f.Change(f.Scale.Rules);
		Assert.AreEqual(-15m, f.Read().Exposure);
		f.Change(f.Scale.Rules, false);
		Assert.AreEqual(0, f.Runtime.Scheduled);
	}

	[TestMethod]
	public void ThreeArrivals_RestartPreservesMarksAndDoesNotChargeOfflineHours()
	{
		using var f = new Fixture();
		var scout = f.Subject;
		var watchman = f.AddActor(102);
		var murderer = f.AddActor(103);
		f.Start();
		f.Assign(f.Room, 100, true);
		f.Set(scout, 0, -45);
		f.Set(watchman, 0, -40);
		f.Set(murderer, 0, -30);
		Assert.IsTrue(f.Act("killing", "defence", watchman).Success);
		Assert.IsTrue(f.Act("murder", "crime", murderer).Success);
		foreach (var person in new[] { scout, watchman, murderer })
			Assert.AreEqual(-45m, f.Read(person).Present);
		f.Elapse(TimeSpan.FromMinutes(18));
		f.Runtime.Checkpoint();
		f.Runtime.Dispose();
		f.Elapse(TimeSpan.FromDays(7), pulse: false);
		f.Restart();
		Assert.IsTrue(f.Runtime.Ground(f.Room, "test")!.Value.Locked);
		Assert.AreEqual(-30m, f.Read(watchman).Present);
		f.Elapse(TimeSpan.FromMinutes(18));
		foreach (var person in new[] { scout, watchman, murderer })
			Assert.AreEqual(-15m, f.Read(person).Present);
		f.Elapse(TimeSpan.FromMinutes(18));
		Assert.AreEqual(0m, f.Read(scout).Present);
		Assert.AreEqual(-5m, f.Read(watchman).Present);
		Assert.AreEqual(-15m, f.Read(murderer).Present);
		Assert.AreEqual(0m, f.Read(murderer).Exposure);
		Assert.IsTrue(f.Act("murder", "crime", murderer).Replay);
		Assert.AreEqual(-15m, f.Read(murderer).Present);
	}

	[TestMethod]
	public void Consequences_CapCreditCorrectAndRefuseConflictingOrReusedEvidence()
	{
		using var f = new Fixture();
		f.Start();
		f.Set(f.Subject, 39, -30);
		Assert.IsTrue(f.Act("burial", "funeral").Success);
		Assert.AreEqual(40m, f.Read().Earned);
		Assert.IsTrue(f.Act("vow", "promise").Success);
		Assert.IsTrue(f.Runtime.Correct(f.Scale, f.Subject, "funeral", 101, "ineligible").Success);
		Assert.AreEqual(49m, f.Read().Earned);
		Assert.AreEqual(-30m, f.Read().Exposure);
		Assert.IsTrue(f.Act("injury", "case1").Success);
		f.Elapse(TimeSpan.FromHours(2));
		Assert.IsTrue(f.Act("murder", "case1").Success);
		Assert.IsTrue(f.Act("murder", "case2").Success);
		Assert.AreEqual(-30m, f.Read().Marks);
		InfluenceResult Pay(string incident, string proof) =>
			f.Runtime.Resolve(f.Scale, f.Subject, incident, "bloodguilt", "restitution", proof, 101, "receipt");
		Assert.IsFalse(Pay("case1", "promise").Success);
		Assert.IsTrue(Pay("case1", "payment").Success);
		Assert.IsTrue(Pay("case1", "payment").Replay);
		Assert.IsFalse(Pay("case2", "payment").Success);
		Assert.IsFalse(f.Act("rescue", "payment").Success);
		Assert.IsFalse(f.Act("killing", "case1").Success);
		Assert.AreEqual(-20m, f.Read().Marks);
		Assert.ThrowsExactly<ArgumentException>(() => f.Change(f.Scale.Rules with { Stages = [] }));
		f.Elapse(TimeSpan.FromHours(8));
		Assert.AreEqual(-15m, f.Read().Marks);
		Assert.IsTrue(Pay("case1", "payment").Replay);
		Assert.IsFalse(Pay("case1", "other").Success);
		Assert.AreEqual(-30m, f.Read().Exposure);
	}

	[TestMethod]
	public void RecordOnlyDisputedAndDuplicateFacts_DoNotDecideIntentOrStackWounds()
	{
		using var f = new Fixture();
		f.Start();
		var fact = new InfluenceFact(InfluenceFactKind.Injury, f.Subject, "fight", 200);
		f.Runtime.Report(fact);
		f.Runtime.Report(fact);
		Assert.AreEqual(0m, f.Read().Marks);
		Assert.AreEqual(1, f.Runtime.History(f.Scale, f.Subject.Id).Count);
		var rules = InfluenceTemplates.Load("sanctity");
		foreach (var (key, cause) in rules.Causes.ToArray())
			rules.Causes[key] = cause with { RecordOnly = false };
		f.Change(rules);
		var hit = fact with { Occurrence = "other" };
		f.Runtime.Report(hit);
		f.Runtime.Report(hit);
		Assert.AreEqual(-2m, f.Read().Marks);
		f.Runtime.Report(hit with { Kind = InfluenceFactKind.DisputedDeath });
		Assert.AreEqual(-2m, f.Read().Marks);
		f.Runtime.Report(hit with { Kind = InfluenceFactKind.Killing });
		Assert.AreEqual(-5m, f.Read().Marks);
		Assert.IsTrue(f.Act("murder", "other").Success);
		Assert.AreEqual(-15m, f.Read().Marks);
		f.Runtime.Report(hit);
		Assert.AreEqual(-15m, f.Read().Marks);
	}

	[TestMethod]
	public void DrinksAndBets_RequireANewEpisodeAndARealAllowance()
	{
		using var f = new Fixture();
		var rules = InfluenceTemplates.Load("sanctity");
		foreach (var key in new[] { "wager", "drink" })
			rules.Causes[key] = rules.Causes[key] with { RecordOnly = false };
		f.Start(rules);
		void Report(InfluenceFactKind kind, string id) => f.Runtime.Report(new InfluenceFact(kind, f.Subject, id));
		Report(InfluenceFactKind.VoluntaryIntoxication, "first");
		Report(InfluenceFactKind.VoluntaryIntoxication, "still-drunk");
		Assert.AreEqual(-2m, f.Read().Marks);
		f.Restart();
		Report(InfluenceFactKind.VoluntaryIntoxication, "again");
		Assert.AreEqual(-2m, f.Read().Marks);
		Report(InfluenceFactKind.Sober, "sober");
		Report(InfluenceFactKind.VoluntaryIntoxication, "next");
		Assert.AreEqual(1, f.Runtime.Snapshot(f.Scale, f.Subject).State.Marks.Count);
		f.Elapse(TimeSpan.FromHours(2));
		Report(InfluenceFactKind.VoluntaryIntoxication, "not-sober-yet");
		Assert.AreEqual(0m, f.Read().Marks);
		Report(InfluenceFactKind.Sober, "sober-again");
		Report(InfluenceFactKind.VoluntaryIntoxication, "new-episode");
		Assert.AreEqual(-2m, f.Read().Marks);
		for (var i = 1; i <= 4; i++) Report(InfluenceFactKind.AcceptedWager, $"bet-{i}");
		Assert.AreEqual(4, f.Runtime.Snapshot(f.Scale, f.Subject).State.Marks.Count);
		f.Elapse(TimeSpan.FromHours(3));
		Report(InfluenceFactKind.AcceptedWager, "bet-4");
		Assert.AreEqual(0m, f.Read().Marks);
		Report(InfluenceFactKind.AcceptedWager, "bet-5");
		Assert.AreEqual(-1m, f.Read().Marks);
	}

	[TestMethod]
	public void Surety_RejectsSelfStaleOrBorrowedOffersAndCommitsBothPartiesOnce()
	{
		using var f = new Fixture();
		var leader = f.Subject;
		var traveller = f.AddActor(102);
		f.Start();
		f.Set(leader, 90, 0);
		f.Set(traveller, 0, -67.5m);
		Assert.IsTrue(f.Act("killing", "fight", traveller).Success);
		InfluenceResult Offer(out InfluenceService.Request? request) =>
			f.Runtime.RequestRite(f.Scale, "surety", leader, traveller, null, null, out request);
		Assert.IsFalse(f.Runtime.RequestRite(f.Scale, "surety", leader, leader, null, null, out _).Success);
		var proposed = Offer(out var stale);
		Assert.IsTrue(proposed.Success, proposed.Message);
		f.Move(traveller, f.AddSite(2));
		f.Move(traveller, f.Room);
		Assert.IsFalse(f.Runtime.Complete(stale!).Success);
		Assert.AreEqual(-72.5m, f.Read(traveller).Present);
		Assert.AreEqual(90m, f.Read().Earned);
		Assert.IsTrue(Offer(out var request).Success);
		Assert.IsTrue(f.Runtime.Complete(request!).Success);
		Assert.IsTrue(f.Runtime.Complete(request!).Replay);
		f.Restart();
		Assert.AreEqual(75m, f.Read().Earned);
		Assert.AreEqual(-57.5m, f.Read(traveller).Present);
		Assert.AreEqual(-5m, f.Read(traveller).Marks);
		var low = InfluenceTemplates.Load("sanctity");
		low.Roles["surety"] = low.Roles["surety"] with { Range = new InfluenceRange(Min: 15) };
		f.Change(low);
		f.Set(leader, 8, 0);
		Assert.IsTrue(f.Act("vigil", "temporary").Success);
		Assert.IsTrue(f.Runtime.CheckRole(leader, "test", "surety").Allowed);
		Assert.IsFalse(Offer(out _).Success);
		Assert.AreEqual(8m, f.Read().Earned);
	}

	[TestMethod]
	public void CompletedService_FollowsTheContributorAndCanOnlyAddressOnePreexistingIncident()
	{
		using var f = new Fixture();
		var worker = f.AddActor(102);
		var novice = f.AddActor(103);
		var rule = InfluenceTemplates.Load("sanctity");
		var project = f.Job(123, f.Local(42));
		rule.Service["penance"] = new InfluenceServiceWork(42, "bloodguilt", "restitution", 2.0);
		f.Start(rule);
		Assert.IsTrue(f.Runtime.RequiresWorkerVerification(42));
		var job = Mock.Of<IProjectLabourRequirement>(x => x.Id == 70);
		Mock.Get(project).SetupGet(x => x.ActiveLabour).Returns([(worker, job), (novice, job)]);
		foreach (var actor in new[] { worker, novice })
		{
			Mock.Get(actor).SetupGet(x => x.CurrentProject).Returns((project, job));
			Mock.Get(actor).SetupGet(x => x.CurrentProjectHours).Returns(actor == worker ? 2.0 : 1.9);
			Assert.IsTrue(f.Act("murder", "first", actor).Success);
		}
		Assert.IsTrue(f.Act("murder", "second", worker).Success);
		f.Move(worker, f.AddSite(2));
		Assert.IsTrue(f.Runtime.FinishProject(project).Allowed);
		Assert.IsTrue(f.Runtime.FinishProject(project).Allowed);
		f.Restart();
		Assert.IsTrue(f.Act("murder", "later", worker).Success);
		StringAssert.Contains(f.Runtime.Personal(worker), "rite test service 123 for first");
		Assert.IsFalse(f.Runtime.Redeem(f.Scale, novice, project.Id, "first").Success);
		Assert.IsFalse(f.Runtime.Redeem(f.Scale, f.Subject, project.Id, "first").Success);
		Assert.IsFalse(f.Runtime.Redeem(f.Scale, worker, project.Id, "later").Success);
		Assert.IsTrue(f.Runtime.Redeem(f.Scale, worker, project.Id, "second").Success);
		Assert.IsFalse(f.Runtime.Redeem(f.Scale, worker, project.Id, "first").Success);
		Assert.IsTrue(f.Runtime.Redeem(f.Scale, worker, project.Id, "second").Replay);
		Assert.IsFalse(f.Act("burial", "labour-123-102", worker).Success);
		Assert.AreEqual(0m, f.Read(worker).Earned);
		Assert.AreEqual(-35m, f.Read(worker).Marks);
		Assert.IsFalse(f.Runtime.Personal(worker).Contains("rite test service", StringComparison.Ordinal));
		f.Elapse(TimeSpan.FromHours(8));
		Assert.AreEqual(-30m, f.Read(worker).Marks);
		Assert.AreEqual(-15m, f.Read(novice).Marks);
		var rows = f.Runtime.History(f.Scale, worker.Id);
		Assert.AreEqual(1, rows.Count(x => x.Kind == "credit"));
		Assert.AreEqual(1, rows.Count(x => x.Kind == "resolution"));
	}

	[TestMethod]
	public void Settlement_OnlyOneCrewMayClaim_CompletionIsDurableAndDoesNotYetChangeTheRoom()
	{
		using var f = new Fixture();
		var rules = InfluenceTemplates.Load("sanctity");
		var definition = f.Local(42);
		var first = f.Job(1, definition);
		var second = f.Job(2, definition);
		f.World.Setup(x => x.ItemProtos.Get(12)).Returns(Mock.Of<IGameItemProto>(x => x.Id == 12));
		f.World.Setup(x => x.Liquids.Get(13)).Returns(Mock.Of<ILiquid>(x => x.Id == 13));
		rules.Settlements["camp"] = new InfluenceSettlement(42, new InfluenceRange(Max: -60), -30, 12, 13, 10);
		f.Start(rules);
		f.Assign(f.Room, -90);
		Assert.IsTrue(f.Runtime.ClaimProject(first).Allowed);
		Assert.IsTrue(f.Runtime.ClaimProject(first).Allowed);
		Assert.IsFalse(f.Runtime.ClaimProject(second).Allowed);
		Assert.IsFalse(f.Runtime.FinishProject(second).Allowed);
		f.Runtime.CancelProject(first);
		Assert.IsFalse(f.Runtime.ClaimProject(first).Allowed);
		Assert.IsTrue(f.Runtime.ClaimProject(second).Allowed);
		Assert.IsFalse(f.Runtime.Bind(f.Scale, [(f.Room, 4L)], new InfluenceSite(SiteBinding.Override, -30), 101, "skip").Success);
		f.Restart();
		Assert.IsTrue(f.Runtime.FinishProject(second).Allowed);
		Assert.IsTrue(f.Runtime.FinishProject(second).Allowed);
		f.Runtime.CancelProject(second);
		f.Restart();
		Assert.IsTrue(f.Scale.Sites[f.Room.Id].Data.Claim!.Ready);
		Assert.AreEqual(-90m, f.Runtime.Ground(f.Room, "test")!.Value.Durable);
		Assert.IsFalse(f.Runtime.ClaimProject(f.Job(3, definition)).Allowed);
		Assert.AreEqual(1, f.Runtime.History(f.Scale, null).Count(x => x.Kind == "finish"));
	}

	[TestMethod]
	public void GroundChecks_SeparateWardsFromSettlementAndMaintainTheOriginalCraftSite()
	{
		using var f = new Fixture();
		var rules = InfluenceTemplates.Load("sanctity");
		f.World.Setup(x => x.Crafts.Get(18)).Returns(Mock.Of<ICraft>(x => x.Interruptable));
		rules.Work["forge"] = new InfluenceWorkRule(InfluenceWorkKind.Craft, 18, new InfluenceRange(Max: -60), "Too mild.");
		rules.Work["sow"] = new InfluenceWorkRule(InfluenceWorkKind.Agriculture, (int)AgricultureOperationType.Sow,
			new InfluenceRange(Min: -10), "Too severe.");
		rules.Work["harvest"] = new InfluenceWorkRule(InfluenceWorkKind.Agriculture, (int)AgricultureOperationType.Harvest,
			new InfluenceRange(Min: -10), "Too severe.", Effective: true);
		f.Start(rules);
		var forge = new InfluenceWork(InfluenceWorkKind.Craft, 18, f.Room, f.Subject, Starting: true);
		var sow = new InfluenceWork(InfluenceWorkKind.Agriculture, (int)AgricultureOperationType.Sow, f.Room, f.Subject);
		Assert.IsFalse(f.Runtime.CheckWork(forge).Allowed);
		f.Assign(f.Room, -90);
		var other = f.AddSite(2);
		f.Assign(other, -90);
		Assert.IsTrue(f.Runtime.CheckWork(forge).BindSite);
		Assert.IsFalse(f.Runtime.CheckWork(forge with { Interruptible = false }).Allowed);
		Assert.IsFalse(f.Runtime.CheckWork(forge with { Starting = false, Site = other, BoundRoomId = f.Room.Id }).Allowed);
		var ward = new InfluenceSite(SiteBinding.Override, -90, Ward: 0, Expires: RuntimeClock.UtcNow.AddMinutes(5));
		Assert.IsTrue(f.Runtime.Bind(f.Scale, [(f.Room, 1L)], ward, 101, "test ward").Success);
		Assert.IsFalse(f.Runtime.CheckWork(sow).Allowed);
		var harvest = sow with { DefinitionId = (int)AgricultureOperationType.Harvest };
		Assert.IsTrue(f.Runtime.CheckWork(harvest).Allowed);
		f.Elapse(TimeSpan.FromMinutes(6));
		Assert.IsFalse(f.Runtime.CheckWork(harvest).Allowed);
		Assert.AreEqual(-0.75m, f.Read().Exposure);
		f.Change(rules, false);
		Assert.IsFalse(f.Runtime.CheckWork(forge).Allowed);
		Assert.IsTrue(f.Runtime.CheckWork(forge with { DefinitionId = 99 }).Allowed);
	}

	[TestMethod]
	public void ClaimedOrLockedRoom_RefusesTheWholeBatchAndRequiresASeparateUnlock()
	{
		using var f = new Fixture();
		var second = f.AddSite(2);
		f.Start();
		f.Assign(second, 100, true);
		var proposed = new InfluenceSite(SiteBinding.Override, -90);
		var outcome = f.Runtime.Bind(f.Scale, [(f.Room, 0L), (second, 1L)], proposed, 101, "area");
		Assert.IsFalse(outcome.Success);
		Assert.IsNull(f.Runtime.Ground(f.Room, "test"));
		Assert.IsTrue(f.Runtime.Ground(second, "test")!.Value.Locked);
		f.Change(f.Scale.Rules, false);
		Assert.IsFalse(f.Runtime.Bind(f.Scale, [(second, 1L)], proposed, 101, "paused").Success);
		Assert.IsTrue(f.Runtime.Bind(f.Scale, [(second, 1L)],
			new InfluenceSite(SiteBinding.Override, 100), 101, "unlock", true).Success);
		Assert.IsFalse(f.Runtime.Bind(f.Scale, [(second, 1L)], proposed, 101, "stale").Success);
		f.Change(f.Scale.Rules);
		Assert.IsFalse(f.Runtime.Ground(second, "test")!.Value.Locked);
	}

	[TestMethod]
	public void EmergencyStopAndShortExit_PreserveGraceAcrossBodiesAndDoNotGrantPassiveRecovery()
	{
		using var f = new Fixture();
		var npc = f.AddActor(102, false);
		var sanctuary = f.AddSite(2);
		f.Start();
		f.Assign(sanctuary, 100, true);
		f.Set(npc, -90, 0, "infernal");
		f.Set(f.Subject, 0, -60);
		Assert.IsFalse(f.Runtime.CheckEntry(npc, sanctuary).Allowed);
		Assert.IsFalse(f.Runtime.CheckEntry(f.Subject, sanctuary).Allowed);
		f.Move(f.Subject, sanctuary);
		f.Move(npc, sanctuary);
		f.Elapse(TimeSpan.FromSeconds(12));
		f.Move(f.Subject, f.Room);
		f.Elapse(TimeSpan.FromSeconds(20));
		f.Move(f.Subject, sanctuary);
		var view = f.Runtime.Snapshot(f.Scale, f.Subject).State;
		Assert.AreEqual(TimeSpan.FromSeconds(8).Ticks, view.Danger[f.Subject.Body.Id].Remaining);
		Assert.AreEqual(-60m, f.Read().Exposure);
		Assert.AreEqual(-90m, f.Read(npc).Present);
		Assert.IsTrue(f.Runtime.StopInjury(f.Scale, f.Subject.Id).Success);
		f.Runtime.Checkpoint();
		f.Restart();
		Assert.IsFalse(f.Scale.Row.AllowHarm);
		Assert.AreEqual(TimeSpan.FromSeconds(8).Ticks, f.Runtime.Snapshot(f.Scale, f.Subject).State.Danger[f.Subject.Body.Id].Remaining);
	}

	[TestMethod]
	public void Mixture_PaysProportionallyOrRefusesInsufficientQuantities()
	{
		Assert.AreEqual(12.5, InfluenceDose.RequiredVolume(50, 20, 5));
		Assert.AreEqual(50, InfluenceDose.RequiredVolume(50, 20, 20));
		Assert.IsNull(InfluenceDose.RequiredVolume(50, 4.999, 5));
		Assert.IsNull(InfluenceDose.RequiredVolume(double.NaN, 50, 5));
		Assert.IsNull(InfluenceDose.RequiredVolume(5, 6, 1));
		Assert.IsNull(InfluenceDose.RequiredVolume(5, 1, 0));
	}
}
