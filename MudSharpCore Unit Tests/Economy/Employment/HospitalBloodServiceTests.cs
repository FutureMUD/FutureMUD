#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Units;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using Mode = MudSharp.GameItems.Components.IVBagGameItemComponent.IVMode;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class BloodStock
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IHospital> Hospital { get; } = new();
		public Mock<IHospitalService> Service { get; }
		public Mock<ICharacter> Patient { get; }
		public Mock<IBody> Body { get; } = new();
		public Mock<IBloodtype> Type { get; } = new();
		public Mock<ILiquid> Liquid { get; } = new();
		public List<IGameItem> Items { get; } = [];
		public ICannula Access { get; }
		public IDrip Drip { get; }

		public BloodStock(HospitalServiceType type = HospitalServiceType.BloodTransfusion)
		{
			var prototype = BodyPrototype();
			Type.SetupGet(x => x.Id).Returns(3);
			Type.Setup(x => x.IsCompatibleWithDonorBlood(Type.Object)).Returns(true);
			Liquid.SetupGet(x => x.Density).Returns(1.0);
			var units = new Mock<IUnitManager>();
			units.SetupGet(x => x.BaseFluidToLitres).Returns(0.001);
			World.SetupGet(x => x.UnitManager).Returns(units.Object);
			World.SetupGet(x => x.SurgicalProcedures).Returns(new All<ISurgicalProcedure>());
			Patient = Character(9201, "Patient", gameworld: World.Object);
			Access = CannulaItem(9202, "installed cannula", prototype.Object).Object.GetItemType<ICannula>()!;
			Drip = DripItem(9203, "drip").Object.GetItemType<IDrip>()!;
			Items.Add(Drip.Parent);
			Body.SetupGet(x => x.Implants).Returns([Access]);
			Body.SetupGet(x => x.Prototype).Returns(prototype.Object);
			Body.SetupGet(x => x.TotalBloodVolumeLitres).Returns(5.0);
			Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(type == HospitalServiceType.BloodDonation ? 5.0 : 4.5);
			Body.SetupGet(x => x.Bloodtype).Returns(Type.Object);
			Body.SetupGet(x => x.BloodLiquid).Returns(Liquid.Object);
			Patient.SetupGet(x => x.Body).Returns(Body.Object);
			var room = PhysicalRoom(9204, "clinic", Items);
			Patient.SetupGet(x => x.Location).Returns(room.Object);
			Hospital.SetupGet(x => x.IsTrading).Returns(true);
			Hospital.SetupGet(x => x.Gameworld).Returns(World.Object);
			Hospital.SetupGet(x => x.Locations).Returns([room.Object]);
			Hospital.SetupGet(x => x.SupplyRooms).Returns([]);
			SetupAvailableMedicalEmployee(Hospital);
			Service = CareComponent(type, 0M);
			Service.SetupGet(x => x.BloodVolumeLitres).Returns(0.5);
			Service.SetupGet(x => x.OfferingMode).Returns(HospitalServiceOfferingMode.StandaloneAndCombined);
		}

		public BloodLiquidInstance Blood(double quantity, IBloodtype? donor = null) =>
			new(Patient.Object, Mock.Of<IRace>(), donor ?? Type.Object, Liquid.Object, World.Object, quantity);

		public ILiquidContainer Bag(long id, double capacity, params LiquidInstance[] contents)
		{
			var item = IvContainer(id, "bag", World.Object,
				contents.Length == 0 ? null : new LiquidMixture(contents, World.Object), capacity).Object;
			Items.Add(item);
			return item.GetItemType<ILiquidContainer>()!;
		}

		public HospitalServiceAvailabilityResult Evaluate() =>
			HospitalServiceAvailability.Evaluate(Hospital.Object, Service.Object, Patient.Object, Patient.Object);
	}

	private static void StageBlood(HospitalBillingFixture visit, BloodStock stock)
	{
		visit.Patient.SetupGet(x => x.Body).Returns(stock.Body.Object);
		visit.Patient.SetupGet(x => x.Wounds).Returns([]);
		visit.Supplies.Clear();
		visit.Supplies.AddRange(stock.Items);
		Mock.Get(visit.Hospital.Object.Gameworld).SetupGet(x => x.UnitManager).Returns(stock.World.Object.UnitManager);
		visit.Hospital.SetupGet(x => x.Services).Returns([visit.Service.Object, stock.Service.Object]);
	}

	private static void AdvanceBlood(HospitalBillingFixture visit, EmploymentActionStepResult result)
	{
		Assert.IsTrue(result.Success && !result.Completed, result.Message);
		visit.Task.MarkStep(0, EmploymentActionStepStatus.InProgress, result.OperationalState);
		visit.Context.HydrateTaskState(visit.Task, 0);
	}

	[TestMethod]
	[DataRow(HospitalServiceType.Stabilisation)]
	[DataRow(HospitalServiceType.FullTreatment)]
	public void HospitalBlood_CombinedTransfusionBillsOnceAcrossTwoBagsEvenWithIndependentRecovery(HospitalServiceType combined)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, combined);
		var stock = new BloodStock();
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(3.0);
		stock.Service.SetupGet(x => x.Price).Returns(7M);
		stock.Service.SetupGet(x => x.BloodVolumeLitres).Returns(0.012);
		var first = stock.Bag(501, 8, stock.Blood(8));
		var second = stock.Bag(502, 4, stock.Blood(4));
		StageBlood(visit, stock);

		var start = visit.Execute();
		AdvanceBlood(visit, start);
		StringAssert.Contains(start.OperationalState!.OperationalPayload, "target:0.012");
		Assert.AreEqual(7M, visit.Request.DebtCharged);
		// Recovery alone is larger than the entire order. Both bags are still full.
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(3.05);
		AdvanceBlood(visit, visit.Execute());
		Assert.AreEqual(7M, visit.Account.Balance);
		Mock.Get(first).SetupGet(x => x.LiquidVolume).Returns(0.0);
		Mock.Get(first).SetupGet(x => x.LiquidMixture).Returns((LiquidMixture)null!);
		var next = visit.Execute();
		AdvanceBlood(visit, next);
		StringAssert.Contains(next.OperationalState!.OperationalPayload, "container:502");
		StringAssert.Contains(next.OperationalState.OperationalPayload, "completed:0.008");
		Assert.AreEqual(7M, visit.Account.Balance);
		// Separate volume loss cannot grant a third bag.
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(2.9);
		Mock.Get(second).SetupGet(x => x.LiquidVolume).Returns(0.0);
		Mock.Get(second).SetupGet(x => x.LiquidMixture).Returns((LiquidMixture)null!);
		var done = visit.Execute();
		Assert.IsTrue(done.Success && done.Completed, done.Message);
		Assert.AreEqual(7M, visit.Account.Balance);
		Assert.AreEqual(7M, visit.Request.Price);
		StringAssert.Contains(done.OperationalState!.OperationalPayload, "bloodbags=501,502");
		Assert.IsEmpty(stock.Drip.ConnectedItems);
		stock.Body.Verify(x => x.RemoveImplant(stock.Access), Times.Never);
	}

	[TestMethod]
	[DataRow("done=bloodtransfusion,transfusion;charges=BloodTransfusion:1;reserved=bloodtransfusion:1:7", true)]
	[DataRow("done=transfusion;charges=BloodTransfusion:1;reserved=bloodtransfusion:1:7", true)]
	[DataRow("reserved=bloodtransfusion:1:7", false)]
	[DataRow("done=bloodtransfusion;charges=BloodTransfusion:2;reserved=bloodtransfusion:2:7", false)]
	[DataRow("active=bloodtransfusion;activecount=0;reserved=bloodtransfusion:2:7;blood=kind:bloodtransfusion|stage:dripping|target:0.5", false)]
	public void HospitalBlood_CombinedVisitRecognisesOneCompletedTransfusionAndRejectsConflictingCharges(
		string payload, bool consistent)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: 7M);
		var stock = new BloodStock();
		stock.Service.SetupGet(x => x.Price).Returns(9M);
		stock.Bag(501, 500, stock.Blood(500));
		StageBlood(visit, stock);
		visit.Request.MarkCharged(0M, 7M, 7M);
		visit.Hydrate(payload);

		var result = visit.Execute();
		Assert.AreEqual(consistent, result.Success, result.Message);
		if (consistent)
		{
			Assert.IsTrue(result.Completed);
			StringAssert.Contains(result.OperationalState!.OperationalPayload!, "done=bloodtransfusion;");
		}
		else
		{
			StringAssert.Contains(result.Message, "do not agree");
		}

		Assert.AreEqual(7M, visit.Request.DebtCharged);
		Assert.AreEqual(7M, visit.Account.Balance);
		Assert.IsEmpty(stock.Drip.ConnectedItems);
	}

	[TestMethod]
	[DataRow(true, false)]
	[DataRow(true, true)]
	[DataRow(false, false)]
	public void HospitalBlood_StockAndBedsideUseTheSameCompatibleDrip(bool explicitDrip, bool bothFit)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.BloodTransfusion);
		var stock = new BloodStock();
		var bag = stock.Bag(501, 500, stock.Blood(500));
		var first = DripItem(502, "first drip").Object.GetItemType<IDrip>()!;
		stock.Items.Insert(0, first.Parent);
		Mock.Get(first).Setup(x => x.CanConnect(It.IsAny<ICharacter?>(), stock.Access)).Returns(bothFit);
		if (explicitDrip)
		{
			stock.Service.SetupGet(x => x.RequiredEquipment).Returns([
				new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForPrototype(stock.Drip.Parent.Id))
			]);
		}

		visit.Service.SetupGet(x => x.RequiredEquipment).Returns(stock.Service.Object.RequiredEquipment);
		Assert.IsTrue(stock.Evaluate().Available);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(stock.Hospital.Object,
			stock.Service.Object, stock.Patient.Object, stock.Items, out var selected));
		CollectionAssert.AreEquivalent(new[] { stock.Drip.Parent.Id, bag.Parent.Id },
			selected.Select(x => x.Id).ToArray());

		StageBlood(visit, stock);
		// An unused drip is also in the theatre ahead of the delivered set.
		visit.Supplies.Clear();
		visit.Supplies.Add(first.Parent);
		visit.Supplies.AddRange(selected);
		visit.Request.MarkSuppliesPrepared(visit.Doctor.Object, "The selected supplies arrived in theatre.");
		var start = visit.Execute();
		AdvanceBlood(visit, start);
		StringAssert.Contains(start.OperationalState!.OperationalPayload, $"drip:{stock.Drip.Parent.Id}");
		Assert.IsEmpty(first.ConnectedItems);
		Assert.IsTrue(stock.Drip.ConnectedItems.Any(x => x.Item2 == stock.Access));
		Assert.IsTrue(((IConnectable)bag).ConnectedItems.Any(x => x.Item2 == stock.Drip));
	}

	[TestMethod]
	public void HospitalBlood_RejectsAnUnusableCircuitBeforeBookingAndTriesTheNextAccess()
	{
		var stock = new BloodStock();
		var bag = stock.Bag(501, 500, stock.Blood(500));
		Mock.Get(stock.Drip).Setup(x => x.CanConnect(null, stock.Access)).Returns(false);
		Assert.IsFalse(stock.Evaluate().Available);
		var other = CannulaItem(902, "second port", stock.Body.Object.Prototype).Object.GetItemType<ICannula>()!;
		stock.Body.SetupGet(x => x.Implants).Returns([stock.Access, other]);
		Assert.AreSame(other, HospitalBloodSupplies.SelectCircuit(stock.Hospital.Object, stock.Service.Object,
			stock.Patient.Object, stock.Items, null)?.Access);
		Mock.Get((IConnectable)bag).Setup(x => x.CanConnect(null, stock.Drip)).Returns(false);
		Assert.IsFalse(stock.Evaluate().Available);
	}

	[TestMethod]
	public void HospitalBlood_RefusedCombinedConnectionReleasesOnlyUnstartedTransfusion()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.FullTreatment, balance: -3M);
		var stock = new BloodStock();
		stock.Service.SetupGet(x => x.Price).Returns(7M);
		var bag = stock.Bag(501, 500, stock.Blood(500));
		Mock.Get((IConnectable)bag).Setup(x => x.CanConnect(visit.Doctor.Object, stock.Drip)).Returns(false);
		Mock.Get((IConnectable)bag).Setup(x => x.WhyCannotConnect(visit.Doctor.Object, stock.Drip)).Returns("No compatible connector.");
		StageBlood(visit, stock);
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "No compatible connector");
		Assert.AreEqual(-3M, visit.Account.Balance);
		Assert.AreEqual(0M, visit.Request.DebtCharged);
		Assert.AreEqual(0M, visit.Request.Price);
		StringAssert.Contains(visit.Task.StepOperationalStates[0].OperationalPayload!, "released=true");
		Assert.IsEmpty(stock.Drip.ConnectedItems);
		stock.Body.Verify(x => x.RemoveImplant(stock.Access), Times.Never);
	}

	[TestMethod]
	[DataRow("completion", true)]
	[DataRow("waiting", true)]
	[DataRow("cancelled", true)]
	[DataRow("login", true)]
	[DataRow("bedside login", true)]
	[DataRow("picked up", false)]
	[DataRow("contained", false)]
	[DataRow("owner changed", false)]
	[DataRow("moved", false)]
	[DataRow("no receipt", false)]
	public void HospitalBlood_EscortBringsOnlyTheRecordedLoosePayment(string scenario, bool follows)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.BloodDonation,
			paymentMethod: HospitalPaymentMethod.DonorPayout);
		var previous = Item(50, "older payment");
		var payment = Item(51, "donor payment");
		var floor = new List<IGameItem> { previous.Object, payment.Object };
		var delivered = new List<IGameItem>();
		var theatre = PhysicalRoom(811, "theatre", floor);
		var destination = PhysicalRoom(812, "ward", delivered);
		var donor = visit.Patient.Object;
		foreach (var item in new[] { previous, payment })
		{
			item.SetupGet(x => x.Location).Returns(theatre.Object);
			item.Setup(x => x.IsOwnedBy(donor)).Returns(true);
			item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(Mock.Of<ICurrencyPile>(
				x => x.Currency == visit.Hospital.Object.Currency));
		}

		visit.Patient.SetupGet(x => x.Location).Returns(theatre.Object);
		visit.Patient.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		destination.Setup(x => x.Enter(donor, null, true, RoomLayer.GroundLevel))
			.Callback(() => visit.Patient.SetupGet(x => x.Location).Returns(destination.Object));
		var bedside = scenario == "bedside login";
		visit.Request.UsedInPlaceFallback = bedside;
		visit.Hospital.SetupGet(x => x.Locations).Returns([theatre.Object, destination.Object]);
		visit.Hospital.SetupGet(x => x.OperatingTheatres).Returns(bedside ? [] : [theatre.Object]);
		visit.Hospital.SetupGet(x => x.RecoveryRooms).Returns(scenario == "waiting" ? [] : [destination.Object]);
		visit.Hospital.SetupGet(x => x.WaitingRooms).Returns([destination.Object]);
		visit.Service.SetupGet(x => x.RequiresRecovery).Returns(true);
		visit.Request.OperatingTheatreRoomId = theatre.Object.Id;
		visit.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, scenario == "no receipt"
			? "Previous hospital version" : HospitalPatientFlow.DonationPaymentNote(payment.Object.Id));

		switch (scenario)
		{
			case "picked up":
				payment.SetupGet(x => x.InInventoryOf).Returns(donor.Body);
				break;
			case "contained":
				payment.SetupGet(x => x.ContainedIn).Returns(Item(32, "purse").Object);
				break;
			case "owner changed":
				payment.Setup(x => x.IsOwnedBy(donor)).Returns(false);
				break;
			case "moved":
				payment.SetupGet(x => x.Location).Returns(Room(999, "elsewhere").Object);
				break;
		}

		if (scenario is "login" or "bedside login")
		{
			visit.Patient.SetupGet(x => x.InstanceId).Returns(912);
			visit.Patient.SetupGet(x => x.IsPlayerCharacter).Returns(true);
			visit.Patient.SetupGet(x => x.IsPrimaryInstance).Returns(true);
			visit.Patient.SetupGet(x => x.State).Returns(CharacterState.Stasis);
			visit.Request.MarkStatus(HospitalServiceRequestStatus.Failed, "Interrupted while offline");
			Assert.IsTrue(HospitalPatientFlow.DeferRecoveryIfOffline(visit.Request));
			visit.Patient.SetupGet(x => x.State).Returns(CharacterState.Awake);
			HospitalPatientFlow.RecoverReturningPatient(donor, visit.Request);
			HospitalPatientFlow.RecoverReturningPatient(donor, visit.Request);
		}
		else if (scenario == "cancelled")
		{
			visit.Request.MarkStatus(HospitalServiceRequestStatus.Cancelled, "After collection");
			HospitalPatientFlow.TransferAfterFailedTreatment(visit.Hospital.Object, visit.Request, null, "Cancellation");
		}
		else
		{
			HospitalPatientFlow.TransferAfterTreatment(visit.Hospital.Object, visit.Request, null, "Recovery");
		}

		Assert.AreSame(destination.Object, donor.Location);
		Assert.IsTrue(floor.Any(x => ReferenceEquals(x, previous.Object)));
		Assert.AreEqual(!follows, floor.Any(x => ReferenceEquals(x, payment.Object)));
		Assert.AreEqual(follows ? 1 : 0, delivered.Count);
		if (follows) Assert.AreSame(payment.Object, delivered.Single());
		Mock.Get(donor.OutputHandler).Verify(x => x.Send(It.Is<string>(s =>
			s.Contains("brought your donation payment")), true, false), follows ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(HospitalServiceType.BloodDonation)]
	[DataRow(HospitalServiceType.BloodTransfusion)]
	public void HospitalBlood_InPlaceVisitStopsWhenPatientLeavesItsOriginalRoom(HospitalServiceType type)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, type);
		var original = visit.Patient.Object.Location;
		var next = Room(991, "waiting room").Object;
		visit.Hospital.SetupGet(x => x.Locations).Returns([original, next]);
		visit.Hospital.SetupGet(x => x.OperatingTheatres).Returns([]);
		visit.Request.UsedInPlaceFallback = true;
		visit.Request.OperatingTheatreRoomId = original.Id;
		visit.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Bedside care");
		Assert.IsNull(visit.Request.ReturnRoomId);
		Assert.AreSame(original, HospitalPatientFlow.PreparedTreatmentRoom(visit.Request));
		Assert.IsFalse(HospitalPatientFlow.TryGetUnavailablePatientReason(visit.Hospital.Object, visit.Request,
			null, true, out _));

		visit.Patient.SetupGet(x => x.Location).Returns(next);
		Assert.IsTrue(HospitalPatientFlow.TryGetUnavailablePatientReason(visit.Hospital.Object, visit.Request,
			null, true, out var reason));
		StringAssert.Contains(reason, "left the room where IV care began");
		Assert.IsTrue(HospitalActionStepPatientGuard.TryFail(visit.Hospital.Object, visit.Request,
			visit.Doctor.Object, true, out var result, visit.Context));
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "left the room where IV care began");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, visit.Request.Status);
		Assert.AreEqual(original.Id, visit.Request.OperatingTheatreRoomId);
		visit.Hospital.SetupGet(x => x.Locations).Returns([next]);
		Assert.IsNull(HospitalPatientFlow.PreparedTreatmentRoom(visit.Request));
	}

	[TestMethod]
	[DataRow(HospitalPaymentMethod.Cash, "paid at booking")]
	[DataRow(HospitalPaymentMethod.BankPaymentItem, "paid at booking")]
	[DataRow(HospitalPaymentMethod.Debt, "charged to your hospital account")]
	[DataRow(HospitalPaymentMethod.DonorPayout, "no patient fee")]
	public void HospitalBlood_InterruptedVisitReportsOriginalPaymentOnLogin(HospitalPaymentMethod method, string wording)
	{
		using var scope = new HospitalBillingTestDbScope();
		var donation = method == HospitalPaymentMethod.DonorPayout;
		var visit = new HospitalBillingFixture(scope.Database,
			donation ? HospitalServiceType.BloodDonation : HospitalServiceType.BloodTransfusion, paymentMethod: method);
		var theatre = visit.Patient.Object.Location;
		var recovery = Room(811, "Recovery");
		visit.Hospital.SetupGet(x => x.OperatingTheatres).Returns([theatre]);
		visit.Hospital.SetupGet(x => x.RecoveryRooms).Returns([recovery.Object]);
		visit.Request.OperatingTheatreRoomId = theatre.Id;
		visit.Patient.SetupGet(x => x.InstanceId).Returns(912);
		visit.Patient.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		visit.Patient.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		visit.Patient.SetupGet(x => x.State).Returns(CharacterState.Stasis);
		visit.Request.MarkCharged(method is HospitalPaymentMethod.Cash or HospitalPaymentMethod.BankPaymentItem ? 20M : 0M,
			method == HospitalPaymentMethod.Debt ? 20M : 0M, donation ? 0M : 20M);
		visit.Request.MarkStatus(HospitalServiceRequestStatus.Failed, "Interrupted while offline");
		Assert.IsTrue(HospitalPatientFlow.DeferRecoveryIfOffline(visit.Request));
		visit.Patient.SetupGet(x => x.State).Returns(CharacterState.Awake);
		HospitalPatientFlow.RecoverReturningPatient(visit.Patient.Object, visit.Request);
		HospitalPatientFlow.RecoverReturningPatient(visit.Patient.Object, visit.Request);
		Mock.Get(visit.Patient.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(line =>
			line.Contains(wording) && (donation || line.Contains("20.00 test dollars"))), true, false), Times.Once);
		Assert.AreEqual(recovery.Object.Id, visit.Request.RecoveryRoomId);
	}

	[TestMethod]
	public void HospitalBlood_RestartBeforeTransfusionStartsReturnsReservationWithoutReplaying()
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.Stabilisation, balance: 10M);
		visit.Request.MarkCharged(0M, 6M, 6M);
		visit.Hydrate("active=bloodtransfusion;activecount=0;pending=true;reserved=bloodtransfusion:1:6;blood=kind:bloodtransfusion|stage:|target:0.02|completed:0");
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "reservation was released");
		Assert.AreEqual(4M, visit.Account.Balance);
		Assert.AreEqual(0M, visit.Request.DebtCharged);
		Assert.IsEmpty(visit.CommandsRun);
	}

	[TestMethod]
	[DataRow("kind:blooddonation|stage:payingdonor|target:0.015|completed:0|payout:5|container:1|used:1")]
	[DataRow("kind:blooddonation|stage:draining|target:NaN|container:1")]
	[DataRow("kind:blooddonation|stage:payingdonor|target:0.01|completed:0.01|payout:5|payout:10|container:1|used:1")]
	[DataRow("kind:bloodtransfusion|stage:dripping|target:0.015")]
	public void HospitalBlood_DamagedDonationCheckpointCannotPayOrDrawAgain(string claim)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.BloodDonation,
			paymentMethod: HospitalPaymentMethod.DonorPayout);
		visit.Hydrate($"active=blooddonation;activecount=0;blood={claim}");
		var result = visit.Execute();
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "inconsistent");
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, visit.Request.Status);
		Mock.Get(visit.Patient.Object.Body).VerifySet(x => x.CurrentBloodVolumeLitres = It.IsAny<double>(), Times.Never);
	}

	[TestMethod]
	public void HospitalBlood_DonationWillNotTopUpMergeableBagOrTakeAnOccupiedCircuit()
	{
		var stock = new BloodStock(HospitalServiceType.BloodDonation);
		var filled = stock.Bag(1, 300, stock.Blood(5));
		Assert.IsFalse(stock.Evaluate().Available);
		var empty = stock.Bag(2, 15);
		Assert.IsTrue(stock.Evaluate().Available);
		Assert.AreSame(empty, HospitalBloodSupplies.DonationBag([filled, empty], 0.001));
		((IConnectable)empty).Connect(stock.Patient.Object, stock.Drip);
		Assert.IsFalse(stock.Evaluate().Available);
	}

	[TestMethod]
	public void HospitalBlood_QuoteCapsBothSafetyAndStockPolicyAtActualBagCapacity()
	{
		var stock = new BloodStock(HospitalServiceType.BloodDonation);
		var bag = stock.Bag(1, 15);
		stock.Bag(2, 500, stock.Blood(495));
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(4.02);
		var policy = new Mock<IHospitalBloodStockPolicy>();
		policy.SetupGet(x => x.TargetLitres).Returns(0.5);
		policy.SetupGet(x => x.PricePerLitre).Returns(1000M);
		stock.Hospital.Setup(x => x.BloodStockPolicyFor(stock.Type.Object, false)).Returns(policy.Object);
		var currency = Currency(9191);
		stock.Hospital.SetupGet(x => x.Currency).Returns(currency.Object);
		// An unrepresentable fee must be caught before the physical draw.
		var exact = false;
		currency.Setup(x => x.FindCoinsForAmount(5M, out exact)).Returns(new Dictionary<ICoin, int>());
		Assert.IsFalse(HospitalServiceAvailability.TryQuoteDonation(stock.Hospital.Object, stock.Service.Object,
			stock.Patient.Object, bag, out var target, out var before, out var payout, out var error));
		Assert.AreEqual(0.015, target, 1e-9);
		Assert.AreEqual(0.495, before, 1e-9);
		Assert.AreEqual(5M, payout);
		StringAssert.Contains(error, "exact");
		policy.SetupGet(x => x.TargetLitres).Returns(before);
		var assessment = stock.Evaluate();
		Assert.IsTrue(assessment.Available);
		Assert.AreEqual((0.015, (decimal?)0M), assessment.BloodEstimate);
		StringAssert.Contains(assessment.DescribeBloodEstimate(stock.Hospital.Object, stock.Patient.Object),
			"no donor payout");
		Assert.AreEqual(0M, HospitalServiceBilling.DonorPayout(stock.Hospital.Object, stock.Service.Object,
			stock.Patient.Object, target, before));
	}

	[TestMethod]
	public void HospitalBlood_UnfundedEstimateNeedsCashAndNeverDebitsIt()
	{
		using var scope = new HospitalBillingTestDbScope();
		var stock = new BloodStock(HospitalServiceType.BloodDonation);
		stock.Bag(1, 15);
		stock.Service.SetupGet(x => x.Price).Returns(10M);
		var coins = Currency(771, "pence");
		stock.Hospital.SetupGet(x => x.Currency).Returns(coins.Object);
		var exact = true;
		coins.Setup(x => x.FindCoinsForAmount(10M, out exact))
			.Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>(x => x.Value == 1M)] = 10 });
		StringAssert.Contains(stock.Evaluate().Reason, "cannot fund");
		VirtualCashLedger.Credit(stock.Hospital.Object, coins.Object, 15M, null, null, "Deposit", "Test clinic");
		var assessment = stock.Evaluate();
		Assert.IsTrue(assessment.Available, assessment.Reason);
		Assert.AreEqual((0.015, (decimal?)10M), assessment.BloodEstimate);
		StringAssert.Contains(assessment.DescribeBloodEstimate(stock.Hospital.Object, stock.Patient.Object), "pence");
		Assert.AreEqual(15M, VirtualCashLedger.Balance(stock.Hospital.Object, coins.Object));
		Assert.AreEqual(1, VirtualCashLedger.LedgerEntries(stock.Hospital.Object).Count());
	}

	[TestMethod]
	public void HospitalBlood_TransfusionRequiresATypedRecipientWithActualDeficit()
	{
		var stock = new BloodStock();
		stock.Bag(1, 500, stock.Blood(500));
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(4.996);
		var assessment = stock.Evaluate();
		Assert.IsTrue(assessment.Available);
		Assert.IsNotNull(assessment.BloodEstimate);
		Assert.AreEqual(0.004, assessment.BloodEstimate.Value.Litres, 1e-9);
		Assert.IsNull(assessment.BloodEstimate.Value.DonorPayout);
		StringAssert.Contains(assessment.DescribeBloodEstimate(stock.Hospital.Object, stock.Patient.Object),
			0.004.ToString("0.000", stock.Patient.Object));
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(5.0);
		StringAssert.Contains(stock.Evaluate().Reason, "does not need");
		Assert.IsNull(stock.Evaluate().BloodEstimate);
		stock.Body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(4.8);
		stock.Body.SetupGet(x => x.Bloodtype).Returns((IBloodtype)null!);
		Assert.IsFalse(stock.Evaluate().Available);
		stock.Body.SetupGet(x => x.Bloodtype).Returns(stock.Type.Object);
		stock.Body.SetupGet(x => x.BloodLiquid).Returns((ILiquid)null!);
		Assert.IsFalse(stock.Evaluate().Available);
	}

	[TestMethod]
	public void HospitalBlood_TransfusionNeverCountsOnlyTheGoodPartOfAMixture()
	{
		var stock = new BloodStock();
		var substitute = Mock.Of<ILiquid>(x => x.InjectionConsequence == LiquidInjectionConsequence.BloodVolume);
		var mixed = stock.Bag(1, 600, stock.Blood(500), new LiquidInstance { Liquid = substitute, Amount = 50 });
		Assert.AreEqual(0.0, HospitalBloodSupplies.ProductAmount(mixed, stock.Type.Object, false));
		Assert.AreEqual(0.0, HospitalBloodSupplies.ProductAmount(mixed, stock.Type.Object, true));
		stock.Bag(2, 600, stock.Blood(500), stock.Blood(20, Mock.Of<IBloodtype>(x => x.Id == 8)));
		var pure = stock.Bag(3, 500, new LiquidInstance { Liquid = substitute, Amount = 500 });
		Assert.IsFalse(stock.Evaluate().Available);
		Assert.AreEqual(500.0, HospitalBloodSupplies.ProductAmount(pure, stock.Type.Object, true));
		var combined = CareComponent(HospitalServiceType.FullTreatment, 0M);
		stock.Hospital.SetupGet(x => x.Services).Returns([stock.Service.Object, combined.Object]);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(stock.Hospital.Object,
			combined.Object, stock.Patient.Object, stock.Items, out var selected, out var reason), reason);
		CollectionAssert.AreEquivalent(new[] { stock.Drip.Parent.Id, pure.Parent.Id }, selected.Select(x => x.Id).ToArray());
	}

	[TestMethod]
	public void HospitalBlood_ExactBagsFirstThenCompatibleStockWithoutDoubleCounting()
	{
		var stock = new BloodStock();
		var other = Mock.Of<IBloodtype>(x => x.Id == 7);
		stock.Type.Setup(x => x.IsCompatibleWithDonorBlood(other)).Returns(true);
		var different = stock.Bag(1, 500, stock.Blood(390, other));
		var exact = stock.Bag(2, 200, stock.Blood(100));
		stock.Items.Add(exact.Parent);
		Assert.IsFalse(stock.Evaluate().Available);
		stock.Service.SetupGet(x => x.BloodVolumeLitres).Returns(0.49);
		Assert.IsTrue(stock.Evaluate().Available);
		var sequence = HospitalBloodSupplies.Products([different, exact, exact], stock.Type.Object).ToList();
		CollectionAssert.AreEqual(new[] { exact, different }, sequence.Select(x => x.Container).ToArray());
	}

	[TestMethod]
	public void HospitalBlood_SiteSelectionAndStockCollectionRequireUsablePhysicalAccess()
	{
		var stock = new BloodStock();
		var bag = stock.Bag(1, 500, stock.Blood(500));
		var cabinet = new Mock<IGameItem>();
		var door = new Mock<IOpenable>();
		cabinet.Setup(x => x.GetItemType<IOpenable>()).Returns(door.Object);
		Mock.Get(bag.Parent).SetupGet(x => x.ContainedIn).Returns(cabinet.Object);
		Assert.IsFalse(stock.Evaluate().Available);
		door.SetupGet(x => x.IsOpen).Returns(true);
		Assert.IsTrue(stock.Evaluate().Available);

		var left = Mock.Of<IBodypart>();
		var right = Mock.Of<IBodypart>();
		stock.Body.Setup(x => x.GetTargetBodypart("left")).Returns(left);
		stock.Body.Setup(x => x.GetTargetBodypart("right")).Returns(right);
		Mock.Get(stock.Access).SetupGet(x => x.TargetBodypart).Returns(left);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(stock.Hospital.Object,
			stock.Service.Object, stock.Patient.Object, stock.Items, out _, "left"));
		Assert.IsFalse(HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(stock.Hospital.Object,
			stock.Service.Object, stock.Patient.Object, stock.Items, out _, "right"));

		var spare = CannulaItem(123, "spare", stock.Body.Object.Prototype).Object;
		stock.Items.Add(spare);
		Assert.IsTrue(HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(stock.Hospital.Object,
			stock.Service.Object, stock.Patient.Object, stock.Items, out var selected, "right"));
		Assert.AreSame(spare, selected.Single(x => x.Id == spare.Id));
	}

	[TestMethod]
	public void HospitalBlood_BoundInsertionAndRemovalMustBothServeTheRequestedSite()
	{
		var stock = new BloodStock();
		stock.Bag(1, 500, stock.Blood(500));
		stock.Body.SetupGet(x => x.Implants).Returns([]);
		stock.Items.Add(CannulaItem(2, "cannula", stock.Body.Object.Prototype).Object);
		var left = Mock.Of<IBodypart>();
		stock.Body.Setup(x => x.GetTargetBodypart("left")).Returns(left);
		stock.Service.SetupGet(x => x.ProcedureParameters).Returns("left");
		var doctor = stock.Hospital.Object.EmploymentContracts.Single().Employee;
		Mock.Get(doctor).SetupGet(x => x.Gameworld).Returns(stock.World.Object);
		var procedures = new All<ISurgicalProcedure>();
		stock.World.SetupGet(x => x.SurgicalProcedures).Returns(procedures);
		Mock<ISurgicalProcedure> Procedure(long id, SurgicalProcedureType type)
		{
			var result = new Mock<ISurgicalProcedure>();
			result.SetupGet(x => x.Id).Returns(id);
			result.SetupGet(x => x.Name).Returns(type.ToString());
			result.SetupGet(x => x.Procedure).Returns(type);
			result.Setup(x => x.IsPermissibleBodypart(left)).Returns(true);
			procedures.Add(result.Object);
			return result;
		}

		Procedure(1, SurgicalProcedureType.Cannulation);
		StringAssert.Contains(stock.Evaluate().Reason, "decannulation");
		var removal = Procedure(2, SurgicalProcedureType.Decannulation);
		Assert.IsTrue(stock.Evaluate().Available);
		var binding = Procedure(3, SurgicalProcedureType.Cannulation);
		stock.Service.SetupGet(x => x.AnesthesiaCannulationProcedure).Returns(binding.Object);
		binding.Setup(x => x.IsPermissibleBodypart(left)).Returns(false);
		Assert.IsFalse(stock.Evaluate().Available, "The explicit binding cannot be silently replaced.");
		binding.Setup(x => x.IsPermissibleBodypart(left)).Returns(true);
		removal.Setup(x => x.IsPermissibleBodypart(left)).Returns(false);
		Assert.IsFalse(stock.Evaluate().Available);
	}

	[TestMethod]
	public void HospitalBlood_SeparateSupplyRoomsCannotEachProvideHalfAnOrder()
	{
		var stock = new BloodStock();
		var first = stock.Bag(501, 250, stock.Blood(250));
		var second = stock.Bag(502, 250, stock.Blood(250));
		stock.Items.RemoveAll(x => x.Id == 501 || x.Id == 502);
		var store = PhysicalRoom(505, "store", [first.Parent]);
		stock.Hospital.SetupGet(x => x.SupplyRooms).Returns([store.Object, PhysicalRoom(506, "store 2", [second.Parent]).Object]);
		SetupAvailableSupplyEmployee(stock.Hospital, store.Object);
		var unavailable = stock.Evaluate();
		Assert.IsFalse(unavailable.Available);
		StringAssert.Contains(unavailable.Reason, "insufficient compatible blood");
	}

	// Construct the same stock and receipt a native IV bag would restore
	// between the final heartbeat and the next employment turn.
	private static IVBagGameItemComponent RestoreDonationBag(HospitalBillingFixture visit, double volume)
	{
		var stock = new BloodStock(HospitalServiceType.BloodDonation);
		var world = stock.World;
		var race = Mock.Of<IRace>(x => x.Id == 1);
		stock.Liquid.SetupGet(x => x.Id).Returns(2);
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		world.Setup(x => x.Races.Get(1)).Returns(race);
		world.Setup(x => x.Liquids.Get(2)).Returns(stock.Liquid.Object);
		world.Setup(x => x.Bloodtypes.Get(3)).Returns(stock.Type.Object);
		Mock.Get(visit.Hospital.Object.Gameworld).SetupGet(x => x.UnitManager).Returns(world.Object.UnitManager);
		Mock.Get(visit.Patient.Object.Body).SetupGet(x => x.Bloodtype).Returns(stock.Type.Object);

		var item = IvContainer(501, "donation bag", world.Object);
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		var product = new BloodLiquidInstance(visit.Patient.Object, race, stock.Type.Object, stock.Liquid.Object,
			world.Object, volume);
		var id = Guid.NewGuid();
		var prototype = (IVBagGameItemComponentProto)new GameItemComponentManager().GetProto(
			new MudSharp.Models.GameItemComponentProto
			{
				Type = "IVBag", Name = "collection bag", EditableItem = new MudSharp.Models.EditableItem(),
				Definition = "<Definition LiquidCapacity='15'><Connectors/></Definition>"
			}, world.Object)!;
		var saved = new XElement("Definition", new LiquidMixture(product, world.Object).SaveToXml(),
			new XElement("Transfer", new XAttribute("id", id), new XAttribute("volume", volume)));
		var bag = new IVBagGameItemComponent(new MudSharp.Models.GameItemComponent
			{ Id = 1, Definition = saved.ToString() }, prototype, item.Object);
		item.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(bag);
		Mock.Get(visit.Doctor.Object.Body).SetupGet(x => x.HeldOrWieldedItems).Returns([item.Object]);
		visit.Hydrate($"active=blooddonation;activecount=0;blood=kind:blooddonation|stage:draining|target:0.015|startblood:5|startcontainer:0|stockbefore:0|completed:0|inserted:False|substitute:False|container:501|drip:9203|cannula:9202|payout:5|meter:{id:N}");
		return bag;
	}

	[TestMethod]
	[DataRow(10.0, true)]
	[DataRow(15.0, false)]
	public void HospitalBlood_CancellationAfterAssignmentReleasePreservesEarnedClaim(double inBag, bool cancellable)
	{
		using var scope = new HospitalBillingTestDbScope();
		var visit = new HospitalBillingFixture(scope.Database, HospitalServiceType.BloodDonation,
			paymentMethod: HospitalPaymentMethod.DonorPayout);
		visit.Request.EmploymentTaskId = visit.Task.Id;
		visit.Request.AssignedEmployeeId = visit.Doctor.Object.Id;
		visit.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Collecting");
		var bag = RestoreDonationBag(visit, inBag);
		visit.Task.ReleaseAssignment("worker changed shift");
		Assert.IsNull(visit.Task.AssignedEmployee);
		Assert.AreSame(visit.Doctor.Object, HospitalMedicalServiceRunner.BloodWorkflowDoctor(visit.Request, visit.Task));
		// This fixture has no physical payment room. Only an incomplete
		// collection can be closed without first paying the donor.
		Assert.AreEqual(cancellable, HospitalMedicalServiceRunner.TrySettleCollectedDonation(
			visit.Request, visit.Task, out var reason), reason);
		if (!cancellable)
		{
			StringAssert.Contains(reason, "until the hospital pays");
			StringAssert.Contains(visit.Task.StepOperationalStates[0].OperationalPayload!, "stage:payingdonor");
			Assert.IsNull(bag.TransferReceipt);
			Mock.Get(visit.Doctor.Object.Body).SetupGet(x => x.HeldOrWieldedItems).Returns([]);
			Assert.IsFalse(HospitalMedicalServiceRunner.TrySettleCollectedDonation(visit.Request, visit.Task, out reason));
			StringAssert.Contains(reason, "until the hospital pays");
		}

		Assert.AreEqual(0M, visit.Request.DebtCharged);
		Mock.Get(visit.Patient.Object.Body).VerifySet(x => x.CurrentBloodVolumeLitres = It.IsAny<double>(), Times.Never);
	}

	[TestMethod]
	[DataRow("lforearm")]
	[DataRow("left forearm")]
	[DataRow("\"left forearm\"")]
	public void HospitalBlood_IVSiteAcceptsNativeNameOrFullDescription(string text)
	{
		var stock = new BloodStock();
		var part = new Mock<IBodypart>();
		part.Setup(x => x.FullDescription()).Returns("left forearm");
		stock.Body.Setup(x => x.GetTargetBodypart("lforearm")).Returns(part.Object);
		stock.Body.SetupGet(x => x.Bodyparts).Returns([part.Object]);
		var procedure = new Mock<ISurgicalProcedure>();
		procedure.Setup(x => x.IsPermissibleBodypart(part.Object)).Returns(true);
		var request = new Mock<IHospitalServiceRequest>();
		request.SetupGet(x => x.Service).Returns(stock.Service.Object);
		request.SetupGet(x => x.ProcedureParameters).Returns(text);
		Assert.IsTrue(HospitalMedicalServiceRunner.TryGetBloodAccessBodyparts(stock.Patient.Object, request.Object,
			procedure.Object, out var sites, out var reason), reason);
		Assert.AreSame(part.Object, sites.Single());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalBlood_MeterOnlyAllowsItsOwnCircuitAndExactLastPartialHeartbeat(bool drain)
	{
		var stock = new BloodStock();
		var mode = drain ? Mode.Drain : Mode.Drip;
		var remaining = 14.0;
		var meter = new IVTransferMeter(Guid.NewGuid(), mode, stock.Patient.Object, stock.Drip, stock.Access,
			drain ? 0 : 20, 12, () => remaining);
		var volume = drain ? 0.0 : 20.0;
		double Limit() => meter.Limit(mode, stock.Patient.Object, stock.Drip, stock.Access, volume, 5);
		Assert.AreEqual(0.0, meter.Limit(mode, Mock.Of<ICharacter>(), stock.Drip, stock.Access, volume, 5));
		Assert.AreEqual(0.0, meter.Limit(mode, stock.Patient.Object, Mock.Of<IDrip>(), stock.Access, volume, 5));
		Assert.AreEqual(0.0, meter.Limit(mode, stock.Patient.Object, stock.Drip, Mock.Of<ICannula>(), volume, 5));
		Assert.AreEqual(0.0, meter.Limit(Mode.Neutral, stock.Patient.Object, stock.Drip, stock.Access, volume, 5));
		foreach (var tick in new[] { 5, 5, 2 })
		{
			Assert.AreEqual((double)tick, Limit());
			Assert.AreEqual(tick == 2, meter.Record(tick));
			Assert.AreEqual(0.0, Limit(), "The bag volume must agree with the previous transfer.");
			volume += drain ? tick : -tick;
			remaining -= tick;
		}

		Assert.AreEqual(12.0, meter.Transferred);
		Assert.AreEqual(0.0, Limit());
	}
}
