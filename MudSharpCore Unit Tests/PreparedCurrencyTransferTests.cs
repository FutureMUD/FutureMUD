#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy.Currency;
using MudSharp.Events.Hooks;
using MudSharp.Construction;
using MudSharp.FutureProg.Functions.Currency;
using MudSharp.FutureProg.Variables;
using MudSharp.PerceptionEngine;
using MudSharp.Economy;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class PreparedCurrencyTransferTests
{
	[TestMethod]
	[DataRow("tuple")]
	[DataRow("pair")]
	[DataRow("value-tuple")]
	public void TemporaryCurrencyFactory_AllOverloadsCreateOnlyUnpublishedNativeValue(string overload)
	{
		using var fixture = new CurrencyPreviewFixture();
		for (var i = 0; i < 3; i++)
		{
			var item = (GameItem)(overload switch
			{
				"tuple" => CurrencyGameItemComponentProto.CreateNewCurrencyPile(fixture.Currency, new[] { Tuple.Create(fixture.Coin, 2), Tuple.Create(fixture.Coin, 3) }, true),
				"pair" => CurrencyGameItemComponentProto.CreateNewCurrencyPile(fixture.Currency, new[] { new KeyValuePair<ICoin, int>(fixture.Coin, 2), new(fixture.Coin, 3) }, true),
				_ => CurrencyGameItemComponentProto.CreateNewCurrencyPile(fixture.Currency, new[] { (fixture.Coin, 2), (fixture.Coin, 3) }, true)
			});
			Assert.IsTrue(item.GetNoSave());
			Assert.IsFalse(item.IdHasBeenRegistered);
			Assert.IsFalse(item.Changed);
			Assert.IsNull(item.DirectLocation);
			Assert.IsNull(item.ContainedIn);
			Assert.IsNull(item.InInventoryOf);
			var pile = item.GetItemType<CurrencyGameItemComponent>();
			Assert.AreSame(fixture.Currency, pile.Currency);
			Assert.AreEqual(5, pile.Coins.Single().Item2);
			Assert.AreEqual(5m, pile.TotalValue);
			Assert.IsTrue(pile.GetNoSave());
			Assert.IsFalse(pile.Changed);
		}
		fixture.AssertUnpublished();
	}

	[TestMethod]
	public void CurrencyDeletion_PurgeRecordsOnlySuccessfulNativeRemovalAndAggregates()
	{
		using var fixture = new CurrencyPreviewFixture();
		var analytics = new Mock<IEconomyAnalyticsService>();
		fixture.World.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var deletedOne = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(
			fixture.Currency, new[] { (fixture.Coin, 3) }, true);
		var deletedTwo = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(
			fixture.Currency, new[] { (fixture.Coin, 5) }, true);
		var deletionHeld = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(
			fixture.Currency, new[] { (fixture.Coin, 7) }, true);

		using (EconomicActivityAttribution.ForDeletion(fixture.World.Object,
			EconomicActivityType.StaffPurge, 19, "Account"))
		{
			deletedOne.Delete();
			deletedTwo.Delete();
			deletionHeld.DeleteCommittedEmptyCurrency(() => false, () => Assert.Fail("Held deletion detached custody."));
			Assert.IsTrue(deletedOne.Deleted);
			Assert.IsTrue(deletedTwo.Deleted);
			Assert.IsFalse(deletionHeld.Deleted);
			analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Never,
				"A purge emits its single aggregate only after all item removals complete.");
		}

		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.StaffPurge && activity.CurrencyId == 27 &&
			activity.Amount == 8m && activity.ReferenceId == 19 && activity.ReferenceType == "Account")),
			Times.Once);
		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity => activity.Amount == 7m)),
			Times.Never, "A native deletion held before teardown must not be counted as destroyed coins.");
	}

	[TestMethod]
	public void GiveCurrencyFunction_NewPileBranchRecordsActualCoinsAndTargetZone()
	{
		using var fixture = new CurrencyPreviewFixture();
		fixture.World.SetupGet(x => x.DefaultHooks).Returns([]);
		var analytics = new Mock<IEconomyAnalyticsService>();
		fixture.World.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var timeZone = Mock.Of<IZone>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Zone).Returns(timeZone);
		var economicZone = Mock.Of<IEconomicZone>(x => x.Id == 31 && x.ZoneForTimePurposes == timeZone);
		fixture.World.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { economicZone });
		var container = new Mock<IContainer>();
		container.SetupGet(x => x.Contents).Returns(Array.Empty<IGameItem>());
		var target = new Mock<IGameItem>();
		target.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(false);
		target.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		target.SetupGet(x => x.Id).Returns(82);
		target.SetupGet(x => x.FrameworkItemType).Returns("GameItem");
		target.SetupGet(x => x.LocationLevelPerceivable).Returns(room.Object);
		var coins = new Dictionary<ICoin, int> { [fixture.Coin] = 5 };
		var exact = true;
		Mock.Get(fixture.Currency).Setup(x => x.FindCoinsForAmount(5m, out exact)).Returns(coins);
		FutureProgTestBootstrap.EnsureInitialised();
		var prog = new FutureProg(fixture.World.Object, "PayQuestReward", ProgVariableTypes.Boolean,
			[Tuple.Create(ProgVariableTypes.Currency, "currency"), Tuple.Create(ProgVariableTypes.Item, "target")],
			"return givecurrency(@currency, 5, @target, false)");
		Assert.IsTrue(prog.Compile(), prog.CompileError);
		Assert.IsTrue(prog.ExecuteWithStatus(out var result, fixture.Currency, target.Object));
		Assert.AreEqual(true, result);
		container.Verify(x => x.Put(null, It.IsAny<IGameItem>(), false), Times.Once);
		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.ProgCurrencyGive &&
			activity.Classification == EconomicVolumeClassification.Source && activity.CurrencyId == 27 &&
			activity.Amount == 5m && activity.EconomicZoneId == 31 && activity.DestinationId == 82 &&
			activity.DestinationType == "GameItem" && activity.ReferenceType == "FutureProg")),
			Times.Once);
	}

	[TestMethod]
	public void GiveCurrencyFunction_ItemWithoutContainer_ReturnsFalseWithoutRecording()
	{
		using var fixture = new CurrencyPreviewFixture();
		var analytics = new Mock<IEconomyAnalyticsService>();
		fixture.World.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var target = new Mock<IGameItem>();
		target.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(false);
		IFunction[] parameters =
		[
			new ConstantFunction(fixture.Currency), new ConstantFunction(new NumberVariable(5m)),
			new ConstantFunction(target.Object), new ConstantFunction(new BooleanVariable(false))
		];
		var function = new GiveCurrencyFunction(parameters, fixture.World.Object);

		Assert.AreEqual(StatementResult.Normal, function.Execute(Mock.Of<IVariableSpace>()));
		Assert.AreEqual(false, function.Result.GetObject);
		analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Never);
	}

	[TestMethod]
	public void TakeCurrencyFunction_ReturnsChangeAndRecordsOnlyRetiredAmountAtSourceZone()
	{
		using var fixture = new CurrencyPreviewFixture();
		fixture.World.SetupGet(x => x.DefaultHooks).Returns([]);
		var analytics = new Mock<IEconomyAnalyticsService>();
		fixture.World.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		Mock.Get(fixture.Currency).SetupGet(x => x.Gameworld).Returns(fixture.World.Object);
		var timeZone = Mock.Of<IZone>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Zone).Returns(timeZone);
		room.SetupGet(x => x.Id).Returns(52);
		room.SetupGet(x => x.FrameworkItemType).Returns("Room");
		var economicZone = Mock.Of<IEconomicZone>(x => x.Id == 31 && x.ZoneForTimePurposes == timeZone);
		fixture.World.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { economicZone });
		var pile = new Mock<ICurrencyPile>();
		pile.SetupGet(x => x.Currency).Returns(fixture.Currency);
		pile.Setup(x => x.RemoveCoins(It.IsAny<IEnumerable<Tuple<ICoin, int>>>())).Returns(true);
		var sourceItem = new Mock<IGameItem>();
		sourceItem.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
		sourceItem.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile.Object);
		room.SetupGet(x => x.GameItems).Returns([sourceItem.Object]);
		var removed = new Dictionary<ICoin, int> { [fixture.Coin] = 12 };
		var targetCoins = new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile.Object] = removed };
		Mock.Get(fixture.Currency).Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 10m))
			.Returns(targetCoins);
		var change = new Dictionary<ICoin, int> { [fixture.Coin] = 1 };
		var exact = false;
		Mock.Get(fixture.Currency).Setup(x => x.FindCoinsForAmount(2m, out exact)).Returns(change);
		IFunction[] parameters =
		[
			new ConstantFunction(fixture.Currency), new ConstantFunction(new NumberVariable(10m)),
			new ConstantFunction(room.Object), new ConstantFunction(new BooleanVariable(false)),
			new ConstantFunction(new BooleanVariable(true))
		];
		var function = new TakeCurrencyFunction(parameters);

		Assert.AreEqual(StatementResult.Normal, function.Execute(Mock.Of<IVariableSpace>()));
		Assert.AreEqual(true, function.Result.GetObject);
		room.Verify(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()), Times.Once);
		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.ProgCurrencyTake &&
			activity.Classification == EconomicVolumeClassification.Sink && activity.CurrencyId == 27 &&
			activity.Amount == 11m && activity.EconomicZoneId == 31 && activity.SourceId == 52 &&
			activity.SourceType == "Room" && activity.ReferenceType == "FutureProg")),
			Times.Once);
	}

	[TestMethod]
	public void CurrencyPreviewOwner_CopyDoesNotResolveOrPublishOwnership()
	{
		using var fixture = new CurrencyPreviewFixture();
		var item = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(fixture.Currency, new[] { (fixture.Coin, 4) }, true);
		var source = new Mock<IGameItem>();
		source.SetupGet(x => x.OwnershipReference).Returns(new ItemOwnershipReference("Character", 71));
		item.CopyCurrencyPreviewOwner(source.Object);
		Assert.AreEqual(source.Object.OwnershipReference, item.OwnershipReference);
		source.VerifyGet(x => x.Owner, Times.Never);
		Assert.IsFalse(item.Changed);
		fixture.AssertUnpublished();
	}

	[TestMethod]
	public void DeferredSpellConstructor_ApplicableHooksStillRejectInsteadOfUsingCurrencyPreview()
	{
		using var fixture = new CurrencyPreviewFixture();
		Assert.ThrowsExactly<InvalidOperationException>(() => new GameItem(fixture.Prototype, null, ItemQuality.Standard, true));
		fixture.Hook.Verify(x => x.Applies(It.IsAny<IProgVariable>(), "GameItem"), Times.Once);
		Assert.ThrowsExactly<ArgumentException>(() => new GameItem(fixture.Prototype, null, ItemQuality.Standard, true, true));
		Assert.AreEqual(0, fixture.Save.Invocations.Count);
		fixture.LoadProg.Verify(x => x.Execute(It.IsAny<object[]>()), Times.Never);
	}

	private sealed class CurrencyPreviewFixture : IDisposable
	{
		private readonly IGameItemProto _previous = CurrencyGameItemComponentProto.ItemPrototype;
		internal Mock<IFuturemud> World { get; } = new() { DefaultValue = DefaultValue.Mock };
		internal Mock<ISaveManager> Save { get; } = new();
		internal Mock<IDefaultHook> Hook { get; } = new();
		internal Mock<IFutureProg> LoadProg { get; } = new();
		internal GameItemProto Prototype { get; }
		internal ICurrency Currency { get; } = Mock.Of<ICurrency>(x => x.Id == 27);
		internal ICoin Coin { get; } = Mock.Of<ICoin>(x => x.Value == 1m);

		internal CurrencyPreviewFixture()
		{
			World.SetupGet(x => x.SaveManager).Returns(Save.Object);
			World.SetupGet(x => x.DefaultHooks).Returns([Hook.Object]);
			Hook.Setup(x => x.Applies(It.IsAny<IProgVariable>(), "GameItem")).Returns(true);
			Prototype = TestObjectFactory.CreateUninitialized<GameItemProto>();
			typeof(GameItemProto).GetProperty("Gameworld")!.SetValue(Prototype, World.Object);
			SetField(Prototype, "_name", "preview currency");
			SetField(Prototype, "_components", new List<IGameItemComponentProto>
			{
				TestObjectFactory.CreateUninitialized<CurrencyGameItemComponentProto>(),
				TestObjectFactory.CreateUninitialized<HoldableGameItemComponentProto>()
			});
			Prototype.OnLoadProgs = [LoadProg.Object];
			CurrencyGameItemComponentProto.ItemPrototype = Prototype;
		}

		internal void AssertUnpublished()
		{
			Assert.AreEqual(0, Save.Invocations.Count, "A query preview touched persistence.");
			Hook.Verify(x => x.Applies(It.IsAny<IProgVariable>(), It.IsAny<string>()), Times.Never);
			LoadProg.Verify(x => x.Execute(It.IsAny<object[]>()), Times.Never);
			Assert.IsFalse(World.Invocations.Any(x => x.Method.Name is "Add" or "Destroy"));
		}

		public void Dispose() => CurrencyGameItemComponentProto.ItemPrototype = _previous;
	}

	private sealed class ConstantFunction(IProgVariable value) : IFunction
	{
		public IProgVariable Result => value;
		public ProgVariableTypes ReturnType => value.Type;
		public string ErrorMessage => string.Empty;
		public StatementResult ExpectedResult => StatementResult.Normal;
		public StatementResult Execute(IVariableSpace variables) => StatementResult.Normal;
		public bool IsReturnOrContainsReturnOnAllBranches() => false;
	}

	private static void SetField(object value, string name, object fieldValue)
	{
		for (var type = value.GetType(); type is not null; type = type.BaseType)
			if (type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly) is { } field)
			{
				field.SetValue(value, fieldValue);
				return;
			}
		Assert.Fail($"Missing native fixture field {name}.");
	}
}
