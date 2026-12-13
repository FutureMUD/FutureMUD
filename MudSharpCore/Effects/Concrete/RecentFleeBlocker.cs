#nullable enable

namespace MudSharp.Effects.Concrete;

internal sealed class RecentFleeBlocker(ICharacter actor, ICharacter? pursuer) : Effect(actor), IRemoveOnCombatEnd
{
	private ICharacter? Pursuer { get; } = pursuer;
	internal bool ExitWasBlocked => Pursuer is null;

	internal static bool Record(ICharacter actor, ICharacter? pursuer = null)
	{
		var previous = actor.EffectsOfType<RecentFleeBlocker>().FirstOrDefault();
		if (previous is not null && ReferenceEquals(previous.Pursuer, pursuer)) return false;
		if (previous is not null) actor.RemoveEffect(previous, true);
		actor.AddEffect(new RecentFleeBlocker(actor, pursuer));
		return true;
	}

	protected override string SpecificEffectType => "RecentFleeBlocker";
	public override string Describe(IPerceiver voyeur) => "Has received feedback about the obstacle to fleeing.";
}
