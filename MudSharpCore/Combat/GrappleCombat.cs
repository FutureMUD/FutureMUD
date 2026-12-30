#nullable enable

using MudSharp.Character.Heritage;
using MudSharp.Effects.Interfaces;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat;

internal static class GrappleCombat
{
	internal const string HoldEndedMessage = "The hold is already gone. You do not need to break free.";
	internal const string FightEndedMessage = "The fight ended before you could try to break free.";

	internal static double SizeBonus(ICharacter attacker, ICharacter defender, string setting) =>
		(attacker.CurrentContextualSize(SizeContext.GrappleAttack) -
		 defender.CurrentContextualSize(SizeContext.GrappleDefense)) * attacker.Gameworld.GetStaticDouble(setting);

	internal static Difficulty Adjust(IFuturemud world, Difficulty difficulty, double bonus) =>
		bonus == 0 ? difficulty : difficulty.StageDown((int)(bonus / world.GetStaticInt("CheckBonusPerDifficultyLevel")));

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
