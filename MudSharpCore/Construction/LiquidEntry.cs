#nullable enable

using MudSharp.Body.Position.PositionStates;
using MudSharp.Construction.Boundary;
using MudSharp.Form.Material;
using MudSharp.Vehicles;

namespace MudSharp.Construction;

internal static class LiquidEntry
{
	internal static string Description(IRoom? room)
	{
		var name = room?.Terrain(null)?.WaterFluid?.Name;
		// Position emotes parse their own markup. Keep authored names literal.
		return !string.IsNullOrWhiteSpace(name) && name.All(c => char.IsLetterOrDigit(c) || " -'".Contains(c))
			? $"the {name}" : "the water";
	}

	private static ILiquid? At(IRoom room, RoomLayer layer)
	{
		var terrain = room.Terrain(null);
		if (terrain?.WaterFluid is not ILiquid liquid) return null;
		return room.IsSwimmingLayer(layer) ||
		       layer == RoomLayer.GroundLevel && terrain.Immersion?.Medium == TerrainMedium.Liquid
			? liquid : null;
	}

	private static bool HasLegacyDamage(ILiquidSurfaceReaction rule) =>
		rule.DamagePerTick > 0 || rule.PainPerTick > 0 || rule.StunPerTick > 0;

	private static bool DamagingContact(ILiquidSurfaceReaction rule, EnvironmentalExposureMode mode)
	{
		if (rule is not IEnvironmentalReaction { Version: >= 2 } reaction) return HasLegacyDamage(rule);
		if (mode == EnvironmentalExposureMode.Legacy)
		{
			return rule is LiquidSurfaceReaction { Legacy: { } original } && HasLegacyDamage(original);
		}

		return !reaction.NoReaction && reaction.Routes.HasFlag(ExposureRoute.LiquidContact) &&
		       (reaction.DamageRate > 0 || reaction.PainRate > 0 || reaction.StunRate > 0);
	}

	// Check potential contact without evaluating reaction progs or changing the world.
	internal static string? Warning(ICharacter actor, IRoom? origin, IRoom destination,
		RoomLayer layer, RoomMovementTransition transition)
	{
		if (transition is RoomMovementTransition.FlyOnly or RoomMovementTransition.NoViableTransition ||
		    At(destination, layer) is not { } liquid) return null;

		if (origin is not null && actor.PositionState != PositionFlying.Instance &&
		    At(origin, actor.RoomLayer)?.Id == liquid.Id && !actor.IsProtectedFromSurfaceWater(out _))
		{
			return null;
		}

		var warning = liquid.EntryWarning;
		if (string.IsNullOrWhiteSpace(warning))
		{
			if (!liquid.SurfaceReactions.Any()) return null;
			var options = EnvironmentalExposureOptions.Read(actor.Gameworld);
			if (!options.Liquids || options.Mode == EnvironmentalExposureMode.Disabled ||
			    !liquid.SurfaceReactions.Any(rule => DamagingContact(rule, options.Mode)))
			{
				return null;
			}

			warning = "Contact may harm you or your equipment.";
		}

		return $"You would enter {liquid.Name.ColourName()}. {warning.ColourError()}";
	}
}
