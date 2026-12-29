#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Position;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Climate;
using MudSharp.Construction;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BlackPowderWeaponEnvironmentTests
{
	[TestMethod]
	[DataRow(PrecipitationLevel.Parched, RoomOutdoorsType.Outdoors, 0.0)]
	[DataRow(PrecipitationLevel.Dry, RoomOutdoorsType.Outdoors, 0.0)]
	[DataRow(PrecipitationLevel.Humid, RoomOutdoorsType.Outdoors, 0.0)]
	[DataRow(PrecipitationLevel.HeavyRain, RoomOutdoorsType.Indoors, 0.0)]
	[DataRow(PrecipitationLevel.Sleet, RoomOutdoorsType.IndoorsWithWindows, 0.0)]
	[DataRow(PrecipitationLevel.Blizzard, RoomOutdoorsType.IndoorsNoLight, 0.0)]
	[DataRow(PrecipitationLevel.HeavyRain, RoomOutdoorsType.IndoorsClimateExposed, 5.0)]
	[DataRow(PrecipitationLevel.LightSnow, RoomOutdoorsType.Outdoors, 6.0)]
	[DataRow(PrecipitationLevel.LightRain, RoomOutdoorsType.Outdoors, 3.0)]
	public void ExposedPowderAndMatch_OnlyReceiveFallingPrecipitationInExposedRooms(
		PrecipitationLevel level, RoomOutdoorsType outdoors, double expected)
	{
		var actor = new Mock<ICharacter>();
		var room = new Mock<IRoom>();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		room.SetupGet(x => x.Atmosphere).Returns(Mock.Of<IGas>());
		room.Setup(x => x.OutdoorsType(actor.Object)).Returns(outdoors);
		room.Setup(x => x.CurrentWeather(actor.Object)).Returns(Mock.Of<IWeatherEvent>(x => x.Precipitation == level));

		Assert.AreEqual(expected, BlackPowderWeaponEnvironment.PrecipitationIntensity(actor.Object));
		Assert.AreEqual(expected == 0.0, BlackPowderWeaponEnvironment.CanHandleExposedPowder(actor.Object));
		Assert.AreEqual(expected == 0.0, BlackPowderWeaponEnvironment.CanSustainOpenFlame(actor.Object));
	}

	[TestMethod]
	[DataRow(SizeCategory.Normal, false)]
	[DataRow(SizeCategory.Huge, true)]
	public void MatchInRain_UsesTheCharactersActualShelter(SizeCategory size, bool sheltered)
	{
		var actor = new Mock<ICharacter>();
		var room = new Mock<IRoom>();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.PositionModifier).Returns(PositionModifier.Under);
		actor.SetupGet(x => x.PositionTarget).Returns(Mock.Of<IPerceivable>(x => x.Size == size));
		actor.Setup(x => x.CurrentContextualSize(SizeContext.RainfallExposure)).Returns(SizeCategory.Normal);
		room.SetupGet(x => x.Atmosphere).Returns(Mock.Of<IGas>());
		room.Setup(x => x.OutdoorsType(actor.Object)).Returns(RoomOutdoorsType.Outdoors);
		room.Setup(x => x.CurrentWeather(actor.Object)).Returns(Mock.Of<IWeatherEvent>(x => x.Precipitation == PrecipitationLevel.Rain));

		Assert.AreEqual(sheltered, BlackPowderWeaponEnvironment.CanHandleExposedPowder(actor.Object));
		Assert.AreEqual(sheltered, BlackPowderWeaponEnvironment.CanSustainOpenFlame(actor.Object));
	}

	[TestMethod]
	public void CanHandlePowder_UnderwaterOrLiquidAtmosphere_ReturnsFalse()
	{
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanHandlePowder(true, false));
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanHandlePowder(false, true));
		Assert.IsTrue(BlackPowderWeaponEnvironment.CanHandlePowder(false, false));
	}

	[TestMethod]
	public void CanHandleExposedPowder_HeavyPrecipitation_ReturnsFalse()
	{
		Assert.IsTrue(BlackPowderWeaponEnvironment.CanHandleExposedPowder(true, 0.5));
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanHandleExposedPowder(true, 0.5001));
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanHandleExposedPowder(false, 0.0));
	}

	[TestMethod]
	public void CanSustainOpenFlame_VacuumOrHeavyPrecipitation_ReturnsFalse()
	{
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanSustainOpenFlame(true, false, 0.0));
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanSustainOpenFlame(true, true, 0.75));
		Assert.IsTrue(BlackPowderWeaponEnvironment.CanSustainOpenFlame(true, true, 0.0));
	}

	[TestMethod]
	public void CanPropagateSound_Vacuum_ReturnsFalse()
	{
		Assert.IsFalse(BlackPowderWeaponEnvironment.CanPropagateSound(false));
		Assert.IsTrue(BlackPowderWeaponEnvironment.CanPropagateSound(true));
	}
}
