#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MarketTradeDiscoveryTests
{
	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	public void Routes_FailedChecks_DoNotReadTheWorldOrPublication(bool quotesAllowed, bool comparisonAllowed)
	{
		var actor = new Mock<ICharacter>();
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var first = new Mock<IMarket>();
		first.SetupGet(x => x.Id).Returns(1);
		first.SetupGet(x => x.Name).Returns("Harbour");
		var second = new Mock<IMarket>();
		second.SetupGet(x => x.Id).Returns(2);
		second.SetupGet(x => x.Name).Returns("Hillford");
		MarketTradeDiscovery.Execute(actor.Object, "routes", new StringStack("Harbour Hillford"),
			[first.Object, second.Object], _ => quotesAllowed, _ => comparisonAllowed,
			_ => throw new AssertFailedException("Age must not be disclosed"),
			() => throw new AssertFailedException("Publication must not be queried"));
		actor.VerifyGet(x => x.Gameworld, Times.Never);
		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("too limited")), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
	}

	[TestMethod]
	public void SupplyRequirements_ReferenceAndReceivingProfilesMustBothAcceptTheStock()
	{
		var supplier = new Mock<IMerchandise>();
		var receiving = new Mock<IMerchandise>();
		var otherSkin = Mock.Of<IGameItem>();
		var intended = Mock.Of<IGameItem>();
		supplier.Setup(x => x.IsMerchandiseFor(It.IsAny<IGameItem>(), true)).Returns(true);
		receiving.Setup(x => x.IsMerchandiseFor(intended, true)).Returns(true);
		var order = new MarketWorkListing(supplier.Object, Mock.Of<ICurrency>(), "test", "Tailor", 1, false, 104,
			true, false, "orders claim test", "one red bolt", ReceivingLine: receiving.Object);
		Assert.IsTrue(MarketTradeDiscovery.MatchesRequirements(order, intended));
		Assert.IsFalse(MarketTradeDiscovery.MatchesRequirements(order, otherSkin));
		Assert.IsTrue(MarketTradeDiscovery.MatchesRequirements(order with { ReceivingLine = null }, otherSkin));
	}

	[TestMethod]
	public void CandidateAmounts_Counts_IncludeBothDealBoundariesAndAvailableLimit()
	{
		var result = MarketTradeMath.CandidateAmounts(false, 12, 11, 1, 1, [10, 10, 1], [5], out var truncated);
		CollectionAssert.AreEqual(new double[] { 1, 4, 5, 9, 10, 11 }, result.ToArray());
		Assert.IsFalse(truncated);
	}

	[TestMethod]
	public void CandidateAmounts_WeightedDeals_UseEachShopsPricingWeight()
	{
		var result = MarketTradeMath.CandidateAmounts(true, 800, null, 100, 250, [3], [2], out var truncated);
		Assert.IsFalse(truncated);
		Assert.IsTrue(result.Contains(100));
		Assert.IsTrue(result.Contains(200));
		Assert.IsTrue(result.Contains(250));
		Assert.IsTrue(result.Contains(300));
		Assert.IsTrue(result.Contains(500));
		Assert.IsTrue(result.Contains(800));
		Assert.IsTrue(result.Any(x => x > 200 && Math.Ceiling(x / 100) == 3));
		Assert.IsTrue(result.Any(x => x > 250 && Math.Ceiling(x / 250) == 2));
	}

	[TestMethod]
	public void CandidateAmounts_InvalidAndEmptyLots_ReturnNoCandidates()
	{
		foreach (var available in new[] { 0.0, -1.0, double.NaN, double.PositiveInfinity })
		{
			Assert.AreEqual(0, MarketTradeMath.CandidateAmounts(false, available, null, 1, 1, [], [], out _).Count);
		}
		Assert.AreEqual(0, MarketTradeMath.CandidateAmounts(true, 10, 0, 1, 1, [], [], out _).Count);
		Assert.AreEqual(0, MarketTradeMath.CandidateAmounts(true, 10, null, 0, 1, [], [], out _).Count);
	}

	[TestMethod]
	public void CandidateAmounts_TooManyThresholds_ReportsTheLimit()
	{
		var result = MarketTradeMath.CandidateAmounts(false, 1000, null, 1, 1,
			Enumerable.Range(2, 100), [], out var truncated);
		Assert.IsTrue(truncated);
		Assert.IsTrue(result.Contains(1000));
		Assert.IsFalse(result.Contains(101));
	}

	[TestMethod]
	public void Margin_CurrencyAndAmounts_RequireComparableTender()
	{
		Assert.AreEqual(24M, MarketTradeMath.Margin(1, 1, 80M, 104M));
		Assert.AreEqual(-16M, MarketTradeMath.Margin(1, 1, 80M, 64M));
		Assert.IsNull(MarketTradeMath.Margin(1, 2, 80M, 104M));
		Assert.IsNull(MarketTradeMath.Margin(1, 1, -1M, 104M));
	}
}
