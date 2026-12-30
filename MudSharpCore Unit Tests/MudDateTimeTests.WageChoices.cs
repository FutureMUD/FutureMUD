#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Shops;
using MudSharp.Economy.Wages;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	[TestMethod]
	public void WagePayroll_BootAtPaydayWaitsForTheMandateAndPostsOneClaim()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, zone, _) = PopulationShopperWorld(0M);
		Mock.Get(world.Object.SaveManager).SetupGet(x => x.MudBootingMode).Returns(true);
		Mock.Get(zone.Currency).SetupGet(x => x.Id).Returns(4L);
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var pending = new List<IPostCharacterLoadFinalisable>();
		world.Setup(x => x.RegisterPostCharacterLoadFinalisable(It.IsAny<IPostCharacterLoadFinalisable>()))
			.Callback<IPostCharacterLoadFinalisable>(pending.Add);
		var due = _testCalendar.CurrentDateTime;
		var row = new MudSharp.Models.Clan
		{
			Id = 31, Name = "Porters", Alias = "porters", FullName = "Porters", CalendarId = _testCalendar.Id,
			PayIntervalType = (int)IntervalType.Monthly, PayIntervalModifier = 1,
			PayIntervalReferenceDate = due.Date.GetDateString(), PayIntervalReferenceTime = due.Time.GetTimeString()
		};
		var clan = new Clan(row, world.Object);
		var grade = Mock.Of<IPaygrade>(x => x.Id == 3 && x.Name == "Apprentice" &&
			x.PayCurrency == zone.Currency && x.PayAmount == 20M);
		var member = new ClanMembership(world.Object)
		{
			MemberId = 7, Clan = clan, Paygrade = grade,
			Rank = Mock.Of<IRank>(x => x.Id == 5), Appointments = []
		};
		clan.Memberships.Add(member);
		var listeners = Mock.Get(_gameworld).Invocations;
		var first = listeners.Count;
		try
		{
			clan.FinaliseLoad(row, [], loadElections: false);
			Assert.IsEmpty(member.BackPayDiciontary);
			Assert.AreEqual(due, clan.NextPay);

			// Even post-character finalisation is too early to flush a payday transaction.
			var group = new WageGroup(1, zone.Id, zone.Currency.Id, "Port wages")
			{
				Status = WageStatus.Active,
				Desks = [new WageDesk(31, 1, 2, 0, 0, 0, "", [])],
				Sources = [new WageSource(7, 31, 0, 20, grade.Id, due.GetDateTimeString())]
			};
			WageService.Save(world.Object, group);
			foreach (var item in pending)
				item.FinaliseLoading();
			Assert.IsEmpty(member.BackPayDiciontary);

			using var boot = new Futuremud(null);
			boot.Add(clan);
			((IFuturemudLoader)boot).LoadTemporalListeners();
			((IFuturemudLoader)boot).LoadTemporalListeners();

			var award = WageService.Book(world.Object, group, 31).Claims.Single();
			Assert.AreEqual(20M, member.BackPayDiciontary[zone.Currency]);
			Assert.AreEqual(20M, award.Owed);
			Assert.AreEqual(due.GetDateTimeString(), award.Due);
			Assert.AreEqual((due + MudTimeSpan.FromMinutes(5)).GetDateTimeString(), award.CollectAfter);
			Assert.AreEqual(award.HistoryId, database.Context.ClanPayrollHistories.Single().Id);
			Assert.IsTrue(clan.NextPay > due);
		}
		finally
		{
			foreach (var listener in listeners.Skip(first).SelectMany(x => x.Arguments).OfType<ITemporalListener>().Distinct().ToList())
				listener.CancelListener();
		}
	}

	[TestMethod]
	public void WageChoices_ReceiptSkipsFullCoinCountsAndCanUseADifferentPile()
	{
		var gold = Mock.Of<ICoin>();
		var silver = Mock.Of<ICoin>();
		var full = new Mock<ICurrencyPile>();
		full.SetupGet(x => x.Coins).Returns([Tuple.Create(gold, int.MaxValue)]);
		var next = new Mock<ICurrencyPile>();
		next.SetupGet(x => x.Coins).Returns([Tuple.Create(gold, int.MaxValue - 1)]);
		var payment = new Dictionary<ICoin, int> { [gold] = 1, [silver] = 2 };
		Assert.IsFalse(Shop.FitsHouseholdReceipt(full.Object, payment));
		Assert.IsTrue(Shop.FitsHouseholdReceipt(next.Object, payment));
		payment.Remove(gold);
		Assert.IsTrue(Shop.FitsHouseholdReceipt(full.Object, payment));
	}

	[TestMethod]
	public void WageChoices_UnboughtThenOldestWithStableTies()
	{
		var choices = new long[] { 5, 7, 8, 6 }
			.Select(id => new WageShoppingChoice(3, id, 2, 12, 3, 7))
			.ToList();
		var ages = new Dictionary<long, int> { [5] = 3, [7] = 9, [6] = 9 };
		CollectionAssert.AreEqual(new long[] { 8, 7, 6, 5 },
			WageService.OrderedChoices(choices, ages).Select(x => x.MerchandiseId).ToArray());
		CollectionAssert.AreEqual(new long[] { 5, 7, 8, 6 }, choices.Select(x => x.MerchandiseId).ToArray());
	}

	[TestMethod]
	public void WageChoices_ArrearsDoNotOpenSavingsToSubstitutes()
	{
		var account = new WageAccount(3, 1) { Savings = 80, Held = 5 };
		Assert.IsNull(WagePolicy.Buy(account, 90, 6, 10, true, true, false));
		Assert.AreEqual(account, WagePolicy.Buy(account, 90, 5, 10, true, true, false));
		Assert.IsNull(WagePolicy.Buy(account, 90, 1, 10, true, false, false));
		var staple = WagePolicy.Buy(account, 90, 6, 10, true, true);
		Assert.IsNotNull(staple);
		Assert.AreEqual(79M, staple.Savings);
		Assert.AreEqual(1M, staple.ReliefSpent);
	}

	private MudSharp.Models.Shopper WageRow(string detail) => new()
	{
		Id = 76, Name = "Food", Type = "wage", EconomicZoneId = 1,
		Interval = "every 1 days +000",
		NextDate = (_testCalendar.CurrentDateTime + MudTimeSpan.FromDays(1)).GetDateTimeString(),
		Definition = $"""
			<Wage group="1" population="2" limit="10" gap="1" armed="true" staple="true">
				<Line shop="3" merchandise="5" reserve="1" essential="true" />
				{detail}
			</Wage>
			"""
	};

	[TestMethod]
	public void WageChoices_SaveReloadPreservesOriginalUnitAndSeparatesDraft()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, _, _) = PopulationShopperWorld(0M);
		var original = new WageShoppingChoice(3, 5, 1, 10, 1, 0);
		var changed = original with { Limit = 14, PersonalDays = 2 };
		var weighed = new WageShoppingChoice(4, 8, 3, 12, 4, 7, 250.5);
		var row = WageRow($"{WageShopper.WriteChoices("Choices", [weighed, changed])}{WageShopper.WriteChoices("DraftChoices", [])}");
		WageShopper.RegisterLoaders();
		var shopper = (WageShopper)SaveAndLoadPopulationShopper(world.Object, row);
		try
		{
			Assert.AreEqual(original, shopper.Original);
			Assert.AreEqual(14M, shopper.VisitLimit);
			Assert.AreEqual(10M, shopper.DraftLimit);
			using (new FMDB())
			{
				shopper.Save();
				FMDB.Context.SaveChanges();
				row = FMDB.Context.Shoppers.Find(row.Id)!;
			}
			var reloaded = (WageShopper)ShopperBase.LoadShopper(row, world.Object);
			try
			{
				Assert.AreEqual(original, reloaded.Original);
				CollectionAssert.AreEqual(new[] { weighed, changed }, reloaded.Choices.ToArray());
				Assert.IsNotNull(reloaded.DraftChoices);
				Assert.IsEmpty(reloaded.DraftChoices);
				Assert.AreEqual(new PopulationShopperLine(4, 8, 3, true, 250.5), reloaded.RetailLine(weighed));
			}
			finally
			{
				reloaded.ReleaseListener();
			}
		}
		finally
		{
			shopper.ReleaseListener();
		}
	}

	[TestMethod]
	public void WageChoices_BadActiveXmlClosesTheLineAndBadDraftLeavesOriginalIntact()
	{
		var (world, _, _) = PopulationShopperWorld(0M);
		WageShopper.RegisterLoaders();
		foreach (var invalid in new[] { "<Choices />", "<Choices><Choice /></Choices>",
			         "<Choices><Unknown /></Choices>", "<Choices /><Choices />" })
		{
			var shopper = (WageShopper)ShopperBase.LoadShopper(WageRow(invalid), world.Object);
			var draft = (WageShopper)ShopperBase.LoadShopper(WageRow(invalid.Replace("Choices", "DraftChoices")), world.Object);
			try
			{
				Assert.IsNull(shopper.Line);
				Assert.AreEqual(5L, draft.EffectiveChoices.Single().MerchandiseId);
				Assert.AreEqual(10M, draft.VisitLimit);
				if (invalid != "<Choices />") Assert.IsNull(draft.DraftChoices);
			}
			finally
			{
				shopper.ReleaseListener();
				draft.ReleaseListener();
			}
		}
	}

	[TestMethod]
	public void WageChoices_ReviewPreservesPartnerAndRejectsOtherMarketsWrongWeightsAndDuplicateLines()
	{
		var (world, zone, market) = PopulationShopperWorld(0M);
		var coin = Mock.Of<ICoin>(x => x.UseForChange && x.Value == 1M);
		Mock.Get(zone.Currency).SetupGet(x => x.Coins).Returns([coin]);
		var shop = TradingShopForPopulation(3, zone, market);
		shop.SetupGet(x => x.Currency).Returns(zone.Currency);
		var anchor = Mock.Of<IMerchandise>(x => x.Id == 5 && x.Shop == shop.Object && x.WillSell &&
			x.MerchandiseType == MerchandiseType.Item);
		var grain = Mock.Of<IMerchandise>(x => x.Id == 6 && x.Shop == shop.Object && x.WillSell &&
			x.MerchandiseType == MerchandiseType.Commodity && x.CommodityPricingWeight == 250);
		shop.SetupGet(x => x.Merchandises).Returns([anchor, grain]);
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop.Object });
		WageShopper.RegisterLoaders();
		var buyer = (WageShopper)ShopperBase.LoadShopper(WageRow(""), world.Object);
		try
		{
			var first = buyer.Original with { Limit = 15, PersonalDays = 3 };
			var second = new WageShoppingChoice(3, 6, 2, 12, 3, 7, 250);
			Assert.IsNull(buyer.ChoiceIssue([second, first]));
			Assert.IsNotNull(buyer.ChoiceIssue([second]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, first]));
			Assert.IsNotNull(buyer.ChoiceIssue([first with { Reserve = 0 }]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, second with { Weight = 1000 }]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, second with { Weight = double.NaN }]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, second with { GroupDays = -1 }]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, second with { Limit = 5.5M }]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, second with { ShopId = 10 }]));
			Assert.IsNotNull(buyer.ChoiceIssue([first, second, second with { MerchandiseId = 7 },
				second with { MerchandiseId = 8 }, second with { MerchandiseId = 9 }], false));
			shop.SetupGet(x => x.MarketForPricingPurposes).Returns(Mock.Of<IMarket>());
			Assert.IsNotNull(buyer.ChoiceIssue([first, second]));
		}
		finally
		{
			buyer.ReleaseListener();
		}
	}
}
