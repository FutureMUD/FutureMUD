#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

[TestClass]
public class WellFedTests
{
	private readonly Mock<ICharacter> _diner = new();
	private readonly Mock<IPreparedFood> _food = new();
	private readonly Mock<IFuturemud> _world = new();
	private readonly Dictionary<IEffect, TimeSpan> _timers = new();

	[TestInitialize]
	public void Setup()
	{
		_world.Setup(x => x.GetStaticDouble(It.IsAny<string>())).Returns((string key) => key switch
		{
			"WellFedMinimumSatiation" => 1.8, "WellFedMealHours" => 1, "WellFedStaminaBonus" => 0.1,
			"WellFedGoodHours" => 4, "WellFedVeryGoodHours" => 6, "WellFedGreatHours" => 8,
			_ => throw new ArgumentException(key)
		});
		_world.Setup(x => x.FutureProgs.Get(0L)).Returns((MudSharp.FutureProg.IFutureProg?)null);
		var clock = Mock.Of<IClock>(x => x.SecondsPerMinute == 60 && x.MinutesPerHour == 60 &&
			x.InGameSecondsPerRealSecond == 4);
		_diner.SetupGet(x => x.Gameworld).Returns(_world.Object);
		_diner.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		_diner.Setup(x => x.Location.Clocks).Returns([clock]);
		_diner.Setup(x => x.EffectsOfType<MealPortion>(null)).Returns(() => _timers.Keys.OfType<MealPortion>());
		_diner.Setup(x => x.EffectsOfType<WellFed>(null)).Returns(() => _timers.Keys.OfType<WellFed>());
		_diner.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>(_timers.Add);
		_diner.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>()))
			.Callback<IEffect, bool>((effect, _) => _timers.Remove(effect));
	}

	private void Eat(double credit, ItemQuality grade, FoodFreshness freshness = FoodFreshness.Fresh)
	{
		_food.Setup(x => x.Parent.Quality).Returns(grade);
		_food.Setup(x => x.Freshness).Returns(freshness);
		WellFed.Record(_diner.Object, _food.Object, credit);
	}

	[TestMethod]
	public void OnlyFreshCreditedPreparedFoodQualifies()
	{
		Eat(1.8, ItemQuality.Standard);
		Eat(1.8, ItemQuality.Good, FoodFreshness.Stale);
		Eat(1.8, ItemQuality.Excellent, FoodFreshness.Spoiled);
		Eat(0, ItemQuality.Great);
		Eat(double.NaN, ItemQuality.Great);
		WellFed.Record(_diner.Object, Mock.Of<IEdible>(), 2);
		_world.Setup(x => x.GetStaticDouble("WellFedMinimumSatiation")).Returns(0);
		Eat(2, ItemQuality.Good);
		Assert.AreEqual(0, _timers.Count);
	}

	[TestMethod]
	public void PortionsExpireIndependentlyAndPreserveGradeOnLoad()
	{
		MealPortion.InitialiseEffectType();
		Eat(1.7, ItemQuality.VeryGood);
		var original = (MealPortion)_timers.Keys.Single();
		var xml = original.SaveToXml(_timers);
		Assert.AreEqual(900000, (int)xml.Element("Remaining")!);
		var loaded = (MealPortion)Effect.LoadEffect(xml, _diner.Object);
		Assert.AreEqual(1.7, loaded.Amount, 1e-9);
		Assert.AreEqual(ItemQuality.VeryGood, loaded.Grade);
		Eat(0.05, ItemQuality.Great);
		original.ExpireEffect();
		Eat(0.1, ItemQuality.Great);
		Assert.AreEqual(2, _timers.Keys.OfType<MealPortion>().Count());
		Assert.AreEqual(0.15, _timers.Keys.OfType<MealPortion>().Sum(x => x.Amount), 1e-9);
	}

	[TestMethod]
	[DataRow(ItemQuality.Good, 4)]
	[DataRow(ItemQuality.VeryGood, 6)]
	[DataRow(ItemQuality.Legendary, 8)]
	public void MixedMealUsesEarnedTierWithSingleClockScaledTimer(ItemQuality grade, int hours)
	{
		WellFed.InitialiseEffectType();
		Eat(1.7, grade);
		Eat(0.1, ItemQuality.Great);
		var original = (WellFed)_timers.Keys.Single();
		Assert.AreEqual(TimeSpan.FromSeconds(900 * hours), _timers[original]);
		Eat(1.8, ItemQuality.Good);
		_diner.Verify(x => x.RescheduleIfLonger(original, TimeSpan.FromHours(1)), Times.Once);
		Assert.AreSame(original, _timers.Keys.Single());
		var restored = (WellFed)Effect.LoadEffect(original.SaveToXml(_timers), _diner.Object);
		Assert.IsTrue(restored.ShowInHealth && restored.ShowInScore);
		Assert.AreEqual(1.1, restored.Multiplier, 1e-9);
		_diner.SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
		Assert.AreEqual(1, restored.Multiplier, 1e-9);
		original.ExpireEffect();
		Assert.AreEqual(0, _timers.Count);
	}
}
