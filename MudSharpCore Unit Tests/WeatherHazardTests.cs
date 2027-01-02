#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Traits;
using MudSharp.Effects;
using MudSharp.RPG.Checks;
using MudSharp.Character;
using MudSharp.Climate;
using MudSharp.Construction;
using MudSharp.Form.Audio;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Form.Material;
using MudSharp.Effects.Interfaces;
using MudSharp.PerceptionEngine;
using MudSharp.Planes;
using MudSharp.FutureProg;
using MudSharp.Testing.EnvironmentalMagic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class WeatherHazardTests
{
	[TestMethod]
	public void Impact_ExposedTargetsReceivePhysicalDamage_ProtectedTargetsExcluded()
	{
		var f = new Fixture(new() { ImpactChance = 1, ImpactType = DamageType.Piercing, ImpactDamage = 4, ImpactPain = 2 });
		void Tick() => WeatherHazardService.Tick(f.Weather.Object, f.Room.Object, () => 0.5);
		Tick();
		f.Room.Setup(x => x.OutdoorsType(null)).Returns(RoomOutdoorsType.IndoorsClimateExposed);
		Tick();
		f.Room.Setup(x => x.OutdoorsType(null)).Returns(RoomOutdoorsType.Outdoors);
		f.Actor.SetupGet(x => x.PositionModifier).Returns(PositionModifier.Under);
		f.Actor.SetupGet(x => x.PositionTarget).Returns(Mock.Of<IPerceivable>(x => x.Size == SizeCategory.Huge));
		f.Item.SetupGet(x => x.ContainedIn).Returns(Mock.Of<IGameItem>());
		Tick();
		f.Actor.SetupGet(x => x.PositionModifier).Returns(PositionModifier.None);
		f.Room.Setup(x => x.IsUnderwaterLayer(RoomLayer.GroundLevel)).Returns(true);
		Tick();
		f.Actor.Verify(x => x.SufferDamage(It.Is<IDamage>(d => d.DamageType == DamageType.Piercing &&
			d.DamageAmount == 4 && d.PainAmount == 2 && !d.BypassWornArmour)), Times.Once);
		f.Actor.Verify(x => x.SufferDamage(It.IsAny<IDamage>()), Times.Once);
		f.Item.Verify(x => x.PassiveSufferDamage(It.IsAny<IDamage>()), Times.Once);
	}

	[TestMethod]
	[DataRow(RoomLayer.GroundLevel, MovementAbility.Free, true, Outcome.Fail, 1)]
	[DataRow(RoomLayer.GroundLevel, MovementAbility.Free, true, Outcome.Pass, 0)]
	[DataRow(RoomLayer.GroundLevel, MovementAbility.Free, false, Outcome.Fail, 0)]
	[DataRow(RoomLayer.GroundLevel, MovementAbility.Flying, true, Outcome.Fail, 0)]
	[DataRow(RoomLayer.InAir, MovementAbility.Free, true, Outcome.Fail, 0)]
	[DataRow(RoomLayer.Underwater, MovementAbility.Free, true, Outcome.Fail, 0)]
	public void Tremor_Indoors_OnlyKnocksDownUprightGroundedFailures(RoomLayer layer, MovementAbility movement,
		bool upright, Outcome outcome, int falls)
	{
		var f = new Fixture(new() { TremorChance = 1 });
		f.Room.Setup(x => x.OutdoorsType(null)).Returns(RoomOutdoorsType.Indoors);
		f.Actor.SetupGet(x => x.RoomLayer).Returns(layer);
		f.Actor.SetupGet(x => x.PositionState).Returns(Mock.Of<IPositionState>(x => x.Upright == upright && x.MoveRestrictions == movement));
		var check = new Mock<ICheck>();
		check.Setup(x => x.Check(f.Actor.Object, Difficulty.Normal, It.IsAny<IPerceivable>(), It.IsAny<IUseTrait>(),
			It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>())).Returns(new CheckOutcome { Outcome = outcome });
		f.World.Setup(x => x.GetCheck(CheckType.AvoidFallDueToWind)).Returns(check.Object);
		var pulse = WeatherHazardService.RegionalPulse(f.Weather.Object, () => 0.2)!;
		pulse(f.Room.Object);
		pulse(f.Room.Object);
		f.Actor.Verify(x => x.DoCombatKnockdown(It.IsAny<int>()), Times.Exactly(falls));
	}

	[TestMethod]
	public void Tremor_NearbyGuideAddsTenFlatPointsToOneCheck()
	{
		var f = new Fixture(new() { TremorChance = 1 });
		var guide = new Mock<ICharacter>();
		guide.SetupGet(x => x.Location).Returns(f.Room.Object);
		guide.SetupGet(x => x.Id).Returns(207);
		f.Actor.SetupGet(x => x.Location).Returns(f.Room.Object);
		PartyTravelTests.Join(guide, f.Actor);
		var check = new Mock<ICheck>();
		check.Setup(x => x.Check(f.Actor.Object, Difficulty.Normal, It.IsAny<IPerceivable>(), It.IsAny<IUseTrait>(),
			0, It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>())).Returns(new CheckOutcome { Outcome = Outcome.Pass });
		f.World.Setup(x => x.GetCheck(CheckType.AvoidFallDueToWind)).Returns(check.Object);
		WeatherHazardService.RegionalPulse(f.Weather.Object, () => 0.2)!(f.Room.Object);
		var invocation = check.Invocations.Single(x => x.Method.Name == nameof(ICheck.Check));
		var parameters = ((string, object)[])invocation.Arguments.Last()!;
		Assert.AreEqual((CheckEvaluationContext.FlatBonusParameterName, (object)10.0), parameters.Single());
	}

	[TestMethod]
	public void Resonance_RequiresHearingAndExposure_OneEchoPerRegionalPulse()
	{
		var f = new Fixture(new() { ResonanceChance = 1, ResonanceEcho = "A distant voice." });
		void Pulse()
		{
			var pulse = WeatherHazardService.RegionalPulse(f.Weather.Object, () => 0.25)!;
			pulse(f.Room.Object);
			pulse(f.Room.Object);
		}
		Pulse();
		f.Actor.Setup(x => x.CanHear(It.IsAny<IPerceivable>())).Returns(true);
		f.Room.Setup(x => x.LocalAudioDifficulty(f.Actor.Object, AudioVolume.Loud, Proximity.Distant)).Returns(Difficulty.Hard);
		var listen = new Mock<ICheck>();
		listen.SetupSequence(x => x.Check(f.Actor.Object, Difficulty.Hard, It.IsAny<IPerceivable>(), It.IsAny<IUseTrait>(),
			It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>()))
			.Returns(new CheckOutcome { Outcome = Outcome.Fail }).Returns(new CheckOutcome { Outcome = Outcome.Pass });
		f.World.Setup(x => x.GetCheck(CheckType.GenericListenCheck)).Returns(listen.Object);
		Pulse();
		f.Output.Verify(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
		Pulse();
		f.Room.Setup(x => x.OutdoorsType(null)).Returns(RoomOutdoorsType.IndoorsWithWindows);
		Pulse();
		f.Output.Verify(x => x.Send("A distant voice.", It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
	}

	[TestMethod]
	public void Disorientation_SavedWhileScheduled_RetainsRemainingTimeAndPenalty()
	{
		var f = new Fixture(new());
		f.World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		WeatherDisorientation.InitialiseEffectType();
		var effect = new WeatherDisorientation(f.Actor.Object, 4.5);
		var xml = effect.SaveToXml(new Dictionary<IEffect, TimeSpan> { [effect] = TimeSpan.FromSeconds(7) });
		var restored = (WeatherDisorientation)Effect.LoadEffect(xml, f.Actor.Object);
		Assert.IsTrue(restored.SavingEffect);
		Assert.AreEqual(7000L, (long)xml.Element("Remaining")!);
		Assert.AreEqual(-4.5, restored.CheckBonus);
	}

	[TestMethod]
	[DataRow(Outcome.Pass, 0)]
	[DataRow(Outcome.Fail, 1)]
	public void Resonance_NonAudibleIndoorPulse_UsesTraitAndBoundedPenalty(Outcome outcome, int count)
	{
		var f = new Fixture(new() { ResonanceChance = 1, ResonanceAudible = false, ResonanceIndoors = true,
			ResonanceTraitId = 13, ResonanceSeconds = 12, ResonancePenalty = 7 });
		f.Room.Setup(x => x.OutdoorsType(null)).Returns(RoomOutdoorsType.Indoors);
		var trait = Mock.Of<ITraitDefinition>(x => x.Id == 13);
		f.World.SetupGet(x => x.Traits).Returns(new All<ITraitDefinition> { trait });
		var check = new Mock<ICheck>();
		check.Setup(x => x.Check(f.Actor.Object, Difficulty.Normal, trait, It.IsAny<IPerceivable>(),
			It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>())).Returns(new CheckOutcome { Outcome = outcome });
		f.World.Setup(x => x.GetCheck(CheckType.ResistMagicSpellCheck)).Returns(check.Object);
		WeatherHazardService.RegionalPulse(f.Weather.Object, () => 0.1)!(f.Room.Object);
		f.Actor.Setup(x => x.AffectedBy<WeatherDisorientation>()).Returns(true);
		WeatherHazardService.RegionalPulse(f.Weather.Object, () => 0.1)!(f.Room.Object);
		f.Actor.Verify(x => x.AddEffect(It.Is<IEffect>(e => ((WeatherDisorientation)e).CheckBonus == -7),
			TimeSpan.FromSeconds(12)), Times.Exactly(count));
	}

	[TestMethod]
	public void RoomSubscriptions_ReassignmentAndSharedControllers_TickEffectiveRoomExactlyOnce()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.OfType<Room>().First();
		var zone = Mock.Get(room.Zone);
		var first = new Mock<IWeatherController>();
		var second = new Mock<IWeatherController>();
		zone.SetupGet(x => x.WeatherController).Returns(first.Object);
		room.RefreshWeatherSubscriptions();
		room.RefreshWeatherSubscriptions();
		var ticks = 0;
		Action<IRoom> visit = _ => ticks++;
		first.Raise(x => x.WeatherRoomTick += null, first.Object, visit);
		Assert.AreEqual(1, ticks);
		var area = Mock.Of<IArea>(x => x.WeatherController == first.Object);
		room.AddArea(area);
		zone.SetupGet(x => x.WeatherController).Returns(second.Object);
		room.RefreshWeatherSubscriptions();
		second.Raise(x => x.WeatherRoomTick += null, second.Object, visit);
		Assert.AreEqual(1, ticks, "An inactive zone controller must not tick the area-controlled cell.");
		first.Raise(x => x.WeatherRoomTick += null, first.Object, visit);
		Assert.AreEqual(2, ticks);
		room.RemoveArea(area);
		first.Raise(x => x.WeatherRoomTick += null, first.Object, visit);
		second.Raise(x => x.WeatherRoomTick += null, second.Object, visit);
		Assert.AreEqual(3, ticks);
	}

	[TestMethod]
	public void RoomAtmosphere_MagicThenExposedWeatherThenOverlay_RestoresWithoutMutation()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.OfType<Room>().First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		var normal = Mock.Of<IGas>();
		var dust = Mock.Of<IGas>(x => x.Id == 1);
		var magic = Mock.Of<IGas>();
		world.World.SetupGet(x => x.Gases).Returns(new All<IGas> { dust });
		overlay.Atmosphere = normal;
		overlay.OutdoorsType = RoomOutdoorsType.Outdoors;
		var weather = Mock.Of<IWeatherEvent>(x => x.Hazards == new WeatherHazardSettings { AtmosphereGasId = 1 });
		Mock.Get(room.Zone).SetupGet(x => x.WeatherController).Returns(Mock.Of<IWeatherController>(x => x.CurrentWeatherEvent == weather));
		Assert.AreSame(dust, room.Atmosphere);
		var effect = new Mock<IAffectAtmosphere>();
		effect.SetupGet(x => x.Atmosphere).Returns(magic);
		effect.Setup(x => x.Applies()).Returns(true);
		effect.Setup(x => x.IsEffectType<IAffectAtmosphere>()).Returns(true);
		effect.Setup(x => x.GetSubtype<IAffectAtmosphere>()).Returns(effect.Object);
		room.AddEffect(effect.Object);
		Assert.AreSame(magic, room.Atmosphere);
		room.RemoveEffect(effect.Object);
		Assert.AreSame(dust, room.Atmosphere);
		overlay.OutdoorsType = RoomOutdoorsType.IndoorsWithWindows;
		Assert.AreSame(normal, room.Atmosphere);
		overlay.OutdoorsType = RoomOutdoorsType.IndoorsClimateExposed;
		Assert.AreSame(dust, room.Atmosphere);
		Mock.Get(room.Zone).SetupGet(x => x.WeatherController).Returns((IWeatherController)null!);
		Assert.AreSame(normal, room.Atmosphere);
		Assert.AreSame(normal, overlay.Atmosphere);
	}

	[TestMethod]
	[DataRow(RoomOutdoorsType.Indoors)]
	[DataRow(RoomOutdoorsType.IndoorsWithWindows)]
	[DataRow(RoomOutdoorsType.IndoorsClimateExposed)]
	public void Lightning_ProtectedRoom_DoesNotRollOrInjure(RoomOutdoorsType outdoors)
	{
		var fixture = new Fixture(new() { LightningChance = 1 });
		fixture.Room.Setup(x => x.OutdoorsType(null)).Returns(outdoors);
		WeatherHazardService.Tick(fixture.Weather.Object, fixture.Room.Object, () => throw new AssertFailedException("Protected cell rolled lightning."));
		fixture.Actor.Verify(x => x.SufferDamage(It.IsAny<IDamage>()), Times.Never);
	}

	[TestMethod]
	public void Lightning_InactiveControllerEvent_DoesNotRoll()
	{
		var fixture = new Fixture(new() { LightningChance = 1 });
		WeatherHazardService.Tick(Mock.Of<IWeatherEvent>(), fixture.Room.Object, () => throw new AssertFailedException("Inactive weather rolled lightning."));
	}

	[TestMethod]
	public void Lightning_DirectCharacter_UsesElectricalDamageAndAudioPropagation()
	{
		var fixture = new Fixture(new() { LightningChance = 1, GroundWeight = 0, ItemWeight = 0, CharacterWeight = 1, Damage = 150 });
		WeatherHazardService.Tick(fixture.Weather.Object, fixture.Room.Object, () => 0.1);
		fixture.Actor.Verify(x => x.SufferDamage(It.Is<IDamage>(d => d.DamageType == DamageType.Electrical && d.DamageAmount == 150)), Times.Once);
		fixture.Room.Verify(x => x.HandleAudioEcho(It.IsAny<string>(), AudioVolume.ExtremelyLoud, 10,
			AudioPropagationMode.Topological, It.IsAny<IPerceiver>(), RoomLayer.GroundLevel, false, "thunder"), Times.Once);
	}

	[TestMethod]
	public void Lightning_DirectItem_UsesOrdinaryItemWounds()
	{
		var fixture = new Fixture(new() { LightningChance = 1, GroundWeight = 0, ItemWeight = 1, CharacterWeight = 0, Damage = 80 });
		WeatherHazardService.Tick(fixture.Weather.Object, fixture.Room.Object, () => 0.1);
		fixture.Item.Verify(x => x.PassiveSufferDamage(It.Is<IDamage>(d => d.DamageType == DamageType.Electrical && d.DamageAmount == 80)), Times.Once);
		fixture.Actor.Verify(x => x.SufferDamage(It.IsAny<IDamage>()), Times.Never);
	}

	[TestMethod]
	[DataRow(0.0, 0)]
	[DataRow(0.2, 1)]
	public void Lightning_GroundSplash_ConfigurableAndExcludesSubmergedTargets(double factor, int count)
	{
		var fixture = new Fixture(new() { LightningChance = 1, GroundWeight = 1, ItemWeight = 0, CharacterWeight = 0, Damage = 100, GroundDamageFactor = factor });
		fixture.Item.SetupGet(x => x.RoomLayer).Returns(RoomLayer.Underwater);
		fixture.Room.Setup(x => x.IsUnderwaterLayer(RoomLayer.Underwater)).Returns(true);
		WeatherHazardService.Tick(fixture.Weather.Object, fixture.Room.Object, () => 0.1);
		fixture.Actor.Verify(x => x.SufferDamage(It.Is<IDamage>(d => d.DamageAmount == 20)), Times.Exactly(count));
		fixture.Item.Verify(x => x.PassiveSufferDamage(It.IsAny<IDamage>()), Times.Never);
	}

	[TestMethod]
	public void Lightning_AtmosphericOnly_EchoesWithoutDamage()
	{
		var fixture = new Fixture(new() { AtmosphericLightningChance = 1 });
		WeatherHazardService.Tick(fixture.Weather.Object, fixture.Room.Object, () => 0.1);
		fixture.Actor.Verify(x => x.SufferDamage(It.IsAny<IDamage>()), Times.Never);
		fixture.Item.Verify(x => x.PassiveSufferDamage(It.IsAny<IDamage>()), Times.Never);
		fixture.Output.Verify(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
	}

	private sealed class Fixture
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IRoom> Room { get; } = new();
		public Mock<IWeatherEvent> Weather { get; } = new();
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<IGameItem> Item { get; } = new();
		public Mock<IOutputHandler> Output { get; } = new();
		public Fixture(WeatherHazardSettings settings)
		{
			Weather.SetupGet(x => x.Hazards).Returns(settings);
			Room.SetupGet(x => x.Gameworld).Returns(World.Object);
			Actor.SetupGet(x => x.Gameworld).Returns(World.Object);
			Actor.SetupGet(x => x.Location).Returns(Room.Object);
			Item.SetupGet(x => x.Location).Returns(Room.Object);
			Item.SetupGet(x => x.Gameworld).Returns(World.Object);
			Room.Setup(x => x.CurrentWeather(null)).Returns(Weather.Object);
			Room.Setup(x => x.OutdoorsType(null)).Returns(RoomOutdoorsType.Outdoors);
			Room.SetupGet(x => x.Characters).Returns([Actor.Object]);
			Room.SetupGet(x => x.GameItems).Returns([Item.Object]);
			Actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
			var body = new Mock<IBody>();
			body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			Item.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			Actor.SetupGet(x => x.Body).Returns(body.Object);
			Actor.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Actor.Setup(x => x.CanSee(Room.Object, PerceiveIgnoreFlags.None)).Returns(true);
			Actor.Setup(x => x.SufferDamage(It.IsAny<IDamage>())).Returns(Array.Empty<IWound>());
			Item.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
			Item.Setup(x => x.PassiveSufferDamage(It.IsAny<IDamage>())).Returns(Array.Empty<IWound>());
		}
	}
}
