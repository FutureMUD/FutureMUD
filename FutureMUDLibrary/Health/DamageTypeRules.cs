#nullable enable

namespace MudSharp.Health;

/// <summary>Shared defaults for threshold severing and stock bodypart formulas.</summary>
public static class DamageTypeRules
{
	public static bool CanSever(DamageType type) =>
		type is DamageType.Bite or DamageType.Chopping or DamageType.Claw or DamageType.Slashing
			or DamageType.Shearing or DamageType.Shrapnel or DamageType.Shockwave;
}
