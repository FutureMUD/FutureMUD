#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class SurgicalVisit
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IHospital> Hospital { get; } = new();
		public Mock<IHospitalService> Service { get; } = new();
		public Mock<IRoom> Theatre { get; } = Room(701, "Theatre");
		public Mock<IRoom> Reception { get; } = Room(702, "Reception");
		public Mock<INPC> Doctor { get; }
		public Mock<ICharacter> Patient { get; }
		public Mock<IBody> PatientBody { get; } = new();
		public Mock<IBody> DoctorBody { get; } = new();
		public IKnowledge Knowledge { get; } = Mock.Of<IKnowledge>(x => x.Id == 2);
		public IBodypart Site { get; } = SitePart(1, "chest");
		public IBodypart Other { get; } = SitePart(2, "abdomen");
		public IBodypart Limb { get; } = SitePart(3, "hand", false);
		public List<IGameItem> Stock { get; } = [];
		public List<SurgeryFinalisationRequired> OpenSites { get; } = [];
		public ISurgicalProcedure Procedure { get; }
		public IGameItem Instrument { get; }
		public IGameItem Pack { get; }

		public SurgicalVisit(bool closure = false, bool bound = true, bool tools = true)
		{
			SetupAvailableMedicalEmployee(Hospital);
			Hospital.SetupGet(x => x.EmploymentRegister).Returns(Mock.Of<IEmploymentRegister>());
			Doctor = Mock.Get((INPC)Hospital.Object.EmploymentContracts.Single().Employee);
			Doctor.SetupGet(x => x.Location).Returns(Reception.Object);
			Doctor.SetupGet(x => x.Body).Returns(DoctorBody.Object);
			DoctorBody.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			Doctor.SetupGet(x => x.Gameworld).Returns(World.Object);
			Doctor.SetupGet(x => x.Knowledges).Returns([Knowledge]);
			var hand = Mock.Of<IGrab>();
			DoctorBody.SetupGet(x => x.HoldLocs).Returns([hand]);
			DoctorBody.Setup(x => x.CanUseBodypart(hand)).Returns(CanUseBodypartResult.CanUse);
			Patient = Character(90, "Patient", gameworld: World.Object);
			Patient.SetupGet(x => x.State).Returns(CharacterState.Awake);
			Patient.SetupGet(x => x.Location).Returns(Reception.Object);
			Patient.SetupGet(x => x.Body).Returns(PatientBody.Object);
			Patient.Setup(x => x.EffectsOfType<ISurgeryFinalisationRequiredEffect>()).Returns(() => OpenSites);
			Patient.Setup(x => x.EffectsOfType<SurgeryFinalisationRequired>()).Returns(() => OpenSites);
			Patient.Setup(x => x.CombinedEffectsOfType<SurgeryFinalisationRequired>()).Returns(() => OpenSites);
			PatientBody.SetupGet(x => x.Bodyparts).Returns([Limb, Site, Other]);
			PatientBody.SetupGet(x => x.ExposedBodyparts).Returns([Limb, Site, Other]);
			PatientBody.Setup(x => x.GetTargetBodypart(It.IsAny<string>()))
			           .Returns((string keyword) => PatientBody.Object.Bodyparts.FirstOrDefault(x => x.Name == keyword)!);
			var body = BodyPrototype().Object;
			Mock.Get(body).SetupGet(x => x.Id).Returns(1);
			PatientBody.SetupGet(x => x.Prototype).Returns(body);
			Hospital.SetupGet(x => x.Gameworld).Returns(World.Object);
			Hospital.SetupGet(x => x.IsTrading).Returns(true);
			Hospital.SetupGet(x => x.OperatingTheatres).Returns([Theatre.Object]);
			Hospital.SetupGet(x => x.WaitingRooms).Returns([Reception.Object]);
			Hospital.SetupGet(x => x.Locations).Returns([Theatre.Object, Reception.Object]);
			Theatre.SetupGet(x => x.GameItems).Returns(Stock);
			Theatre.Setup(x => x.CanGetAccess(It.IsAny<IGameItem>(), It.IsAny<ICharacter>())).Returns(true);
			Theatre.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns(Stock);
			DoctorBody.Setup(x => x.CanGet(It.IsAny<IGameItem>(), It.IsAny<int>(), It.IsAny<ItemCanGetIgnore>())).Returns(true);
			var tool = Mock.Of<ITag>(x => x.Id == 101 && x.Name == "Instrument");
			var pack = Mock.Of<ITag>(x => x.Id == 102 && x.Name == "Pack");
			World.SetupGet(x => x.Tags).Returns(new All<ITag> { tool, pack });
			World.SetupGet(x => x.Knowledges).Returns(new All<IKnowledge> { Knowledge });
			World.SetupGet(x => x.Traits).Returns(new All<ITraitDefinition>());
			World.SetupGet(x => x.BodyPrototypes).Returns(new All<IBodyPrototype> { body });
			World.SetupGet(x => x.BodypartPrototypes).Returns(new All<IBodypart> { Site, Other, Limb });
			World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
			Instrument = Supply(50, tool);
			Pack = Supply(51, pack);
			Stock.AddRange([Instrument, Pack]);
			var model = new MudSharp.Models.SurgicalProcedure
			{
				Id = 4, Name = closure ? "Closure" : "Exploration", ProcedureName = closure ? "Closure" : "Exploration",
				KnowledgeRequiredId = Knowledge.Id, TargetBodyTypeId = body.Id,
				ProcedureBeginEmote = "@ begin|begins treating $1.", ProcedureGerund = "treating",
				Definition = """<Definition><Parts forbidden="true" /></Definition>"""
			};
			// Load out of sequence to exercise the saved phase numbers.
			model.SurgicalProcedurePhases.Add(new MudSharp.Models.SurgicalProcedurePhase
			{
				PhaseNumber = closure ? 1 : 2, PhaseEmote = "@ finish|finishes treating $1.", BaseLengthInSeconds = 10,
				InventoryActionPlan = tools ? """<Plan><Action state="consumed" tag="102" quantity="1" /></Plan>""" : ""
			});
			if (!closure)
			{
				model.SurgicalProcedurePhases.Add(new MudSharp.Models.SurgicalProcedurePhase
				{
					PhaseNumber = 1, PhaseEmote = "@ prepare|prepares $1.", BaseLengthInSeconds = 10,
					InventoryActionPlan = tools ? """<Plan><Action state="held" tag="101" quantity="1" /></Plan>""" : ""
				});
			}

			Procedure = closure ? new InvasiveProcedureFinalisation(model, World.Object) : new ExploratorySurgery(model, World.Object);
			World.SetupGet(x => x.SurgicalProcedures).Returns(new All<ISurgicalProcedure> { Procedure });
			Service.SetupGet(x => x.IsActive).Returns(true);
			Service.SetupGet(x => x.RequiredEquipment).Returns([]);
			Service.SetupGet(x => x.Hospital).Returns(Hospital.Object);
			Service.SetupGet(x => x.ProcedureParameters).Returns(string.Empty);
			Hospital.SetupGet(x => x.SupplyRooms).Returns([]);
			Service.SetupGet(x => x.PreferOperatingTheatre).Returns(true);
			Service.SetupGet(x => x.ServiceType).Returns(closure
				? HospitalServiceType.InvasiveProcedureFinalisation : HospitalServiceType.ExploratorySurgery);
			Service.SetupGet(x => x.SurgicalProcedure).Returns(bound ? Procedure : null);
			if (closure)
			{
				OpenSites.Add(new SurgeryFinalisationRequired(Patient.Object, Site, Difficulty.Normal));
				Patient.SetupGet(x => x.IsHelpless).Returns(true);
			}
		}

		private static IBodypart SitePart(long id, string name, bool hasOrgans = true)
		{
			var part = new Mock<IBodypart>();
			part.SetupGet(x => x.Name).Returns(name);
			part.SetupGet(x => x.Id).Returns(id);
			part.SetupGet(x => x.IdHasBeenRegistered).Returns(true);
			part.Setup(x => x.ToString()).Returns($"Bodypart {name} - {id}");
			part.Setup(x => x.FullDescription()).Returns(name);
			part.Setup(x => x.CountsAs(It.IsAny<IBodypart>())).Returns((IBodypart other) => other == part.Object);
			part.SetupGet(x => x.Organs).Returns(hasOrgans ? [Mock.Of<IOrganProto>()] : []);
			return part.Object;
		}

		private IGameItem Supply(long id, ITag tag)
		{
			var item = Item(id, tag.Name, [Theatre.Object], [tag]);
			item.SetupGet(x => x.Location).Returns(Theatre.Object);
			item.SetupGet(x => x.Gameworld).Returns(World.Object);
			item.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			item.Setup(x => x.IsA(tag)).Returns(true);
			item.Setup(x => x.IsItemType<IHoldable>()).Returns(true);
			item.Setup(x => x.GetItemType<IHoldable>()).Returns(Mock.Of<IHoldable>(x => x.IsHoldable));
			item.Setup(x => x.CanGet(It.IsAny<int>(), It.IsAny<ItemCanGetIgnore>())).Returns(ItemGetResponse.CanGet);
			Theatre.Setup(x => x.CanGet(item.Object, Doctor.Object)).Returns(true);
			return item.Object;
		}

		public HospitalServiceAvailabilityResult Book(string? parameters = "chest") =>
			HospitalServiceAvailability.Evaluate(Hospital.Object, Service.Object, Patient.Object, Patient.Object, parameters);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalSurgery_ResolvedSiteUsesPatientPartWithoutParsingDiagnosticText(bool closure)
	{
		var visit = new SurgicalVisit(closure, tools: false);
		var procedure = visit.Procedure;
		var doctor = visit.Doctor.Object;
		var patient = visit.Patient.Object;
		Assert.IsTrue(procedure.CanPerformProcedure(doctor, patient, "chest"));
		Assert.AreSame(visit.Site, procedure.TargetBodypart(doctor, patient, visit.Site));
		Assert.IsTrue(procedure.CanPerformProcedure(doctor, patient, visit.Site));
		Assert.IsFalse(procedure.CanPerformProcedure(doctor, patient, Mock.Of<IBodypart>()));
		Assert.IsFalse(procedure.CanPerformProcedure(doctor, patient, visit.Limb));
		Assert.IsFalse(procedure.CanPerformProcedure(doctor, patient, "absent"));
	}

	[TestMethod]
	[DataRow(false, true)]
	[DataRow(false, false)]
	[DataRow(true, true)]
	[DataRow(true, false)]
	public void HospitalSurgery_UsesTheatreStockAndCorrectSiteWithoutMovingDoctorOrTakingSupplies(bool closure, bool bound)
	{
		var visit = new SurgicalVisit(closure, bound);
		var available = visit.Book();
		Assert.IsTrue(available.Available, available.Reason);
		Assert.IsTrue(visit.Book(null).Available);
		Assert.AreSame(visit.Reception.Object, visit.Doctor.Object.Location);
		Assert.AreEqual(2, visit.Stock.Count);
		Assert.IsFalse(visit.Book("missing").Available);
		Assert.IsFalse(visit.Book("hand").Available);
		Assert.IsFalse(visit.Book("chest abdomen").Available);
		if (closure)
		{
			Assert.IsFalse(visit.Book("abdomen").Available);
			visit.OpenSites.Clear();
			Assert.IsFalse(visit.Book().Available);
			Assert.IsFalse(visit.Book(null).Available);
			return;
		}

		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Instrument.Id));
		Assert.IsFalse(visit.Book().Available);
		visit.Stock.Add(visit.Instrument);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Pack.Id));
		visit.Reception.SetupGet(x => x.GameItems).Returns([visit.Pack]);
		Assert.IsFalse(visit.Book().Available);
		visit.Stock.Add(visit.Pack);
		visit.Doctor.SetupGet(x => x.Knowledges).Returns([]);
		Assert.IsFalse(visit.Book().Available);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalSurgery_ClosureExplainsTemporaryMovementAndCanBeRetriedWhenStationary(bool doctorMoving)
	{
		var visit = new SurgicalVisit(closure: true);
		var moving = true;
		var movement = Mock.Of<IMovement>();
		visit.Doctor.SetupGet(x => x.Movement).Returns(() => moving && doctorMoving ? movement : null!);
		visit.Patient.SetupGet(x => x.Movement).Returns(() => moving && !doctorMoving ? movement : null!);

		var refused = visit.Book();
		Assert.IsFalse(refused.Available);
		StringAssert.Contains(refused.Reason, doctorMoving ? "doctor is moving" : "patient is moving");
		StringAssert.Contains(refused.Reason, "Try again");
		moving = false;
		var available = visit.Book();
		Assert.IsTrue(available.Available, available.Reason);
		Assert.AreSame(visit.Site, available.Surgery!.Site);
		Assert.HasCount(1, visit.OpenSites);
		Assert.HasCount(2, visit.Stock);
	}

	[TestMethod]
	public void HospitalSurgery_ClosureNeedsAnEligiblePatientOrConfiguredAnesthesia()
	{
		var visit = new SurgicalVisit(closure: true);
		visit.Patient.SetupGet(x => x.IsHelpless).Returns(false);
		Assert.IsFalse(visit.Book().Available);
		var drug = new Mock<IDrug>();
		visit.Service.SetupGet(x => x.AnesthesiaDrug).Returns(drug.Object);
		Assert.IsFalse(visit.Book().Available);
		drug.SetupGet(x => x.DrugTypes).Returns([DrugType.Anesthesia]);
		drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Injected);
		drug.Setup(x => x.IntensityForType(DrugType.Anesthesia)).Returns(1.0);
		Assert.IsTrue(visit.Book().Available);
		visit.OpenSites.Clear();
		Assert.IsFalse(visit.Book().Available);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalSurgery_PaidSelectionSurvivesDefaultChangesButCannotSwitchSiteOrProcedure(bool closure)
	{
		var visit = new SurgicalVisit(closure, tools: false);
		var booked = visit.Book(null).Surgery!;
		Assert.AreSame(visit.Site, booked.Site);
		Assert.AreSame(visit.Theatre.Object, booked.Location);
		visit.Service.SetupGet(x => x.ProcedureParameters).Returns("abdomen");
		visit.Doctor.SetupGet(x => x.Location).Returns(booked.Location);
		visit.Patient.SetupGet(x => x.Location).Returns(booked.Location);

		bool Start(string parameters, out HospitalSurgicalPlan? plan) =>
			HospitalSurgicalPlan.TrySelect(visit.Doctor.Object, visit.Patient.Object, visit.Service.Object,
				parameters, booked.Location, true, out plan, out _);

		Assert.IsTrue(Start(booked.Parameters, out var reloaded));
		Assert.AreSame(visit.Site, reloaded!.Site);
		Assert.AreSame(booked.Procedure, reloaded.Procedure);
		Assert.IsFalse(Start("hospital-site-v1:999:1", out _));
		Assert.IsFalse(Start("hospital-site-v1:4:unknown", out _));
		if (closure)
		{
			visit.OpenSites.Clear();
			visit.OpenSites.Add(new SurgeryFinalisationRequired(visit.Patient.Object, visit.Other, Difficulty.Easy));
		}
		else
		{
			visit.PatientBody.SetupGet(x => x.Bodyparts).Returns([visit.Other]);
		}

		Assert.IsFalse(Start(booked.Parameters, out _));
		Assert.IsTrue(Start("abdomen", out _), "A fresh request could still select the other eligible site.");
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalSurgery_ConsentNamesAutomaticSiteAndRejectsChangedChoiceBeforeCharging(bool change)
	{
		using var fixture = new HospitalConsentFixture();
		var visit = new SurgicalVisit(tools: false);
		var doctor = Mock.Get((INPC)fixture.Hospital.Object.EmploymentContracts.Single().Employee);
		doctor.SetupGet(x => x.Body).Returns(visit.DoctorBody.Object);
		doctor.SetupGet(x => x.Knowledges).Returns([visit.Knowledge]);
		fixture.Hospital.SetupGet(x => x.OperatingTheatres).Returns([visit.Theatre.Object]);
		fixture.Hospital.SetupGet(x => x.Locations).Returns([fixture.Reception.Object, visit.Theatre.Object]);
		fixture.Patient.SetupGet(x => x.Body).Returns(visit.PatientBody.Object);
		fixture.Service.SetupGet(x => x.PreferOperatingTheatre).Returns(true);
		fixture.Service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.ExploratorySurgery);
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(visit.Procedure);
		fixture.Service.SetupGet(x => x.Name).Returns("Exploration");
		fixture.Hospital.Setup(x => x.ServiceByIdOrName("Exploration")).Returns(fixture.Service.Object);
		fixture.Command("hospital request Exploration for patient debt");
		Assert.HasCount(1, fixture.Offers, string.Join("\n", fixture.PayerOutput));
		var proposal = fixture.Offers.Single().Proposal;
		StringAssert.Contains(proposal.Describe(fixture.Patient.Object).StripANSIColour(), "Exploration on the chest");
		fixture.AssertNoBooking();
		if (change)
		{
			visit.PatientBody.SetupGet(x => x.Bodyparts).Returns([visit.Other]);
		}

		proposal.Accept();
		if (change)
		{
			fixture.AssertNoBooking();
			return;
		}

		Assert.HasCount(1, fixture.Requests, string.Join("\n", fixture.PayerOutput));
		var request = fixture.Requests.Single();
		Assert.AreEqual(visit.Theatre.Object.Id, request.OperatingTheatreRoomId);
		Assert.AreEqual("hospital-site-v1:4:1", request.ProcedureParameters);
		Assert.AreEqual(12M, request.DebtCharged);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalSurgery_ConfiguredLengthsApplyToTheFirstAndEverySubsequentPhase(bool singlePhase)
	{
		var visit = new SurgicalVisit(closure: singlePhase, tools: false);
		visit.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var procedure = visit.Procedure;
		var doctor = visit.Doctor.Object;
		Assert.IsTrue(procedure.BuildingCommand(doctor, new StringStack("phase 1 length 7")));
		if (!singlePhase)
		{
			Assert.IsTrue(procedure.BuildingCommand(doctor, new StringStack("phase 2 length 23")));
		}

		SurgicalProcedureEffect? scheduled = null;
		visit.Doctor.Setup(x => x.AddEffect(It.IsAny<SurgicalProcedureEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, duration) =>
			{
				scheduled = (SurgicalProcedureEffect)effect;
				Assert.AreEqual(TimeSpan.FromSeconds(7), duration);
			});
		procedure.PerformProcedure(doctor, visit.Patient.Object, visit.Site);
		Assert.IsNotNull(scheduled);
		Assert.AreEqual(singlePhase ? 1 : 2, scheduled.FireOnCount);
		Assert.IsTrue(procedure.BuildingCommand(doctor, new StringStack("phase 1 length 18")));
		if (singlePhase)
		{
			Assert.IsEmpty(scheduled.TimesBetweenTicks);
		}
		else
		{
			Assert.IsTrue(procedure.BuildingCommand(doctor, new StringStack("phase 2 length 9")));
			Assert.AreEqual(TimeSpan.FromSeconds(23), scheduled.TimesBetweenTicks.Single(),
				"Changing a definition must not retime a procedure already under way.");
		}
	}

	[TestMethod]
	public void HospitalSurgery_BuilderCanRetimeWithoutDeletingPhaseRequirements()
	{
		var visit = new SurgicalVisit();
		visit.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var doctor = visit.Doctor.Object;
		var phase = visit.Procedure.Phases.First();
		var plan = phase.InventoryPlanTemplate;
		var emote = phase.PhaseEmote;
		Assert.IsNotNull(plan);
		Assert.IsTrue(visit.Procedure.BuildingCommand(doctor, new StringStack("phase 1 length 20")));
		foreach (var invalid in new[] { "", "-1", "0", "NaN", "Infinity", "1e30", "invalid" })
		{
			Assert.IsFalse(visit.Procedure.BuildingCommand(doctor, new StringStack($"phase 1 length {invalid}")));
			Assert.IsFalse(visit.Procedure.BuildingCommand(doctor, new StringStack($"phase add {invalid} @ pause|pauses.")));
		}

		Assert.IsFalse(visit.Procedure.BuildingCommand(doctor, new StringStack("phase 1 length 11 extra")));
		Assert.HasCount(2, visit.Procedure.Phases);
		Assert.AreSame(phase, visit.Procedure.Phases.First());
		Assert.AreEqual(TimeSpan.FromSeconds(20), phase.BaseLength);
		Assert.AreSame(plan, phase.InventoryPlanTemplate);
		Assert.AreEqual(emote, phase.PhaseEmote);
	}

	[TestMethod]
	public void HospitalSurgery_MissingPhaseSupplyRaisesOneAbortAfterOpeningTheSite()
	{
		var visit = new SurgicalVisit();
		Assert.AreSame(visit.Site, visit.Book().Surgery!.Site);
		StringAssert.Contains(visit.Procedure.Phases.First().PhaseEmote, "prepare");
		var doctor = visit.Doctor.Object;
		var patient = visit.Patient.Object;
		visit.Patient.Setup(x => x.AddEffect(It.IsAny<IEffect>(), TimeSpan.FromSeconds(600)))
			.Callback<IEffect, TimeSpan>((e, _) => visit.OpenSites.Add((SurgeryFinalisationRequired)e));
		var procedure = (SurgicalProcedureEffect)visit.Procedure.GetActionEffect(doctor, patient, visit.Site);
		var effects = new List<IEffect> { procedure, Mock.Of<IEffect>() };
		visit.Doctor.SetupGet(x => x.Effects).Returns(effects);
		visit.Doctor.Setup(x => x.RemoveEffect(procedure, false)).Callback(() => effects.Remove(procedure));
		var calls = 0;
		procedure.OnProcedureResolved = (effect, completed, result) =>
		{
			calls++;
			Assert.IsFalse(completed);
			Assert.AreEqual(Outcome.NotTested, result.Outcome);
			Assert.AreSame(visit.Site, visit.OpenSites.Single().Bodypart);
			StringAssert.Contains(effect.InterruptionReason, "supplies");
		};

		// No instrument is available in this room when the phase actually fires.
		procedure.ExpireEffect();
		procedure.RemovalEffect();
		Assert.AreEqual(1, calls);
		Assert.HasCount(1, effects);
		Assert.HasCount(1, visit.OpenSites);
		visit.Doctor.Verify(x => x.RemoveEffect(procedure, false), Times.Once);
	}

	[TestMethod]
	public void HospitalSurgery_MajorFailureKeepsSameSiteAndDifficultyAcrossSaveThenRetryClosesOnlyThatSite()
	{
		var visit = new SurgicalVisit(closure: true);
		var doctor = visit.Doctor.Object;
		var patient = visit.Patient.Object;
		var site = visit.OpenSites.Single();
		visit.OpenSites.Add(new SurgeryFinalisationRequired(patient, visit.Other, Difficulty.Easy));
		var request = new Mock<IHospitalServiceRequest>();
		request.SetupGet(x => x.Patient).Returns(patient);
		request.SetupGet(x => x.Service).Returns(visit.Service.Object);
		request.SetupGet(x => x.ProcedureParameters).Returns(visit.Book().Surgery!.Parameters);
		visit.Procedure.CompleteProcedure(doctor, patient,
			CheckOutcome.SimpleOutcome(visit.Procedure.Check, Outcome.MajorFail), visit.Site);
		Assert.AreEqual(Difficulty.Normal.StageUp(1), site.Difficulty);
		Assert.HasCount(2, visit.OpenSites);
		StringAssert.Contains(HospitalSurgicalPlan.SiteStatus(request.Object, reportClosed: true), "still required on the chest");
		var xml = site.SaveToXml(new Dictionary<IEffect, TimeSpan> { [site] = TimeSpan.FromSeconds(510) });
		Assert.AreEqual("510000", xml.Element("Remaining")!.Value);
		var reloaded = new SurgeryFinalisationRequired(xml, patient);
		Assert.AreSame(visit.Site, reloaded.Bodypart);
		Assert.AreEqual(Difficulty.Normal, reloaded.OriginalDifficulty);
		Assert.AreEqual(site.Difficulty, reloaded.Difficulty);
		visit.OpenSites[0] = reloaded;
		visit.Patient.Setup(x => x.RemoveEffect(reloaded, false)).Callback(() => visit.OpenSites.Remove(reloaded));
		var strategy = new Mock<IHealthStrategy>();
		var wound = new Mock<IWound>();
		wound.SetupAllProperties();
		visit.PatientBody.SetupGet(x => x.HealthStrategy).Returns(strategy.Object);
		strategy.Setup(x => x.GetSeverityCeiling(It.IsAny<WoundSeverity>())).Returns(5);
		strategy.Setup(x => x.SufferDamage(patient, It.IsAny<IDamage>(), visit.Site)).Returns([wound.Object]);

		visit.Procedure.CompleteProcedure(doctor, patient,
			CheckOutcome.SimpleOutcome(visit.Procedure.Check, Outcome.Pass), visit.Site);

		Assert.AreSame(visit.Other, visit.OpenSites.Single().Bodypart);
		Assert.AreEqual(BleedStatus.Closed, wound.Object.BleedStatus);
		visit.PatientBody.Verify(x => x.AddWounds(It.Is<IEnumerable<IWound>>(w => w.Single() == wound.Object)), Times.Once);
		StringAssert.Contains(HospitalSurgicalPlan.SiteStatus(request.Object, reportClosed: true), "chest no longer requires");
		Assert.IsFalse(visit.Book("chest").Available);
		Assert.IsTrue(visit.Book("abdomen").Available);
	}

	[TestMethod]
	public void HospitalSurgery_UsesOnlyItemsAnAvailableOrderlyWouldDeliverFromStores()
	{
		var visit = new SurgicalVisit();
		var store = Room(703, "Stores");
		var extra = Item(52, "Cloth", [store.Object]).Object;
		visit.Hospital.SetupGet(x => x.SupplyRooms).Returns([store.Object]);
		visit.Hospital.SetupGet(x => x.Locations).Returns([store.Object, visit.Theatre.Object, visit.Reception.Object]);
		store.SetupGet(x => x.GameItems).Returns([visit.Instrument, extra]);
		store.Setup(x => x.CanGetAccess(It.IsAny<IGameItem>(), visit.Doctor.Object)).Returns(true);
		Mock.Get(visit.Instrument).SetupGet(x => x.Location).Returns(store.Object);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Instrument.Id));
		visit.Service.SetupGet(x => x.RequiredEquipment).Returns([
			new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForItemId(visit.Instrument.Id))
		]);
		Assert.IsFalse(visit.Book().Available, "Without an orderly the instrument cannot reach the theatre.");
		SetupAvailableSupplyEmployee(visit.Hospital, store.Object);
		var prepared = visit.Book();
		Assert.IsTrue(prepared.Available, prepared.Reason);
		Assert.AreSame(store.Object, visit.Instrument.Location);
		Assert.HasCount(1, visit.Stock);
		visit.Service.SetupGet(x => x.RequiredEquipment).Returns([
			new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForItemId(extra.Id))
		]);
		Assert.IsFalse(visit.Book().Available, "Delivering cloth does not deliver the instrument beside it.");
		visit.Service.SetupGet(x => x.RequiredEquipment).Returns([]);
		Assert.IsFalse(visit.Book().Available, "Ordinary phase tags do not send an orderly to stores.");
	}

	[TestMethod]
	public void HospitalSurgery_SelectsAnAvailableStockedTheatreAndNeverBorrowsFromAnotherRoom()
	{
		var visit = new SurgicalVisit();
		var empty = Room(704, "Second Theatre");
		visit.Hospital.SetupGet(x => x.OperatingTheatres).Returns([empty.Object, visit.Theatre.Object]);
		visit.Hospital.SetupGet(x => x.Locations).Returns([empty.Object, visit.Theatre.Object, visit.Reception.Object]);
		var result = visit.Book();
		Assert.IsTrue(result.Available, result.Reason);
		Assert.AreSame(visit.Theatre.Object, result.Surgery!.Location);
		Assert.IsTrue(HospitalMedicalServiceRunner.TryResolveSurgicalProcedureForService(
			visit.Doctor.Object, visit.Patient.Object, visit.Service.Object, "chest", out var procedure));
		Assert.AreSame(visit.Procedure, procedure);
		visit.Hospital.SetupGet(x => x.ActiveServiceRequests).Returns([
			Mock.Of<IHospitalServiceRequest>(x => x.OperatingTheatreRoomId == visit.Theatre.Object.Id)
		]);
		Assert.IsFalse(visit.Book().Available);
		visit.Hospital.SetupGet(x => x.ActiveServiceRequests).Returns([]);
		empty.SetupGet(x => x.GameItems).Returns([visit.Pack]);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Pack.Id));
		Assert.IsFalse(visit.Book().Available);
	}

	[TestMethod]
	public void HospitalSurgery_DoesNotCountOneDisposablePackForTwoPhasesOrRejectAReusableHeldTool()
	{
		var visit = new SurgicalVisit();
		visit.DoctorBody.SetupGet(x => x.HeldItems).Returns([visit.Instrument]);
		Mock.Get(visit.Instrument).Setup(x => x.IsInInventory(visit.DoctorBody.Object)).Returns(true);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Instrument.Id));
		var booking = visit.Book();
		Assert.IsTrue(booking.Available, booking.Reason);
		visit.Procedure.Phases.First().InventoryPlanTemplate = visit.Procedure.Phases.Last().InventoryPlanTemplate;
		Assert.IsFalse(visit.Book().Available);
		Mock.Get(visit.Pack).Setup(x => x.GetItemType<IStackable>()).Returns(Mock.Of<IStackable>(x => x.Quantity == 2));
		Assert.IsTrue(visit.Book().Available);
	}

	[TestMethod]
	public void HospitalSurgery_RemoteTheatreUsesNativeWieldAndContainerRulesWithoutChangingTheTemplate()
	{
		var visit = new SurgicalVisit();
		var doctor = visit.Doctor.Object;
		var phase = visit.Procedure.Phases.First();
		var hold = phase.InventoryPlanTemplate;
		var hand = new Mock<IWield>();
		hand.Setup(x => x.Hands(visit.Instrument)).Returns(1);
		visit.DoctorBody.SetupGet(x => x.WieldLocs).Returns([hand.Object]);
		visit.DoctorBody.Setup(x => x.CanUseBodypart(hand.Object)).Returns(CanUseBodypartResult.CanUse);
		visit.DoctorBody.Setup(x => x.CanWield(visit.Instrument, ItemCanWieldFlags.IgnoreFreeHands)).Returns(true);
		Mock.Get(visit.Instrument).Setup(x => x.IsItemType<IWieldable>()).Returns(true);
		phase.InventoryPlanTemplate = new InventoryPlanTemplate(
			XElement.Parse("""<Plan><Action state="wielded" tag="101" wieldstate="0" /></Plan>"""), visit.World.Object);
		var wield = visit.Book();
		Assert.IsTrue(wield.Available, wield.Reason);
		Assert.IsFalse(visit.Procedure.CanPerformProcedure(doctor, visit.Patient.Object, visit.Site),
			"The shared template must still see the doctor's actual room.");
		visit.DoctorBody.Setup(x => x.CanWield(visit.Instrument, ItemCanWieldFlags.IgnoreFreeHands)).Returns(false);
		Assert.IsFalse(visit.Book().Available);

		phase.InventoryPlanTemplate = hold;
		var box = Item(53, "Case", [visit.Theatre.Object]);
		var container = new Mock<IContainer>();
		container.SetupGet(x => x.Contents).Returns([visit.Instrument]);
		container.SetupGet(x => x.Parent).Returns(box.Object);
		box.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		visit.Theatre.Setup(x => x.CanGetAccess(box.Object, doctor)).Returns(true);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Instrument.Id));
		visit.Stock.Add(box.Object);
		Assert.IsFalse(visit.Book().Available, "The instrument cannot be taken from the closed case.");
		visit.DoctorBody.Setup(x => x.CanGet(visit.Instrument, box.Object, 1, It.IsAny<ItemCanGetIgnore>())).Returns(true);
		var opened = visit.Book();
		Assert.IsTrue(opened.Available, opened.Reason);
		visit.Theatre.Setup(x => x.CanGetAccess(box.Object, doctor)).Returns(false);
		Assert.IsFalse(visit.Book().Available);
		Assert.AreSame(visit.Reception.Object, doctor.Location);
		Assert.AreSame(visit.Instrument, container.Object.Contents.Single());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalSurgery_DispatchSelectsDoctorWithCarriedInstrumentAtEscortAndHandover(bool escort)
	{
		var visit = new SurgicalVisit();
		var hospital = visit.Hospital.Object;
		var other = NpcCharacter(7001, "Alternate",
			[EmploymentWorkerAi(EmploymentAICapability.CanPerformMedicalServices)]);
		var body = new Mock<IBody>();
		body.SetupGet(x => x.HoldLocs).Returns(visit.DoctorBody.Object.HoldLocs);
		body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		body.Setup(x => x.CanUseBodypart(It.IsAny<IBodypart>())).Returns(CanUseBodypartResult.CanUse);
		other.SetupGet(x => x.Body).Returns(body.Object);
		other.SetupGet(x => x.Location).Returns(visit.Reception.Object);
		other.SetupGet(x => x.Gameworld).Returns(visit.World.Object);
		other.SetupGet(x => x.Knowledges).Returns([visit.Knowledge]);
		hospital.Employment.Hire(other.Object, Offer(Currency().Object, EmploymentRole.MedicalWorker,
			EmploymentAuthority.PerformMedicalServices), null);
		visit.DoctorBody.SetupGet(x => x.HeldItems).Returns([visit.Instrument]);
		Mock.Get(visit.Instrument).Setup(x => x.IsInInventory(visit.DoctorBody.Object)).Returns(true);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == visit.Instrument.Id));
		var booked = visit.Book().Surgery!;
		var request = new Mock<IHospitalServiceRequest>();
		request.SetupGet(x => x.Id).Returns(777);
		request.SetupGet(x => x.Service).Returns(visit.Service.Object);
		request.SetupGet(x => x.Patient).Returns(visit.Patient.Object);
		request.SetupGet(x => x.Hospital).Returns(hospital);
		request.SetupGet(x => x.ProcedureParameters).Returns(booked.Parameters);
		request.SetupGet(x => x.Status).Returns(escort ? HospitalServiceRequestStatus.Queued : HospitalServiceRequestStatus.Assigned);
		request.SetupGet(x => x.OperatingTheatreRoomId).Returns(booked.Location.Id);
		request.SetupGet(x => x.ReturnRoomId).Returns(visit.Reception.Object.Id);
		if (!escort)
		{
			visit.Patient.SetupGet(x => x.Location).Returns(booked.Location);
			visit.Doctor.SetupGet(x => x.Location).Returns(booked.Location);
			other.SetupGet(x => x.Location).Returns(booked.Location);
		}

		IEmploymentActionStep step = escort ? new HospitalPatientPreparationActionStep(hospital, request.Object)
			: new HospitalServiceActionStep(hospital, request.Object);
		var task = new EmploymentActiveTask(hospital, "Surgery", new EmploymentActionPlan([step]), Guid.NewGuid());
		var caps = Caps(EmploymentAICapability.CanPerformMedicalServices);
		var context = new EmploymentTaskContext(hospital);
		var assigned = new EmploymentTaskDispatcher().TryAssignTask(task,
			[Profile(other.Object, 1M, PaymentMethodKind.Cash, caps),
			 Profile(visit.Doctor.Object, 1M, PaymentMethodKind.Cash, caps)], context, out var reason);

		Assert.IsTrue(assigned, reason);
		Assert.AreSame(visit.Doctor.Object, task.AssignedEmployee);
		request.Verify(x => x.MarkCharged(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal?>()), Times.Never);
	}

	[TestMethod]
	public void HospitalSurgery_SavedStartWithoutLiveEffectKeepsChargeAndOutstandingSite()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new SurgicalVisit(closure: true, tools: false);
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(visit.Procedure);
		fixture.Patient.SetupGet(x => x.Body).Returns(visit.PatientBody.Object);
		fixture.Patient.Setup(x => x.EffectsOfType<ISurgeryFinalisationRequiredEffect>()).Returns(visit.OpenSites);
		fixture.Request.ProcedureParameters = visit.Book().Surgery!.Parameters;
		fixture.Request.MarkCharged(35M, 0M);
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Closure started");
		fixture.Hydrate("completed=False");

		var result = fixture.Execute();

		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "interrupted");
		StringAssert.Contains(result.Message, "still required on the chest");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, fixture.Request.Status);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
		Assert.AreEqual(0M, fixture.Request.DebtCharged);
		Assert.HasCount(1, visit.OpenSites);
		fixture.Doctor.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	public void HospitalSurgery_WorkerRecordsTheActualPhaseFailureAfterRecovery()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new SurgicalVisit(tools: false);
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.ExploratorySurgery);
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(visit.Procedure);
		fixture.Doctor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		fixture.Doctor.SetupGet(x => x.Knowledges).Returns([visit.Knowledge]);
		fixture.Doctor.SetupGet(x => x.Body).Returns(visit.DoctorBody.Object);
		fixture.Patient.SetupGet(x => x.Body).Returns(visit.PatientBody.Object);
		fixture.Patient.SetupGet(x => x.State).Returns(CharacterState.Awake);
		fixture.Patient.Setup(x => x.EffectsOfType<ISurgeryFinalisationRequiredEffect>()).Returns(visit.OpenSites);
		fixture.Request.ProcedureParameters = visit.Book().Surgery!.Parameters;
		fixture.Request.MarkCharged(120M, 0M);
		var active = new List<SurgicalProcedureEffect>();
		fixture.Doctor.Setup(x => x.CombinedEffectsOfType<SurgicalProcedureEffect>()).Returns(active);
		fixture.Doctor.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((e, _) => active.Add((SurgicalProcedureEffect)e));
		var started = fixture.Execute();
		Assert.IsTrue(started.Success, started.Message);
		Assert.IsFalse(started.Completed);
		var effect = active.Single();
		Assert.AreEqual(fixture.Request.Id, effect.HospitalRequestId);
		Assert.AreSame(visit.Site, effect.AdditionalArguments.Single());
		effect.AbortPhase("Required surgical supplies were missing.",
			() => visit.OpenSites.Add(new SurgeryFinalisationRequired(fixture.Patient.Object, visit.Site, Difficulty.Easy)));

		Assert.AreEqual(HospitalServiceRequestStatus.Failed, fixture.Request.Status);
		Assert.AreEqual(120M, fixture.Request.AmountPaid);
		var step = new HospitalServiceActionStep(fixture.Hospital.Object, fixture.Request);
		Assert.IsEmpty(step.ExecutionLocationHints(fixture.Context, fixture.Doctor.Object));
		var failure = step.Execute(fixture.Context, fixture.Doctor.Object);
		Assert.IsFalse(failure.Success);
		StringAssert.Contains(failure.Message, "Required surgical supplies were missing");
		StringAssert.Contains(failure.Message, "still required on the chest");
		fixture.Doctor.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()), Times.Once);
	}

	[TestMethod]
	public void HospitalSurgery_RejectsWrongFamilyAtSetupAndBookingAndDoesNotAcceptInternalParameters()
	{
		using var fixture = new HospitalConsentFixture();
		var visit = new SurgicalVisit();
		fixture.Hospital.Setup(x => x.IsManager(fixture.Requester.Object)).Returns(true);
		Mock.Get(fixture.Hospital.Object.Gameworld).SetupGet(x => x.SurgicalProcedures)
			.Returns(visit.World.Object.SurgicalProcedures);
		fixture.Command("hospital service set \"Medical examination\" procedure Exploration");
		fixture.Service.VerifySet(x => x.SurgicalProcedure = visit.Procedure, Times.Never);
		StringAssert.Contains(string.Join("\n", fixture.PayerOutput), "requires a procedure of type");
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(visit.Procedure);
		var legacy = HospitalServiceAvailability.Evaluate(fixture.Hospital.Object, fixture.Service.Object,
			fixture.Requester.Object, fixture.Patient.Object);
		Assert.IsFalse(legacy.Available);
		StringAssert.Contains(legacy.Reason, "requires a procedure of type");
		Assert.IsFalse(visit.Book("hospital-site-v1:4:1").Available);
		fixture.AssertNoBooking();
	}

	[TestMethod]
	public void HospitalSurgery_RejectsInaccessibleStockBeforePaymentEvenWhenItsTagsMatch()
	{
		var visit = new SurgicalVisit();
		Assert.IsTrue(visit.Book().Available);
		var instrument = Mock.Get(visit.Instrument);
		instrument.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(2));
		Assert.IsFalse(visit.Book().Available);
		instrument.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		visit.Theatre.Setup(x => x.CanGetAccess(visit.Pack, visit.Doctor.Object)).Returns(false);
		Assert.IsFalse(visit.Book().Available);
		visit.Theatre.Setup(x => x.CanGetAccess(visit.Pack, visit.Doctor.Object)).Returns(true);
		Assert.IsTrue(visit.Book().Available);
	}
}
