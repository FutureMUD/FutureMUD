#nullable enable

using MudSharp.Body.Position;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Form.Audio;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Planes;
using MudSharp.Movement;
using MudSharp.RPG.Checks;

namespace MudSharp.Climate;

internal static class WeatherHazardService
{
	internal static bool AtmosphereExposed(IRoom room) => room.OutdoorsType(null) is RoomOutdoorsType.Outdoors or RoomOutdoorsType.IndoorsClimateExposed;
	internal static IFluid? WeatherAtmosphere(IRoom room) => AtmosphereExposed(room) && room.CurrentWeather(null)?.Hazards is { AtmosphereGasId: > 0 } hazard
		? room.Gameworld.Gases.Get(hazard.AtmosphereGasId) : null;

	internal static bool Exposed(IRoom room, ICharacter character) => !room.IsUnderwaterLayer(character.RoomLayer) &&
		!(character.PositionModifier == PositionModifier.Under && character.PositionTarget is { } shelter &&
		  shelter.Size > character.CurrentContextualSize(SizeContext.RainfallExposure));
	internal static bool Exposed(IRoom room, IGameItem item) => !room.IsUnderwaterLayer(item.RoomLayer) &&
		item.ContainedIn is null && item.InInventoryOf is null &&
		!(item.PositionModifier == PositionModifier.Under && item.PositionTarget is { } shelter && shelter.Size > item.Size);

	internal static void Tick(IWeatherEvent weather, IRoom room, Func<double> random)
	{
		var config = weather.Hazards;
		if (room.CurrentWeather(null) != weather || config is null) return;
		if (AtmosphereExposed(room)) WeatherResidue.Deposit(room, config);
		if (room.OutdoorsType(null) != RoomOutdoorsType.Outdoors) return;
		if (config.ImpactChance > 0) FallingSolids(room, config, random);
		if (config.LightningChance <= 0 && config.AtmosphericLightningChance <= 0) return;
		var strike = config.LightningChance > 0 && random() < config.LightningChance;
		if (!strike && !(config.AtmosphericLightningChance > 0 && random() < config.AtmosphericLightningChance)) return;
		foreach (var character in room.Characters.Where(x => !room.IsUnderwaterLayer(x.RoomLayer)).ToArray())
			if (character.CanSee(room)) character.OutputHandler.Send(config.Flash.SubstituteANSIColour());
		room.HandleAudioEcho(config.Thunder.SubstituteANSIColour(), AudioVolume.ExtremelyLoud,
			config.ThunderDistance, AudioPropagationMode.Topological, new DummyPerceiver("the sky", location: room),
			RoomLayer.GroundLevel, false, "thunder");
		if (!strike) return;
		var characters = room.Characters.Where(x => Exposed(room, x)).ToArray();
		var items = room.GameItems.Where(x => Exposed(room, x)).ToArray();
		var choices = new List<(int Event, double Chance)> { (0, config.GroundWeight) };
		if (characters.Length > 0) choices.Add((1, config.CharacterWeight));
		if (items.Length > 0) choices.Add((2, config.ItemWeight));
		var total = choices.Sum(x => x.Chance);
		if (total <= 0) return;
		switch (WeatherSelection.Choose(choices, total, random))
		{
			case 1:
				Strike(characters[Math.Min(characters.Length - 1, (int)(random() * characters.Length))], config, 1);
				break;
			case 2:
				Strike(items[Math.Min(items.Length - 1, (int)(random() * items.Length))], config, 1);
				break;
			default:
				foreach (var character in characters.Where(x => x.RoomLayer == RoomLayer.GroundLevel)) Strike(character, config, config.GroundDamageFactor);
				foreach (var item in items.Where(x => x.RoomLayer == RoomLayer.GroundLevel)) Strike(item, config, config.GroundDamageFactor);
				break;
		}
	}

	private static void FallingSolids(IRoom room, WeatherHazardSettings config, Func<double> random)
	{
		Damage Impact(ICharacter? target = null) => new()
		{
			Bodypart = target?.Body.RandomBodypart,
			DamageType = config.ImpactType, DamageAmount = config.ImpactDamage,
			PainAmount = config.ImpactPain, StunAmount = config.ImpactStun, AngleOfIncidentRadians = Math.PI / 2
		};

		var items = room.GameItems.ToArray();
		foreach (var actor in room.Characters.ToArray())
		{
			if (actor.Location != room || !Exposed(room, actor) || random() >= config.ImpactChance ||
				actor.GetPlanarPresence().SuspendsPhysicalContact) continue;
			actor.OutputHandler.Send(config.ImpactEcho.SubstituteANSIColour());
			actor.SufferDamage(Impact(actor)).ProcessPassiveWounds();
		}

		foreach (var item in items)
		{
			if (item.Location != room || !Exposed(room, item) || random() >= config.ImpactChance ||
				item.GetPlanarPresence().SuspendsPhysicalContact) continue;
			item.PassiveSufferDamage(Impact()).ProcessPassiveWounds();
		}
	}

	// Roll once per controller minute, so adjoining rooms experience the same pulse.
	internal static Action<IRoom>? RegionalPulse(IWeatherEvent weather, Func<double> random)
	{
		var config = weather.Hazards;
		if (config is null) return null;
		var tremor = config.TremorChance > 0 && random() < config.TremorChance;
		var resonance = config.ResonanceChance > 0 && random() < config.ResonanceChance;
		if (!tremor && !resonance) return null;
		var visited = new HashSet<ICharacter>(ReferenceEqualityComparer.Instance);
		return room =>
		{
			if (room.CurrentWeather(null) != weather) return;
			var reaches = resonance && (config.ResonanceIndoors || AtmosphereExposed(room));
			if (!tremor && !reaches) return;
			foreach (var actor in room.Characters.ToArray())
			{
				if (actor.Location != room || !visited.Add(actor)) continue;
				if (tremor) Tremor(actor, config);
				if (reaches && actor.Location == room) Resonance(room, actor, config);
			}
		};
	}

	private static void Tremor(ICharacter actor, WeatherHazardSettings config)
	{
		if (actor.RoomLayer != RoomLayer.GroundLevel ||
			actor.PositionState.MoveRestrictions is MovementAbility.Flying or MovementAbility.Swimming or
				MovementAbility.ZeroGravity or MovementAbility.Climbing || actor.GetPlanarPresence().SuspendsPhysicalContact) return;
		actor.OutputHandler.Send(config.TremorEcho.SubstituteANSIColour());
		if (!actor.PositionState.Upright || config.TremorDifficulty == Difficulty.Automatic) return;
		var result = PartyTravel.CheckFooting(actor.Gameworld.GetCheck(CheckType.AvoidFallDueToWind), actor, config.TremorDifficulty);
		if (!result.IsFail()) return;
		actor.OutputHandler.Send("You lose your footing!".ColourError());
		actor.DoCombatKnockdown(result.FailureDegrees());
	}

	private static void Resonance(IRoom room, ICharacter actor, WeatherHazardSettings config)
	{
		if (config.ResonanceAudible && (room.IsUnderwaterLayer(actor.RoomLayer) ||
			!AudioPerception.CanHear(actor, new DummyPerceiver("the weather", location: room),
				config.ResonanceVolume, Proximity.Distant))) return;
		var world = room.Gameworld;
		if (config.ResonanceFilterId > 0 && world.FutureProgs.Get(config.ResonanceFilterId)?.ExecuteBool(actor) != true) return;
		var personal = config.ResonanceTextId > 0 ? world.FutureProgs.Get(config.ResonanceTextId)?.ExecuteString(actor) : null;
		actor.OutputHandler.Send((string.IsNullOrWhiteSpace(personal) ? config.ResonanceEcho : personal).SubstituteANSIColour());
		if (config.ResonancePenalty <= 0 || actor.AffectedBy<WeatherDisorientation>()) return;
		var trait = world.Traits.Get(config.ResonanceTraitId);
		if (trait is null || !world.GetCheck(CheckType.ResistMagicSpellCheck).Check(actor, config.ResonanceDifficulty, trait).IsFail()) return;
		actor.OutputHandler.Send("You struggle to concentrate.".ColourError());
		actor.AddEffect(new WeatherDisorientation(actor, config.ResonancePenalty), TimeSpan.FromSeconds(config.ResonanceSeconds));
	}

	internal static void Strike(IHaveWounds target, WeatherHazardSettings config, double factor)
	{
		if (factor <= 0) return;
		var damage = new Damage
		{
			DamageType = DamageType.Electrical, DamageAmount = config.Damage * factor,
			PainAmount = config.Pain * factor, StunAmount = config.Stun * factor,
			Bodypart = (target as ICharacter)?.Body.RandomBodypart,
			AngleOfIncidentRadians = Math.PI / 2
		};
		if (target is ICharacter character)
		{
			character.OutputHandler.Send(factor >= 1 ? "Lightning strikes you!".ColourError() : "A nearby lightning strike sends a shock through you!".ColourError());
			character.SufferDamage(damage).ProcessPassiveWounds();
		}
		else target.PassiveSufferDamage(damage).ProcessPassiveWounds();
	}
}
