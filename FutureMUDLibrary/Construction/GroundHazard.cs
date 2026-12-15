#nullable enable

using MudSharp.Health;

namespace MudSharp.Construction;

/// <summary>Rates per second for a completely exposed reference area, before protection.</summary>
public sealed record GroundHazard(DamageType Type, double RestRate, double MovingRate)
{
	public bool IsValid() => Type is DamageType.Burning or DamageType.Freezing or DamageType.Slashing or
			DamageType.Piercing or DamageType.Chemical &&
		RestRate is >= 0 and <= 1000000 && MovingRate is >= 0 and <= 1000000 &&
		(RestRate > 0 || MovingRate > 0);
}
