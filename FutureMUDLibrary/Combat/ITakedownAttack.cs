#nullable enable

namespace MudSharp.Combat;

/// <summary>Specifies whether a successful takedown can finish with the attacker still on their feet.</summary>
public interface ITakedownAttack : IWeaponAttack
{
	bool StandingFinish { get; }
}
