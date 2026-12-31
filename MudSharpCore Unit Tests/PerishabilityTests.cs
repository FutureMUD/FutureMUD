using System;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Economy;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Decorators;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Work.Crafts.Inputs;

#nullable enable

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	[TestMethod]
	public void StockRotation_PreviewExactCheckoutAndReserveUseTheSameEligibleLots()
	{
		var bank = CreateBankPaymentActor();
		bank.Actor.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>(x => x.Culture == CultureInfo.InvariantCulture));
		var proto = RegisterPrototype(121);
		var line = new Merchandise(_shop, "loaf", proto.Object, 10m, false, null, null);
		_shop.AddMerchandise(line);
		IGameItem Add(long id, int hours, bool bitten = false, double damageCondition = 1)
		{
			var item = CreateStackedItem(id, 1, proto.Object);
			item.SetupGet(x => x.Condition).Returns(1);
			item.SetupGet(x => x.DamageCondition).Returns(damageCondition);
			item.SetupGet(x => x.DeepItems).Returns([item.Object]);
			var component = new Mock<IPerishable>();
			var age = FreshnessAssessment.FromAge(TimeSpan.FromHours(hours), TimeSpan.FromDays(3), TimeSpan.FromDays(7), 1);
			component.Setup(x => x.AssessFreshness(It.IsAny<DateTime>())).Returns(age);
			component.Setup(x => x.PreviewFreshness(It.IsAny<DateTime>())).Returns(age);
			item.Setup(x => x.GetItemType<IPerishable>()).Returns(component.Object);
			if (bitten) item.Setup(x => x.GetItemType<IEdible>()).Returns(Mock.Of<IEdible>(x => x.TotalBites == 4 && x.BitesRemaining == 3));
			_shop.AddToStock(null!, item.Object, line);
			return item.Object;
		}

		var spoiled = Add(1, 168);
		var newest = Add(2, 3);
		var older = Add(3, 48);
		var stale = Add(4, 72);
		Add(5, 66, true);
		Add(6, 1, damageCondition: 0.9);
		Assert.AreEqual(6, _shop.ForPurchase(line).Count(), "Unconfigured shops still use the existing physical stock.");
		Assert.IsTrue(line.BuildingCommand(bank.Actor.Object, new StringStack("freshness sell usable")));
		Assert.IsTrue(line.BuildingCommand(bank.Actor.Object, new StringStack("freshness staleprice 50%")));
		var advertised = _shop.ForPurchase(line, preview: true).ToList();
		CollectionAssert.AreEqual(new[] { stale, older, newest }, advertised);
		var market = _shop.PreviewMarketLot(bank.Actor.Object, line, 3, ShopDealApplicability.Sell, advertised);
		Assert.AreEqual(25M, market.TotalPrice);
		foreach (var lot in advertised)
		{
			Mock.Get(lot.GetItemType<IPerishable>()).Verify(x => x.AssessFreshness(It.IsAny<DateTime>()), Times.Never);
		}
		var preview = _shop.PreviewBuy(bank.Actor.Object, line, 3, bank.Payment);
		CollectionAssert.AreEqual(new[] { stale, older, newest }, preview.Items.ToArray());
		Assert.AreEqual(25M, preview.Price);
		var receipt = new FreshnessRequirement(false, TimeSpan.FromHours(24));
		CollectionAssert.AreEqual(new[] { older, newest }, _shop.ForPurchase(line, receipt).ToArray());
		CollectionAssert.AreEqual(new[] { newest }, _shop.ForPurchase(line,
			receipt with { MinimumFresh = receipt.MinimumFresh.Add(TimeSpan.FromTicks(1)) }).ToArray());
		Assert.IsFalse(_shop.CanBuyExact(bank.Actor.Object, line, 1, bank.Payment, [spoiled]).Truth);
		Assert.IsTrue(line.BuildingCommand(bank.Actor.Object, new StringStack("freshness sell fresh")));
		Assert.IsEmpty(_shop.BuyExact(bank.Actor.Object, line, 1, bank.Payment, [stale]));
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		Assert.AreEqual(2L, PerishableStock.UnitsOnHand(_shop, line));
		Assert.AreEqual(6, _shop.RecordedStockCount(line));
		Assert.IsFalse(_shop.TryBuyVirtualShopper(line, older, 1, 100, 2, null!, out _),
			"A protected reserve cannot be met by damaged, bitten or deteriorated stock.");
		Assert.IsTrue(_shop.CanBuyExact(bank.Actor.Object, line, 1, bank.Payment, [older]).Truth);
		Mock.Get(older.GetItemType<IPerishable>()).Setup(x => x.AssessFreshness(It.IsAny<DateTime>()))
			.Returns(new FreshnessAssessment(FoodFreshness.Stale, TimeSpan.Zero, TimeSpan.FromDays(2), 1));
		Assert.IsEmpty(_shop.BuyExact(bank.Actor.Object, line, 1, bank.Payment, [older]));
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
	}

	[TestMethod]
	public void MixedSale_SettlesExactDiscountedQuantitiesAndTaxesIncludingPartialCreditRelease()
	{
		var tax = new Mock<ISalesTax>();
		var line = Mock.Of<IMerchandise>();
		tax.Setup(x => x.Applies(line, null)).Returns(true);
		tax.Setup(x => x.TaxValue(line, null, It.IsAny<decimal>())).Returns<IMerchandise, MudSharp.Character.ICharacter?, decimal>(
			(_, _, price) => price / 5M);
		tax.SetupGet(x => x.MinimumPrice).Returns(10M);
		var terms = new ShopSaleTerms(10M, _currency.Object, [tax.Object], line, null, 1, 5M);
		Assert.AreEqual((25M, 5M), terms.Settle(3, false));
		Assert.AreEqual((20M, 4M), terms.Settle(2, false, 0));
		Assert.AreEqual((5M, 0M), terms.Settle(1, false, 1));
	}
}

[TestClass]
public class PerishabilityTests
{
	[TestMethod]
	public void WorldClock_RestartCountsOfflineTimeOnlyWhenConfiguredAndIgnoresWallClockJumps()
	{
		var start = DateTime.UnixEpoch;
		var elapsed = TimeSpan.Zero;
		var clock = new FoodAgeClock(start, null, () => elapsed);
		elapsed = TimeSpan.FromHours(7);
		var row = new MudSharp.Models.FoodAgeCheckpoint();
		clock.Save(row, start.AddDays(3));
		var reboot = row.SavedUtc.AddDays(10);
		Assert.AreEqual(start.AddHours(7).Ticks, row.AgeTicks);
		Assert.AreEqual(start.AddDays(10).AddHours(7).Ticks, new FoodAgeClock(reboot, row, null).Now(reboot));
		Assert.AreEqual(reboot.Ticks, new FoodAgeClock(start, null, null).Now(reboot));
		elapsed = TimeSpan.Zero;
		var resumed = new FoodAgeClock(reboot, row, () => elapsed);
		elapsed = TimeSpan.FromHours(2);
		Assert.AreEqual(start.AddHours(9).Ticks, resumed.Now(start.AddDays(-1)));
	}

	[TestMethod]
	public void CalendarAge_DoesNotChargeTheSameHourTwiceAfterClockCorrectionAndRestart()
	{
		var context = CelestialTestFactory.CreateEarthSystem();
		var now = DateTime.UtcNow;
		context.SetDateTime("1/jan/2000", 10, 0, 0);
		var clock = new FoodAgeClock(now, null, null, context.Calendar);
		context.Clock.CurrentTime.SetTime(13, 0, 0);
		Assert.AreEqual(now.AddHours(3).Ticks, clock.Now(now));
		context.Clock.CurrentTime.SetTime(11, 0, 0);
		var row = new MudSharp.Models.FoodAgeCheckpoint();
		clock.Save(row, now);
		var resumed = new FoodAgeClock(now, row, null, context.Calendar);
		context.Clock.CurrentTime.SetTime(14, 0, 0);
		Assert.AreEqual(now.AddHours(4).Ticks, resumed.Now(now));
	}

	private sealed class FoodProto(IFuturemud world) : PreparedFoodGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto { Id = 5, Name = "Food", Definition = "", EditableItem = new() }, world);

	private sealed class SavedFood(MudSharp.Models.GameItemComponent row, FoodProto proto, IGameItem parent)
		: PreparedFoodGameItemComponent(row, proto, parent)
	{
		internal string Definition => SaveToXml();
	}

	[TestMethod]
	public void MeasuredFood_OnlyCleanCutsRemainEligibleAndTheRemainderCannotRegrowAfterReload()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<MudSharp.Framework.Save.ISaveManager>());
		world.SetupGet(x => x.StackDecorators).Returns(new All<IStackDecorator>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		item.SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 2 && x.Weight == 180));
		var proto = new FoodProto(world.Object);
		var row = new MudSharp.Models.GameItemComponent { Id = 7,
			Definition = "<Definition totalBites='3' bitesRemaining='3' />" };
		var food = new SavedFood(row, proto, item.Object);
		item.Setup(x => x.GetItemType<IPreparedFood>()).Returns(() => food);
		item.SetupGet(x => x.Condition).Returns(1.0);
		item.SetupGet(x => x.DamageCondition).Returns(0.9);
		Assert.IsFalse(PreparedFoodGameItemComponent.IsWholeFood(item.Object));
		item.SetupGet(x => x.DamageCondition).Returns(1.0);
		Assert.IsTrue(PreparedFoodGameItemComponent.IsWholeFood(item.Object));
		var repacked = new SavedFood(new MudSharp.Models.GameItemComponent { Id = 8, Definition = row.Definition },
			proto, item.Object);
		food.CreatedAt = DateTime.UtcNow.AddHours(-3);
		repacked.Repack(food);
		Assert.AreEqual(food.CreatedAt, repacked.CreatedAt);
		Assert.AreEqual(food.BitesRemaining, repacked.BitesRemaining);
		var cut = FoodPortion.MeasuredBites(180, 3, 16);
		food.RecordCut(3 - cut);
		Assert.ThrowsExactly<InvalidOperationException>(() => repacked.Repack(food));
		Assert.IsFalse(PreparedFoodGameItemComponent.IsWholeFood(item.Object));
		var created = food.CreatedAt;
		row.Definition = food.Definition;
		food = new SavedFood(row, proto, item.Object);
		food.BitesRemaining = 3;
		Assert.AreEqual(created, food.CreatedAt);
		Assert.IsTrue(food.Unbitten);
		Assert.AreEqual(164, 180 * food.ComponentWeightMultiplier, 1e-9);
		food.BitesRemaining -= 0.5;
		Assert.IsFalse(food.Unbitten);
		row.Definition = food.Definition;
		Assert.IsFalse(new SavedFood(row, proto, item.Object).Unbitten);
	}

	[TestMethod]
	public void MeasuredFood_FourQuarterCutsUseTheLastBiteAndCantOverdraw()
	{
		double bites = 3.0;
		for (var i = 0; i < 4; i++)
			bites -= FoodPortion.MeasuredBites(180 * bites / 3, bites, 45);
		Assert.AreEqual(0, bites);
		Assert.ThrowsExactly<InvalidOperationException>(() => FoodPortion.MeasuredBites(0, 0, 45));
		Assert.ThrowsExactly<InvalidOperationException>(() => FoodPortion.MeasuredBites(44.99, 1, 45));
		Assert.ThrowsExactly<InvalidOperationException>(() => FoodPortion.MeasuredBites(45, 1, double.NaN));
	}

	[TestMethod]
	public void PreparedFood_AccumulatesAtTheOldStorageRateAndPreservesLegacyAgeThroughReloadAndSplit()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<MudSharp.Framework.Save.ISaveManager>());
		world.SetupGet(x => x.StackDecorators).Returns(new All<IStackDecorator>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		item.SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 2));
		var cold = new Mock<IGameItem>();
		var modifier = new Mock<IItemTimeRateModifier>();
		modifier.Setup(x => x.RateMultiplierFor(ItemTimeRateType.PreparedFoodFreshness)).Returns(0.5);
		cold.SetupGet(x => x.Components).Returns([modifier.Object]);
		item.SetupGet(x => x.ContainedIn).Returns(cold.Object);
		var proto = new FoodProto(world.Object);
		var start = DateTime.UtcNow;
		var row = new MudSharp.Models.GameItemComponent { Id = 7, Definition =
			$"<Definition created=\"{start:o}\" lastAgeResolvedUtc=\"{start:o}\" staleSeconds=\"10800\" spoilSeconds=\"14400\" />" };
		var food = new SavedFood(row, proto, item.Object);
		food.Changed = false;
		var projected = food.PreviewFreshness(start.AddHours(2));
		Assert.AreEqual(TimeSpan.FromHours(2), projected.FreshLife);
		Assert.AreEqual(FoodFreshness.Spoiled, food.PreviewFreshness(start.AddHours(8)).State);
		Assert.IsFalse(food.Changed);
		Assert.AreEqual(projected, food.AssessFreshness(start.AddHours(2)));
		Assert.IsTrue(food.Changed);
		item.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
		row.Definition = food.Definition;
		var reloaded = new SavedFood(row, proto, item.Object);
		var split = (IPerishable)reloaded.Copy(item.Object, true);
		Assert.AreEqual(FoodFreshness.Stale, split.AssessFreshness(start.AddHours(4)).State);
		Assert.AreEqual(FoodFreshness.Spoiled, food.AssessFreshness(start.AddHours(5)).State);
		Assert.IsTrue(reloaded.PreventsMerging(food), "A fresh batch cannot merge with one carrying more age.");
	}

	[TestMethod]
	public void Assessment_UnknownDecayCannotPromiseHoursAndUnassessedGoodsDoNotPassAnExplicitRequirement()
	{
		var rule = new FreshnessRequirement(true);
		var remains = new Mock<IGameItem>();
		remains.Setup(x => x.GetItemType<IButcherable>()).Returns(Mock.Of<IButcherable>(x => x.Decay == DecayState.Recent));
		var assessment = remains.Object.AssessFreshness(DateTime.UtcNow);
		Assert.IsTrue(rule.Accepts(assessment));
		Assert.IsFalse((rule with { MinimumUsable = TimeSpan.FromHours(1) }).Accepts(assessment));
		Assert.IsFalse(rule.Accepts(null));
		var indefinite = FreshnessAssessment.FromAge(TimeSpan.Zero, null, null, 1);
		Assert.IsTrue(new FreshnessRequirement(false, TimeSpan.FromDays(1)).Accepts(indefinite));
	}
}
