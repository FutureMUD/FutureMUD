#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;
using Mode = MudSharp.GameItems.Components.IVBagGameItemComponent.IVMode;
using Order = MudSharp.Economy.Hospitals.HospitalMedicalServiceRunner.AnaesthesiaOrder;
using Stage = MudSharp.Economy.Hospitals.HospitalMedicalServiceRunner.AnaesthesiaStage;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class IvVisit
	{
		internal SurgicalVisit Visit { get; }
		internal Mock<IDrug> Drug { get; } = new();
		internal Mock<ILiquid> Liquid { get; } = new();
		internal Mock<ISurgicalProcedure> Insert { get; } = new();
		internal Mock<ISurgicalProcedure> Remove { get; } = new();
		internal Mock<ICannula> Port { get; }
		internal Mock<IDrip> Drip { get; }
		internal IVBagGameItemComponent Bag { get; }
		internal Mock<IHeartbeatManager> Clock { get; } = new();
		internal Mock<IHealthStrategy> Strategy { get; } = new();
		internal List<SurgicalProcedureEffect> Procedures { get; } = [];
		internal List<double> Injected { get; } = [];

		internal IvVisit(bool installed = true, bool tools = true)
		{
			Visit = new SurgicalVisit(closure: true, tools: tools);
			var world = Visit.World;
			world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			world.SetupGet(x => x.HeartbeatManager).Returns(Clock.Object);
			world.SetupGet(x => x.UnitManager).Returns(Mock.Of<IUnitManager>(x =>
				x.BaseWeightToKilograms == 0.001 && x.BaseFluidToLitres == 0.001));
			Visit.Patient.SetupGet(x => x.IsHelpless).Returns(false);
			Visit.PatientBody.SetupGet(x => x.Weight).Returns(80000);
			Visit.PatientBody.SetupGet(x => x.Gameworld).Returns(world.Object);
			Visit.PatientBody.SetupGet(x => x.HealthStrategy).Returns(Strategy.Object);
			Visit.PatientBody.Setup(x => x.GetLimbFor(Visit.Limb)).Returns(Mock.Of<ILimb>(x => x.LimbType == LimbType.Arm));
			Strategy.Setup(x => x.InjectedLiquid(It.IsAny<IHaveWounds>(), It.IsAny<LiquidMixture>()))
				.Callback<IHaveWounds, LiquidMixture>((_, amount) => Injected.Add(amount.TotalVolume));
			Drug.SetupGet(x => x.Id).Returns(35);
			Drug.SetupGet(x => x.Name).Returns("Harbour anaesthetic");
			Drug.SetupGet(x => x.DrugTypes).Returns([DrugType.Anesthesia]);
			Drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Injected);
			Drug.Setup(x => x.IntensityForType(DrugType.Anesthesia)).Returns(1);
			Liquid.SetupGet(x => x.Id).Returns(81);
			Liquid.SetupGet(x => x.Density).Returns(1.0);
			Liquid.SetupGet(x => x.InjectionConsequence).Returns(LiquidInjectionConsequence.Benign);
			Liquid.SetupGet(x => x.Drug).Returns(Drug.Object);
			Liquid.SetupGet(x => x.DrugGramsPerUnitVolume).Returns(0.01);
			world.SetupGet(x => x.Liquids).Returns(new All<ILiquid> { Liquid.Object });

			void Access(Mock<ISurgicalProcedure> procedure, long id, SurgicalProcedureType type)
			{
				procedure.SetupGet(x => x.Id).Returns(id);
				procedure.SetupGet(x => x.Name).Returns(type.ToString());
				procedure.SetupGet(x => x.Procedure).Returns(type);
				procedure.SetupGet(x => x.Phases).Returns([new SurgicalProcedurePhase
				{
					BaseLength = TimeSpan.FromSeconds(1), PhaseEmote = "@ adjust|adjusts the line.",
					OnPhaseProg = null!, InventoryPlanTemplate = null!, PhaseSpecialEffects = string.Empty
				}]);
				procedure.Setup(x => x.IsPermissibleBodypart(Visit.Limb)).Returns(true);
			}

			Access(Insert, 52, SurgicalProcedureType.Cannulation);
			Access(Remove, 53, SurgicalProcedureType.Decannulation);
			world.SetupGet(x => x.SurgicalProcedures).Returns(new All<ISurgicalProcedure>
				{ Visit.Procedure, Insert.Object, Remove.Object });
			Configure(Visit.Service);

			var line = CannulaItem(54, "catheter", Visit.PatientBody.Object.Prototype);
			Port = Mock.Get(line.Object.GetItemType<ICannula>()!);
			Port.SetupGet(x => x.FreeConnections).Returns([new ConnectorType(Gender.Female, "cannula")]);
			Port.SetupGet(x => x.TargetBodypart).Returns(Visit.Limb);
			if (installed)
			{
				Port.SetupGet(x => x.InstalledBody).Returns(Visit.PatientBody.Object);
				Visit.PatientBody.SetupGet(x => x.Implants).Returns([Port.Object]);
			}
			else
			{
				Visit.Stock.Add(line.Object);
			}

			var drip = DripItem(55, "drip");
			Drip = Mock.Get(drip.Object.GetItemType<IDrip>()!);
			Drip.Setup(x => x.CanBeConnectedTo(It.IsAny<IConnectable>())).Returns(true);
			Drip.SetupGet(x => x.FreeConnections).Returns([
				new ConnectorType(Gender.Female, "cannula"), new ConnectorType(Gender.Male, "cannula")
			]);
			var ports = new List<Tuple<ConnectorType, IConnectable>>();
			Drip.SetupGet(x => x.ConnectedItems).Returns(ports);
			Drip.Setup(x => x.Connect(It.IsAny<ICharacter?>(), It.IsAny<IConnectable>()))
				.Callback<ICharacter?, IConnectable>((_, access) =>
					ports.Add(Tuple.Create(new ConnectorType(Gender.Male, "cannula"), access)));
			Drip.Setup(x => x.Disconnect(It.IsAny<ICharacter>(), It.IsAny<IConnectable>()))
				.Callback<ICharacter, IConnectable>((_, access) => ports.RemoveAll(x => x.Item2 == access));

			var item = Item(56, "IV bag", [Visit.Theatre.Object]);
			item.SetupGet(x => x.Gameworld).Returns(world.Object);
			var proto = (IVBagGameItemComponentProto)new GameItemComponentManager().GetProto(
				new MudSharp.Models.GameItemComponentProto
				{
					Type = "IVBag", Name = "anaesthetic bag", EditableItem = new MudSharp.Models.EditableItem(),
					Definition = "<Definition LiquidCapacity='50'><Connectors /></Definition>"
				}, world.Object)!;
			proto.Connections.Add(new ConnectorType(Gender.Male, "cannula"));
			Bag = new IVBagGameItemComponent(proto, item.Object, true)
				{ LiquidMixture = new LiquidMixture(Liquid.Object, 50, world.Object) };
			item.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(Bag);
			item.Setup(x => x.GetItemType<ISwitchable>()).Returns(Bag);
			item.Setup(x => x.GetItemTypes<IConnectable>()).Returns([Bag]);
			Visit.Stock.AddRange([item.Object, drip.Object]);
			Bag.Login();
		}

		private void Configure(Mock<IHospitalService> service)
		{
			service.SetupGet(x => x.AnesthesiaDrug).Returns(Drug.Object);
			service.SetupGet(x => x.AnesthesiaIntensity).Returns(1.25);
			service.SetupGet(x => x.AnesthesiaCannulationProcedure).Returns(Insert.Object);
		}

		internal void Prepare(HospitalBillingFixture fixture)
		{
			var plan = Visit.Book();
			Assert.IsTrue(plan.Available, plan.Reason);
			Configure(fixture.Service);
			fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(Visit.Procedure);
			fixture.Service.SetupGet(x => x.Hospital).Returns(fixture.Hospital.Object);
			fixture.Doctor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			fixture.Doctor.SetupGet(x => x.Knowledges).Returns([Visit.Knowledge]);
			fixture.Doctor.SetupGet(x => x.Body).Returns(Visit.DoctorBody.Object);
			fixture.Doctor.Setup(x => x.CanManipulateItem(It.IsAny<IGameItem>())).Returns((true, string.Empty));
			fixture.Patient.SetupGet(x => x.Body).Returns(Visit.PatientBody.Object);
			fixture.Patient.SetupGet(x => x.State).Returns(CharacterState.Awake);
			Visit.PatientBody.SetupGet(x => x.Actor).Returns(fixture.Patient.Object);
			fixture.Patient.Setup(x => x.EffectsOfType<ISurgeryFinalisationRequiredEffect>()).Returns(Visit.OpenSites);
			fixture.Patient.Setup(x => x.CombinedEffectsOfType<SurgeryFinalisationRequired>()).Returns(Visit.OpenSites);
			fixture.Patient.Setup(x => x.EffectsOfType<SurgeryFinalisationRequired>()).Returns(Visit.OpenSites);
			fixture.Request.ProcedureParameters = plan.Surgery!.Parameters;
			fixture.Request.MarkCharged(35M, 0M);
			fixture.Doctor.Setup(x => x.CombinedEffectsOfType<SurgicalProcedureEffect>()).Returns(Procedures);
			fixture.Doctor.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
				.Callback<IEffect, TimeSpan>((e, _) => Procedures.Add((SurgicalProcedureEffect)e));
			fixture.Supplies.AddRange(Visit.Stock);
			var world = Mock.Get(fixture.Hospital.Object.Gameworld);
			world.SetupGet(x => x.UnitManager).Returns(Visit.World.Object.UnitManager);
			world.SetupGet(x => x.Items).Returns(new All<IGameItem> { Bag.Parent, Drip.Object.Parent, Port.Object.Parent });
		}
	}

	[TestMethod]
	public void HospitalAnaesthesia_BookingChecksTheWholeSolutionAndTheActualPrimingRequirement()
	{
		var iv = new IvVisit();
		var visit = iv.Visit;
		var booked = visit.Book();
		Assert.IsTrue(booked.Available, booked.Reason);
		Assert.AreSame(visit.Site, booked.Surgery!.Site);
		iv.Liquid.SetupGet(x => x.InjectionConsequence).Returns(LiquidInjectionConsequence.Harmful);
		Assert.IsFalse(visit.Book().Available);
		iv.Liquid.SetupGet(x => x.InjectionConsequence).Returns(LiquidInjectionConsequence.Benign);
		iv.Drug.SetupGet(x => x.DoseBehaviour).Returns(DrugDoseBehaviour.FixedDose);
		Assert.IsFalse(visit.Book().Available);
		iv.Drug.SetupGet(x => x.DoseBehaviour).Returns(DrugDoseBehaviour.Normal);
		var other = Mock.Of<ILiquid>(x => x.Id == 87 && x.Density == 1.0 && x.Drug == Mock.Of<IDrug>(d => d.Id == 99));
		iv.Bag.LiquidMixture = new LiquidMixture([
			new LiquidInstance { Liquid = iv.Liquid.Object, Amount = 30 }, new LiquidInstance { Liquid = other, Amount = 1 }
		], visit.World.Object);
		Assert.IsFalse(visit.Book().Available);
		iv.Bag.LiquidMixture = new LiquidMixture(iv.Liquid.Object, 9.9, visit.World.Object);
		Assert.IsFalse(visit.Book().Available);
		iv.Bag.LiquidMixture = new LiquidMixture(iv.Liquid.Object, 10, visit.World.Object);
		Assert.IsTrue(visit.Book().Available);
		iv.Liquid.SetupGet(x => x.DrugGramsPerUnitVolume).Returns(double.NaN);
		Assert.IsFalse(visit.Book().Available);
		Assert.AreEqual(10.0, iv.Bag.LiquidVolume);
		Assert.IsEmpty(iv.Injected);
		Assert.IsEmpty(iv.Bag.ConnectedItems);
	}

	[TestMethod]
	[DataRow(2.5)]
	[DataRow(double.PositiveInfinity)]
	[DataRow(double.NaN)]
	[DataRow(-1.0)]
	public void HospitalAnaesthesia_UnreadableTargetCannotStartAnOrder(double target)
	{
		var iv = new IvVisit();
		iv.Visit.Service.SetupGet(x => x.AnesthesiaIntensity).Returns(target);
		Assert.IsFalse(iv.Visit.Book().Available, "A saved service must not sell an order it cannot reload.");

		// The service can change after payment but before the doctor starts.
		iv.Visit.Service.SetupGet(x => x.AnesthesiaIntensity).Returns(1.25);
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		iv.Prepare(fixture);
		fixture.Service.SetupGet(x => x.AnesthesiaIntensity).Returns(target);
		var result = fixture.Execute();
		Assert.IsFalse(result.Success);
		Assert.IsEmpty(iv.Injected);
		Assert.IsEmpty(iv.Procedures);
		Assert.IsNull(iv.Bag.TransferReceipt);
		Assert.IsEmpty(iv.Bag.ConnectedItems);
		Assert.AreEqual(50.0, iv.Bag.LiquidVolume);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
	}

	[TestMethod]
	public void HospitalAnaesthesia_RequiresCompatibleAccessAndOneDoctorWithConsumablesForAllStages()
	{
		var iv = new IvVisit(installed: false);
		var visit = iv.Visit;
		var result = visit.Book();
		Assert.IsTrue(result.Available, result.Reason);
		iv.Insert.Setup(x => x.IsPermissibleBodypart(visit.Limb)).Returns(false);
		Assert.IsFalse(visit.Book().Available);
		iv.Insert.Setup(x => x.IsPermissibleBodypart(visit.Limb)).Returns(true);
		iv.Remove.SetupGet(x => x.KnowledgeRequired).Returns(Mock.Of<IKnowledge>(x => x.Id == 98));
		Assert.IsFalse(visit.Book().Available);
		iv.Remove.SetupGet(x => x.KnowledgeRequired).Returns(visit.Knowledge);
		iv.Remove.Setup(x => x.IsPermissibleBodypart(visit.Limb)).Returns(false);
		Assert.IsFalse(visit.Book().Available);
		iv.Remove.Setup(x => x.IsPermissibleBodypart(visit.Limb)).Returns(true);
		iv.Insert.Object.Phases.Single().InventoryPlanTemplate = visit.Procedure.Phases.Single().InventoryPlanTemplate;
		Assert.IsFalse(visit.Book().Available, "The closure and cannulation cannot consume the same pack.");
		Mock.Get(visit.Pack).Setup(x => x.GetItemType<IStackable>()).Returns(Mock.Of<IStackable>(x => x.Quantity == 2));
		Assert.IsTrue(visit.Book().Available);
		iv.Drip.SetupGet(x => x.FreeConnections).Returns([new ConnectorType(Gender.Female, "cannula")]);
		Assert.IsFalse(visit.Book().Available);
		visit.Patient.SetupGet(x => x.IsHelpless).Returns(true);
		Assert.IsTrue(visit.Book().Available, "An already eligible patient needs no IV setup.");
	}

	[TestMethod]
	public void HospitalAnaesthesia_PreparesOnlyMissingItemsFromOneReachableStore()
	{
		var iv = new IvVisit(installed: false);
		var visit = iv.Visit;
		var store = Room(704, "Stores");
		visit.Hospital.SetupGet(x => x.SupplyRooms).Returns([store.Object]);
		visit.Hospital.SetupGet(x => x.Locations).Returns([store.Object, visit.Theatre.Object, visit.Reception.Object]);
		store.SetupGet(x => x.GameItems).Returns([iv.Bag.Parent]);
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == iv.Bag.Parent.Id));
		Assert.IsFalse(visit.Book().Available);
		SetupAvailableSupplyEmployee(visit.Hospital, store.Object);
		var plan = visit.Book();
		Assert.IsTrue(plan.Available, plan.Reason);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.RequiresSupplyPreparation(visit.Hospital.Object,
			visit.Service.Object, visit.Patient.Object));
		var orderly = visit.Hospital.Object.EmploymentContracts.Last().Employee;
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TryFindStagedSupplyBundle(
			new EmploymentTaskContext(visit.Hospital.Object), orderly, visit.Hospital.Object, visit.Service.Object,
			visit.Patient.Object, visit.Theatre.Object, out var source, out var delivery, out var reason), reason);
		Assert.AreSame(store.Object, source);
		Assert.AreSame(iv.Bag.Parent, delivery.Single().Item);
		var cupboard = Item(57, "cupboard");
		cupboard.Setup(x => x.GetItemType<IOpenable>()).Returns(Mock.Of<IOpenable>(x => !x.IsOpen));
		Mock.Get(iv.Bag.Parent).SetupGet(x => x.ContainedIn).Returns(cupboard.Object);
		Assert.IsFalse(visit.Book().Available);
		Mock.Get(iv.Bag.Parent).SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
		var other = Room(705, "Other store");
		Assert.AreEqual(1, visit.Stock.RemoveAll(x => x.Id == iv.Drip.Object.Parent.Id));
		other.SetupGet(x => x.GameItems).Returns([iv.Drip.Object.Parent]);
		visit.Hospital.SetupGet(x => x.SupplyRooms).Returns([store.Object, other.Object]);
		Assert.IsFalse(visit.Book().Available);
	}

	[TestMethod]
	public void HospitalAnaesthesia_DoesNotPrimeAgainDuringAbsorptionAndHonoursActualPatientState()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		var started = fixture.Execute();
		Assert.IsTrue(started.Success, started.Message);
		Assert.IsFalse(started.Completed);
		Assert.AreEqual(10, iv.Injected.Single(), 1e-9);
		Assert.AreEqual(40, iv.Bag.LiquidVolume, 1e-9);
		Assert.AreEqual(Mode.Drip, iv.Bag.Mode);
		Assert.IsEmpty(iv.Procedures);
		AdvanceBlood(fixture, started);
		var waiting = fixture.Execute();
		Assert.IsTrue(waiting.Success, waiting.Message);
		Assert.IsFalse(waiting.Completed);
		Assert.IsEmpty(iv.Procedures);
		iv.Clock.Raise(x => x.FuzzyFiveSecondHeartbeat += null);
		Assert.HasCount(1, iv.Injected);
		Assert.AreEqual(Mode.Drip, iv.Bag.Mode);
		fixture.Patient.SetupGet(x => x.IsHelpless).Returns(true);
		iv.Visit.PatientBody.SetupGet(x => x.LatentDrugDosages).Returns([new DrugDosage { Drug = iv.Drug.Object, Grams = 0.1 }]);
		iv.Clock.Raise(x => x.FuzzyFiveSecondHeartbeat += null);
		Assert.HasCount(1, iv.Injected);
		var surgery = fixture.Execute();
		Assert.IsTrue(surgery.Success, surgery.Message);
		Assert.IsFalse(surgery.Completed);
		AdvanceBlood(fixture, surgery);
		var effect = iv.Procedures.Single();
		Assert.AreSame(iv.Visit.Site, effect.AdditionalArguments.Single());
		Assert.IsNull(effect.HospitalPhaseFailure!());
		// A dispatcher may have moved on to another task by the time the
		// phase runs. The old procedure still owns its own cleanup.
		var otherTask = fixture.Hospital.Object.TaskBoard.CreateActiveTask("other visit",
			new EmploymentActionPlan([new HospitalServiceActionStep(fixture.Hospital.Object, fixture.Request)]), null);
		fixture.Context.HydrateTaskState(otherTask, 0);
		fixture.Patient.SetupGet(x => x.IsHelpless).Returns(false);
		iv.Drip.SetupGet(x => x.RatePerMinute).Returns(12.0);
		iv.Visit.PatientBody.SetupGet(x => x.LatentDrugDosages).Returns([new DrugDosage { Drug = iv.Drug.Object, Grams = 0.05 }]);
		iv.Clock.Raise(x => x.FuzzyFiveSecondHeartbeat += null);
		Assert.AreEqual(Mode.Neutral, iv.Bag.Mode, "Waking during surgery must stop the drip before the next phase.");
		effect.ExpireEffect();
		Assert.AreSame(otherTask, fixture.Context.CurrentTask);
		Assert.IsNull(iv.Bag.TransferReceipt);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, fixture.Request.Status);
		Assert.AreEqual(Mode.Neutral, iv.Bag.Mode);
		Assert.IsEmpty(iv.Bag.ConnectedItems);
		Assert.IsEmpty(iv.Drip.Object.ConnectedItems);
		Assert.AreEqual(40, iv.Bag.LiquidVolume, 1e-9);
		Assert.HasCount(1, iv.Injected);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
		Assert.HasCount(1, iv.Visit.OpenSites);
		iv.Visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), Times.Never);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalAnaesthesia_RecordsEachTransitionAndTheSurgicalOutcomeOnlyOnce(bool removed)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		var doctor = fixture.Doctor.Object;
		var patient = fixture.Patient.Object;
		Mock.Get(doctor.Gameworld).SetupGet(x => x.SurgicalProcedures)
			.Returns(iv.Visit.World.Object.SurgicalProcedures);
		Mock.Get(iv.Port.Object.Parent).Setup(x => x.IsItemType<ICannula>()).Returns(true);
		iv.Remove.SetupGet(x => x.ProcedureName).Returns("Access removal");
		iv.Remove.Setup(x => x.CanPerformProcedure(doctor, patient, It.IsAny<object[]>())).Returns(true);
		iv.Remove.Setup(x => x.PerformProcedure(doctor, patient, It.IsAny<object[]>()))
			.Callback(() => iv.Procedures.Add(new SurgicalProcedureEffect(doctor, patient, iv.Remove.Object,
				[_ => { }], "removing a cannula", ["general"], "removing a cannula", 1, [], [])));

		// Start with a functioning line. Record that this visit supplied it
		// so that the real completion callback must also resolve removal.
		AdvanceBlood(fixture, fixture.Execute());
		var order = new Order(iv.Bag.TransferReceipt!.Value.Id, 405, 402, 401, 403, 4, 52, 53, 54, 55, 56, 35,
			1.25, 50, 0.01, Stage.Preparing);
		fixture.Hydrate($"completed=False;anaesthesia={order.ToPayload()}");
		StringAssert.EndsWith(fixture.Request.OperationalNotes, "Waiting for the patient to be ready for surgery.");
		fixture.Patient.SetupGet(x => x.IsHelpless).Returns(true);
		AdvanceBlood(fixture, fixture.Execute());
		StringAssert.EndsWith(fixture.Request.OperationalNotes, "Closure began under IV anaesthesia.");
		var surgery = iv.Procedures.Single();
		iv.Procedures.Clear();
		iv.Visit.OpenSites.Clear();
		surgery.OnProcedureResolved!(surgery, true, CheckOutcome.SimpleOutcome(surgery.Procedure.Check, Outcome.Pass));
		Assert.AreEqual(HospitalServiceRequestStatus.InProgress, fixture.Request.Status, fixture.Request.OperationalNotes);
		StringAssert.EndsWith(fixture.Request.OperationalNotes, "Only removal of the hospital cannula remains.");
		var removal = iv.Procedures.Single();
		if (removed)
		{
			iv.Visit.PatientBody.SetupGet(x => x.Implants).Returns([]);
		}

		iv.Procedures.Clear();
		removal.OnProcedureResolved!(removal, removed, CheckOutcome.SimpleOutcome(removal.Procedure.Check, Outcome.Pass));
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, fixture.Request.Status);
		var notes = fixture.Request.OperationalNotes;
		Assert.AreEqual(1, notes.Split('\n').Count(x => x.Contains("Closure completed")), notes);
		StringAssert.Contains(notes, removed ? "Access removal completed" : "IV removal procedure was interrupted");
		Assert.IsNull(iv.Bag.TransferReceipt);
		Assert.HasCount(1, iv.Injected);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
	}

	[TestMethod]
	public void HospitalAnaesthesia_PrimingAccountsForExistingDrugBeforeItsFirstEffectTick()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Visit.PatientBody.SetupGet(x => x.ActiveDrugDosages)
			.Returns([new DrugDosage { Drug = iv.Drug.Object, Grams = 0.06 }]);
		iv.Visit.PatientBody.SetupGet(x => x.LatentDrugDosages)
			.Returns([new DrugDosage { Drug = iv.Drug.Object, Grams = 0.03 }]);
		iv.Bag.LiquidMixture = new LiquidMixture(iv.Liquid.Object, 2, iv.Visit.World.Object);
		iv.Prepare(fixture);
		var result = fixture.Execute();
		Assert.IsTrue(result.Success, result.Message);
		Assert.AreEqual(1.0, iv.Injected.Single(), 1e-9);
		Assert.AreEqual(1.0, iv.Bag.LiquidVolume, 1e-9);
		Assert.IsEmpty(iv.Procedures);
	}

	[TestMethod]
	public void HospitalAnaesthesia_OnlyReplacesMeasuredLossIncludingLatentDrugAndStopsOnInvalidation()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		iv.Drip.SetupGet(x => x.RatePerMinute).Returns(12.0);
		var active = new DrugDosage { Drug = iv.Drug.Object, Grams = 0.06 };
		var latent = new DrugDosage { Drug = iv.Drug.Object, Grams = 0.04 };
		var start = fixture.Execute();
		AdvanceBlood(fixture, start);
		Assert.AreEqual(10.0, iv.Injected.Single(), 1e-9);
		iv.Visit.PatientBody.SetupGet(x => x.ActiveDrugDosages).Returns([active]);
		iv.Visit.PatientBody.SetupGet(x => x.LatentDrugDosages).Returns([latent]);
		void Tick() => iv.Clock.Raise(x => x.FuzzyFiveSecondHeartbeat += null);
		Tick();
		Assert.HasCount(1, iv.Injected);
		active.Grams -= 0.003;
		Tick();
		Assert.AreEqual(0.3, iv.Injected.Last(), 1e-9, "Never infuse an entire heartbeat when less was lost.");
		latent.Grams += 0.003;
		Tick();
		Assert.HasCount(2, iv.Injected);
		Assert.AreEqual(39.7, iv.Bag.LiquidVolume, 1e-9);
		iv.Liquid.SetupGet(x => x.InjectionConsequence).Returns(LiquidInjectionConsequence.Harmful);
		active.Grams -= 0.01;
		Tick();
		Assert.AreEqual(Mode.Neutral, iv.Bag.Mode);
		Assert.HasCount(2, iv.Injected);
		var failed = fixture.Execute();
		Assert.IsFalse(failed.Success);
		StringAssert.Contains(fixture.Request.OperationalNotes, "remaining stock changed");
		Assert.IsEmpty(iv.Bag.ConnectedItems);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
	}

	[TestMethod]
	[DataRow("disconnect")]
	[DataRow("missing")]
	[DataRow("quit")]
	[DataRow("breathing")]
	[DataRow("change")]
	[DataRow("stasis")]
	public void HospitalAnaesthesia_InterruptedInductionEndsOnceWithoutReusingTheReceipt(string fault)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		AdvanceBlood(fixture, fixture.Execute());
		var receipt = iv.Bag.TransferReceipt!.Value;
		Assert.AreEqual(10.0, receipt.Volume, 1e-9);
		switch (fault)
		{
			case "disconnect":
				iv.Bag.RawDisconnect(iv.Drip.Object, true);
				break;
			case "missing":
				iv.Bag.RawDisconnect(iv.Drip.Object, true);
				Mock.Get(fixture.Hospital.Object.Gameworld).SetupGet(x => x.Items)
					.Returns(new All<IGameItem> { iv.Port.Object.Parent, iv.Drip.Object.Parent });
				break;
			case "quit":
				iv.Bag.Quit();
				iv.Bag.Login();
				Assert.AreEqual(receipt, iv.Bag.TransferReceipt);
				Assert.IsNull(iv.Bag.LiveDripTime(receipt.Id));
				break;
			case "breathing":
				fixture.Patient.SetupGet(x => x.NeedsToBreathe).Returns(true);
				fixture.Patient.SetupGet(x => x.IsBreathing).Returns(false);
				break;
			case "change":
				fixture.Service.SetupGet(x => x.AnesthesiaDrug).Returns((IDrug)null!);
				break;
			case "stasis":
				fixture.Patient.SetupGet(x => x.State).Returns(CharacterState.Stasis);
				break;
		}

		fixture.Patient.SetupGet(x => x.IsHelpless).Returns(true);
		var result = fixture.Execute();
		Assert.IsFalse(result.Success);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, fixture.Request.Status);
		if (fault == "missing")
		{
			StringAssert.Contains(fixture.Request.OperationalNotes, "IV bag #56 is missing");
		}
		else
		{
			Assert.IsNull(iv.Bag.TransferReceipt);
		}

		Assert.AreEqual(Mode.Neutral, iv.Bag.Mode);
		Assert.IsEmpty(iv.Bag.ConnectedItems);
		Assert.IsEmpty(iv.Drip.Object.ConnectedItems);
		Assert.IsEmpty(iv.Procedures);
		StringAssert.Contains(result.Message, "still required on the chest");
		Assert.IsFalse(fixture.Execute().Success);
		Assert.AreEqual(40.0, iv.Bag.LiquidVolume, 1e-9);
		Assert.HasCount(1, iv.Injected);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
		Assert.AreEqual(0M, fixture.Request.DebtCharged);
		iv.Visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), Times.Never);
	}

	[TestMethod]
	public void HospitalAnaesthesia_CancellationOnReleasedAssignmentDisconnectsOnlyTheRecordedOrder()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		AdvanceBlood(fixture, fixture.Execute());
		fixture.Task.ReleaseAssignment("Shift ended");
		Assert.IsTrue(HospitalMedicalServiceRunner.CleanupIvWorkflowForTerminalRequest(
			fixture.Hospital.Object, fixture.Request, fixture.Task));
		Assert.IsEmpty(iv.Bag.ConnectedItems);
		Assert.IsEmpty(iv.Drip.Object.ConnectedItems);
		Assert.IsNull(iv.Bag.TransferReceipt);
		StringAssert.Contains(fixture.Request.OperationalNotes, "delivered 0.01 L and retained 0.04 L");
		var once = fixture.Request.OperationalNotes;
		HospitalMedicalServiceRunner.CleanupIvWorkflowForTerminalRequest(fixture.Hospital.Object, fixture.Request, fixture.Task);
		Assert.AreEqual(once, fixture.Request.OperationalNotes);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
		iv.Visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), Times.Never);
	}

	[TestMethod]
	public void HospitalAnaesthesia_SavedOperatingOrderOrInvalidCheckpointCannotRestartTheDoseOrSurgery()
	{
		var saved = new Order(Guid.NewGuid(), 405, 402, 401, 403, 4, 52, 53, 54, 55, 56, 35, 1.25, 50, 0.01, Stage.Operating);
		Assert.AreEqual(saved, Order.Read(saved.ToPayload()));
		Assert.IsNull(Order.Read((saved with { DripId = saved.BagId }).ToPayload()));
		Assert.IsNull(Order.Read((saved with { StartingVolume = 0 }).ToPayload()));
		Assert.IsNull(Order.Read(saved.ToPayload().Replace("1.25", "1e500")));
		Assert.IsNull(Order.Read("{}"));
		Assert.IsNull(Order.Read("corrupt"));
		foreach (var data in new[]
		         {
			         saved.ToPayload(), (saved with { PatientId = 409, Stage = Stage.Preparing }).ToPayload(),
			         "broken", $"{saved.ToPayload()};anaesthesia={saved.ToPayload()}"
		         })
		{
			using var scope = new HospitalBillingTestDbScope();
			var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
			var iv = new IvVisit(tools: false);
			iv.Prepare(fixture);
			fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "IV care started");
			fixture.Hydrate($"completed=False;anaesthesia={data}");
			var failed = fixture.Execute();
			Assert.IsFalse(failed.Success, data);
			Assert.IsEmpty(iv.Injected);
			Assert.IsEmpty(iv.Procedures);
			Assert.AreEqual(50.0, iv.Bag.LiquidVolume);
			Assert.AreEqual(35M, fixture.Request.AmountPaid);
		}
	}

	[TestMethod]
	[DataRow(true, false)]
	[DataRow(true, true)]
	[DataRow(false, false)]
	public void HospitalAnaesthesia_PreparesOnlyTheBookedSiteBeforeDrawingAnyDrug(bool removable, bool blocksOtherLayers)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		var visit = iv.Visit;
		visit.Procedure.Phases.Single().PhaseSpecialEffects = "exposed";
		Assert.IsTrue(visit.Procedure.RequiresTargetBodypartExposure);
		iv.Prepare(fixture);
		var gown = Item(85, "gown").Object;
		var held = new Mock<IHoldable>();
		held.SetupProperty(x => x.HeldBy, visit.PatientBody.Object);
		Mock.Get(gown).Setup(x => x.GetItemType<IHoldable>()).Returns(held.Object);
		Mock.Get(gown).SetupGet(x => x.InInventoryOf).Returns(() => held.Object.HeldBy);
		Mock.Get(gown).Setup(x => x.Drop(null!)).Callback(() => held.Object.HeldBy = null!).Returns(gown);
		var glove = Item(86, "glove").Object;
		var covering = Mock.Of<IWearlocProfile>(x => x.PreventsRemoval == blocksOtherLayers);
		var worn = new List<IGameItem> { gown, glove };
		var chest = Mock.Of<IWear>(x => x.CountsAs(visit.Site));
		visit.PatientBody.SetupGet(x => x.WornItemsFullInfo).Returns([
			(gown, chest, covering), (glove, Mock.Of<IWear>(), covering)
		]);
		visit.PatientBody.SetupGet(x => x.DirectWornItems).Returns(worn);
		visit.PatientBody.SetupGet(x => x.DirectItems).Returns(worn);
		visit.PatientBody.SetupGet(x => x.ExposedBodyparts).Returns(() =>
			worn.Any(x => x.Id == gown.Id) ? [] : [visit.Site]);
		StripItemConsent? consent = null;
		fixture.Patient.Setup(x => x.AddEffect(It.IsAny<StripItemConsent>()))
			.Callback<IEffect>(x => consent = (StripItemConsent)x);
		fixture.Patient.Setup(x => x.RemoveEffect(It.IsAny<StripItemConsent>(), It.IsAny<bool>()))
			.Callback<IEffect, bool>((e, _) =>
			{
				Assert.AreSame(consent, e);
				consent = null;
			});
		visit.PatientBody.Setup(x => x.CanBeRemoved(gown, fixture.Doctor.Object))
			.Returns(() => removable && consent?.Item == gown && consent.Stripper == fixture.Doctor.Object);
		visit.PatientBody.Setup(x => x.RemoveItem(gown, null!, fixture.Doctor.Object))
			.Callback(() =>
			{
				Assert.AreSame(gown, consent!.Item);
				Assert.AreNotSame(glove, consent.Item);
				Assert.AreEqual(50.0, iv.Bag.LiquidVolume, "No dose before exposure.");
				worn.RemoveAll(x => x.Id == gown.Id);
			});
		var result = fixture.Execute();
		Assert.AreEqual(removable, result.Success, result.Message);
		Assert.AreEqual(removable ? 40.0 : 50.0, iv.Bag.LiquidVolume, 1e-9);
		Assert.AreEqual(removable ? 85L : (long?)null, HospitalPatientFlow.StagedPatientBelongingsItemId(fixture.Request));
		Assert.IsTrue(worn.Any(x => x.Id == glove.Id));
		Assert.IsEmpty(iv.Procedures);
		Assert.IsNull(consent);
		Mock.Get(gown).Verify(x => x.Drop(null!), removable ? Times.Once() : Times.Never());
		fixture.Patient.Verify(x => x.AddEffect(It.IsAny<BeDressedEffect>(), It.IsAny<TimeSpan>()), Times.Never);
		fixture.Patient.Verify(x => x.AddEffect(It.IsAny<BeDressedEffect>()), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalAnaesthesia_RemovalCallbackCanTakeCustodyWithoutLosingTheGarment(bool backToPatient)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		var visit = iv.Visit;
		visit.Procedure.Phases.Single().PhaseSpecialEffects = "exposed";
		iv.Prepare(fixture);
		var gown = Item(85, "apron");
		var held = new Mock<IHoldable>();
		held.SetupProperty(x => x.HeldBy, visit.PatientBody.Object);
		gown.Setup(x => x.GetItemType<IHoldable>()).Returns(held.Object);
		gown.SetupGet(x => x.InInventoryOf).Returns(() => held.Object.HeldBy);
		var wearing = true;
		var chest = Mock.Of<IWear>(x => x.CountsAs(visit.Site));
		visit.PatientBody.SetupGet(x => x.WornItemsFullInfo)
			.Returns([(gown.Object, chest, Mock.Of<IWearlocProfile>())]);
		visit.PatientBody.SetupGet(x => x.DirectWornItems).Returns(() => wearing ? [gown.Object] : []);
		visit.PatientBody.SetupGet(x => x.DirectItems).Returns(() => backToPatient || wearing ? [gown.Object] : []);
		visit.PatientBody.SetupGet(x => x.ExposedBodyparts).Returns(() => wearing ? [] : [visit.Site]);
		visit.PatientBody.Setup(x => x.CanBeRemoved(gown.Object, fixture.Doctor.Object)).Returns(true);
		visit.PatientBody.Setup(x => x.RemoveItem(gown.Object, null!, fixture.Doctor.Object)).Callback(() =>
		{
			wearing = false;
			held.Object.HeldBy = backToPatient ? visit.PatientBody.Object : visit.DoctorBody.Object;
		});
		Assert.IsFalse(fixture.Execute().Success);
		Assert.IsFalse(wearing);
		gown.Verify(x => x.Drop(It.IsAny<IRoom>()), Times.Never);
		Assert.IsNull(HospitalPatientFlow.StagedPatientBelongingsItemId(fixture.Request));
		Assert.AreEqual(50.0, iv.Bag.LiquidVolume);
	}

	[TestMethod]
	public void HospitalAnaesthesia_DirectInjectionStillUsesItsNativeRouteWithoutAnyIvStock()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		fixture.Service.SetupGet(x => x.AnesthesiaCannulationProcedure).Returns((ISurgicalProcedure)null!);
		fixture.Supplies.Clear();
		iv.Visit.PatientBody.Setup(x => x.DoseImmediate(iv.Drug.Object, DrugVector.Injected, 0.1, fixture.Request))
			.Callback(() => fixture.Patient.SetupGet(x => x.IsHelpless).Returns(true));
		var result = fixture.Execute();
		Assert.IsTrue(result.Success, result.Message);
		Assert.HasCount(1, iv.Procedures);
		Assert.IsEmpty(iv.Injected);
		Assert.IsEmpty(iv.Bag.ConnectedItems);
		Assert.AreEqual(50.0, iv.Bag.LiquidVolume);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalAnaesthesia_AccessAndSurgeryCannotSpendTheSameLiquidOrCommodity(bool useLiquid)
	{
		var iv = new IvVisit(installed: false);
		var visit = iv.Visit;
		var item = Mock.Get(visit.Instrument);
		var world = visit.World.Object;
		var weight = 1.0;
		var antiseptic = Mock.Of<ILiquid>(x => x.Id == 92 && x.Density == 1.0 &&
			x.Name == "antiseptic" && x.MaterialDescription == "antiseptic" && x.DisplayColour == Telnet.Green);
		var mixture = new LiquidMixture(antiseptic, 1.0, world);
		var container = Mock.Of<ILiquidContainer>(x => x.Parent == item.Object);
		Mock.Get(container).SetupGet(x => x.LiquidMixture).Returns(() => mixture);
		item.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(container);
		var solid = Mock.Of<ISolid>(x => x.Id == 93 && x.Name == "powder" && x.ResidueColour == Telnet.Green);
		var commodity = Mock.Of<ICommodity>(x => x.Parent == item.Object && x.Material == solid);
		Mock.Get(commodity).SetupGet(x => x.Weight).Returns(() => weight);
		item.Setup(x => x.GetItemType<ICommodity>()).Returns(commodity);
		InventoryPlanAction use = useLiquid
			? new InventoryPlanActionConsumeLiquid(world, 101, 0, _ => true, _ => true, _ => true,
				new LiquidMixture(antiseptic, 1.0, world))
			: new InventoryPlanActionConsumeCommodity(world, 1.0, solid, 0, _ => true, _ => true);
		var plan = new InventoryPlanTemplate(world, use);
		visit.Procedure.Phases.Single().InventoryPlanTemplate = plan;
		iv.Insert.Object.Phases.Single().InventoryPlanTemplate = plan;
		var missing = visit.Book();
		Assert.IsFalse(missing.Available);
		StringAssert.Contains(missing.Reason, "Missing surgical supply");
		Assert.AreEqual(1.0, mixture.TotalVolume);

		weight = 2.0;
		mixture = new LiquidMixture(antiseptic, 2.0, world);
		var enough = visit.Book();
		Assert.IsTrue(enough.Available, enough.Reason);
		Assert.IsTrue(visit.Book().Available, "A second preview sees the original unspent supplies.");
		Assert.AreEqual(2.0, mixture.TotalVolume);
		Mock.Get(commodity).VerifySet(x => x.Weight = It.IsAny<double>(), Times.Never);
		iv.Remove.Object.Phases.Single().InventoryPlanTemplate = plan;
		Assert.IsFalse(visit.Book().Available, "Removal needs a third dose of supplies.");
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalAnaesthesia_ReloadDuringRemovalKeepsTheCompletedOperationAndNeverChargesAgain(bool stillInstalled)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		if (!stillInstalled)
		{
			iv.Visit.PatientBody.SetupGet(x => x.Implants).Returns([]);
		}

		var saved = new Order(Guid.NewGuid(), 405, 402, 401, 403, 4, 52, 53, 54, 55, 56, 35,
			1.25, 50, 0.01, Stage.RemovingAccess);
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Closure completed with a pass.");
		fixture.Hydrate($"completed=False;anaesthesia={saved.ToPayload()}");
		var result = fixture.Execute();
		Assert.IsTrue(result.Success && result.Completed, result.Message);
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, fixture.Request.Status);
		StringAssert.Contains(fixture.Request.OperationalNotes, "Closure completed with a pass.");
		StringAssert.Contains(fixture.Request.OperationalNotes, "IV removal was interrupted");
		Assert.IsTrue(fixture.Execute().Completed);
		Assert.IsEmpty(iv.Procedures);
		Assert.IsEmpty(iv.Injected);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
		iv.Visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), stillInstalled ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalAnaesthesia_TaskCancellationReconcilesTheLinkedVisitAndPreservesFinishedCare(bool finished)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		fixture.Request.EmploymentTaskId = fixture.Task.Id;
		if (finished)
		{
			var order = new Order(Guid.NewGuid(), 405, 402, 401, 403, 4, 52, 53, 54, 55, 56, 35,
				1.25, 50, 0.01, Stage.RemovingAccess);
			fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Closure completed with a pass.");
			fixture.Hydrate($"completed=False;anaesthesia={order.ToPayload()}");
		}
		else
		{
			AdvanceBlood(fixture, fixture.Execute());
		}

		fixture.Hospital.SetupGet(x => x.EmploymentContracts).Returns([]);
		var taskManager = Character(841, "Task manager");
		fixture.Hospital.Setup(x => x.HasAuthority(taskManager.Object, EmploymentAuthority.CancelTasks)).Returns(true);
		var commands = new EmploymentCommandService();
		Assert.IsFalse(commands.TryCancelTask(taskManager.Object, fixture.Hospital.Object,
			fixture.Task.Id.ToString(), "cancel", out var refused));
		StringAssert.Contains(refused, "hospital managers");
		Assert.AreEqual(HospitalServiceRequestStatus.InProgress, fixture.Request.Status);
		fixture.Hospital.Setup(x => x.IsManager(taskManager.Object)).Returns(true);
		Assert.IsTrue(commands.TryCancelTask(taskManager.Object, fixture.Hospital.Object,
			fixture.Task.Id.ToString(), "cancel", out var message), message);
		Assert.AreEqual(finished ? EmploymentTaskStatus.Completed : EmploymentTaskStatus.Cancelled, fixture.Task.Status);
		Assert.AreEqual(finished ? HospitalServiceRequestStatus.Completed : HospitalServiceRequestStatus.Cancelled,
			fixture.Request.Status);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
		Assert.AreEqual(finished ? 50.0 : 40.0, iv.Bag.LiquidVolume, 1e-9);
		Assert.AreEqual(Mode.Neutral, iv.Bag.Mode);
		Assert.IsNull(iv.Bag.TransferReceipt);
		Assert.IsEmpty(iv.Drip.Object.ConnectedItems);
		Assert.IsFalse(EconomyModule.TryCancelHospitalRequest(fixture.Patient.Object, fixture.Hospital.Object,
			fixture.Request, out _));
		iv.Visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), finished ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(CharacterState.Dead)]
	[DataRow(CharacterState.Stasis)]
	[DataRow(CharacterState.Awake)]
	public void HospitalAnaesthesia_InterruptedRemovalEscortsOnlyTheOriginalLivePatient(CharacterState state)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		fixture.Service.SetupGet(x => x.RequiresRecovery).Returns(true);
		fixture.Patient.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		fixture.Patient.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		fixture.Patient.SetupGet(x => x.State).Returns(state);
		fixture.Request.OperatingTheatreRoomId = 403;
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.Completed, "Closure finished before removal stopped.");
		var order = new Order(Guid.NewGuid(), 405, 402, 401, state == CharacterState.Awake ? 404 : 403,
			4, 52, 53, 54, 55, 56, 35, 1.25, 50, 0.01, Stage.RemovingAccess);
		HospitalMedicalServiceRunner.RouteAfterIvSurgery(fixture.Request, fixture.Doctor.Object, order);
		Assert.AreEqual(state == CharacterState.Stasis, HospitalPatientFlow.HasPendingRecovery(fixture.Request));
		fixture.Hospital.VerifyGet(x => x.RecoveryRooms, Times.Never);
		Assert.AreEqual(35M, fixture.Request.AmountPaid);
	}

	[TestMethod]
	[DataRow(CharacterState.Awake, true, false)]
	[DataRow(CharacterState.Awake, false, true)]
	[DataRow(CharacterState.Dead, true, true)]
	[DataRow(CharacterState.Stasis, true, true)]
	[DataRow(CharacterState.Paralysed, true, true)]
	public void HospitalAnaesthesia_PostoperativeRemovalSurvivesOnlyNormalWaking(
		CharacterState nextState, bool postoperative, bool abort)
	{
		var iv = new IvVisit();
		var doctor = iv.Visit.Doctor;
		var patient = iv.Visit.Patient;
		patient.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		var effect = new SurgicalProcedureEffect(doctor.Object, patient.Object, iv.Remove.Object,
			[_ => { }], "removing a cannula", ["general"], "removing a cannula", 1,
			[TimeSpan.FromSeconds(10)], [])
		{
			ContinueRemovalOnWaking = postoperative
		};
		patient.SetupGet(x => x.State).Returns(nextState);
		patient.Raise(x => x.OnStateChanged += null, patient.Object);
		doctor.Verify(x => x.RemoveEffect(effect, true), abort ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void HospitalAnaesthesia_EmergencyReleaseHonoursRemovalSettingsOnlyForAnInstalledHospitalLine(
		bool installed, bool disposable)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.InvasiveProcedureFinalisation);
		var iv = new IvVisit(tools: false);
		iv.Prepare(fixture);
		var removal = new Removal(new MudSharp.Models.SurgicalProcedure
		{
			Id = 53, Name = "Remove", ProcedureName = "Remove", ProcedureGerund = "removing the port",
			KnowledgeRequiredId = iv.Visit.Knowledge.Id, TargetBodyTypeId = iv.Visit.PatientBody.Object.Prototype.Id,
			Definition = $"<Definition><Parts forbidden='true' /><DestroyCannula>{disposable}</DestroyCannula></Definition>"
		}, iv.Visit.World.Object);
		Mock.Get(fixture.Patient.Object.Gameworld).SetupGet(x => x.SurgicalProcedures)
			.Returns(new All<ISurgicalProcedure> { removal });
		if (!installed)
		{
			iv.Visit.PatientBody.SetupGet(x => x.Implants).Returns([]);
		}

		var order = new Order(Guid.NewGuid(), 405, 402, 401, 403, 4, 52, removal.Id, 54, 55, 56, 35,
			1.25, 50, 0.01, Stage.Preparing);
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Preparing for closure.");
		fixture.Hydrate($"completed=False;anaesthesia={order.ToPayload()}");
		Assert.IsTrue(HospitalMedicalServiceRunner.CleanupIvWorkflowForTerminalRequest(fixture.Context,
			fixture.Doctor.Object, fixture.Request));
		iv.Visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), installed ? Times.Once() : Times.Never());
		Mock.Get(iv.Port.Object.Parent).Verify(x => x.Delete(), installed && disposable ? Times.Once() : Times.Never());
		Mock.Get(fixture.Patient.Object.Location).Verify(x => x.Insert(iv.Port.Object.Parent, It.IsAny<bool>()),
			installed && !disposable ? Times.Once() : Times.Never());
		Assert.IsEmpty(iv.Injected);
	}

	private sealed class Removal(MudSharp.Models.SurgicalProcedure model, IFuturemud world)
		: DecannulationProcedure(model, world)
	{
		internal string Definition => SaveDefinition();
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalAnaesthesia_RemovalPersistsDispositionAndRetiresOnlyDisposableItems(bool disposable)
	{
		var iv = new IvVisit();
		var visit = iv.Visit;
		var model = new MudSharp.Models.SurgicalProcedure
		{
			Id = 77, Name = "Remove", ProcedureName = "Remove", ProcedureGerund = "removing the port",
			KnowledgeRequiredId = visit.Knowledge.Id, TargetBodyTypeId = visit.PatientBody.Object.Prototype.Id,
			Definition = """<Definition><Parts forbidden="true" /></Definition>"""
		};
		var removal = new Removal(model, visit.World.Object);
		Assert.IsTrue(removal.DestroyCannula);
		var doctor = visit.Doctor.Object;
		Assert.IsTrue(removal.BuildingCommand(doctor, new StringStack("cannula reusable")));
		if (disposable)
		{
			Assert.IsTrue(removal.BuildingCommand(doctor, new StringStack("cannula disposable")));
		}

		Assert.IsFalse(removal.BuildingCommand(doctor, new StringStack("cannula unknown")));
		model.Definition = removal.Definition;
		var restored = new Removal(model, visit.World.Object);
		Assert.AreEqual(disposable, restored.DestroyCannula);
		Assert.IsTrue(restored.IsPermissibleBodypart(visit.Limb));
		var item = iv.Port.Object.Parent;
		restored.CompleteProcedure(doctor, visit.Patient.Object,
			CheckOutcome.SimpleOutcome(restored.Check, Outcome.Pass), visit.Limb, item);
		visit.PatientBody.Verify(x => x.RemoveImplant(iv.Port.Object), Times.Once);
		Mock.Get(item).Verify(x => x.Delete(), disposable ? Times.Once() : Times.Never());
		iv.Port.Verify(x => x.Delete(), Times.Never);
	}
}
