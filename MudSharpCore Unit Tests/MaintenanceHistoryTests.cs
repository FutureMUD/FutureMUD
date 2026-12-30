#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Economy.Shops;
using MudSharp.TimeAndDate;
using Db = MudSharp.Models;
using Step = MudSharp.Economy.Employment.EmploymentActionStepType;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MaintenanceHistoryTests
{
	private static readonly DateTime Cutoff = new(2024, 7, 5, 8, 0, 0, DateTimeKind.Utc);
	private static readonly DateTime Old = Cutoff.AddDays(-10);

	internal static AuctionResult Sale() => new()
	{
		AssetId = 7, AssetType = "GameItem", Sold = true, SalePrice = 42M, SellerId = 9,
		SellerType = "Character", SoldToId = 10, AssetDescription = "a lot", PaidOutAtTime = true,
		ResultDateTime = MudDateTime.Never, RecordedUtc = Old
	};

	[TestMethod]
	public void Auctions_UseExplicitUtcOrTheInitialLegacyStamp_AndHoldUnusableAges()
	{
		var result = Sale().SaveToXml();
		Assert.AreEqual(Old, AuctionHouse.RecordedAt(result, Cutoff));
		result.Attribute("recordedutc")!.Remove();
		Assert.AreEqual(Old, AuctionHouse.RecordedAt(result, DateTime.SpecifyKind(Old, DateTimeKind.Unspecified)));
		Assert.AreEqual(DateTimeKind.Utc, AuctionHouse.RecordedAt(result, Old)!.Value.Kind);
		Assert.IsNull(AuctionHouse.RecordedAt(result, null));
		result.SetAttributeValue("recordedutc", "bad");
		Assert.IsNull(AuctionHouse.RecordedAt(result, Old));
		Assert.IsNull(AuctionHouse.RecordedAt((Sale() with { RecordedUtc = null }).SaveToXml(), Old));
		result.SetAttributeValue("recordedutc", "2020-01-01T00:00:00.0000000");
		Assert.IsNull(AuctionHouse.RecordedAt(result, Old));
	}

	[TestMethod]
	[DataRow("<Unclaimed><ActiveItem item='7'/></Unclaimed>", false)]
	[DataRow("<ActiveItem assetid='7' assettype='GAMEITEM'/>", false)]
	[DataRow("<ActiveItem assetid='7' assettype='Property'/>", true)]
	[DataRow("<SellerPayment targetid='9' targettype='character' amount='9'/>", false)]
	[DataRow("<SellerPayment targetid='9' targettype='Clan' amount='9'/>", true)]
	[DataRow("<Refund character='10' amount='30'/>", false)]
	[DataRow("<Refund character='9' amount='10'/>", false)]
	[DataRow("<Refund character='11' amount='10'/>", true)]
	[DataRow("<Refund character='10' amount='0'/>", true)]
	public void Auctions_HoldClaimsByTypeAndIdentity(string claim, bool eligible)
	{
		Assert.IsTrue(AuctionHouse.ResultClaims.TryRead(XElement.Parse($"<Definition>{claim}</Definition>"), out var claims));
		var sale = Sale();
		Assert.AreEqual(eligible, claims.CanExpire(sale, sale.SaveToXml()));
	}

	[TestMethod]
	[DataRow("<Unclaimed/>")]
	[DataRow("<ActiveItem item='bad'/>")]
	[DataRow("<ActiveItem assetid='7' assettype='Unknown'/>")]
	[DataRow("<Refund character='10'/>")]
	[DataRow("<SellerPayment targetid='9' amount='4'/>")]
	public void Auctions_IncompleteClaimsRetainTheHouse(string claim)
	{
		Assert.IsFalse(AuctionHouse.ResultClaims.TryRead(XElement.Parse($"<Definition>{claim}</Definition>"), out _));
	}

	[TestMethod]
	public void Auctions_RequirePositiveSettlementAndConsistentOwnership()
	{
		Assert.IsTrue(AuctionHouse.ResultClaims.TryRead(new XElement("Definition"), out var claims));
		var pending = Sale() with { PaidOutAtTime = false };
		var waiting = pending with { QueuedProceeds = 23M };
		Assert.AreEqual(23M, (decimal?)waiting.SaveToXml().Attribute("queuedproceeds"));
		Assert.IsFalse(claims.CanExpire(pending, pending.SaveToXml()));
		Assert.IsFalse(claims.CanExpire(waiting, waiting.SaveToXml()));
		var settled = pending with { DeferredPaymentSettled = true };
		Assert.IsTrue(claims.CanExpire(settled, settled.SaveToXml()));
		var inconsistent = settled.SaveToXml();
		inconsistent.SetAttributeValue("character", 44);
		Assert.IsFalse(claims.CanExpire(settled, inconsistent));
		inconsistent.SetAttributeValue("character", "invalid");
		Assert.IsFalse(claims.CanExpire(settled, inconsistent));
		var unsold = Sale() with { Sold = false, SalePrice = 0M, SoldToId = 0L };
		Assert.IsTrue(claims.CanExpire(unsold, unsold.SaveToXml()));
		Assert.IsFalse(claims.CanExpire(unsold with { PaidOutAtTime = false }, unsold.SaveToXml()));
	}

	internal static Db.RestaurantOrder Served() => new()
	{
		Quantity = 1, Price = 10, PretaxPrice = 10, AmountPaid = 10, RevenueRecognised = true,
		Status = (int)RestaurantOrderStatus.Served, CreatedAtUtc = Old, ServedAtUtc = Old.AddDays(1),
		LastUpdatedAtUtc = Old.AddDays(2), Payments = { new() { Amount = 10, PaidAtUtc = Old } }
	};

	[TestMethod]
	public void Restaurant_ExpiredServedOrRefundedHistoryMustBalanceAndBeFullyDelivered()
	{
		var order = Served();
		Assert.IsTrue(Restaurant.SettledOrder(order, Cutoff));
		order.Payments.Single().PaidAtUtc = Cutoff;
		Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		order.Payments.Single().PaidAtUtc = Old;
		order.RevenueRecognised = false;
		Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		order.RevenueRecognised = true;
		order.ProducedItems.Add(new() { Role = (int)RestaurantOrderItemRole.Product, CreatedAtUtc = Old });
		Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		var item = order.ProducedItems.Single();
		item.Delivered = true;
		item.DeliveredAtUtc = Cutoff;
		Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		item.DeliveredAtUtc = order.ServedAtUtc;
		Assert.IsTrue(Restaurant.SettledOrder(order, Cutoff));
		order.Payments.Add(new() { Amount = 10M, IsRefund = true, PaidAtUtc = Old.AddDays(4) });
		order.Status = (int)RestaurantOrderStatus.Refunded;
		Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		order.AmountPaid = 0;
		Assert.IsTrue(Restaurant.SettledOrder(order, Cutoff));
	}

	[TestMethod]
	public void Restaurant_KeepCancelledRefundLiabilityAndFailedOrActiveOrders()
	{
		var order = Served();
		order.RevenueRecognised = false;
		order.Status = (int)RestaurantOrderStatus.Cancelled;
		Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		order.Payments.Clear();
		order.AmountPaid = 0;
		Assert.IsTrue(Restaurant.SettledOrder(order, Cutoff));
		foreach (var status in new[] { RestaurantOrderStatus.Preparing, RestaurantOrderStatus.Queued,
			         RestaurantOrderStatus.Failed, RestaurantOrderStatus.ReadyForService })
		{
			order.Status = (int)status;
			Assert.IsFalse(Restaurant.SettledOrder(order, Cutoff));
		}
	}

	[TestMethod]
	public void Hospitals_HoldPaidFailuresRecentUpdatesUnbalancedOrOpenRequests()
	{
		var row = new Db.HospitalServiceRequest
		{
			CreatedAtUtc = Old, CompletedAtUtc = Old.AddDays(1), LastUpdatedAtUtc = Old.AddDays(1),
			PaymentMethod = (int)HospitalPaymentMethod.BankPaymentItem, AmountPaid = 10, Price = 10,
			Status = (int)HospitalServiceRequestStatus.Completed
		};
		Assert.IsTrue(Hospital.SettledRequest(row, Cutoff));
		row.LastUpdatedAtUtc = Cutoff;
		Assert.IsFalse(Hospital.SettledRequest(row, Cutoff));
		row.LastUpdatedAtUtc = Old.AddDays(2);
		row.AmountPaid = 9;
		Assert.IsFalse(Hospital.SettledRequest(row, Cutoff));
		row.Status = (int)HospitalServiceRequestStatus.Failed;
		Assert.IsFalse(Hospital.SettledRequest(row, Cutoff));
		row.AmountPaid = 0;
		Assert.IsTrue(Hospital.SettledRequest(row, Cutoff));
		row.SupplyPrepared = true;
		Assert.IsFalse(Hospital.SettledRequest(row, Cutoff));
		row.SupplyPrepared = false;
		row.Status = (int)HospitalServiceRequestStatus.InProgress;
		Assert.IsFalse(Hospital.SettledRequest(row, Cutoff));
		row.Status = (int)HospitalServiceRequestStatus.Completed;
		row.PaymentMethod = (int)HospitalPaymentMethod.Debt;
		row.DebtCharged = 10;
		Assert.IsTrue(Hospital.SettledRequest(row, Cutoff));
		row.CompletedAtUtc = null;
		Assert.IsFalse(Hospital.SettledRequest(row, Cutoff));
	}

	[TestMethod]
	public void Hospitals_RetainOfflineRecoveryAndDevices()
	{
		const string pending = "Recovery on return for patient instance #30";
		const string done = "Hospital recovery on return checked.";
		Assert.IsTrue(HospitalPatientFlow.HasUnresolvedRecovery(pending));
		Assert.IsTrue(HospitalPatientFlow.HasUnresolvedRecovery($"{done}\n{pending}"));
		Assert.IsFalse(HospitalPatientFlow.HasUnresolvedRecovery($"{pending}\n{done}"));
		Assert.IsTrue(HospitalPatientFlow.HasUnresolvedRecovery($"Patient belongings staged for recovery: item #4\n{done}"));
		Assert.IsFalse(HospitalPatientFlow.HasUnresolvedRecovery("Patient belongings returned after treatment: item #4"));
		Assert.IsTrue(Hospital.KeepProcedureReceipt(HospitalServiceType.InstallProsthetic, null));
		Assert.IsTrue(Hospital.KeepProcedureReceipt(HospitalServiceType.InstallImplant, null));
		Assert.IsFalse(Hospital.KeepProcedureReceipt(HospitalServiceType.Binding, null));
	}

	[TestMethod]
	public void Hospitals_RecogniseOnlySingleBookingPlansAndReadableIndexedLinks()
	{
		Assert.IsTrue(EmploymentPersistenceStore.NativeBookingSteps([Step.HospitalService]));
		Assert.IsTrue(EmploymentPersistenceStore.NativeBookingSteps(
			[Step.HospitalPatientPreparation, Step.HospitalSupplyPreparation, Step.HospitalService]));
		Assert.IsFalse(EmploymentPersistenceStore.NativeBookingSteps([Step.HospitalService, Step.HospitalService]));
		Assert.IsFalse(EmploymentPersistenceStore.NativeBookingSteps([Step.HospitalSupplyPreparation]));
		Assert.IsFalse(EmploymentPersistenceStore.NativeBookingSteps([Step.ActiveTaskAdministration, Step.HospitalService]));
		Assert.AreEqual((5L, 9L), EmploymentPersistenceStore.ReadRequestLink("""{"HospitalId":5,"RequestId":9}"""));
		Assert.IsNull(EmploymentPersistenceStore.ReadRequestLink("""{"HospitalId":5,"RequestId":0}"""));
		Assert.IsNull(EmploymentPersistenceStore.ReadRequestLink("""{"HospitalId":5,"RequestId":2,"RequestId":7}"""));
		Assert.IsNull(EmploymentPersistenceStore.ReadRequestLink("""{"HospitalId":5,"RequestId":7,"Retry":true}"""));
		Assert.IsNull(EmploymentPersistenceStore.ReadRequestLink("<malformed>"));
		Assert.IsNull(EmploymentPersistenceStore.ReadRequestLink(null));
	}

	[TestMethod]
	public void Hospitals_PageLookupDoesNotRescanLargeCompletedTaskBoards()
	{
		var host = Mock.Of<IHospital>();
		var task = new Mock<IEmploymentActiveTask>();
		task.SetupGet(x => x.ActionPlan).Returns(new EmploymentActionPlan([]));
		task.SetupGet(x => x.Status).Returns(EmploymentTaskStatus.Completed);
		var board = new EmploymentTaskBoard(host, null!, [], Enumerable.Repeat(task.Object, 5000));
		Assert.AreEqual(5000, board.ActiveTasks.Count);
		task.Invocations.Clear();
		var request = Mock.Of<IHospitalServiceRequest>(x => x.Id == 15L);
		for (var i = 0; i < 50; i++)
		{
			Assert.IsTrue(board.MatchBooking(request, out var booking));
			Assert.IsNull(booking);
		}
		task.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void Hospitals_DonorCompletionRequiresAClosedWorkflowAndEvidenceWhenMoneyWasPaid()
	{
		var request = new Mock<IHospitalServiceRequest>();
		request.SetupGet(x => x.Id).Returns(9);
		request.SetupGet(x => x.PaymentMethod).Returns(HospitalPaymentMethod.DonorPayout);
		request.SetupGet(x => x.PatientId).Returns(10);
		request.SetupGet(x => x.Service).Returns(Mock.Of<IHospitalService>(x => x.Id == 4 && x.ServiceType == HospitalServiceType.BloodDonation));
		request.SetupGet(x => x.Hospital).Returns(Mock.Of<IHospital>(x => x.Id == 5));
		const string stamp = "hospitalservice;hospital=5;request=9;type=BloodDonation;completed=True;done=blooddonation";
		var state = new EmploymentActionStepOperationalState(stamp, SelectedResources: "hospitalservice:request=9;patient=10;service=4;resource=3");
		bool Settled(EmploymentActionStepOperationalState test) =>
			HospitalMedicalServiceRunner.SettledBookingStep(request.Object, Step.HospitalService, test);
		Assert.IsTrue(Settled(state));
		foreach (var extra in new[] { ";blood=unfinished", ";active=phase", ";pending=true", ";completed=False", ";new=claim" })
			Assert.IsFalse(Settled(state with { OperationalPayload = stamp + extra }));
		Assert.IsFalse(Settled(state with { ReservationReference = "42" }));
		Assert.IsFalse(Settled(state with { OperationalPayload = stamp.Replace("request=9", "request=7") }));
		foreach (var field in new[] { "request=9", "patient=10", "service=4", "resource=3" })
			Assert.IsFalse(Settled(state with { SelectedResources = state.SelectedResources!.Replace(field, field + "x") }));
		Assert.IsFalse(Settled(state with { SelectedResources = state.SelectedResources + ";payout=unknown" }));
		state = state with { SelectedResources = state.SelectedResources + ";payout=true" };
		Assert.IsFalse(Settled(state));
		var payment = HospitalPatientFlow.DonationPaymentNote(123L);
		foreach (var bad in new[] { HospitalPatientFlow.DonationPaymentNote(0), payment + "x", payment + "\n" + payment })
		{
			request.SetupGet(x => x.OperationalNotes).Returns(bad);
			Assert.IsFalse(Settled(state));
		}
		request.SetupGet(x => x.OperationalNotes).Returns(payment);
		Assert.IsTrue(Settled(state));
	}
}
