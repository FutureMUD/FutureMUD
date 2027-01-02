#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;
using MudSharp.Planes;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private static Mock<IHospitalService> CareComponent(HospitalServiceType type, decimal price)
	{
		var component = new Mock<IHospitalService>();
		component.SetupGet(x => x.Id).Returns(1000L + (int)type);
		component.SetupGet(x => x.Name).Returns(type.ToString());
		component.SetupGet(x => x.ServiceType).Returns(type);
		component.SetupGet(x => x.IsActive).Returns(true);
		component.SetupGet(x => x.Price).Returns(price);
		component.SetupGet(x => x.OfferingMode).Returns(HospitalServiceOfferingMode.CombinedOnly);
		component.SetupGet(x => x.RequiredEquipment).Returns([]);
		return component;
	}

	private static void ConfigureCombinedCare(Mock<IHospital> hospital, Mock<IHospitalService> parent)
	{
		hospital.SetupGet(x => x.Services).Returns([parent.Object,
			CareComponent(HospitalServiceType.Binding, 7M).Object,
			CareComponent(HospitalServiceType.WoundClosing, 13M).Object,
			CareComponent(HospitalServiceType.WoundCleaning, 11M).Object,
			CareComponent(HospitalServiceType.WoundTending, 17M).Object]);
	}

	private static IGameItem CareItem(long id, IRoom room, params TreatmentType[] types)
	{
		var item = Item(id, $"stock {id}", [room]);
		item.SetupGet(x => x.Location).Returns(room);
		item.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		var treatment = new Mock<ITreatment>();
		treatment.SetupGet(x => x.Parent).Returns(item.Object);
		treatment.SetupGet(x => x.UsesRemaining).Returns(-1);
		treatment.Setup(x => x.IsTreatmentType(It.IsAny<TreatmentType>())).Returns((TreatmentType type) => types.Contains(type));
		item.Setup(x => x.GetItemType<ITreatment>()).Returns(treatment.Object);
		return item.Object;
	}

	[TestMethod]
	[DataRow("customer")]
	[DataRow("display")]
	[DataRow("customer bag")]
	[DataRow("display bag")]
	public void HospitalApothecary_OnlyUsesIndependentDressingsAtASharedCounter(string source)
	{
		var hospital = new Mock<IHospital>();
		var service = CareComponent(HospitalServiceType.Binding, 3M);
		var counter = Room(2, "Shared counter");
		var cupboard = Room(6, "Supply cupboard");
		var retail = CareItem(116, counter.Object, TreatmentType.Trauma);
		var held = source.EndsWith("bag", StringComparison.Ordinal) ? Item(115, "bag").Object : retail;
		if (retail != held) Mock.Get(retail).SetupGet(x => x.ContainedIn).Returns(held);
		if (source.StartsWith("display", StringComparison.Ordinal))
		{
			Mock.Get(held).Setup(x => x.AffectedBy<ItemOnDisplayInShop>()).Returns(true);
		}
		else
		{
			Mock.Get(held).SetupGet(x => x.HasOwner).Returns(true);
			Mock.Get(held).Setup(x => x.IsOwnedBy(hospital.Object)).Returns(false);
		}

		var supply = CareItem(128, cupboard.Object, TreatmentType.Trauma);
		counter.SetupGet(x => x.GameItems).Returns([retail]);
		cupboard.SetupGet(x => x.GameItems).Returns([supply]);
		hospital.SetupGet(x => x.WaitingRooms).Returns([counter.Object]);
		hospital.SetupGet(x => x.SupplyRooms).Returns([cupboard.Object]);
		Assert.IsFalse(HospitalSupplyPreparationActionStep.TreatmentLocationSuppliesAreReady(hospital.Object,
			service.Object, null, [counter.Object]), "The counter must not displace the cupboard delivery.");
		Assert.IsTrue(HospitalSupplyPreparationActionStep.RequiresSupplyPreparation(hospital.Object, service.Object, null));
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(hospital.Object, service.Object,
			null, [retail, supply], out var selected, out var reason, service.Object), reason);
		Assert.AreSame(supply, selected.Single());
		Mock.Get(supply).SetupGet(x => x.HasOwner).Returns(true);
		Mock.Get(supply).Setup(x => x.IsOwnedBy(hospital.Object)).Returns(true);
		counter.SetupGet(x => x.GameItems).Returns([retail, supply]);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TreatmentLocationSuppliesAreReady(hospital.Object,
			service.Object, null, [counter.Object]));
	}

	private sealed class BedsideSupplyProbe(ICharacter medic, ICharacter patient) : WoundCareAction(medic, patient)
	{
		internal IInventoryPlanTemplate Plan(IInventoryPlanTemplate template) =>
			HospitalTreatmentSupplies.ForBedsideCare(template, TreatmentHospital);

		internal IGameItem[] EligibleHeldItems() => HeldSupplies.ToArray();
	}

	[TestMethod]
	public void HospitalApothecary_DelayedCareRetainsHospitalBoundaryWithoutChangingThePlayersPlan()
	{
		var world = Mock.Of<IFuturemud>();
		var patient = Character(2, "Customer");
		var doctor = Character(3, "Healer");
		var other = Character(4, "Friend");
		var hospital = Mock.Of<IHospital>();
		var request = Mock.Of<IHospitalServiceRequest>(x => x.Hospital == hospital);
		var counter = Room(2, "Shared counter").Object;
		var sold = CareItem(116, counter, TreatmentType.Trauma);
		var retail = CareItem(117, counter, TreatmentType.Trauma);
		var clinic = CareItem(128, counter, TreatmentType.Trauma);
		var wrong = CareItem(129, counter, TreatmentType.Clean);
		Mock.Get(sold).SetupGet(x => x.HasOwner).Returns(true);
		Mock.Get(sold).Setup(x => x.IsOwnedBy(patient.Object)).Returns(true);
		Mock.Get(retail).Setup(x => x.AffectedBy<ItemOnDisplayInShop>()).Returns(true);
		var body = new Mock<MudSharp.Body.IBody>();
		body.SetupGet(x => x.HeldOrWieldedItems).Returns([sold, retail, clinic]);
		doctor.SetupGet(x => x.Body).Returns(body.Object);
		var permission = new HospitalTreatmentPermissionEffect(patient.Object, doctor.Object, request);
		var permissions = new List<HospitalTreatmentPermissionEffect> { permission };
		patient.Setup(x => x.EffectsOfType<HospitalTreatmentPermissionEffect>(null)).Returns(permissions);
		var action = new BedsideSupplyProbe(doctor.Object, patient.Object);
		var original = new InventoryPlanActionHold(world, 0, 0,
			item => item.GetItemType<ITreatment>()?.IsTreatmentType(TreatmentType.Trauma) == true, null);
		var template = new InventoryPlanTemplate(world, original) { Options = InventoryPlanOptions.DoNotClearHands };
		Assert.AreSame(template, new BedsideSupplyProbe(other.Object, patient.Object).Plan(template));
		permissions.Clear();

		var treatmentPlan = action.Plan(template);
		Assert.AreEqual(template.Options, treatmentPlan.Options);
		var selected = ((InventoryPlanAction)treatmentPlan.FirstPhase.Actions.Single()).PrimaryItemSelector;
		Assert.IsFalse(selected(sold));
		Assert.IsFalse(selected(retail));
		Assert.IsFalse(selected(wrong));
		Assert.IsTrue(selected(clinic));
		CollectionAssert.AreEqual(new[] { clinic }, action.EligibleHeldItems());
		Mock.Get(clinic).SetupGet(x => x.HasOwner).Returns(true);
		Assert.IsFalse(selected(clinic), "Ownership must be checked again on subsequent ticks.");
		Assert.IsEmpty(action.EligibleHeldItems());
		Assert.IsTrue(original.PrimaryItemSelector(sold));
		Assert.AreSame(template, new BedsideSupplyProbe(doctor.Object, patient.Object).Plan(template));
	}

	private static void PrepareForClosing(HospitalBillingFixture visit)
	{
		visit.Wound.SetupGet(x => x.BleedStatus).Returns(BleedStatus.TraumaControlled);
		visit.Wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Impossible);
		visit.Wound.Setup(x => x.CanBeTreated(TreatmentType.Close)).Returns(Difficulty.Normal);
		visit.Wound.Setup(x => x.CanBeTreated(TreatmentType.Clean)).Returns(Difficulty.Normal);
		visit.Wound.Setup(x => x.CanBeTreated(TreatmentType.Antiseptic)).Returns(Difficulty.Normal);
		visit.Wound.Setup(x => x.CanBeTreated(TreatmentType.Tend)).Returns(Difficulty.Normal);
	}

	[TestMethod]
	[DataRow(HospitalServiceType.Stabilisation, 20)]
	[DataRow(HospitalServiceType.FullTreatment, 48)]
	public void HospitalCombinedCare_ChargesOnlyStartedPhasesAndPersistsFinishedWork(HospitalServiceType type, int total)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, type, balance: -30M) { StartCommand = true };
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		visit.BeforeCommand = () => Assert.AreEqual(visit.Request.Id, visit.Permissions.Single().RequestId);
		Assert.IsTrue(visit.Execute().Success);
		Assert.IsEmpty(visit.Permissions);
		Assert.AreEqual(-23M, visit.Account.Balance);
		PrepareForClosing(visit);
		Assert.IsFalse(visit.Execute().Completed);
		Assert.HasCount(1, visit.CommandsRun, "An eligible second phase cannot start over a live binding action.");
		visit.Finish();

		var checkpoint = scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload!;
		StringAssert.Contains(checkpoint, "done=bind");
		StringAssert.Contains(checkpoint, "reserved=bind:1:7");
		Assert.IsFalse(checkpoint.Contains("active="));
		visit.Context.HydrateTaskState(visit.Task, 0);
		Assert.IsTrue(visit.Execute().Success);
		Assert.AreEqual(-10M, visit.Account.Balance);
		visit.Finish();
		var commands = new List<string> { "bind #1", "suture #1" };
		if (type == HospitalServiceType.FullTreatment)
		{
			Assert.IsTrue(visit.Execute().Success);
			Assert.AreEqual(1M, visit.Account.Balance, "Clean and antiseptic are one quoted cleaning.");
			visit.Finish();
			Assert.IsTrue(visit.Execute().Success);
			visit.Finish();
			commands.AddRange(["cleanwounds #1", "tend #1"]);
		}

		var result = visit.Execute();
		Assert.IsTrue(result.Success && result.Completed, result.Message);
		Assert.IsTrue(visit.Execute().Completed);
		CollectionAssert.AreEqual(commands, visit.CommandsRun);
		Assert.IsEmpty(visit.Permissions);
		Assert.AreEqual((decimal)total, visit.Request.DebtCharged);
		Assert.AreEqual((decimal)total, visit.Request.Price);
		Mock.Get(visit.Patient.Object.OutputHandler).Verify(x => x.Send(
			It.Is<string>(line => line.Contains("Total charged") && line.Contains($"{total}.00 test dollars")),
			true, false), Times.Once);
		Assert.AreEqual(total - 30M, scope.Database.HospitalPatientDebtAccounts.AsNoTracking().Single().Balance);
		Assert.AreEqual((decimal)total, scope.Database.HospitalServiceRequests.AsNoTracking().Single().DebtCharged);
	}

	[TestMethod]
	[DataRow("credit")]
	[DataRow("missing")]
	[DataRow("refused")]
	public void HospitalCombinedCare_FailedSecondStartPreservesFirstReceiptAndStock(string failure)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment,
			balance: -10M, maximumDebt: failure == "credit" ? 0M : 20M) { StartCommand = true };
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		Assert.IsTrue(visit.Execute().Success);
		PrepareForClosing(visit);
		visit.Finish();
		if (failure == "missing")
		{
			visit.Supplies.Clear();
		}

		visit.StartCommand = failure != "refused";
		var refused = visit.Execute();
		Assert.IsFalse(refused.Success, refused.Message);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, visit.Request.Status);
		Assert.AreEqual(failure == "refused" ? 2 : 1, visit.CommandsRun.Count);
		Assert.IsEmpty(visit.Permissions);
		Assert.IsEmpty(visit.Actions);
		Assert.AreEqual(7M, visit.Request.DebtCharged);
		Assert.AreEqual(7M, visit.Request.Price);
		Assert.AreEqual(-3M, scope.Database.HospitalPatientDebtAccounts.AsNoTracking().Single().Balance);
		Mock.Get(visit.Patient.Object.OutputHandler).Verify(x => x.Send(
			It.Is<string>(line => line.Contains("Total charged") && line.Contains("7.00 test dollars")),
			true, false), Times.Once);
		var checkpoint = scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload!;
		StringAssert.Contains(checkpoint, "reserved=bind:1:7");
		Assert.IsFalse(checkpoint.Contains("suture"));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalCombinedCare_LostOrForeignActionCannotAdvanceOrRebill(bool foreignAction)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation) { StartCommand = true };
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		Assert.IsTrue(visit.Execute().Success);
		var action = visit.Actions.Single();
		if (foreignAction)
		{
			action.HospitalRequestId = 999;
			Assert.AreEqual(0, HospitalMedicalServiceRunner.StopWoundCare(visit.Doctor.Object, visit.Request));
			Assert.HasCount(1, visit.Actions);
		}
		else
		{
			visit.Actions.Clear();
		}

		PrepareForClosing(visit);
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "interrupted");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, visit.Request.Status);
		action.OnTreatmentFinished?.Invoke();
		Assert.IsFalse(visit.Execute().Success);
		Assert.AreEqual(7M, visit.Account.Balance);
		Assert.HasCount(1, visit.CommandsRun);
		Assert.IsFalse(visit.Task.StepOperationalStates[0].OperationalPayload!.Contains("done=bind"));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalCombinedCare_DisabledOrStandaloneServiceNeverRunsFree(bool standalone)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation) { StartCommand = true };
		visit.BindingService.SetupGet(x => x.IsActive).Returns(standalone);
		visit.BindingService.SetupGet(x => x.OfferingMode).Returns(standalone
			? HospitalServiceOfferingMode.StandaloneOnly : HospitalServiceOfferingMode.CombinedOnly);
		Assert.IsFalse(visit.Execute().Success);
		Assert.IsEmpty(visit.CommandsRun);
		Assert.AreEqual(0M, visit.Request.DebtCharged);
	}

	[TestMethod]
	public void HospitalCombinedCare_FreePhaseAndSeparateTendingApplicationsUseConfiguredRates()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		visit.BindingService.SetupGet(x => x.Price).Returns(0M);
		var tend = CareComponent(HospitalServiceType.WoundTending, 5M);
		visit.Hospital.SetupGet(x => x.Services).Returns([tend.Object, visit.BindingService.Object, visit.Service.Object]);
		Assert.IsTrue(visit.Execute().Success);
		Assert.AreEqual(0M, visit.Account.Balance);
		visit.Finish();
		PrepareForClosing(visit);
		visit.Wound.Setup(x => x.CanBeTreated(TreatmentType.AntiInflammatory)).Returns(Difficulty.Easy);
		Assert.IsTrue(visit.Execute().Success);
		visit.Finish();
		Assert.IsTrue(visit.Execute().Completed);
		CollectionAssert.AreEqual(new[] { "bind #1", "tend #1" }, visit.CommandsRun);
		Assert.AreEqual(10M, visit.Account.Balance);
		StringAssert.Contains(visit.Request.OperationalNotes, "2x Wound Tending");
	}

	[TestMethod]
	public void HospitalCombinedCare_CancellationStopsOnlyTheBookedAction()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation) { StartCommand = true };
		Assert.IsTrue(visit.Execute().Success);
		var action = visit.Actions.Single();
		Assert.AreEqual(1, HospitalMedicalServiceRunner.StopWoundCare(visit.Doctor.Object, visit.Request));
		Assert.IsNull(action.OnTreatmentFinished);
		Assert.IsEmpty(visit.Actions);
		Assert.AreEqual(0, HospitalMedicalServiceRunner.StopWoundCare(visit.Doctor.Object, visit.Request));
		Assert.AreEqual(12.5M, visit.Account.Balance);
	}

	[TestMethod]
	public void HospitalCombinedCare_CommandExceptionLeavesNoPermissionOrDebit()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation, balance: -10M);
		visit.BeforeCommand = () => throw new InvalidOperationException("native command stopped");
		Assert.ThrowsExactly<InvalidOperationException>(() => visit.Execute());
		Assert.IsEmpty(visit.Permissions);
		Assert.AreEqual(-10M, scope.Database.HospitalPatientDebtAccounts.AsNoTracking().Single().Balance);
		Assert.AreEqual(0M, visit.Request.DebtCharged);
		Assert.IsFalse(visit.Task.StepOperationalStates[0].OperationalPayload!.Contains("active="));
	}

	[TestMethod]
	[DataRow(HospitalPaymentMethod.Debt)]
	[DataRow(HospitalPaymentMethod.Waived)]
	public void HospitalCombinedCare_ColdPendingReservationIsReversedExactlyOnce(HospitalPaymentMethod method)
	{
		using var scope = new HospitalBillingTestDbScope();
		var charged = method == HospitalPaymentMethod.Debt ? 20M : 0M;
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: charged - 30M,
			paymentMethod: method);
		visit.Request.MarkCharged(0M, charged, 20M);
		visit.Hydrate("active=suture;activecount=1;pending=true;done=bind;charges=Binding:1;reserved=bind:1:7,suture:1:13");
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "reservation was released");
		Assert.IsFalse(visit.Execute().Success);
		Assert.IsEmpty(visit.CommandsRun);
		Assert.AreEqual(7M, visit.Request.Price);
		Assert.AreEqual(charged == 0M ? 0M : 7M, visit.Request.DebtCharged);
		Assert.AreEqual(charged == 0M ? -30M : -23M, visit.Account.Balance);
		var checkpoint = scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload!;
		StringAssert.Contains(checkpoint, "reserved=bind:1:7");
		Assert.IsFalse(checkpoint.Contains("suture"));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalCombinedCare_ReloadAfterReleaseCannotRestartARefusedPhase(bool earlierBinding)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation, balance: -30M)
		{
			StartCommand = earlierBinding
		};
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		if (earlierBinding)
		{
			Assert.IsTrue(visit.Execute().Success);
			visit.Finish();
			PrepareForClosing(visit);
			visit.StartCommand = false;
		}

		Assert.IsFalse(visit.Execute().Success);
		// Reload just the independently committed state. The failure note and
		// terminal request status were still waiting for the ordinary save.
		var row = scope.Database.HospitalServiceRequests.AsNoTracking().Single();
		var request = new HospitalServiceRequest(row, visit.Hospital.Object);
		Assert.AreEqual(HospitalServiceRequestStatus.InProgress, request.Status);
		var payload = scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload!;
		StringAssert.Contains(payload, "released=true");
		visit.Task.MarkStep(0, EmploymentActionStepStatus.InProgress,
			new EmploymentActionStepOperationalState(OperationalPayload: payload));
		visit.Context.HydrateTaskState(visit.Task, 0);
		visit.StartCommand = true;
		var result = HospitalMedicalServiceRunner.ExecuteServiceRequest(visit.Context, visit.Doctor.Object,
			visit.Hospital.Object, request);
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "already released");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
		Assert.HasCount(earlierBinding ? 2 : 1, visit.CommandsRun);
		Assert.IsEmpty(visit.Actions);
		Assert.AreEqual(earlierBinding ? -23M : -30M, visit.Account.Balance);
		Assert.AreEqual(earlierBinding ? 7M : 0M, request.DebtCharged);
	}

	[TestMethod]
	[DataRow("active=bind;activecount=1;pending=true;reserved=bind:1:7;released=true")]
	[DataRow("done=bind;charges=Binding:1;reserved=bind:1:broken")]
	[DataRow("done=bind;charges=Binding:1;reserved=bind:1:1")]
	[DataRow("done=bind;charges=Binding:1;reserved=bind:2:7")]
	[DataRow("reserved=bind:1:7")]
	[DataRow("done=bind,suture;charges=Binding:1;reserved=bind:1:7")]
	[DataRow("active=bind;activecount=1;pending=true;charges=Binding:1;reserved=bind:1:7")]
	[DataRow("done=bind;charges=Binding:1;reserved=bind:1:2;reserved=bind:1:7")]
	[DataRow("done=bind,bind;charges=Binding:1;reserved=bind:1:7")]
	[DataRow("done=bind;charges=Binding:1;reserved=bind:1:7,bind:1:7")]
	[DataRow("type=Stabilisation;active=bind;activecount=1;reserved=bind:1:7")]
	public void HospitalCombinedCare_CorruptPaidCheckpointDoesNotRepriceOrProceed(string state)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: 7M);
		visit.Request.MarkCharged(0M, 7M, 7M);
		visit.Hydrate(state);
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "Staff must review");
		Assert.IsEmpty(visit.CommandsRun);
		Assert.AreEqual(7M, visit.Request.DebtCharged);
		Assert.AreEqual(7M, visit.Account.Balance);
		Assert.IsTrue(visit.Task.StepOperationalStates[0].OperationalPayload!.EndsWith(state, StringComparison.Ordinal));
	}

	[TestMethod]
	public void HospitalCombinedCare_NoCreditDoesNotOpenAnEmptyAccount()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation);
		visit.Hospital.Setup(x => x.DebtAccountFor(visit.Patient.Object, false)).Returns((IHospitalPatientDebtAccount?)null);
		Assert.IsFalse(visit.Execute().Success);
		Assert.IsEmpty(visit.CommandsRun);
		visit.Hospital.Verify(x => x.DebtAccountFor(It.IsAny<ICharacter>(), true), Times.Never);
	}

	[TestMethod]
	[DataRow(1, 2)]
	[DataRow(2, 1)]
	[DataRow(-1, 1)]
	public void HospitalCombinedCare_StagesEnoughFiniteStockAcrossPhases(int capacity, int itemCount)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation);
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		var theatre = visit.Patient.Object.Location;
		var kit = CareItem(701, theatre, TreatmentType.Trauma, TreatmentType.Close);
		Mock.Get(kit.GetItemType<ITreatment>()!).SetupGet(x => x.UsesRemaining).Returns(capacity);
		var spare = CareItem(702, theatre, TreatmentType.Close);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(visit.Hospital.Object,
			visit.Service.Object, visit.Patient.Object, [kit, spare], out var selected, out var reason), reason);
		Assert.HasCount(itemCount, selected);
		Assert.AreEqual(capacity != 1, HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(
			visit.Hospital.Object, visit.Service.Object, visit.Patient.Object, [kit], out _, out _));
	}

	[TestMethod]
	public void HospitalCombinedCare_LastUseCannotBePromisedTwiceForTwoWounds()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation,
			maximumDebt: 30M) { StartCommand = true };
		var second = new Mock<IWound>();
		second.SetupGet(x => x.BleedStatus).Returns(BleedStatus.Bleeding);
		second.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Normal);
		visit.Patient.Setup(x => x.VisibleWounds(visit.Doctor.Object, WoundExaminationType.Examination))
			.Returns([visit.Wound.Object, second.Object]);
		Mock.Get(visit.Supplies.Single().GetItemType<ITreatment>()!).SetupGet(x => x.UsesRemaining).Returns(1);
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "missing treatment supplies");
		Assert.IsEmpty(visit.CommandsRun);
		Assert.AreEqual(0M, visit.Account.Balance);
	}

	[TestMethod]
	public void HospitalCombinedCare_WoundSaveFailureCannotPublishCompletedCheckpoint()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		Assert.IsTrue(visit.Execute().Success);
		Mock.Get(visit.Hospital.Object.Gameworld.SaveManager).Setup(x => x.Flush())
			.Throws(new System.IO.IOException("simulated wound save failure"));
		Assert.ThrowsExactly<System.IO.IOException>(() => visit.Finish());
		var payload = scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload!;
		Assert.IsFalse(payload.Contains("done=bind"));
		StringAssert.Contains(payload, "active=bind");
		Assert.AreEqual(12.5M, visit.Account.Balance);
	}

	[TestMethod]
	public void HospitalCombinedCare_SingleSourceCompletesStagedKitWithoutCollectingDuplicates()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation);
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		var theatre = visit.Patient.Object.Location;
		visit.Supplies.Clear();
		visit.Supplies.Add(CareItem(701, theatre, TreatmentType.Trauma));
		var first = Room(710, "First");
		var second = Room(720, "Second");
		var spare = CareItem(711, first.Object, TreatmentType.Trauma);
		var closure = CareItem(721, second.Object, TreatmentType.Close);
		var other = CareItem(722, second.Object, TreatmentType.Trauma);
		visit.Hospital.SetupGet(x => x.SupplyRooms).Returns([first.Object, second.Object]);
		visit.Context.SetAvailableItems(first.Object, [spare]);
		visit.Context.SetAvailableItems(second.Object, [other, closure]);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TryFindStagedSupplyBundle(visit.Context,
			visit.Doctor.Object, visit.Hospital.Object, visit.Service.Object, visit.Patient.Object, theatre,
			out var source, out var items, out var reason), reason);
		Assert.AreSame(second.Object, source);
		Assert.AreSame(closure, items.Single().Item);
	}

	[TestMethod]
	public void HospitalCombinedCare_CancellationBeforeWorkerReleasesOnlyPendingCharge()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: 12.5M);
		visit.Request.MarkCharged(0M, 12.5M, 12.5M);
		visit.Hydrate("active=bind;activecount=1;pending=true;reserved=bind:1:12.5");
		Assert.IsTrue(HospitalMedicalServiceRunner.TryReleasePendingUsage(visit.Hospital.Object, visit.Request,
			visit.Task, out var released));
		Assert.IsTrue(released);
		Assert.IsTrue(HospitalMedicalServiceRunner.TryReleasePendingUsage(visit.Hospital.Object, visit.Request,
			visit.Task, out released));
		Assert.IsFalse(released);
		Assert.AreEqual(0M, visit.Account.Balance);
		Assert.AreEqual(0M, visit.Request.DebtCharged);
		Assert.IsEmpty(visit.CommandsRun);
	}

	[TestMethod]
	public void HospitalCombinedCare_ComponentEquipmentAndPriceUseTheSameConfiguredService()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment) { StartCommand = true };
		var service = CareComponent(HospitalServiceType.Binding, 17M);
		service.SetupGet(x => x.SortOrder).Returns(-1);
		service.SetupGet(x => x.Name).Returns("Priority dressing");
		service.SetupGet(x => x.RequiredEquipment).Returns([
			new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForPrototype(853))]);
		visit.Hospital.SetupGet(x => x.Services).Returns([visit.Service.Object, visit.BindingService.Object, service.Object]);
		var rates = HospitalServiceBilling.DescribeComponentRates(visit.Hospital.Object, HospitalServiceType.FullTreatment);
		StringAssert.Contains(rates, "Priority dressing");
		StringAssert.Contains(rates, "17.00 test dollars");
		Assert.IsFalse(HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(visit.Hospital.Object,
			visit.Service.Object, visit.Patient.Object, visit.Supplies, out _, out _));
		var tool = CareItem(853, visit.Patient.Object.Location);
		visit.Supplies.Add(tool);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(visit.Hospital.Object,
			visit.Service.Object, visit.Patient.Object, visit.Supplies, out var staged, out var reason), reason);
		Assert.HasCount(2, staged);
		Assert.IsTrue(visit.Execute().Success);
		Assert.AreEqual(17M, visit.Request.DebtCharged);
		Assert.AreSame(tool, visit.Supplies.Single(x => x.Id == tool.Id));
	}

	[TestMethod]
	public void HospitalCombinedCare_ChoosesACompleteFreeTheatreWithoutPoolingStock()
	{
		var currency = Currency();
		var firstStock = new List<IGameItem>();
		var secondStock = new List<IGameItem>();
		var first = PhysicalRoom(800, "First", firstStock);
		var second = PhysicalRoom(801, "Second", secondStock);
		firstStock.Add(CareItem(802, first.Object, TreatmentType.Trauma));
		secondStock.Add(CareItem(803, second.Object, TreatmentType.Close));
		var (hospital, state) = HospitalEmploymentHost(804, "Hospital", currency.Object, [],
			[first.Object, second.Object], 100M);
		var doctor = NpcCharacter(805, "Doctor", [EmploymentWorkerAi(EmploymentAICapability.CanPerformMedicalServices)]);
		doctor.SetupGet(x => x.Location).Returns(first.Object);
		state.Hire(doctor.Object, Offer(currency.Object, EmploymentRole.MedicalWorker,
			EmploymentAuthority.PerformMedicalServices), null);
		var service = CareComponent(HospitalServiceType.Stabilisation, 0M);
		ConfigureCombinedCare(hospital, service);
		var refused = HospitalServiceAvailability.Evaluate(hospital.Object, service.Object);
		Assert.IsFalse(refused.Available);
		StringAssert.Contains(refused.Reason, "missing treatment supplies");
		secondStock.Add(CareItem(806, second.Object, TreatmentType.Trauma));
		var available = HospitalServiceAvailability.Evaluate(hospital.Object, service.Object);
		Assert.IsTrue(available.Available, available.Reason);
		Assert.AreSame(second.Object, available.TreatmentRoom);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalCombinedCare_SavesUniqueClosingKitEvenWhenItCanAlsoBind(bool generalFirst)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation);
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		var theatre = visit.Patient.Object.Location;
		var kit = CareItem(851, theatre, TreatmentType.Trauma, TreatmentType.Close);
		var dressing = CareItem(852, theatre, TreatmentType.Trauma);
		Mock.Get(kit.GetItemType<ITreatment>()!).SetupGet(x => x.UsesRemaining).Returns(1);
		Mock.Get(dressing.GetItemType<ITreatment>()!).SetupGet(x => x.UsesRemaining).Returns(1);
		IGameItem[] items = generalFirst ? [kit, dressing] : [dressing, kit];
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(visit.Hospital.Object,
			visit.Service.Object, visit.Patient.Object, items, out var selected, out var reason), reason);
		CollectionAssert.AreEquivalent(new[] { 851L, 852L }, selected.Select(x => x.Id).ToList());

		visit.Supplies.Clear();
		visit.Supplies.AddRange(items);
		visit.StartCommand = true;
		Assert.IsTrue(visit.Execute().Success);
		var action = visit.Actions.Single();
		Assert.AreEqual(852L, action.AlternativeSupply(851, 1, TreatmentType.Trauma));
		Assert.IsNull(action.AlternativeSupply(851, 1, TreatmentType.Close));
	}

	[TestMethod]
	public void HospitalCombinedCare_OnlyOneOfTwoWoundsCanUseTheRegularCleaner()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: -30M)
		{
			StartCommand = true
		};
		var cleaning = CareComponent(HospitalServiceType.WoundCleaning, 11M);
		visit.Hospital.SetupGet(x => x.Services).Returns([visit.Service.Object, cleaning.Object]);
		PrepareForClosing(visit);
		var second = new Mock<IWound>();
		second.Setup(x => x.CanBeTreated(It.IsAny<TreatmentType>())).Returns(Difficulty.Impossible);
		second.Setup(x => x.CanBeTreated(TreatmentType.Antiseptic)).Returns(Difficulty.Normal);
		visit.Patient.Setup(x => x.VisibleWounds(visit.Doctor.Object, WoundExaminationType.Examination))
			.Returns([visit.Wound.Object, second.Object]);
		var theatre = visit.Patient.Object.Location;
		var antiseptic = CareItem(861, theatre, TreatmentType.Antiseptic);
		var cleaner = CareItem(862, theatre, TreatmentType.Clean);
		Mock.Get(antiseptic.GetItemType<ITreatment>()!).SetupGet(x => x.UsesRemaining).Returns(1);
		Mock.Get(cleaner.GetItemType<ITreatment>()!).SetupGet(x => x.UsesRemaining).Returns(1);
		visit.Supplies.Clear();
		visit.Supplies.AddRange([antiseptic, cleaner]);

		var result = visit.Execute();
		Assert.IsTrue(result.Success, result.Message);
		Assert.AreEqual(22M, visit.Request.DebtCharged);
		Assert.AreEqual(-8M, visit.Account.Balance);
		var action = visit.Actions.Single();
		Assert.IsInstanceOfType<CleaningWounds>(action);
		Assert.AreEqual(861L, action.AlternativeSupply(0, 0, TreatmentType.Antiseptic));
		Assert.IsNull(action.AlternativeSupply(862, 1, TreatmentType.Clean));
		visit.Finish();
		Assert.IsTrue(visit.Execute().Completed);
		Assert.HasCount(1, visit.CommandsRun);
	}

	[TestMethod]
	[DataRow("return", true)]
	[DataRow("elsewhere", false)]
	[DataRow("replacement", false)]
	[DataRow("secondary", false)]
	[DataRow("dead", false)]
	public void HospitalCombinedCare_LateLoginRecoversOriginalTheatrePatientOnce(string scenario, bool recover)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation) { StartCommand = true };
		var theatre = visit.Patient.Object.Location;
		var recovery = Room(811, "Recovery");
		visit.Hospital.SetupGet(x => x.OperatingTheatres).Returns([theatre]);
		visit.Hospital.SetupGet(x => x.RecoveryRooms).Returns([recovery.Object]);
		visit.Request.OperatingTheatreRoomId = theatre.Id;
		visit.Patient.SetupGet(x => x.InstanceId).Returns(912);
		visit.Patient.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		visit.Patient.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		Assert.IsTrue(visit.Execute().Success);
		visit.Actions.Clear();
		visit.Patient.SetupGet(x => x.State).Returns(CharacterState.Stasis);
		Assert.IsTrue(HospitalActionStepPatientGuard.TryFail(visit.Hospital.Object, visit.Request, visit.Doctor.Object,
			true, out var result, visit.Context));
		StringAssert.Contains(result.Message, "interrupted");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, visit.Request.Status);
		var finishedAt = visit.Request.CompletedAt;
		Assert.IsTrue(HospitalPatientFlow.HasPendingRecovery(visit.Request));
		Assert.IsNull(visit.Request.RecoveryRoomId);
		Mock.Get(theatre).Verify(x => x.Leave(visit.Patient.Object), Times.Never);

		// The newly connected player can be a fresh object with the same physical instance.
		var player = Character(visit.Patient.Object.Id, "Returning patient");
		player.SetupGet(x => x.State).Returns(scenario == "dead" ? CharacterState.Dead : CharacterState.Awake);
		player.SetupGet(x => x.IsPrimaryInstance).Returns(scenario != "secondary");
		player.SetupGet(x => x.InstanceId).Returns(scenario == "replacement" ? 916 : 912);
		player.SetupGet(x => x.Location).Returns(scenario == "elsewhere" ? Room(813, "Outside").Object : theatre);
		HospitalPatientFlow.RecoverReturningPatient(player.Object, visit.Request);
		HospitalPatientFlow.RecoverReturningPatient(player.Object, visit.Request);
		recovery.Verify(x => x.Enter(player.Object, null, true, player.Object.RoomLayer),
			recover ? Times.Once() : Times.Never());
		Assert.AreEqual(recover ? recovery.Object.Id : (long?)null, visit.Request.RecoveryRoomId);
		Assert.AreEqual(finishedAt, visit.Request.CompletedAt);
		Mock.Get(player.Object.OutputHandler).Verify(x => x.Send(
			It.Is<string>(line => line.Contains("Total charged") && line.Contains("12.50 test dollars")),
			true, false), recover ? Times.Once() : Times.Never());
		StringAssert.Contains(HospitalMedicalServiceRunner.StagedFailureReason(visit.Request)!, "interrupted");
		Assert.AreEqual(12.5M, visit.Account.Balance);
		Assert.HasCount(1, visit.CommandsRun);
	}

	[TestMethod]
	[DataRow("rights")]
	[DataRow("released")]
	[DataRow("replacement")]
	[DataRow("blocked")]
	[DataRow("request")]
	public void HospitalCombinedCare_DelayedAuthorisationBelongsToTheCurrentWorkerAndPhase(string change)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation) { StartCommand = true };
		ConfigureCombinedCare(visit.Hospital, visit.Service);
		Assert.IsTrue(visit.Execute().Success);
		var active = visit.Actions.Single();
		Assert.IsEmpty(visit.Permissions);
		Assert.IsTrue(active.HospitalAuthorised!());
		switch (change)
		{
			case "rights":
				visit.Hospital.Setup(x => x.HasAuthority(visit.Doctor.Object, EmploymentAuthority.PerformMedicalServices)).Returns(false);
				break;
			case "released": visit.Task.ReleaseAssignment("released"); break;
			case "replacement": visit.Task.Assign(visit.Patient.Object); break;
			case "blocked": visit.Task.Block("work suspended"); break;
			case "request": active.HospitalRequestId = 999; break;
		}

		Assert.IsFalse(active.HospitalAuthorised());
		visit.Finish();
		var stored = scope.Database.EmploymentActiveTaskStepStates.AsNoTracking().Single().OperationalPayload!;
		Assert.IsFalse(stored.Contains("done=bind"));
		Assert.AreEqual(7M, visit.Request.DebtCharged);
	}
}
