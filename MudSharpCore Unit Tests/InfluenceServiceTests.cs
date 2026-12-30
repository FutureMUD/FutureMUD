#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Magic;
using MudSharp.Magic.Powers;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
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
		private sealed class Fault : SaveChangesInterceptor
		{
			public bool Armed;
			public bool Unsettled;
			public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
			{
				if (!Unsettled) return result;
				Unsettled = false;
				throw new TimeoutException("Simulated disconnect with old versions still visible.");
			}

			public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
			{
				if (!Armed) return result;
				Armed = false;
				throw new TimeoutException("Simulated disconnect after the write.");
			}
		}

		private readonly Fault _fault = new();
		public void LoseNextAcknowledgement() => _fault.Armed = true;
		public void InterruptNextSave() => _fault.Unsettled = true;
		private readonly Clock _clock = new();
		private readonly IDisposable _time;
		private readonly All<ICharacter> _actors = new();
		private readonly All<IRoom> _sites = new();
		private readonly Mock<IHeartbeatManager> _pulse = new();
		private readonly DbContextOptions<FuturemudDatabaseContext> _options;

		public readonly Mock<IFuturemud> World = new();
		public readonly IRoom Room;
		public readonly ICharacter Subject;
		public InfluenceService Runtime { get; private set; } = null!;
		public InfluenceService.Scale Scale => Runtime.Find("test")!;
		public FuturemudDatabaseContext Open() => new(_options);

		public Fixture(bool registry = false)
		{
			if (registry) World.As<IInfluenceMinistryRegistry>();
			_options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.AddInterceptors(_fault)
				.Options;
			_time = RuntimeClock.Push(_clock);
			World.SetupGet(x => x.HeartbeatManager).Returns(_pulse.Object);
			World.SetupGet(x => x.Actors).Returns(_actors);
			World.SetupGet(x => x.ActiveProjects).Returns(new All<IActiveProject>());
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


		public readonly List<object[]> Withdrawals = [];

		public IGameItem Vessel(ILiquid liquid, double volume)
		{
			World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			World.Setup(x => x.Liquids.Get(liquid.Id)).Returns(liquid);
			var item = new Mock<IGameItem>();
			item.SetupGet(x => x.Gameworld).Returns(World.Object);
			item.SetupGet(x => x.Id).Returns(580);
			var hand = Mock.Of<IGrab>();
			var body = Mock.Get(Subject.Body);
			body.SetupGet(x => x.HeldItems).Returns([item.Object]);
			body.SetupGet(x => x.HoldLocs).Returns([hand]);
			body.Setup(x => x.CanUseBodypart(hand)).Returns(CanUseBodypartResult.CanUse);
			Mock.Get(Subject).Setup(x => x.CanManipulateItem(item.Object)).Returns((true, string.Empty));
			var data = new MudSharp.Models.GameItemComponent
			{
				Id = 581, GameItemId = 580, GameItemComponentProtoId = 90, Definition = "<Definition />"
			};
			var proto = new VesselProto(World.Object);
			var callback = new Mock<IFutureProg>();
			callback.Setup(x => x.Execute(It.IsAny<object[]>())).Callback<object[]>(args => Withdrawals.Add(args));
			proto.SetCallback(callback.Object);
			var container = new LiquidContainerGameItemComponent(data, proto, item.Object)
			{
				LiquidMixture = new LiquidMixture(liquid, volume, World.Object)
			};
			item.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(container);
			Assert.IsTrue(container.IsOpen);
			Assert.AreSame(item.Object, Subject.Body.HeldItems.Single());
			Assert.IsTrue(ItemManipulationGuard.CanManipulate(Subject, out var reason, item.Object), reason);
			Assert.AreEqual(581, container.Id);
			Assert.AreEqual(volume, container.LiquidVolume);
			data.Definition = container.PreparedDefinition(container.LiquidMixture);
			using var db = Open();
			db.GameItemComponents.Add(data);
			db.SaveChanges();
			return item.Object;
		}

		public IGameItem Focus(long id)
		{
			var proto = new Mock<IGameItemProto>();
			proto.SetupGet(x => x.Id).Returns(id);
			proto.Setup(x => x.IsItemType<IOfferingReceiverPrototype>()).Returns(true);
			World.Setup(x => x.ItemProtos.Get(id)).Returns(proto.Object);
			var focus = Mock.Of<IGameItem>(x => x.Id == 590 && x.Location == Room && x.Prototype == proto.Object &&
				x.RoomLayer == Subject.RoomLayer);
			Mock.Get(Subject).Setup(x => x.CanManipulateItem(focus)).Returns((true, string.Empty));
			return focus;
		}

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
	public void Transfer_ReusesACleanSavedParticipant_LogoutReleasesItAfterTheHeartbeat()
	{
		using var f = new Fixture();
		f.Start();
		var other = f.AddSite(2);
		f.Set(f.Subject, 10, 0);
		var saved = f.Scale.People[f.Subject.Id];
		f.Move(f.Subject, other);
		f.Elapse(TimeSpan.FromSeconds(1));
		Assert.AreSame(saved, f.Scale.People[f.Subject.Id]);
		f.Runtime.Leave(f.Subject, other);
		f.Elapse(TimeSpan.FromSeconds(1));
		Assert.IsFalse(f.Scale.People.ContainsKey(f.Subject.Id));
		f.Runtime.Enter(f.Subject, other);
		Assert.AreNotSame(saved, f.Scale.People[f.Subject.Id]);
		Assert.AreEqual(10m, f.Read().Present);
		Assert.ThrowsExactly<ArgumentException>(() => f.Runtime.Create("new", new InfluenceDefinition(), 101));
	}

	[TestMethod]
	public void MalformedRule_CannotBreakOtherWorkAndKnownRequirementsRemainOnHold()
	{
		using var f = new Fixture();
		f.Start();
		var broken = InfluenceTemplates.Load("sanctity");
		broken.Work["invalid"] = null!;
		broken.Work["field"] = new InfluenceWorkRule(InfluenceWorkKind.Agriculture, 1, new InfluenceRange(Min: 0), "Hold.");
		using (var db = f.Open())
		{
			db.InfluenceScales.Single().Definition = InfluenceJson.Write(broken);
			db.SaveChanges();
		}
		f.Restart();
		Assert.IsTrue(f.Scale.NeedsRepair);
		Assert.IsTrue(f.Runtime.RequiresAgricultureCheck(1));
		Assert.IsFalse(f.Runtime.CheckWork(new InfluenceWork(InfluenceWorkKind.Agriculture, 1, f.Room)).Allowed);
		Assert.IsTrue(f.Runtime.CheckWork(new InfluenceWork(InfluenceWorkKind.Agriculture, 2, f.Room)).Allowed);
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
	[TestCategory("Benchmark")]
	public void CrowdedSite_ChargesElapsedTimeOnceAndDrainsTheBoundedQueueAfterABulkEdit()
	{
		using var f = new Fixture();
		f.Start();
		var actors = Enumerable.Range(102, 511).Select(id => f.AddActor(id, false)).Prepend(f.Subject).ToArray();
		var sites = Enumerable.Range(2, 255).Select(id => f.AddSite(id)).Prepend(f.Room).ToArray();
		Assert.AreEqual(1, f.Runtime.Occupied);
		Assert.AreEqual(0, f.Runtime.Scheduled);
		var elapsed = System.Diagnostics.Stopwatch.StartNew();
		var edit = f.Runtime.Bind(f.Scale, sites.Select(room => (room, 0L)).ToArray(),
			new InfluenceSite(SiteBinding.Override, -90), 101, "survey");
		Assert.IsTrue(edit.Success, edit.Message);
		Assert.AreEqual(actors.Length, f.Runtime.Scheduled);
		Assert.AreEqual(1, f.Runtime.Occupied);
		var bulk = elapsed.Elapsed.TotalMilliseconds;
		elapsed.Restart();
		f.Elapse(TimeSpan.FromSeconds(30));
		var first = elapsed.Elapsed.TotalMilliseconds;
		Assert.AreEqual(128, f.Runtime.Unsaved, "256 due participants less one 128-row save.");
		Assert.AreEqual(-0.375m, f.Read(actors.First()).Exposure);
		Assert.AreEqual(-0.375m, f.Read(actors.Last()).Exposure, "A read can project a participant still in the queue.");
		elapsed.Restart();
		f.Elapse(TimeSpan.FromSeconds(1));
		var second = elapsed.Elapsed.TotalMilliseconds;
		Assert.AreEqual(256, f.Runtime.Unsaved);
		f.Elapse(TimeSpan.FromSeconds(1));
		f.Elapse(TimeSpan.FromSeconds(1));
		Assert.AreEqual(0, f.Runtime.Unsaved);
		f.Elapse(TimeSpan.FromMinutes(80) - TimeSpan.FromSeconds(33), pulse: false);
		elapsed.Restart();
		f.Assign(f.Room, -30);
		var switchSite = elapsed.Elapsed.TotalMilliseconds;
		Assert.AreEqual(0, f.Runtime.Scheduled, "Each traveller has already passed the new ground's limit.");
		Assert.IsTrue(actors.All(x => f.Read(x).Present == -60m));
		elapsed.Restart();
		f.Runtime.Checkpoint();
		var checkpoint = elapsed.Elapsed.TotalMilliseconds;
		Assert.AreEqual(0, f.Runtime.Unsaved);
		using var db = f.Open();
		Assert.AreEqual(actors.Length, db.CharacterInfluences.Count());
		Assert.AreEqual(sites.Length, db.RoomInfluences.Count());
		Assert.AreEqual(sites.Length + 1, db.InfluenceReceipts.Count(x => x.Kind == "bind"));
		Console.WriteLine($"In-memory sample with {actors.Length} bodies and {sites.Length} rooms. " +
			$"Bulk edit {bulk:F1} ms, queued ticks {first:F1} and {second:F1} ms, " +
			$"occupied site change {switchSite:F1} ms, forced checkpoint {checkpoint:F1} ms.");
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
		f.Runtime.Report(fact);
		Assert.AreEqual(0m, f.Read().Marks, "Observation cannot be promoted by a retry after switching modes.");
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
	public void TreatmentPreview_OnlyThePatientSeesUnchangedSignsAndRemainingDangerBeforeConsent()
	{
		using var f = new Fixture();
		var traveller = f.AddActor(102);
		var model = InfluenceTemplates.Load("sanctity");
		model.Rites["cleansing"] = model.Rites["cleansing"] with { Available = true };
		f.Start(model);
		f.Assign(f.Room, 15);
		f.Set(traveller, -90, -35);
		var first = f.Runtime.RequestRite(f.Scale, "cleansing", f.Subject, traveller, null, null, out var request);
		Assert.IsTrue(first.Success, first.Message);
		Assert.AreEqual(string.Empty, f.Runtime.TreatmentPreview(request!, f.Subject));
		var preview = f.Runtime.TreatmentPreview(request!, traveller);
		StringAssert.Contains(preview, "visible signs");
		StringAssert.Contains(preview, "would still hurt");
		Assert.AreEqual(-35m, f.Read(traveller).Exposure);
		f.Set(traveller, 0, -70);
		var second = f.Runtime.RequestRite(f.Scale, "cleansing", f.Subject, traveller, null, null, out var safe);
		Assert.AreEqual(first.Message, second.Message);
		StringAssert.Contains(f.Runtime.TreatmentPreview(safe!, traveller), "would be safe");
		Assert.AreEqual(-70m, f.Read(traveller).Exposure);
		Assert.IsTrue(f.Runtime.Complete(safe!).Success);
		Assert.AreEqual(-50m, f.Read(traveller).Exposure);
	}

	[TestMethod]
	public void Surety_CannotProbeExposureBeforeConsent_ExpiryAndInvalidAcceptanceCostNothing()
	{
		using var f = new Fixture();
		var traveller = f.AddActor(102);
		f.Start();
		f.Set(f.Subject, 90, 0);
		InfluenceResult Offer(out InfluenceService.Request? request) =>
			f.Runtime.RequestRite(f.Scale, "surety", f.Subject, traveller, null, null, out request);
		var clear = Offer(out var declined);
		Assert.IsTrue(clear.Success, clear.Message);
		Assert.IsFalse(f.Runtime.Complete(declined!).Success);
		f.Set(traveller, 0, -40);
		var exposed = Offer(out var expired);
		Assert.IsTrue(exposed.Success, exposed.Message);
		Assert.AreEqual(clear.Message, exposed.Message);
		StringAssert.Contains(exposed.Message, "-15");
		f.Elapse(TimeSpan.FromSeconds(61));
		Assert.IsFalse(f.Runtime.Complete(expired!).Success);
		Assert.AreEqual(90m, f.Read().Earned);
		Assert.AreEqual(-40m, f.Read(traveller).Exposure);
	}

	[TestMethod]
	public void Surety_DiscoveryIsRequiredOnListingRequestAndFinalConsent()
	{
		using var f = new Fixture();
		var open = false;
		var gate = new Mock<IFutureProg>();
		gate.SetupGet(x => x.Id).Returns(41);
		gate.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		gate.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
		gate.Setup(x => x.Execute<bool?>(It.IsAny<object[]>())).Returns(() => open);
		var progs = new All<IFutureProg>();
		progs.Add(gate.Object);
		f.World.SetupGet(x => x.FutureProgs).Returns(progs);
		var rules = InfluenceTemplates.Load("sanctity");
		var school = Mock.Of<IMagicSchool>(x => x.Id == 5);
		f.World.Setup(x => x.MagicSchools.Get(5)).Returns(school);
		var capability = Mock.Of<IMagicCapability>(x => x.School == school);
		var trained = false;
		Mock.Get(f.Subject).SetupGet(x => x.Capabilities).Returns(() => trained ? [capability] : []);
		rules.Rites["surety"] = rules.Rites["surety"] with { AccessProgId = 41, SchoolId = 5 };
		var patient = f.AddActor(102);
		f.Start(rules);
		f.Set(f.Subject, 85, 0);
		f.Set(patient, 0, -20);
		bool Listed() => f.Runtime.KnownRites(f.Scale, f.Subject).Any(line => line.Contains("surety"));
		InfluenceResult Offer(out InfluenceService.Request? request) =>
			f.Runtime.RequestRite(f.Scale, "surety", f.Subject, patient, null, null, out request);

		Assert.IsFalse(Listed());
		Assert.IsFalse(Offer(out _).Success);
		open = true;
		Assert.IsFalse(Listed());
		Assert.IsFalse(Offer(out _).Success);
		trained = true;
		Assert.AreEqual("surety", f.Runtime.SchoolRites(f.Subject, 5).Single().Key);
		Assert.IsEmpty(f.Runtime.SchoolRites(f.Subject, 6));
		Assert.IsTrue(Listed());
		var proposed = Offer(out var first);
		Assert.IsTrue(proposed.Success, proposed.Message);
		open = false;
		Assert.IsFalse(f.Runtime.Complete(first!).Success);
		Assert.AreEqual(85m, f.Read().Earned);
		Assert.AreEqual(-20m, f.Read(patient).Exposure);
		open = true;
		Assert.IsTrue(Offer(out var interrupted).Success);
		trained = false;
		Assert.IsFalse(f.Runtime.Complete(interrupted!).Success);
		trained = true;
		Assert.IsTrue(Offer(out var second).Success);
		Assert.IsTrue(f.Runtime.Complete(second!).Success);
		Assert.IsTrue(f.Runtime.Complete(second!).Replay);
		Assert.AreEqual(70m, f.Read().Earned);
		Assert.AreEqual(-5m, f.Read(patient).Exposure);
	}

	private static void InstallMinistries(Fixture f, Func<bool> ordained)
	{
		var gate = new Mock<IFutureProg>();
		gate.SetupGet(x => x.Id).Returns(41);
		gate.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		gate.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
		gate.Setup(x => x.Execute<bool?>(It.IsAny<object[]>())).Returns(() => ordained());
		var progs = new All<IFutureProg>();
		progs.Add(gate.Object);
		f.World.SetupGet(x => x.FutureProgs).Returns(progs);
		var schools = new All<IMagicSchool>();
		schools.Add(Mock.Of<IMagicSchool>(x => x.Id == 5 && x.SchoolVerb == "office"));
		f.World.SetupGet(x => x.MagicSchools).Returns(schools);
		Mock.Get(f.Subject).SetupGet(x => x.Controller).Returns(Mock.Of<IController>());
		var definition = InfluenceTemplates.Load("sanctity");
		definition.Rites["attend"] = new InfluenceRite(InfluenceRiteKind.CharacterMinistry, "Attend a person.",
			SchoolId: 5, AccessProgId: 41, DurationSeconds: 30);
		definition.Rites["remember"] = new InfluenceRite(InfluenceRiteKind.ItemMinistry, "Remember the dead.",
			SchoolId: 5, AccessProgId: 41, DurationSeconds: 60);
		f.Start(definition);
	}

	[TestMethod]
	public void Ministry_BoundPowersStayOutOfBothLegacyListsAndDoNotGrantSchoolAccess()
	{
		using var f = new Fixture(registry: true);
		InstallMinistries(f, () => true);
		var powers = new All<IMagicPower>();
		f.World.SetupGet(x => x.MagicPowers).Returns(powers);
		void Bind(long id, string key) => powers.Add(MagicPowerFactory.LoadPower(new MudSharp.Models.MagicPower
		{
			Id = id, MagicSchoolId = 5, PowerModel = "ministry", Name = key,
			Definition = $"""
			<Definition><ScaleId>{f.Scale.Row.Id}</ScaleId><Rite>{key}</Rite>
			<CanInvokePowerProg>0</CanInvokePowerProg><WhyCantInvokePowerProg>0</WhyCantInvokePowerProg>
			</Definition>
			"""
		}, f.World.Object));

		Bind(7, "attend");
		Assert.AreEqual("remember", f.Runtime.SchoolRites(f.Subject, 5).Single().Key);
		Assert.IsTrue(f.Runtime.KnownRites(f.Scale, f.Subject).Any(x => x.Contains("remember")));
		Assert.IsFalse(f.Runtime.KnownRites(f.Scale, f.Subject).Any(x => x.Contains("attend")));
		Assert.IsTrue(MagicModule.MagicFilterFunction(f.Subject, "office"));

		Bind(8, "remember");
		Assert.IsEmpty(f.Runtime.SchoolRites(f.Subject, 5));
		Assert.IsFalse(f.Runtime.KnownRites(f.Scale, f.Subject).Any(x => x.Contains("remember")));
		Assert.IsFalse(MagicModule.MagicFilterFunction(f.Subject, "office"));
	}

	[TestMethod]
	public void Ministry_WithoutRegistry_DoesNotExposeAnUnfulfillableRite()
	{
		using var f = new Fixture();
		InstallMinistries(f, () => true);
		Assert.IsEmpty(f.Runtime.SchoolRites(f.Subject, 5));
		Assert.IsFalse(f.Runtime.PrepareMinistry(f.Scale, f.Subject, "attend", f.AddActor(102), out _).Success);
		Assert.IsFalse(f.Runtime.KnownRites(f.Scale, f.Subject).Any(x => x.Contains("remember")));
	}

	[TestMethod]
	[DataRow("stop", 0)]
	[DataRow("unconscious", 0)]
	[DataRow("lost access", 0)]
	[DataRow("finish", 1)]
	[DataRow("late", 1)]
	public void Ministry_StepsShareOneInterruptibleActionWithTheOriginalDeadline(string ending, int completions)
	{
		using var f = new Fixture(registry: true);
		var ordained = true;
		InstallMinistries(f, () => ordained);
		var patient = f.AddActor(102);
		var priest = Mock.Get(f.Subject);
		priest.Setup(x => x.TargetActor("patient", PerceiveIgnoreFlags.None)).Returns(patient);
		priest.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var registry = f.World.As<IInfluenceMinistryRegistry>();
		var episode = "patient/102/crisis/A";
		var reason = "";
		registry.Setup(x => x.TryBegin(f.Subject, "attend", patient, out episode, out reason)).Returns(true);
		registry.Setup(x => x.TryComplete(f.Subject, "attend", patient, episode, It.IsAny<string>(), out reason))
			.Returns(true);
		IEffect? active = null;
		var scheduler = new Mock<IEffectScheduler>();
		f.World.SetupGet(x => x.EffectScheduler).Returns(scheduler.Object);
		var timers = new List<IEffectSchedule>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<IEffectSchedule>())).Callback<IEffectSchedule>(timers.Add);
		priest.Setup(x => x.AddEffect(It.IsAny<IEffect>(), TimeSpan.FromSeconds(8)))
			.Callback<IEffect, TimeSpan>((effect, _) => active = effect);
		priest.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>()))
			.Callback<IEffect, bool>((effect, interrupt) =>
			{
				Assert.AreSame(active, effect);
				active = null;
				if (interrupt) effect.RemovalEffect();
				((IEffectRemovalNotification)effect).OnRemovedFromOwner();
			});
		var echoes = new MinistryEchoes("@ bow|bows to $1.", "@ nod|nods.", "@ pause|pauses.",
			[new(8, "@ wait|waits."), new(18, "@ turn|turns to $1.")]);
		var start = f.Runtime.BeginMinistry(f.Scale, f.Subject, "attend", "patient", echoes: echoes);
		Assert.IsTrue(start.Success, start.Message);
		Assert.AreEqual(string.Empty, start.Message);
		var action = active;
		Assert.IsNotNull(action);
		Assert.IsTrue(((IActionEffect)action).HasOwnStopEmote);
		f.Elapse(TimeSpan.FromSeconds(ending == "late" ? 23 : 10), false);
		action.ExpireEffect();
		Assert.AreSame(action, timers.Single().Effect);
		Assert.AreEqual(TimeSpan.FromSeconds(ending == "late" ? 7 : 8), timers.Single().Duration);
		Assert.IsEmpty(registry.Invocations.Where(x => x.Method.Name == "TryComplete"));
		if (ending == "unconscious")
		{
			priest.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
			Assert.IsFalse(((IActionEffect)action).HasOwnStopEmote);
			priest.Raise(x => x.OnStateChanged += null, f.Subject);
		}
		else if (ending == "stop")
		{
			f.Subject.RemoveEffect(action);
			action.CancelEffect();
		}
		else if (ending != "late")
		{
			ordained = ending != "lost access";
			f.Elapse(TimeSpan.FromSeconds(8), false);
			timers[0].Fire();
			if (ordained) Assert.AreEqual(TimeSpan.FromSeconds(12), timers[1].Duration);
		}
		if (completions == 0) Assert.IsNull(active);
		f.Elapse(TimeSpan.FromSeconds(30), false);
		timers[^1].Fire();
		action.ExpireEffect();
		Assert.IsNull(active);
		Assert.HasCount(completions, registry.Invocations.Where(x => x.Method.Name == "TryComplete").ToList());
	}

	[TestMethod]
	public void Ministry_OfficeAloneCanAttendAnUnconsciousPatient_OnlyCompletionMarksThatCase()
	{
		using var f = new Fixture(registry: true);
		var ordained = false;
		InstallMinistries(f, () => ordained);
		var patient = f.AddActor(102);
		Mock.Get(patient).SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		var registry = f.World.As<IInfluenceMinistryRegistry>();
		var episode = "patient/102/crisis/A";
		var reason = "No longer eligible.";
		registry.Setup(x => x.TryBegin(f.Subject, "attend", patient, out episode, out reason)).Returns(true);
		registry.Setup(x => x.TryComplete(f.Subject, "attend", patient, episode,
			It.Is<string>(id => !string.IsNullOrWhiteSpace(id)), out reason)).Returns(true);
		InfluenceResult Begin(out Func<InfluenceResult>? finish) =>
			f.Runtime.PrepareMinistry(f.Scale, f.Subject, "attend", patient, out finish);
		Assert.IsFalse(Begin(out _).Success);
		Assert.IsEmpty(f.Runtime.SchoolRites(f.Subject, 5));
		ordained = true;
		Assert.AreEqual(2, f.Runtime.SchoolRites(f.Subject, 5).Count());
		Assert.IsEmpty(f.Subject.Capabilities);
		Assert.IsFalse(f.Runtime.RequestRite(f.Scale, "attend", f.Subject, patient, null, null, out _).Success);
		Assert.IsFalse(f.Runtime.PrepareMinistry(f.Scale, f.Subject, "attend", f.Subject, out _).Success);
		Assert.IsFalse(f.Runtime.PrepareMinistry(f.Scale, f.Subject, "remember", patient, out _).Success);
		Assert.IsEmpty(registry.Invocations.Where(x => x.Method.Name == "TryBegin"));
		var powerAllowed = false;
		bool Allowed(IPerceivable target) => ReferenceEquals(target, patient) && powerAllowed;
		Assert.IsFalse(f.Runtime.PrepareMinistry(f.Scale, f.Subject, "attend", patient, out _, Allowed).Success);
		Assert.IsEmpty(registry.Invocations.Where(x => x.Method.Name == "TryBegin"));
		powerAllowed = true;
		Assert.IsTrue(f.Runtime.PrepareMinistry(f.Scale, f.Subject, "attend", patient, out var blocked, Allowed).Success);
		powerAllowed = false;
		Assert.IsFalse(blocked!().Success);
		Assert.IsEmpty(registry.Invocations.Where(x => x.Method.Name == "TryComplete"));
		Assert.IsTrue(Begin(out var suspended).Success);
		ordained = false;
		Assert.IsFalse(suspended!().Success);
		ordained = true;
		Assert.IsTrue(Begin(out var departed).Success);
		f.Move(patient, f.AddSite(2));
		f.Move(patient, f.Room);
		Assert.IsFalse(departed!().Success);
		Assert.IsTrue(Begin(out var current).Success);
		Assert.IsEmpty(registry.Invocations.Where(x => x.Method.Name == "TryComplete"));
		Assert.IsTrue(current!().Success);
		Assert.IsFalse(current().Success);
		registry.Verify(x => x.TryComplete(f.Subject, "attend", patient, episode, It.IsAny<string>(), out reason),
			Times.Once);
		Assert.AreEqual(0m, f.Read().Earned);
	}

	[TestMethod]
	public void Ministry_RemainsMustStayInReach_AndTheRegistryCanRejectAnExpiredCase()
	{
		using var f = new Fixture(registry: true);
		InstallMinistries(f, () => true);
		var remains = Mock.Of<IGameItem>(x => x.Id == 37 && x.Location == f.Room);
		Mock.Get(f.Room).SetupGet(x => x.GameItems).Returns([remains]);
		var registry = f.World.As<IInfluenceMinistryRegistry>();
		var episode = "interment-17";
		var reason = "The case has changed.";
		registry.Setup(x => x.TryBegin(f.Subject, "remember", remains, out episode, out reason)).Returns(true);
		registry.Setup(x => x.TryComplete(f.Subject, "remember", remains, episode, It.IsAny<string>(), out reason))
			.Returns(false);
		InfluenceResult Begin(out Func<InfluenceResult>? finish) =>
			f.Runtime.PrepareMinistry(f.Scale, f.Subject, "remember", remains, out finish);
		Assert.IsTrue(Begin(out var missing).Success);
		Mock.Get(f.Room).SetupGet(x => x.GameItems).Returns([]);
		Assert.IsFalse(missing!().Success);
		Mock.Get(f.Room).SetupGet(x => x.GameItems).Returns([remains]);
		Assert.IsTrue(Begin(out var expired).Success);
		var refused = expired!();
		Assert.IsFalse(refused.Success);
		Assert.AreEqual(reason, refused.Message);
		registry.Verify(x => x.TryComplete(f.Subject, "remember", remains, episode, It.IsAny<string>(), out reason),
			Times.Once);
		registry.Verify(x => x.TryBegin(f.Subject, "remember", remains, out episode, out reason), Times.Exactly(2));
	}

	private static (IGameItem Item, IGameItem Receiver, Mock<IOutputHandler> Output) InstallDelivery(Fixture f)
	{
		var definition = new InfluenceDevotion(7, 3, 86400);
		definition.Deliveries[42] = new ServiceDelivery(900, [1], new() { [600] = 1 }, 1, 1800,
			"The store takes the delivery.", MakerOnly: true);
		var resource = Mock.Of<IMagicResource>(x => x.Id == 7 && x.IsServiceReserve &&
			x.ResourceCap(f.Subject) == 12);
		f.World.Setup(x => x.MagicResources.Get(7)).Returns(resource);
		f.World.Setup(x => x.Crafts.Get(42)).Returns(Mock.Of<ICraft>(x => x.Id == 42));
		f.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var product = Mock.Of<IGameItemProto>(x => x.Id == 900);
		f.World.Setup(x => x.ItemProtos.Get(900)).Returns(product);
		var receiver = Mock.Of<IGameItem>(x => x.Id == 600 && x.Location == f.Room);
		var item = Mock.Of<IGameItem>(x => x.Id == 21 && x.Prototype == product && x.ContainedIn == receiver);
		var output = new Mock<IOutputHandler>();
		Mock.Get(f.Subject).SetupGet(x => x.OutputHandler).Returns(output.Object);
		f.Start(InfluenceTemplates.Load("sanctity") with { Devotion = definition });
		return (item, receiver, output);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Delivery_InterruptedRecord_DoesNotInterruptHandlingOrPublishCredit(bool duringIssue)
	{
		using var f = new Fixture();
		var (item, receiver, output) = InstallDelivery(f);
		if (duringIssue) f.InterruptNextSave();
		f.Runtime.RecordProducts(42, f.Subject, [item]);
		if (!duringIssue) f.InterruptNextSave();
		f.Runtime.ReceiveDelivery(f.Subject, item, receiver);
		Assert.IsTrue(f.Scale.NeedsRepair);
		Assert.AreSame(receiver, item.ContainedIn);
		f.Runtime.ReceiveDelivery(f.Subject, item, receiver);
		using var db = f.Open();
		Assert.AreEqual(duringIssue ? 0 : 1, db.InfluenceReceipts.Count(x => x.Kind == "issue"));
		Assert.IsFalse(db.CharactersMagicResources.Any());
		Assert.IsFalse(db.InfluenceReceipts.Any(x => x.Kind == "service" || x.Kind == "completion"));
		output.Verify(x => x.Send("The store takes the delivery.", It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void Delivery_RequiresTheIssuedItemAtTheRightStore_AndSurvivesLostAcknowledgement()
	{
		using var f = new Fixture();
		var (item, receiver, output) = InstallDelivery(f);
		var other = Mock.Of<IGameItem>(x => x.Id == 601 && x.Location == f.Room);
		var work = new InfluenceWork(InfluenceWorkKind.Craft, 42, f.Room, f.Subject, Starting: true);
		Assert.IsTrue(f.Runtime.CheckWork(work).Allowed);
		Assert.IsFalse(f.Runtime.CheckWork(work with { Site = f.AddSite(4) }).Allowed);
		var visitor = f.AddActor(102);
		f.Runtime.ReceiveDelivery(f.Subject, item, receiver);
		Assert.IsFalse(f.Runtime.HasServed(f.Subject, "test"));
		f.Runtime.RecordProducts(42, f.Subject, [item]);
		f.Runtime.ReceiveDelivery(visitor, item, receiver);
		f.Runtime.ReceiveDelivery(f.Subject, item, other);
		Assert.IsFalse(f.Runtime.HasServed(visitor, "test"));
		Assert.IsFalse(f.Runtime.HasServed(f.Subject, "test"));
		f.LoseNextAcknowledgement();
		f.Runtime.ReceiveDelivery(f.Subject, item, receiver);
		Assert.IsTrue(f.Runtime.HasServed(f.Subject, "test"));
		f.Restart();
		Assert.IsTrue(f.Runtime.HasServed(f.Subject, "test"));
		Assert.IsFalse(f.Runtime.CheckWork(work).Allowed);
		f.Runtime.ReceiveDelivery(f.Subject, item, receiver);
		f.Elapse(TimeSpan.FromMinutes(31));
		Assert.IsTrue(f.Runtime.CheckWork(work).Allowed);
		f.Runtime.ReceiveDelivery(f.Subject, item, receiver);
		using var db = f.Open();
		Assert.AreEqual(1.0, db.CharactersMagicResources.Single().Amount);
		Assert.AreEqual(1, db.InfluenceReceipts.Count(x => x.Kind == "service"));
		Assert.AreEqual(1, db.InfluenceReceipts.Count(x => x.Kind == "completion"));
		output.Verify(x => x.Send("The store takes the delivery.", It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
	}

	[TestMethod]
	public void Hazard_CarriedAcrossTheBoundary_CreditsTheWholePartyOnceAfterRealArrival()
	{
		using var f = new Fixture();
		var rules = new InfluenceDevotion(7, 3, 86400)
		{
			Rescue = new ServiceRescue(-40, 0, WoundSeverity.Moderate, 3600, 86400, 3, "You reach safety.")
		};
		var resource = new Mock<IMagicResource>();
		resource.SetupGet(x => x.Id).Returns(7);
		resource.SetupGet(x => x.IsServiceReserve).Returns(true);
		resource.Setup(x => x.ResourceCap(It.IsAny<IHaveMagicResource>())).Returns(12);
		f.World.Setup(x => x.MagicResources.Get(7)).Returns(resource.Object);
		f.Start(InfluenceTemplates.Load("sanctity") with { Devotion = rules });
		var road = f.AddSite(2);
		var refuge = f.AddSite(3);
		f.Assign(f.Room, -90);
		f.Assign(road, -35);
		f.Assign(refuge, 15);
		var helper = f.AddActor(102);
		var casualty = f.AddActor(103, false);
		var bystander = f.AddActor(104);
		foreach (var worker in new[] { f.Subject, helper, bystander })
		{
			var mock = Mock.Get(worker);
			mock.SetupGet(x => x.Controller).Returns(Mock.Of<IController>());
			mock.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>(x => x.Id == worker.Id));
			mock.SetupGet(x => x.Identity).Returns(Mock.Of<ICharacterIdentity>(x =>
				x.Id == worker.Id && x.FocusedInstance == Mock.Of<ICharacterInstance>()));
			mock.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		}
		var injury = Mock.Of<IContinuousExposureWound>(x => x.Parent == casualty && x.ExposureKey == "hazard" &&
			x.RealTimeOfWound == RuntimeClock.UtcNow.AddDays(-2) && x.Severity == WoundSeverity.Severe);
		Mock.Get(casualty.Body).SetupGet(x => x.Wounds).Returns([injury]);
		void Expose(ExposureSourceKind kind, WoundSeverity before = WoundSeverity.Small) =>
			f.Runtime.RecordEnvironmentalInjury(casualty, injury, kind, before);
		Expose(ExposureSourceKind.Splash);
		Expose(ExposureSourceKind.Ground, WoundSeverity.Moderate);
		Assert.IsNull(f.Runtime.Snapshot(f.Scale, casualty).State.Service?.Injury);
		Expose(ExposureSourceKind.Ground);
		Assert.IsNotNull(f.Runtime.Snapshot(f.Scale, casualty).State.Service?.Injury);
		f.Runtime.Checkpoint();
		f.Restart();
		Assert.IsNotNull(f.Runtime.Snapshot(f.Scale, casualty).State.Service?.Injury);
		var movers = new[] { f.Subject, helper, casualty, bystander };
		foreach (var actor in movers) f.Move(actor, road);

		var drag = new Mock<IDragging>();
		drag.SetupGet(x => x.CharacterOwner).Returns(f.Subject);
		drag.SetupGet(x => x.Helpers).Returns([helper, bystander]);
		drag.SetupGet(x => x.Target).Returns(casualty);
		var movement = new Mock<IMovement>();
		movement.SetupGet(x => x.Exit).Returns(Mock.Of<IRoomExit>(x => x.Origin == road && x.Destination == refuge));
		movement.SetupGet(x => x.CharacterMovers).Returns(movers);
		movement.SetupGet(x => x.DragEffects).Returns([drag.Object]);
		movement.SetupGet(x => x.Draggers).Returns([f.Subject]);
		movement.SetupGet(x => x.Helpers).Returns([helper]);
		movement.SetupGet(x => x.Targets).Returns([casualty]);
		Assert.IsNull(f.Runtime.PrepareRescue(movement.Object), "An awake passenger is not a casualty.");
		Mock.Get(casualty).SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		var report = f.Runtime.PrepareRescue(movement.Object);
		Assert.IsNotNull(report);
		report();
		Assert.IsFalse(f.Runtime.HasServed(helper, "test"));
		foreach (var actor in movers) f.Move(actor, refuge);
		movement.SetupGet(x => x.Phase).Returns(MovementPhase.NewRoom);
		movement.SetupGet(x => x.Cancelled).Returns(true);
		report();
		Assert.IsFalse(f.Runtime.HasServed(f.Subject, "test"));
		movement.SetupGet(x => x.Cancelled).Returns(false);
		f.LoseNextAcknowledgement();
		report();
		report();
		Assert.IsTrue(f.Runtime.HasServed(f.Subject, "test"));
		Assert.IsTrue(f.Runtime.HasServed(helper, "test"));
		Assert.IsFalse(f.Runtime.HasServed(bystander, "test"));
		Assert.IsFalse(f.Runtime.HasServed(casualty, "test"));
		using var db = f.Open();
		Assert.AreEqual(1, db.InfluenceReceipts.Count(x => x.Kind == "rescue"));
		Assert.AreEqual(2, db.InfluenceReceipts.Count(x => x.Kind == "service"));
		CollectionAssert.AreEquivalent(new long[] { 101, 102 }, db.CharactersMagicResources
			.Where(x => x.Amount == 3).Select(x => x.CharacterId).ToArray());
		Mock.Get(casualty).SetupGet(x => x.State).Returns(CharacterState.Awake);
		f.Move(casualty, f.Room);
		Expose(ExposureSourceKind.Ground);
		Assert.IsNull(f.Runtime.Snapshot(f.Scale, casualty).State.Service?.Injury);
	}

	[TestMethod]
	public void Contact_BurnsAtTheThresholdBeforeTreatment_AndUnaidedContactNeverCleanses()
	{
		using var f = new Fixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 13);
		var vessel = f.Vessel(water, 40);
		var resource = Mock.Of<IMagicResource>(x => x.Id == 7 && x.IsServiceReserve);
		f.World.Setup(x => x.MagicResources.Get(7)).Returns(resource);
		var rules = InfluenceTemplates.Load("sanctity") with
		{
			Devotion = new InfluenceDevotion(7, 3, 86400)
			{
				Contact = new ServiceContact(13, -60, 10, 4, DamageType.Eldritch, "The water burns.", Enabled: true)
			}
		};
		rules.Rites["water"] = rules.Rites["water"] with { Available = true, Volume = 10, LiquidId = water.Id };
		var received = new List<double>();
		Mock.Get(f.Subject).SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var body = Mock.Get(f.Subject.Body);
		body.SetupGet(x => x.Bodyparts).Returns([Mock.Of<IExternalBodypart>(x => x.Id == 1)]);
		body.Setup(x => x.PassiveSufferDamage(It.IsAny<IDamage>())).Returns((IDamage d) =>
		{
			received.Add(d.DamageAmount);
			return Array.Empty<IWound>();
		});
		f.Start(rules);
		f.Set(f.Subject, 0, -59);
		f.Runtime.LiquidContact(f.Subject, water.Id, 5);
		Assert.IsEmpty(received);
		f.Set(f.Subject, -60, 0);
		f.Runtime.LiquidContact(f.Subject, water.Id, 5);
		Assert.AreEqual(2.0, received.Single());
		Assert.AreEqual(-60m, f.Read().Earned);
		Assert.IsFalse(f.Runtime.RequestRite(f.Scale, "water", f.Subject, f.Subject, vessel, null, out _).Success);

		f.Set(f.Subject, 0, -65);
		var offer = f.Runtime.RequestRite(f.Scale, "water", f.Subject, f.Subject, vessel, null, out var request);
		Assert.IsTrue(offer.Success, offer.Message);
		StringAssert.Contains(f.Runtime.TreatmentPreview(request!, f.Subject), "burns");
		Assert.AreEqual(1, received.Count);
		Assert.IsTrue(f.Runtime.Complete(request!).Success);
		Assert.IsTrue(f.Runtime.Complete(request!).Replay);
		Assert.AreEqual(-55m, f.Read().Exposure);
		CollectionAssert.AreEqual(new[] { 2.0, 4.0 }, received);
		Assert.AreEqual(1, f.Withdrawals.Count);
		Assert.IsTrue(f.Runtime.StopInjury(f.Scale, f.Subject.Id).Success);
		Assert.IsFalse(f.Runtime.ReactsToLiquid(water.Id));
		f.Restart();
		Assert.IsFalse(f.Runtime.ReactsToLiquid(water.Id));
		f.Set(f.Subject, 0, -65);
		f.Runtime.LiquidContact(f.Subject, water.Id, 10);
		Assert.AreEqual(2, received.Count);
	}

	[TestMethod]
	public void Convert_OnlyAnOpenPrescribedVesselOfPureWater_IsChangedWithoutCreatingVolume()
	{
		using var f = new Fixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 13);
		var product = Mock.Of<ILiquid>(x => x.Id == 14);
		var item = f.Vessel(water, 0.35);
		Mock.Get(item).SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 900));
		f.World.Setup(x => x.Liquids.Get(14)).Returns(product);
		var spell = new ServicePractice(11, 1, 3600, "Ready.", InputLiquidId: 13,
			OutputLiquidId: 14, Volume: 0.05, PreparationSeconds: 60, VesselPrototypeId: 900);
		Assert.IsFalse(InfluenceDose.Convert(f.Subject, item, spell with { VesselPrototypeId = 901 }, out _).Allowed);
		var vessel = (LiquidContainerGameItemComponent)item.GetItemType<ILiquidContainer>();
		Assert.IsTrue(InfluenceDose.Convert(f.Subject, item, spell, out var plan).Allowed);
		Assert.AreEqual(13, vessel.LiquidMixture.Instances.Single().Liquid.Id);
		using (var db = f.Open())
		{
			plan!.Write(db);
			db.SaveChanges();
		}
		plan!.Publish();
		plan.Notify();
		Assert.AreEqual(0.35, vessel.LiquidVolume, 1e-9);
		Assert.AreEqual(0.05, vessel.LiquidMixture.Instances.Single(x => x.Liquid == product).Amount, 1e-9);
		Assert.AreEqual(0.30, vessel.LiquidMixture.Instances.Single(x => x.Liquid == water).Amount, 1e-9);
		Assert.AreEqual(0, f.Withdrawals.Count);
		Assert.IsFalse(InfluenceDose.Convert(f.Subject, item, spell, out _).Allowed);
		using var fresh = f.Open();
		Assert.ThrowsExactly<InvalidOperationException>(() => plan.Write(fresh));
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
		var paid = f.Runtime.History(f.Scale, leader.Id).Single(x => x.Kind == "rite");
		Assert.AreEqual(traveller.Id, paid.CharacterId);
		Assert.AreEqual(75m, InfluenceJson.Read<InfluenceAudit>(paid.Details).OtherAfter?.Earned);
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
	public void LocalCatalogue_ExplainsGroundRefusalBeforeStartingOrQueuingWork()
	{
		using var f = new Fixture();
		var project = f.Local(42);
		typeof(EditableItem).GetProperty(nameof(Project.Status))!.SetValue(project, RevisionStatus.Current);
		var policy = new Mock<IFutureProg>();
		policy.Setup(x => x.Execute<bool?>(It.IsAny<object[]>())).Returns(true);
		typeof(Project).GetProperty(nameof(Project.CanInitiateProg))!.SetValue(project, policy.Object);
		var rules = InfluenceTemplates.Load("sanctity");
		rules.Work["farm"] = new InfluenceWorkRule(InfluenceWorkKind.LocalProject, 42, new(Min: 0), "Settle this plot first.");
		f.Start(rules);
		Assert.IsFalse(project.CanInitiateProject(f.Subject));
		Assert.AreEqual("Settle this plot first.", project.WhyCannotInitiateProject(f.Subject));
		f.Assign(f.Room, -10);
		Assert.IsFalse(project.CanInitiateProject(f.Subject));
		f.Assign(f.Room, 0);
		Assert.IsTrue(project.CanInitiateProject(f.Subject));
	}

	[TestMethod]
	public void ActiveWork_CannotAcquireOrLoseAServiceOutcomeRetrospectively()
	{
		using var f = new Fixture();
		var projects = new All<IActiveProject>();
		f.World.SetupGet(x => x.ActiveProjects).Returns(projects);
		var project = f.Job(102, f.Local(42));
		var service = InfluenceTemplates.Load("sanctity");
		service.Service["service"] = new InfluenceServiceWork(42, "bloodguilt", "restitution", 2.0);
		f.Start();
		projects.Add(project);
		Assert.ThrowsExactly<ArgumentException>(() => f.Change(service));
		projects.Clear();
		f.Change(service);
		projects.Add(project);
		Assert.ThrowsExactly<ArgumentException>(() => f.Change(InfluenceTemplates.Load("sanctity")));
		var copy = InfluenceJson.Read<InfluenceDefinition>(InfluenceJson.Write(service));
		f.Change(copy);
		Assert.IsTrue(f.Runtime.HasProjectOutcome(42));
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
		Assert.IsTrue(f.Runtime.HasProjectOutcome(42));
		Assert.IsFalse(f.Runtime.HasProjectOutcome(99));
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
		f.Focus(12);
		f.World.Setup(x => x.Liquids.Get(13)).Returns(Mock.Of<ILiquid>(x => x.Id == 13));
		rules.Settlements["camp"] = new InfluenceSettlement(42, new InfluenceRange(Max: -60), -30, 12, 13, 10);
		f.Start(rules);
		f.Assign(f.Room, -90);
		Assert.IsTrue(f.Runtime.HasProjectOutcome(42));
		Assert.IsTrue(f.Runtime.ClaimProject(first).Allowed);
		Assert.IsTrue(f.Runtime.ClaimProject(first).Allowed);
		Assert.IsFalse(f.Runtime.ClaimProject(second).Allowed);
		Assert.IsFalse(f.Runtime.FinishProject(second).Allowed);
		Assert.IsTrue(f.Runtime.CancelProject(first).Allowed);
		Assert.IsFalse(f.Runtime.ClaimProject(first).Allowed);
		Assert.IsTrue(f.Runtime.ClaimProject(second).Allowed);
		Assert.IsFalse(f.Runtime.Bind(f.Scale, [(f.Room, 4L)], new InfluenceSite(SiteBinding.Override, -30), 101, "skip").Success);
		f.Restart();
		Assert.IsTrue(f.Runtime.FinishProject(second).Allowed);
		Assert.IsTrue(f.Runtime.FinishProject(second).Allowed);
		Assert.IsFalse(f.Runtime.CancelProject(second).Allowed);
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
	public void Movement_AnnouncesReliefOnceOnlyOnTransferToSafety_NotOnLogoutOrAnotherDangerousRoom()
	{
		using var f = new Fixture();
		var output = new Mock<IOutputHandler>();
		var messages = new List<string>();
		output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
			.Callback<string, bool, bool>((line, _, _) => messages.Add(line));
		Mock.Get(f.Subject).SetupGet(x => x.OutputHandler).Returns(output.Object);
		var porch = f.AddSite(2);
		var chapel = f.AddSite(3);
		f.Start();
		f.Assign(porch, 60);
		f.Assign(chapel, 100, true);
		f.Set(f.Subject, 0, -60);
		var exit = f.Scale.Rules.Conflicts["rejection"].ExitMessage!;
		f.Move(f.Subject, porch);
		f.Move(f.Subject, chapel);
		Assert.IsFalse(messages.Contains(exit));
		f.Move(f.Subject, f.Room);
		f.Runtime.Refresh(f.Subject);
		Assert.AreEqual(1, messages.Count(x => x == exit));
		f.Move(f.Subject, chapel);
		f.Runtime.Leave(f.Subject, chapel);
		f.Elapse(TimeSpan.FromMinutes(2));
		f.Move(f.Subject, f.Room);
		Assert.AreEqual(1, messages.Count(x => x == exit));
	}

	[TestMethod]
	public void RecordOnlyConflict_RecordsOneTransitionWithoutWarningTimerOrBlockingMotion()
	{
		using var f = new Fixture();
		var sanctuary = f.AddSite(2);
		var rules = InfluenceTemplates.Load("sanctity");
		rules.Conflicts["rejection"] = rules.Conflicts["rejection"] with { RecordOnly = true };
		f.Start(rules);
		f.Assign(sanctuary, 100, true);
		f.Set(f.Subject, 0, -80);
		Assert.IsTrue(f.Runtime.CheckEntry(f.Subject, sanctuary).Allowed);
		f.Move(f.Subject, sanctuary);
		f.Elapse(TimeSpan.FromMinutes(6));
		f.Runtime.Refresh(f.Subject);
		Assert.AreEqual(-75m, f.Read().Present);
		Assert.AreEqual(0, f.Runtime.Snapshot(f.Scale, f.Subject).State.Danger.Count);
		var record = f.Runtime.History(f.Scale, f.Subject.Id).Single(x => x.Kind == "conflict");
		Assert.AreEqual(sanctuary.Id, record.RoomId);
		Assert.AreEqual("rejection", InfluenceJson.Read<InfluenceAudit>(record.Details).Reason);
		f.Change(InfluenceTemplates.Load("sanctity"));
		Assert.IsFalse(f.Runtime.CheckEntry(f.Subject, sanctuary).Allowed);
		Assert.AreEqual(20 * TimeSpan.TicksPerSecond, f.Runtime.Snapshot(f.Scale, f.Subject).State.Danger.Single().Value.Remaining);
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
		var last = 0.15 - 0.05 - 0.05;
		Assert.AreEqual(last, InfluenceDose.RequiredVolume(last, last, 0.05));
		Assert.AreEqual(0.1, InfluenceDose.RequiredVolume(0.1, Math.BitIncrement(0.05), 0.05));
		Assert.IsNull(InfluenceDose.RequiredVolume(0.1, 0.049999, 0.05));
		Assert.IsNull(InfluenceDose.RequiredVolume(0.1, 0.0, double.Epsilon));
		Assert.IsNull(InfluenceDose.RequiredVolume(50, 4.999, 5));
		Assert.IsNull(InfluenceDose.RequiredVolume(double.NaN, 50, 5));
		Assert.IsNull(InfluenceDose.RequiredVolume(5, 6, 1));
		Assert.IsNull(InfluenceDose.RequiredVolume(5, 1, 0));
	}

	[TestMethod]
	public void LostAcknowledgement_ReconcilesTheCommittedStateBeforeReturningOrReplaying()
	{
		using var f = new Fixture();
		f.Start();
		f.LoseNextAcknowledgement();
		Assert.IsTrue(f.Act("murder", "finding").Success);
		Assert.AreEqual(-15m, f.Read().Standing);
		Assert.IsTrue(f.Act("murder", "finding").Replay);
		f.LoseNextAcknowledgement();
		f.Assign(f.Room, -90);
		Assert.AreEqual(-90m, f.Runtime.Ground(f.Room, "test")!.Value.Durable);
		f.Elapse(TimeSpan.FromMinutes(10));
		f.LoseNextAcknowledgement();
		f.Runtime.Checkpoint();
		Assert.AreEqual(0, f.Runtime.Unsaved);
		Assert.IsTrue(f.Act("vow", "next").Success);
		f.Restart();
		Assert.AreEqual(-5m, f.Read().Standing);
		Assert.AreEqual(-7.5m, f.Read().Exposure);
		Assert.AreEqual(2, f.Runtime.History(f.Scale, f.Subject.Id).Count(x => x.Kind == "finding"));
	}

	[TestMethod]
	public void OldVersionsAfterDisconnect_DoNotProveRollbackOrAuthoriseAnImmediateRetry()
	{
		using var f = new Fixture();
		f.Start();
		f.Set(f.Subject, 8, 0);
		f.InterruptNextSave();
		Assert.ThrowsExactly<InvalidOperationException>(() => f.Act("murder", "unsettled"));
		Assert.IsTrue(f.Scale.NeedsRepair);
		Assert.IsFalse(f.Scale.Active);
		Assert.IsFalse(f.Act("murder", "unsettled").Success);
		Assert.IsFalse(f.Runtime.History(f.Scale, f.Subject.Id).Any(x => x.Incident == "unsettled"));
		f.Restart();
		Assert.AreEqual(8m, f.Read().Present);
	}

	[TestMethod]
	public void ConflictingSave_QuarantinesUntilReloadAndCannotOverwriteANewerRevision()
	{
		using var f = new Fixture();
		f.Start();
		f.Set(f.Subject, 1, 0);
		using (var db = f.Open())
		{
			var stored = db.CharacterInfluences.Single();
			stored.Revision++;
			stored.State = InfluenceJson.Write(new InfluenceState { Earned = 6 });
			db.SaveChanges();
		}
		Assert.ThrowsExactly<InvalidOperationException>(() => f.Act("murder", "conflict"));
		Assert.IsTrue(f.Scale.NeedsRepair);
		Assert.IsFalse(f.Scale.Active);
		Assert.IsNull(f.Runtime.Inspect(f.Subject, "test"));
		f.Restart();
		Assert.AreEqual(6m, f.Read().Standing);
	}

	[TestMethod]
	public void MalformedSavedParticipant_SuspendsOnlyItsScaleAndDoesNotPreventBoot()
	{
		using var f = new Fixture();
		var npc = f.AddActor(200, false);
		f.Start();
		f.Set(npc, -90, 0, "infernal");
		var other = f.Runtime.Create("guild", InfluenceTemplates.Load("reputation"), 101);
		Assert.IsTrue(f.Runtime.Revise(other, 1, other.Rules, true, false, 101, "test").Success);
		using (var db = f.Open())
		{
			db.CharacterInfluences.Single().State = "{broken";
			db.SaveChanges();
		}
		f.Restart();
		Assert.IsTrue(f.Scale.NeedsRepair);
		Assert.IsFalse(f.Scale.Active);
		Assert.IsNull(f.Runtime.Inspect(npc, "test"));
		Assert.AreEqual(50m, f.Runtime.Inspect(npc, "guild")!.Value.Earned);
		Assert.IsFalse(f.Runtime.Revise(f.Scale, f.Scale.Row.Revision, f.Scale.Rules, true, true, 101, "unsafe").Success);
	}

	[TestMethod]
	public void ExistingSecondBodyOutsideTheGlobalRoster_ContributesOnFirstEnableAndRestart()
	{
		using var f = new Fixture();
		var waste = f.AddSite(2);
		var other = new Mock<ICharacterInstance>();
		var identity = new Mock<ICharacterIdentity>();
		identity.SetupGet(x => x.Id).Returns(f.Subject.Id);
		identity.SetupGet(x => x.Instances).Returns([other.Object]);
		Mock.Get(f.Subject).SetupGet(x => x.Identity).Returns(identity.Object);
		other.SetupGet(x => x.Location).Returns(waste);
		other.SetupGet(x => x.Identity).Returns(identity.Object);
		other.SetupGet(x => x.State).Returns(CharacterState.Awake);
		other.SetupGet(x => x.IsEmbodied).Returns(true);
		other.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		other.SetupGet(x => x.Body).Returns(Mock.Of<IBody>(x => x.Id == 800));
		Mock.Get(waste).SetupGet(x => x.Characters).Returns([other.Object]);
		f.Start();
		f.Assign(waste, -90);
		f.Assign(f.Room, 100);
		Assert.AreEqual(2, f.Runtime.Occupied);
		f.Elapse(TimeSpan.FromMinutes(20));
		Assert.AreEqual(-15m, f.Read().Exposure);
		f.Runtime.Checkpoint();
		f.Restart();
		Assert.AreEqual(2, f.Runtime.Occupied);
		f.Elapse(TimeSpan.FromMinutes(20));
		Assert.AreEqual(-30m, f.Read(other.Object).Exposure);
		Assert.AreEqual(-30m, f.Read().Exposure);
		f.Set(f.Subject, 0, -60);
		Assert.AreEqual(1, f.Runtime.Snapshot(f.Scale, f.Subject).State.Danger.Count);
		Assert.IsTrue(f.Runtime.Snapshot(f.Scale, f.Subject).State.Danger.ContainsKey(f.Subject.Body.Id));
	}

	private sealed class VesselProto(IFuturemud world) : LiquidContainerGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto
		{
			Id = 90, Name = "test vessel", Type = "Liquid Container", Definition = "<Definition LiquidCapacity=\"100\" />",
			EditableItem = new MudSharp.Models.EditableItem { RevisionNumber = 1, RevisionStatus = 4 }
		}, world)
	{
		public void SetCallback(IFutureProg callback) => AdjustQuantityProg = callback;
	}

	[TestMethod]
	public void Ward_RevisionAndMeasuredCostPersistTogetherAndExpireOnIndependentClocks()
	{
		using var f = new Fixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 13);
		var vessel = f.Vessel(water, 40);
		var rules = InfluenceTemplates.Load("sanctity");
		rules.Rites["reliquary"] = rules.Rites["reliquary"] with
		{
			Available = true, Volume = 10, LiquidId = water.Id, DurationSeconds = 60, CooldownSeconds = 300
		};
		f.Start(rules);
		f.Assign(f.Room, -30);
		InfluenceResult Offer(out InfluenceService.Request? request) =>
			f.Runtime.RequestRite(f.Scale, "reliquary", f.Subject, f.Subject, vessel, null, out request);
		var preview = Offer(out var request);
		Assert.IsTrue(preview.Success, preview.Message);
		Assert.AreEqual(40, vessel.GetItemType<ILiquidContainer>().LiquidVolume);
		f.LoseNextAcknowledgement();
		Assert.IsTrue(f.Runtime.Complete(request!).Success);
		Assert.IsTrue(f.Runtime.Complete(request!).Replay);
		Assert.AreEqual(30, vessel.GetItemType<ILiquidContainer>().LiquidVolume);
		Assert.AreEqual(-10m, f.Runtime.Ground(f.Room, "test")!.Value.Effective);
		CollectionAssert.AreEqual(new object[] { vessel, 10.0, 30.0, f.Subject, "rite" }, f.Withdrawals.Single());
		f.Restart();
		f.Elapse(TimeSpan.FromMinutes(1));
		Assert.AreEqual(-30m, f.Runtime.Ground(f.Room, "test")!.Value.Effective);
		Assert.IsFalse(Offer(out _).Success);
		f.Elapse(TimeSpan.FromMinutes(4));
		Assert.IsTrue(Offer(out _).Success);
		Assert.AreEqual(30, vessel.GetItemType<ILiquidContainer>().LiquidVolume);
	}

	[TestMethod]
	public void Dedication_RequiresAFinishedClaimAndAnExactPureOfferingAndConsumesBothOnce()
	{
		using var f = new Fixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 13);
		var vessel = f.Vessel(water, 40);
		var focus = f.Focus(12);
		var project = f.Job(800, f.Local(42));
		var rules = InfluenceTemplates.Load("sanctity");
		rules.Settlements["camp"] = new InfluenceSettlement(42, new InfluenceRange(Max: -60), -30, 12, 13, 10);
		f.Start(rules);
		f.Assign(f.Room, -65);
		Assert.IsTrue(f.Runtime.ClaimProject(project).Allowed);
		InfluenceOffering Offer(double amount) => f.Runtime.Offer(f.Subject, focus, vessel, amount)!;
		Assert.IsNull(Offer(10).Liquid);
		Assert.IsTrue(f.Runtime.FinishProject(project).Allowed);
		Assert.IsNull(Offer(9).Liquid);
		Assert.IsNull(Offer(11).Liquid);
		var container = vessel.GetItemType<ILiquidContainer>();
		Assert.AreEqual(40, container.LiquidVolume);
		var saved = container.LiquidMixture;
		container.LiquidMixture = new LiquidMixture(
			[new LiquidInstance { Liquid = water, Amount = 20 },
				new LiquidInstance { Liquid = Mock.Of<ILiquid>(x => x.Id == 14), Amount = 20 }], f.World.Object);
		Assert.IsNull(Offer(10).Liquid);
		container.LiquidMixture = saved;
		f.LoseNextAcknowledgement();
		var poured = Offer(10);
		Assert.IsNotNull(poured.Liquid, poured.Message);
		Assert.AreEqual(10, poured.Liquid.TotalVolume);
		Assert.AreEqual(30, container.LiquidVolume);
		Assert.IsNull(Offer(10).Liquid);
		f.Restart();
		Assert.AreEqual(-30m, f.Runtime.Ground(f.Room, "test")!.Value.Durable);
		Assert.IsNull(f.Scale.Sites[f.Room.Id].Data.Claim);
		Assert.IsNull(Offer(10).Liquid);
		Assert.IsTrue(f.Runtime.FinishProject(project).Allowed);
		Assert.AreEqual(1, f.Runtime.History(f.Scale, null).Count(x => x.Kind == "seal"));
		CollectionAssert.AreEqual(new object[] { vessel, 10.0, 30.0, f.Subject, "libate" }, f.Withdrawals.Single());
		using var db = f.Open();
		var contents = (LiquidContainerGameItemComponent)container;
		Assert.AreEqual(contents.PreparedDefinition(contents.LiquidMixture), db.GameItemComponents.Single().Definition);
	}

	[TestMethod]
	public void Treatment_DilutionChangesTheProposedCost_RequiresFreshConsentAndDebitsOnce()
	{
		using var f = new Fixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 13);
		var vessel = f.Vessel(water, 40);
		var rules = InfluenceTemplates.Load("sanctity");
		rules.Rites["water"] = rules.Rites["water"] with { Available = true, Volume = 10, LiquidId = water.Id };
		f.Start(rules);
		f.Set(f.Subject, 0, -20);
		InfluenceResult Offer(out InfluenceService.Request? request) =>
			f.Runtime.RequestRite(f.Scale, "water", f.Subject, f.Subject, vessel, null, out request);
		Assert.IsTrue(Offer(out var first).Success);
		Assert.AreEqual(10.0, first!.Withdrawal);
		var container = (LiquidContainerGameItemComponent)vessel.GetItemType<ILiquidContainer>();
		container.LiquidMixture = new LiquidMixture(
			[new LiquidInstance { Liquid = water, Amount = 20 },
				new LiquidInstance { Liquid = Mock.Of<ILiquid>(x => x.Id == 14), Amount = 20 }], f.World.Object);
		using (var db = f.Open())
		{
			db.GameItemComponents.Single().Definition = container.PreparedDefinition(container.LiquidMixture);
			db.SaveChanges();
		}
		Assert.IsFalse(f.Runtime.Complete(first).Success);
		Assert.AreEqual(0, f.Withdrawals.Count);
		Assert.AreEqual(40, container.LiquidVolume);
		Assert.AreEqual(-20m, f.Read().Exposure);
		var terms = Offer(out var second);
		Assert.IsTrue(terms.Success, terms.Message);
		Assert.AreEqual(20.0, second!.Withdrawal);
		StringAssert.Contains(terms.Message, "draw 20");
		Assert.IsTrue(f.Runtime.Complete(second).Success);
		Assert.IsTrue(f.Runtime.Complete(second).Replay);
		Assert.AreEqual(-10m, f.Read().Exposure);
		Assert.AreEqual(20, container.LiquidVolume);
		CollectionAssert.AreEqual(new object[] { vessel, 20.0, 20.0, f.Subject, "rite" }, f.Withdrawals.Single());
	}

	[TestMethod]
	public void Treatment_WithAChangedVesselDoesNotDebitTheSubjectOrStartACooldown()
	{
		using var f = new Fixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 13);
		var vessel = f.Vessel(water, 40);
		var rules = InfluenceTemplates.Load("sanctity");
		rules.Rites["water"] = rules.Rites["water"] with { Available = true, Volume = 10, LiquidId = water.Id };
		f.Start(rules);
		f.Set(f.Subject, 0, -20);
		var preview = f.Runtime.RequestRite(f.Scale, "water", f.Subject, f.Subject, vessel, null, out var request);
		Assert.IsTrue(preview.Success, preview.Message);
		using (var db = f.Open())
		{
			db.GameItemComponents.Single().Definition = "<Definition><NoLiquid/></Definition>";
			db.SaveChanges();
		}
		Assert.ThrowsExactly<InvalidOperationException>(() => f.Runtime.Complete(request!));
		Assert.AreEqual(0, f.Withdrawals.Count);
		Assert.AreEqual(40, vessel.GetItemType<ILiquidContainer>().LiquidVolume);
		Assert.AreEqual(-20m, f.Read().Exposure);
		Assert.IsTrue(f.Runtime.Snapshot(f.Scale, f.Subject).State.Ready("rite/water"));
		Assert.IsFalse(f.Runtime.History(f.Scale, f.Subject.Id).Any(x => x.Kind == "rite"));
	}
}
