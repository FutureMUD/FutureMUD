#nullable enable

using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Effects.Interfaces;

namespace MudSharp.Effects.Concrete;

internal sealed class ChargeOpening(ICharacter owner, ICharacter target, ICombat combat, double bonus) :
	Effect(owner), IRemoveOnCombatEnd, ICombatEffectRemovedOnTargetChange
{
	private ICharacter Target { get; } = target;
	private ICombat Combat { get; } = combat;
	private double Bonus { get; } = bonus;
	protected override string SpecificEffectType => "ChargeOpening";

	public override string Describe(IPerceiver voyeur) => $"Opening from a charge against {Target.HowSeen(voyeur)}";

	internal static void Grant(ICharacter actor, ICharacter target)
	{
		if (actor.Combat is not { } combat || !actor.MeleeRange || !ReferenceEquals(actor.CombatTarget, target) ||
		    !ReferenceEquals(target.Combat, combat)) return;
		var bonus = actor.Gameworld.GetStaticDouble("OffensiveAdvantageFromCharge");
		if (!double.IsFinite(bonus) || bonus <= 0.0) return;

		actor.RemoveAllEffects<ChargeOpening>();
		actor.AddEffect(new ChargeOpening(actor, target, combat, bonus));
	}

	internal static double Consume(ICharacter actor, IPerceiver defender)
	{
		if (!actor.MeleeRange || !ReferenceEquals(actor.CombatTarget, defender) || defender is not ICharacter target)
			return 0.0;
		var opening = actor.EffectsOfType<ChargeOpening>().FirstOrDefault();
		if (opening is null || !ReferenceEquals(opening.Target, target) || !ReferenceEquals(opening.Combat, actor.Combat) ||
		    !ReferenceEquals(opening.Combat, target.Combat) || !RouteCombatMovementUtilities.ArePhysicallyImmediate(actor, target))
			return 0.0;

		actor.RemoveEffect(opening);
		return opening.Bonus;
	}

	internal static void ReportUse(ICharacter actor, double bonus)
	{
		if (bonus > 0.0) actor.Send("You use the opening from your charge.");
	}
}
