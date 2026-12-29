using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy.Employment;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Time;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(true, true)]
	public void PublicSupply_SingleReservationThenOriginalWorkerResumes(bool claim, bool release)
	{
		var order = new StockOrder();
		var zone = ManagerZone("1/january/1300");
		order.Buyer.SetupGet(x => x.EconomicZone).Returns(zone);
		var clock = zone.FinancialPeriodReferenceClock;
		void Time(int minute) =>
			clock.SetTime(MudTime.CreatePrimaryTime(0, minute, 9, clock.PrimaryTimezone, clock));
		Time(0);
		var task = (EmploymentActiveTask)order.Evaluate().Single();
		Assert.IsNull(task.Provenance.PublicSupply);
		var now = MudInstant.FromMudDateTime(zone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		Assert.IsTrue(now.Ticks < 0);
		var offer = new PublicSupplyOffer(402, 602, order.Money.Object.Id, 3M, now.Ticks + 60, 2,
			now.SourceCalendarId, now.SourceClockId);
		task.InitialiseSupply(offer);
		Assert.IsTrue(PublicSupply.Held(task));
		Assert.IsFalse(order.Dispatcher.TryAssignTask(task, [order.Profile], order.Context, out _));
		Assert.IsFalse(EmploymentFinanceService.CanFundSupply(order.Buyer.Object, System.Guid.Empty, 1M));
		Assert.IsTrue(EmploymentFinanceService.CanFundSupply(order.Buyer.Object, task.Id, 3M));
		if (claim)
		{
			offer = offer with { ClaimantId = 99, ClaimedUntil = now.Ticks + 120 };
			task.SetSupply(JsonSerializer.Deserialize<PublicSupplyOffer>(JsonSerializer.Serialize(offer))!);
			Time(1);
			Assert.IsTrue(PublicSupply.Held(task));
			if (release) task.SetSupply(offer with { Released = true });
			else Time(2);
		}
		else Time(1);

		Assert.IsFalse(PublicSupply.Held(task));
		Assert.IsTrue(EmploymentFinanceService.CanFundSupply(order.Buyer.Object, System.Guid.Empty, 3M));
		Assert.IsTrue(order.Dispatcher.TryAssignTask(task, [order.Profile], order.Context, out var reason), reason);
		Assert.IsEmpty(order.Evaluate());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void PublicSupply_MovedStockroomOrChangedMerchandisePreventsHandover(bool paid)
	{
		var shop = new StockOrder(inputs: true);
		var task = (EmploymentActiveTask)(paid ? shop.Order() : shop.Evaluate().Single());
		if (paid)
		{
			var purchase = shop.Dispatcher.AdvanceTask(task, shop.Context);
			Assert.IsTrue(purchase.Success, purchase.Message);
		}

		Assert.IsTrue(PublicSupply.AcceptsDelivery(task, shop.Floor.Id));
		Assert.IsFalse(PublicSupply.AcceptsDelivery(task, shop.Market.Id));
		shop.Buyer.SetupGet(x => x.StockroomRoom).Returns(shop.Floor);
		Assert.IsFalse(PublicSupply.AcceptsDelivery(task, shop.Floor.Id));
		shop.Buyer.SetupGet(x => x.StockroomRoom).Returns(shop.Store);
		shop.Retail.SetupGet(x => x.WillSell).Returns(true);
		Assert.IsFalse(PublicSupply.AcceptsDelivery(task, shop.Floor.Id));
		Assert.AreEqual(paid ? 1 : 0, shop.Sold);
		if (!paid) shop.AssertNoSale();
	}

	[TestMethod]
	public void PublicSupply_PaidCommissionOutlivesDeadlineWithoutDoubleReservation()
	{
		var order = new StockOrder();
		var zone = ManagerZone("1/january/1300");
		order.Buyer.SetupGet(x => x.EconomicZone).Returns(zone);
		var task = (EmploymentActiveTask)order.Evaluate().Single();
		var now = MudInstant.FromMudDateTime(zone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		var offer = new PublicSupplyOffer(402, 602, order.Money.Object.Id, 3M, now.Ticks - 20, 2,
			now.SourceCalendarId, now.SourceClockId, 99, now.Ticks - 1, CommissionId: 11, PriorityIds: [3]);
		task.SetSupply(JsonSerializer.Deserialize<PublicSupplyOffer>(JsonSerializer.Serialize(offer))!);
		Assert.IsTrue(PublicSupply.Held(task));
		Assert.IsTrue(EmploymentFinanceService.CanFundSupply(order.Buyer.Object, System.Guid.Empty, 3M));
		Assert.IsFalse(order.Dispatcher.TryAssignTask(task, [order.Profile], order.Context, out _));
		Assert.IsFalse(order.Buyer.Object.TaskBoard.CancelActiveTask(task, null, "cannot drop paid custody"));
		task.SetSupply(offer with { Released = true, CommissionId = null });
		Assert.IsFalse(PublicSupply.Held(task));
		Assert.IsTrue(order.Dispatcher.TryAssignTask(task, [order.Profile], order.Context, out var reason), reason);
	}

	[TestMethod]
	public void PublicSupply_DeliveryIsTerminalAndReleasesReservation()
	{
		var order = new StockOrder();
		var task = (EmploymentActiveTask)order.Evaluate().Single();
		task.SetSupply(new PublicSupplyOffer(402, 602, order.Money.Object.Id, 3M, 100, 2, 1, 1, 42, 200, 801));
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(801L, task.Provenance.PublicSupply!.DeliveredItemId);
		Assert.IsFalse(task.Provenance.PublicSupply.IsLive(0));
		Assert.IsFalse(order.Dispatcher.TryAssignTask(task, [order.Profile], order.Context, out _));
		Assert.AreEqual(-1, task.NextStepIndex);
	}
}
