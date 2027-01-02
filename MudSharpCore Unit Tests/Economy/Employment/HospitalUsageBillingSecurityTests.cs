using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Health;
using MudSharp.Planes;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class HospitalBillingTestDbScope : IDisposable
	{
		private readonly FMDBState _previous = CaptureFMDBState();
		public FuturemudDatabaseContext Database { get; } = BuildContext();

		public HospitalBillingTestDbScope() => PrimeFMDB(Database);

		public void Dispose()
		{
			RestoreFMDBState(_previous);
			Database.Dispose();
		}
	}

	private sealed record HospitalBillingIds(long Doctor, long Patient, long Hospital, long Room, long Currency);

	private sealed class HospitalBillingFixture
	{
		public Mock<IHospital> Hospital { get; } = new();
		public Mock<IHospitalService> Service { get; } = new();
		public Mock<IHospitalService> BindingService { get; } = new();
		public Mock<ICharacter> Doctor { get; }
		public Mock<ICharacter> Patient { get; }
		public Mock<IWound> Wound { get; } = new();
		public Mock<ICharacterCommandManager> Commands { get; } = new();
		public List<WoundCareAction> Actions { get; } = [];
		public List<string> CommandsRun { get; } = [];
		public List<IGameItem> Supplies { get; } = [];
		public List<HospitalTreatmentPermissionEffect> Permissions { get; } = [];
		public HospitalPatientDebtAccount Account { get; }
		public HospitalServiceRequest Request { get; }
		public EmploymentActiveTask Task { get; }
		public EmploymentTaskContext Context { get; }
		public bool StartCommand { get; set; }
		public Action? BeforeCommand { get; set; }

		public HospitalBillingFixture(FuturemudDatabaseContext database, HospitalServiceType serviceType,
			decimal balance = 0.0M, decimal maximumDebt = 20.0M,
			HospitalPaymentMethod paymentMethod = HospitalPaymentMethod.Debt, HospitalBillingIds? seeded = null)
		{
			var currency = Currency();
			if (seeded is not null)
			{
				currency.SetupGet(x => x.Id).Returns(seeded.Currency);
			}

			Doctor = Character(seeded?.Doctor ?? 401, "Doctor");
			Patient = Character(seeded?.Patient ?? 402, "Patient");
			var world = Gameworld(currency.Object, new Dictionary<long, ICharacter>
			{
				[Doctor.Object.Id] = Doctor.Object, [Patient.Object.Id] = Patient.Object
			});
			world.SetupGet(x => x.SaveManager).Returns(seeded is null ? new Mock<ISaveManager>().Object : new SaveManager());
			Doctor.SetupGet(x => x.Gameworld).Returns(world.Object);
			var doctorBody = new Mock<IBody>();
			doctorBody.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			Doctor.SetupGet(x => x.Body).Returns(doctorBody.Object);
			Patient.SetupGet(x => x.Gameworld).Returns(world.Object);
			var room = Room(seeded?.Room ?? 403, "clinic");
			room.Setup(x => x.LayerCharacters(It.IsAny<RoomLayer>())).Returns([Doctor.Object, Patient.Object]);
			Doctor.SetupGet(x => x.Location).Returns(room.Object);
			Patient.SetupGet(x => x.Location).Returns(room.Object);
			Doctor.Setup(x => x.ColocatedWith(Patient.Object)).Returns(true);
			Doctor.Setup(x => x.CanSee(Patient.Object)).Returns(true);
			Hospital.Setup(x => x.HasAuthority(Doctor.Object, EmploymentAuthority.PerformMedicalServices)).Returns(true);
			Supplies.Add(CareItem(410, room.Object, TreatmentType.Trauma, TreatmentType.Close,
				TreatmentType.Clean, TreatmentType.Tend, TreatmentType.AntiInflammatory));
			room.SetupGet(x => x.GameItems).Returns(() => Supplies);
			room.Setup(x => x.CanGetAccess(It.IsAny<IGameItem>(), Doctor.Object)).Returns(true);
			FollowActions<Binding>();
			FollowActions<Suturing>();
			FollowActions<CleaningWounds>();
			FollowActions<TendingWounds>();
			Doctor.Setup(x => x.CombinedEffectsOfType<WoundCareAction>())
				.Returns(() => Actions);
			Doctor.Setup(x => x.RemoveEffect(It.IsAny<WoundCareAction>(), true))
				.Callback<MudSharp.Effects.IEffect, bool>((effect, _) => Actions.Remove((WoundCareAction)effect));
			Patient.Setup(x => x.AddEffect(It.IsAny<HospitalTreatmentPermissionEffect>()))
				.Callback<MudSharp.Effects.IEffect>(effect => Permissions.Add((HospitalTreatmentPermissionEffect)effect));
			Patient.Setup(x => x.RemoveEffect(It.IsAny<HospitalTreatmentPermissionEffect>(), true))
				.Callback<MudSharp.Effects.IEffect, bool>((effect, _) => Permissions.Remove((HospitalTreatmentPermissionEffect)effect));
			var body = new Mock<IBody>();
			body.SetupGet(x => x.TotalBloodVolumeLitres).Returns(5.0);
			body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(5.0);
			Patient.SetupGet(x => x.Body).Returns(body.Object);
			Wound.SetupGet(x => x.BleedStatus).Returns(BleedStatus.Bleeding);
			Wound.Setup(x => x.CanBeTreated(It.IsAny<TreatmentType>())).Returns(Difficulty.Impossible);
			Wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Normal);
			Patient.SetupGet(x => x.Wounds).Returns([Wound.Object]);
			Patient.Setup(x => x.VisibleWounds(It.IsAny<IPerceiver>(), WoundExaminationType.Examination))
				.Returns([Wound.Object]);
			Hospital.SetupGet(x => x.Id).Returns(seeded?.Hospital ?? 404);
			Hospital.SetupGet(x => x.Name).Returns("clinic");
			Hospital.SetupGet(x => x.FrameworkItemType).Returns("Hospital");
			Hospital.SetupGet(x => x.EmploymentHostType).Returns(EmploymentHostType.Hospital);
			Hospital.SetupGet(x => x.Gameworld).Returns(world.Object);
			Hospital.SetupGet(x => x.Currency).Returns(currency.Object);
			var serviceId = seeded is null ? 405L : new HospitalService(Hospital.Object, "Combined care", serviceType, 0M).Id;
			Service.SetupGet(x => x.Id).Returns(serviceId);
			Service.SetupGet(x => x.Name).Returns(serviceType.ToString());
			Service.SetupGet(x => x.ServiceType).Returns(serviceType);
			Service.SetupGet(x => x.AllowDebt).Returns(true);
			Service.SetupGet(x => x.RequiredEquipment).Returns([]);
			BindingService.SetupGet(x => x.Id).Returns(406);
			BindingService.SetupGet(x => x.RequiredEquipment).Returns([]);
			BindingService.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.Binding);
			BindingService.SetupGet(x => x.IsActive).Returns(true);
			BindingService.SetupGet(x => x.Price).Returns(12.5M);
			Hospital.SetupGet(x => x.Services).Returns([Service.Object, BindingService.Object]);
			var accountRecord = new MudSharp.Models.HospitalPatientDebtAccount
			{
				Id = seeded is null ? 407 : 0, HospitalId = Hospital.Object.Id,
				PatientId = Patient.Object.Id, PatientName = "Patient",
				Balance = balance, MaximumDebt = maximumDebt, LastUpdatedAtUtc = DateTime.UtcNow
			};
			var requestRecord = new MudSharp.Models.HospitalServiceRequest
			{
				Id = seeded is null ? 408 : 0, HospitalId = Hospital.Object.Id, HospitalServiceId = Service.Object.Id,
				RequesterId = Patient.Object.Id, PatientId = Patient.Object.Id,
				RequesterName = "Patient", PatientName = "Patient",
				Status = (int)HospitalServiceRequestStatus.Queued, PaymentMethod = (int)paymentMethod,
				CreatedAtUtc = DateTime.UtcNow, LastUpdatedAtUtc = DateTime.UtcNow,
				OperationalNotes = string.Empty, ProcedureParameters = string.Empty
			};
			database.HospitalPatientDebtAccounts.Add(accountRecord);
			database.HospitalServiceRequests.Add(requestRecord);
			database.SaveChanges();
			Account = new HospitalPatientDebtAccount(accountRecord, Hospital.Object);
			Request = new HospitalServiceRequest(requestRecord, Hospital.Object);
			Hospital.Setup(x => x.DebtAccountFor(Patient.Object, It.IsAny<bool>())).Returns(Account);
			Hospital.Setup(x => x.DebtAccountFor(Patient.Object.Id)).Returns(Account);
			var employment = EmploymentPersistenceStore.LoadOrCreate(Hospital.Object);
			Hospital.SetupGet(x => x.Employment).Returns(employment);
			Hospital.SetupGet(x => x.EmploymentRegister).Returns(employment.EmploymentRegister);
			Hospital.SetupGet(x => x.TaskBoard).Returns(employment.TaskBoard);
			Task = (EmploymentActiveTask)employment.TaskBoard.CreateActiveTask("treat patient",
				new EmploymentActionPlan([new HospitalServiceActionStep(Hospital.Object, Request)]), null);
			Task.Assign(Doctor.Object);
			if (seeded is not null)
			{
				Request.EmploymentTaskId = Task.Id;
				world.Object.SaveManager.Flush();
			}
			Context = new EmploymentTaskContext(Hospital.Object);
			Context.HydrateTaskState(Task, 0);
			var tree = new Mock<ICharacterCommandTree>();
			tree.SetupGet(x => x.Commands).Returns(Commands.Object);
			Doctor.SetupGet(x => x.CommandTree).Returns(tree.Object);
			Commands.Setup(x => x.Execute(Doctor.Object, It.IsAny<string>(), It.IsAny<CharacterState>(),
					It.IsAny<PermissionLevel>(), It.IsAny<IOutputHandler>()))
				.Returns((ICharacter _, string command, CharacterState _, PermissionLevel _, IOutputHandler _) =>
				{
					CommandsRun.Add(command);
					BeforeCommand?.Invoke();
					if (StartCommand)
					{
						// Let the test explicitly finish, cancel or lose the delayed action.
						var type = command.Split(' ')[0] switch
						{
							"bind" => typeof(Binding),
							"suture" => typeof(Suturing),
							"cleanwounds" => typeof(CleaningWounds),
							"tend" => typeof(TendingWounds),
							_ => throw new InvalidOperationException(command)
						};
						var effect = (WoundCareAction)RuntimeHelpers.GetUninitializedObject(type);
						effect.TargetCharacter = Patient.Object;
						Actions.Add(effect);
					}

					return StartCommand;
				});
		}

		private void FollowActions<T>() where T : WoundCareAction
		{
			Doctor.Setup(x => x.EffectsOfType<T>(It.IsAny<Predicate<T>>())).Returns(() => Actions.OfType<T>());
		}

		public void Finish()
		{
			var action = Actions.Single();
			Actions.Clear();
			action.OnTreatmentFinished!.Invoke();
		}

		public EmploymentActionStepResult Execute() => HospitalMedicalServiceRunner.ExecuteServiceRequest(
			Context, Doctor.Object, Hospital.Object, Request);

		public void Hydrate(string payload)
		{
			Task.MarkStep(0, EmploymentActionStepStatus.InProgress,
				new EmploymentActionStepOperationalState(OperationalPayload:
					$"hospitalservice;hospital={Hospital.Object.Id};request={Request.Id};type={Service.Object.ServiceType};{payload}"));
			Context.HydrateTaskState(Task, 0);
		}
	}

	[TestMethod]
	[DataRow(HospitalServiceType.Stabilisation)]
	[DataRow(HospitalServiceType.FullTreatment)]
	public void HospitalUsageBilling_InsufficientCredit_PreventsTreatment(HospitalServiceType serviceType)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, serviceType, balance: 15.0M);
		var result = fixture.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "usage charge could not be secured");
		Assert.AreEqual(15.0M, fixture.Account.Balance);
		Assert.AreEqual(0.0M, fixture.Request.DebtCharged);
		fixture.Commands.Verify(x => x.Execute(It.IsAny<ICharacter>(), It.IsAny<string>(), It.IsAny<CharacterState>(),
			It.IsAny<PermissionLevel>(), It.IsAny<IOutputHandler>()), Times.Never);
		fixture.Wound.Verify(x => x.Treat(It.IsAny<IPerceiver>(), It.IsAny<TreatmentType>(),
			It.IsAny<ITreatment>(), It.IsAny<Outcome>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void HospitalUsageBilling_ReservationAndTaskCheckpoint_AreSavedBeforeCommand()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		fixture.BeforeCommand = () =>
		{
			Assert.AreEqual(12.5M, scope.Database.HospitalPatientDebtAccounts.AsNoTracking().Single().Balance);
			Assert.AreEqual(12.5M, scope.Database.HospitalServiceRequests.AsNoTracking().Single().DebtCharged);
			StringAssert.Contains(scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload,
				"reserved=bind:1:12.5");
		};
		Assert.IsTrue(fixture.Execute().Success);
		Assert.AreEqual(12.5M, fixture.Account.Balance);
		Assert.IsTrue(fixture.Execute().Success);
		Assert.AreEqual(12.5M, fixture.Account.Balance, "A repeated active-phase heartbeat must not debit again.");
		fixture.BindingService.SetupGet(x => x.Price).Returns(500.0M);
		fixture.Finish();
		fixture.Patient.Setup(x => x.VisibleWounds(It.IsAny<IPerceiver>(), WoundExaminationType.Examination)).Returns([]);
		var completed = fixture.Execute();
		Assert.IsTrue(completed.Success, completed.Message);
		Assert.IsTrue(completed.Completed);
		Assert.AreEqual(12.5M, fixture.Request.Price, "Delivered care keeps its reserved price.");
		Assert.AreEqual(12.5M, fixture.Request.DebtCharged);
	}

	[TestMethod]
	public void HospitalUsageBilling_UnstartedPhase_RefundsPrepaidCreditExactly()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: -25.0M);
		Assert.IsFalse(fixture.Execute().Success);
		Assert.AreEqual(-25.0M, fixture.Account.Balance);
		Assert.AreEqual(0.0M, fixture.Request.DebtCharged);
		Assert.AreEqual(-25.0M, scope.Database.HospitalPatientDebtAccounts.AsNoTracking().Single().Balance);
		Assert.IsFalse(fixture.Task.StepOperationalStates[0].OperationalPayload?.Contains("reserved=bind") ?? false);
	}

	[TestMethod]
	public void HospitalUsageBilling_WaivedPhase_DoesNotAccessDebt()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment,
			paymentMethod: HospitalPaymentMethod.Waived) { StartCommand = true };
		fixture.Service.SetupGet(x => x.AllowDebt).Returns(false);
		fixture.Account.IsSuspended = true;
		Assert.IsTrue(fixture.Execute().Success);
		Assert.AreEqual(0.0M, fixture.Request.DebtCharged);
		Assert.AreEqual(12.5M, fixture.Request.Price);
		fixture.Hospital.Verify(x => x.DebtAccountFor(It.IsAny<ICharacter>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void HospitalUsageBilling_LegacyUsage_IsReconciledOnlyOnce()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment);
		fixture.Patient.Setup(x => x.VisibleWounds(It.IsAny<IPerceiver>(), WoundExaminationType.Examination)).Returns([]);
		fixture.Hydrate("done=bind;charges=Binding:1");
		Assert.IsTrue(fixture.Execute().Success);
		Assert.AreEqual(12.5M, fixture.Account.Balance);
		Assert.AreEqual(12.5M, fixture.Request.DebtCharged);
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "resume legacy checkpoint");
		fixture.Hydrate("done=bind;charges=Binding:1;reserved=bind:1:12.5");
		Assert.IsTrue(fixture.Execute().Success);
		Assert.AreEqual(12.5M, fixture.Account.Balance);
	}

	[TestMethod]
	public void HospitalUsageBilling_StartedPhaseCancellation_RetainsCharge()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		Assert.IsTrue(fixture.Execute().Success);
		fixture.Request.MarkStatus(HospitalServiceRequestStatus.Cancelled, "patient cancelled");
		Assert.IsFalse(fixture.Execute().Success);
		Assert.AreEqual(12.5M, fixture.Account.Balance);
		Assert.AreEqual(12.5M, fixture.Request.DebtCharged);
	}

	[TestMethod]
	public void HospitalUsageBilling_InterleavedRequests_CannotReuseReservedCredit()
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		Assert.IsTrue(fixture.Execute().Success);
		var secondRequest = new HospitalServiceRequest(fixture.Hospital.Object, fixture.Service.Object,
			fixture.Patient.Object, fixture.Patient.Object, HospitalPaymentMethod.Debt);
		var secondTask = (EmploymentActiveTask)fixture.Hospital.Object.TaskBoard.CreateActiveTask("second treatment",
			new EmploymentActionPlan([new HospitalServiceActionStep(fixture.Hospital.Object, secondRequest)]), null);
		secondTask.Assign(fixture.Doctor.Object);
		var secondContext = new EmploymentTaskContext(fixture.Hospital.Object);
		secondContext.HydrateTaskState(secondTask, 0);
		var result = HospitalMedicalServiceRunner.ExecuteServiceRequest(secondContext, fixture.Doctor.Object,
			fixture.Hospital.Object, secondRequest);
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "usage charge could not be secured");
		Assert.AreEqual(12.5M, fixture.Account.Balance);
		Assert.AreEqual(0.0M, secondRequest.DebtCharged);
		fixture.Commands.Verify(x => x.Execute(It.IsAny<ICharacter>(), It.IsAny<string>(), It.IsAny<CharacterState>(),
			It.IsAny<PermissionLevel>(), It.IsAny<IOutputHandler>()), Times.Once);
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(false, false)]
	public void HospitalUsageBilling_UnavailableDebt_PreventsCare(bool suspended, bool allowDebt)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		fixture.Account.IsSuspended = suspended;
		fixture.Service.SetupGet(x => x.AllowDebt).Returns(allowDebt);
		Assert.IsFalse(fixture.Execute().Success);
		Assert.AreEqual(0.0M, fixture.Account.Balance);
		fixture.Commands.Verify(x => x.Execute(It.IsAny<ICharacter>(), It.IsAny<string>(), It.IsAny<CharacterState>(),
			It.IsAny<PermissionLevel>(), It.IsAny<IOutputHandler>()), Times.Never);
	}

	[TestMethod]
	[DataRow(HospitalServiceType.Stabilisation)]
	[DataRow(HospitalServiceType.FullTreatment)]
	public void HospitalUsageBilling_LegacyActiveTransfusion_RequiresCreditBeforeResumption(HospitalServiceType serviceType)
	{
		using var scope = new HospitalBillingTestDbScope();
		var fixture = new HospitalBillingFixture(scope.Database, serviceType, balance: 15.0M);
		fixture.BindingService.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.BloodTransfusion);
		fixture.Hydrate("active=bloodtransfusion;activecount=0;blood=kind:bloodtransfusion|stage:dripping|target:0.5");
		var result = fixture.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "usage charge could not be secured");
		Assert.AreEqual(15.0M, fixture.Account.Balance);
		Assert.AreEqual(0.0M, fixture.Request.DebtCharged);
		Mock.Get(fixture.Patient.Object.Body).VerifySet(x => x.CurrentBloodVolumeLitres = It.IsAny<double>(), Times.Never);
	}
}
