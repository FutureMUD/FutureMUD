#nullable enable

using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.RPG.Knowledge;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalExamination_BookFromStaffRoomRequiresKnowledgeAndExecutionStillRequiresPresence(bool configured)
	{
		var world = new Mock<IFuturemud>();
		var medicine = Mock.Of<IKnowledge>(x => x.Id == 2);
		world.SetupGet(x => x.Knowledges).Returns(new All<IKnowledge> { medicine });
		world.SetupGet(x => x.Traits).Returns(new All<ITraitDefinition>());
		world.SetupGet(x => x.BodyPrototypes).Returns(new All<IBodyPrototype>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var exam = new MedicalExaminationProcedure(new MudSharp.Models.SurgicalProcedure
		{
			Id = 3, Name = "Physical", KnowledgeRequiredId = medicine.Id
		}, world.Object);
		world.SetupGet(x => x.SurgicalProcedures).Returns(new All<ISurgicalProcedure> { exam });
		var service = new Mock<IHospitalService>();
		service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.DetailedExamination);
		service.SetupGet(x => x.SurgicalProcedure).Returns(configured ? exam : null);
		var doctor = Character(3, "Doctor", gameworld: world.Object);
		var patient = Character(4, "Patient", gameworld: world.Object);
		var body = new Mock<IBody>();
		var hand = Mock.Of<IGrab>();
		body.SetupGet(x => x.HoldLocs).Returns([hand]);
		body.Setup(x => x.CanUseBodypart(hand)).Returns(CanUseBodypartResult.CanUse);
		doctor.SetupGet(x => x.Body).Returns(body.Object);
		doctor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		doctor.SetupGet(x => x.Location).Returns(Room(8, "Staff").Object);
		patient.SetupGet(x => x.Location).Returns(Room(2, "Reception").Object);

		doctor.SetupGet(x => x.Knowledges).Returns([medicine]);
		Assert.IsFalse(HospitalMedicalServiceRunner.TryResolveSurgicalProcedureForService(
			doctor.Object, patient.Object, service.Object, null, out _), "A procedure without phases cannot run.");
		StringAssert.Contains(exam.WhyCannotPerformProcedure(doctor.Object, patient.Object), "no phases");
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		Assert.IsTrue(exam.BuildingCommand(doctor.Object, new StringStack("phase add 5 @ examine|examines $1.")));
		doctor.SetupGet(x => x.Knowledges).Returns([]);
		Assert.IsFalse(HospitalMedicalServiceRunner.TryResolveSurgicalProcedureForService(
			doctor.Object, patient.Object, service.Object, null, out _));
		doctor.SetupGet(x => x.Knowledges).Returns([medicine]);
		Assert.IsTrue(HospitalMedicalServiceRunner.TryResolveSurgicalProcedureForService(
			doctor.Object, patient.Object, service.Object, null, out var resolved));
		Assert.AreSame(exam, resolved);
		Assert.IsFalse(exam.CanPerformProcedure(doctor.Object, patient.Object));
		doctor.SetupGet(x => x.Location).Returns(patient.Object.Location);
		Assert.IsTrue(exam.CanPerformProcedure(doctor.Object, patient.Object));
	}

	[TestMethod]
	public void HospitalExamination_DoctorStaysAtPatientUntilHandoffThenReturnsToStaffRoom()
	{
		var fixture = HospitalSupplyFixture(includeOrderly: true);
		var hospital = fixture.Hospital.Object;
		var staffRoom = Room(714, "Staff").Object;
		fixture.Hospital.SetupGet(x => x.StaffRooms).Returns([staffRoom]);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Hospitals).Returns(new All<IHospital> { hospital });
		var doctor = Mock.Get(fixture.Doctor);
		doctor.SetupGet(x => x.Gameworld).Returns(world.Object);
		var patient = fixture.Request.Object.Patient!;
		doctor.SetupGet(x => x.Location).Returns(patient.Location);
		doctor.Setup(x => x.ColocatedWith(patient)).Returns(true);
		var task = new EmploymentActiveTask(hospital, "Examination", new EmploymentActionPlan([
			new HospitalPatientPreparationActionStep(hospital, fixture.Request.Object),
			new HospitalSupplyPreparationActionStep(hospital, fixture.Request.Object),
			new HospitalServiceActionStep(hospital, fixture.Request.Object)
		]), Guid.NewGuid());
		Mock.Get(hospital.TaskBoard).SetupGet(x => x.ActiveTasks).Returns([task]);
		var ai = EmploymentWorkerAi(EmploymentAICapability.CanPerformMedicalServices);

		task.Assign(doctor.Object);
		Assert.IsNull(ai.ResolvePathTarget(doctor.Object));
		task.MarkStep(0, EmploymentActionStepStatus.Completed);
		task.ReleaseAssignment("Ready for orderly");
		Assert.AreSame(staffRoom, ai.ResolvePathTarget(doctor.Object));
	}

	[TestMethod]
	public void HospitalExamination_DiagnosticsFollowCurrentRoleAcrossHandoffWithoutReservingTheatre()
	{
		var fixture = HospitalSupplyFixture(includeOrderly: false);
		var hospital = fixture.Hospital.Object;
		SetupAvailableMedicalEmployee(fixture.Hospital);
		SetupAvailableSupplyEmployee(fixture.Hospital, hospital.SupplyRooms.Single());
		fixture.Request.Object.UsedInPlaceFallback = true;
		var task = new EmploymentActiveTask(hospital, "Examination", new EmploymentActionPlan([
			new HospitalPatientPreparationActionStep(hospital, fixture.Request.Object),
			new HospitalSupplyPreparationActionStep(hospital, fixture.Request.Object),
			new HospitalServiceActionStep(hospital, fixture.Request.Object)
		]), Guid.NewGuid());
		Mock.Get(hospital.TaskBoard).SetupGet(x => x.ActiveTasks).Returns([task]);
		var commands = new EmploymentCommandService();

		var escort = commands.RenderTaskDiagnostics(fixture.Doctor, hospital).StripANSIColour();
		Assert.IsNull(fixture.Request.Object.OperatingTheatreRoomId);
		Assert.IsTrue(fixture.Request.Object.UsedInPlaceFallback);
		StringAssert.Contains(escort, "CanPerformMedicalServices");
		Assert.IsFalse(escort.Contains("CanPrepareHospitalSupplies"), escort);
		task.MarkStep(0, EmploymentActionStepStatus.Completed);
		var supplies = commands.RenderTaskDiagnostics(fixture.Doctor, hospital).StripANSIColour();
		Assert.IsNull(fixture.Request.Object.OperatingTheatreRoomId);
		Assert.IsTrue(fixture.Request.Object.UsedInPlaceFallback);
		StringAssert.Contains(supplies, "CanPrepareHospitalSupplies");
		Assert.IsFalse(supplies.Contains("CanPerformMedicalServices"), supplies);
	}

	[TestMethod]
	public void HospitalExamination_AvailabilitySkipsUnreachableStaffBeforeBooking()
	{
		var hospital = new Mock<IHospital>();
		hospital.SetupGet(x => x.IsTrading).Returns(true);
		SetupAvailableMedicalEmployee(hospital);
		var reception = Room(7903, "Reception").Object;
		var patient = Character(7904, "Patient");
		patient.SetupGet(x => x.Location).Returns(reception);
		var procedure = new Mock<ISurgicalProcedure>();
		procedure.SetupGet(x => x.Procedure).Returns(SurgicalProcedureType.DetailedExamination);
		var service = new Mock<IHospitalService>();
		service.SetupGet(x => x.IsActive).Returns(true);
		service.SetupGet(x => x.RequiredEquipment).Returns([]);
		service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.DetailedExamination);
		service.SetupGet(x => x.SurgicalProcedure).Returns(procedure.Object);

		var unavailable = HospitalServiceAvailability.Evaluate(hospital.Object, service.Object, patient.Object, patient.Object);
		Assert.IsFalse(unavailable.Available);
		StringAssert.Contains(unavailable.Reason, "no medical employee available");

		var doctor = NpcCharacter(7905, "Second doctor",
			[EmploymentWorkerAi(EmploymentAICapability.CanPerformMedicalServices)]);
		doctor.SetupGet(x => x.Location).Returns(reception);
		hospital.Object.Employment.Hire(doctor.Object, Offer(Currency().Object, EmploymentRole.MedicalWorker,
			EmploymentAuthority.PerformMedicalServices), null);
		procedure.Setup(x => x.CanPerformProcedure(doctor.Object, patient.Object, It.IsAny<object[]>())).Returns(true);
		var available = HospitalServiceAvailability.Evaluate(hospital.Object, service.Object, patient.Object, patient.Object);
		Assert.IsTrue(available.Available, available.Reason);
	}

	[TestMethod]
	public void HospitalExamination_RepeatVisitChecksEquipmentInReservedTheatreBeforeStarting()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.DetailedExamination);
		var doctor = fixture.Doctor.Object;
		var patient = fixture.Patient.Object;
		var theatre = Mock.Get(patient.Location!);
		var hammer = Item(44, "reflex hammer", prototypeId: 64).Object;
		theatre.SetupGet(x => x.Characters).Returns([]);
		theatre.SetupGet(x => x.GameItems).Returns([hammer]);
		fixture.Hospital.SetupGet(x => x.OperatingTheatres).Returns([theatre.Object]);
		fixture.Hospital.SetupGet(x => x.IsTrading).Returns(true);
		fixture.Hospital.Setup(x => x.HasAuthority(doctor, EmploymentAuthority.PerformMedicalServices)).Returns(true);
		fixture.Doctor.Setup(x => x.CanSee(patient)).Returns(true);
		fixture.Request.OperatingTheatreRoomId = theatre.Object.Id;
		fixture.Service.SetupGet(x => x.PreferOperatingTheatre).Returns(true);
		fixture.Service.SetupGet(x => x.RequiredEquipment).Returns([
			new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForPrototype(64))
		]);
		var procedure = new Mock<ISurgicalProcedure>();
		procedure.SetupGet(x => x.Procedure).Returns(SurgicalProcedureType.DetailedExamination);
		procedure.Setup(x => x.CanPerformProcedure(doctor, patient, It.IsAny<object[]>())).Returns(true);
		var effect = (SurgicalProcedureEffect)RuntimeHelpers.GetUninitializedObject(typeof(SurgicalProcedureEffect));
		effect.Patient = patient;
		procedure.Setup(x => x.PerformProcedure(doctor, patient, It.IsAny<object[]>()))
			.Callback(() => fixture.Doctor.Setup(x => x.CombinedEffectsOfType<SurgicalProcedureEffect>()).Returns([effect]));
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(procedure.Object);
		var step = new HospitalServiceActionStep(fixture.Hospital.Object, fixture.Request);

		Assert.IsFalse(HospitalSupplyPreparationActionStep.HasPreparatorySupplyWork(fixture.Hospital.Object, fixture.Request));
		Assert.IsTrue(step.CanExecute(fixture.Context, doctor, out var reason), reason);
		Assert.IsFalse(fixture.Request.SupplyPrepared);
		theatre.SetupGet(x => x.GameItems).Returns([]);
		Assert.IsFalse(step.Execute(fixture.Context, doctor).Success);
		Assert.IsFalse(fixture.Request.SupplyPrepared);
		theatre.SetupGet(x => x.GameItems).Returns([hammer]);

		var result = step.Execute(fixture.Context, doctor);
		Assert.IsTrue(result.Success, result.Message);
		Assert.IsFalse(result.Completed);
		Assert.IsTrue(fixture.Request.SupplyPrepared);
		Assert.AreEqual(doctor.Id, fixture.Request.PreparedByEmployeeId);
		Assert.AreEqual(fixture.Request.Id, effect.HospitalRequestId);
		procedure.Verify(x => x.PerformProcedure(doctor, patient, It.IsAny<object[]>()), Times.Once);
	}

	[TestMethod]
	public void HospitalExamination_MissingProcedureEffectFailsInsteadOfWaitingForCallback()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.DetailedExamination);
		var procedure = new Mock<ISurgicalProcedure>();
		procedure.SetupGet(x => x.Procedure).Returns(SurgicalProcedureType.DetailedExamination);
		procedure.Setup(x => x.CanPerformProcedure(fixture.Doctor.Object, fixture.Patient.Object, It.IsAny<object[]>()))
			.Returns(true);
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(procedure.Object);

		var result = fixture.Execute();

		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "did not start a trackable procedure");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, fixture.Request.Status);
		procedure.Verify(x => x.PerformProcedure(fixture.Doctor.Object, fixture.Patient.Object, It.IsAny<object[]>()),
			Times.Once);
	}

	[TestMethod]
	public void HospitalExamination_LiveProcedureWaitsAndInterruptedCheckpointNeverRestarts()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.DetailedExamination);
		var procedure = new Mock<ISurgicalProcedure>();
		fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(procedure.Object);
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Examination started");
		fixture.Request.MarkCharged(12M, 0M);
		fixture.Hydrate("completed=False");
		var effect = (SurgicalProcedureEffect)RuntimeHelpers.GetUninitializedObject(typeof(SurgicalProcedureEffect));
		effect.HospitalRequestId = fixture.Request.Id;
		fixture.Doctor.Setup(x => x.CombinedEffectsOfType<SurgicalProcedureEffect>()).Returns([effect]);

		var waiting = fixture.Execute();

		Assert.IsTrue(waiting.Success, waiting.Message);
		Assert.IsFalse(waiting.Completed);
		Assert.AreEqual(HospitalServiceRequestStatus.InProgress, fixture.Request.Status);

		// A different patient's effect cannot stand in for the one lost on restart.
		effect.HospitalRequestId = fixture.Request.Id + 1;
		var interrupted = fixture.Execute();

		Assert.IsFalse(interrupted.Success);
		Assert.IsTrue(interrupted.Completed);
		StringAssert.Contains(interrupted.Message, "interrupted");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, fixture.Request.Status);
		Assert.AreEqual(12M, fixture.Request.AmountPaid);
		Assert.AreEqual(0M, fixture.Request.DebtCharged);
		procedure.Verify(x => x.PerformProcedure(It.IsAny<ICharacter>(), It.IsAny<ICharacter>(),
			It.IsAny<object[]>()), Times.Never);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalServiceActionStep_CompletedExaminationFinishesTaskWithoutRecallingPatient(bool inRecovery)
	{
		var hospital = new Mock<IHospital>();
		hospital.SetupGet(x => x.Id).Returns(729);
		hospital.SetupGet(x => x.FrameworkItemType).Returns("Hospital");
		hospital.SetupGet(x => x.IsTrading).Returns(true);
		hospital.Setup(x => x.HasAuthority(It.IsAny<ICharacter>(), EmploymentAuthority.PerformMedicalServices))
		        .Returns(true);
		hospital.SetupGet(x => x.EmploymentRegister).Returns(Mock.Of<IEmploymentRegister>());
		var doctor = Character(730, "Doctor").Object;
		var patient = Character(731, "Patient");
		var recovery = Room(732, "Recovery").Object;
		patient.SetupGet(x => x.Location).Returns(recovery);
		hospital.SetupGet(x => x.Locations).Returns([recovery]);
		var service = new Mock<IHospitalService>();
		service.SetupGet(x => x.Id).Returns(733);
		service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.DetailedExamination);
		var request = new Mock<IHospitalServiceRequest>();
		request.SetupGet(x => x.Id).Returns(734);
		request.SetupGet(x => x.Hospital).Returns(hospital.Object);
		request.SetupGet(x => x.Service).Returns(service.Object);
		request.SetupGet(x => x.Status).Returns(HospitalServiceRequestStatus.Completed);
		request.SetupGet(x => x.OperatingTheatreRoomId).Returns(735);
		request.SetupGet(x => x.ReturnRoomId).Returns(736);
		request.SetupGet(x => x.Patient).Returns(inRecovery ? patient.Object : null);
		var step = new HospitalServiceActionStep(hospital.Object, request.Object);
		var task = new EmploymentActiveTask(hospital.Object, "Examine patient", new EmploymentActionPlan([step]),
			Guid.NewGuid());
		task.Assign(doctor);
		task.MarkStep(0, EmploymentActionStepStatus.InProgress);
		var context = new EmploymentTaskContext(hospital.Object);

		var result = new EmploymentTaskDispatcher().AdvanceTask(task, context);

		Assert.IsTrue(result.Success, result.Message);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates.Single());
		Assert.IsEmpty(step.ExecutionLocationHints(context, doctor));
		request.Verify(x => x.MarkStatus(It.IsAny<HospitalServiceRequestStatus>(), It.IsAny<string>()), Times.Never);
		request.Verify(x => x.MarkCharged(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal?>()), Times.Never);
	}
}
