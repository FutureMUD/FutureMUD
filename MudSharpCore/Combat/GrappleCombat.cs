#nullable enable

using MudSharp.Effects.Interfaces;

namespace MudSharp.Combat;

internal static class GrappleCombat
{
	internal const string HoldEndedMessage = "The hold is already gone. You do not need to break free.";
	internal const string FightEndedMessage = "The fight ended before you could try to break free.";

	internal static IGrappling? GetHold(ICharacter holder, ICharacter target) => holder.EffectsOfType<IGrappling>()
		.FirstOrDefault(x => ReferenceEquals(x.Target, target) && HoldIsCurrent(x.TargetEffect, target));

	internal static bool HoldIsCurrent(IBeingGrappled? hold, ICharacter victim)
	{
		if (hold?.Grappling?.CharacterOwner is not { } holder) return false;
		var grapple = hold.Grappling;
		return ReferenceEquals(grapple.Target, victim) && ReferenceEquals(grapple.TargetEffect, hold) &&
		       !victim.State.HasFlag(CharacterState.Dead) && !holder.State.HasFlag(CharacterState.Dead) &&
		       victim.ColocatedWith(holder) && victim.RoomLayer == holder.RoomLayer &&
		       victim.CombinedEffectsOfType<IBeingGrappled>().Any(x => ReferenceEquals(x, hold)) &&
		       holder.EffectsOfType<IGrappling>().Any(x => ReferenceEquals(x, grapple));
	}
}
