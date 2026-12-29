using MudSharp.Body;
using MudSharp.Body.PartProtos;
using MudSharp.Combat.Moves;
using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.Combat.Strategies;

public class GrappleForKillStrategy : GrappleForIncapacitationStrategy
{
    public override CombatStrategyMode Mode => CombatStrategyMode.GrappleForKill;

    protected GrappleForKillStrategy()
    {
    }

    public new static GrappleForKillStrategy Instance { get; } = new();

    protected override ICombatMove AttemptGrappleInProgress(ICharacter ch, IGrappling grapple,
        IEnumerable<(ILimb Limb, bool Grappled)> limbStates)
    {
        // Hollows favour a usable strangle once a native grapple is established.
        // Other combatants retain the normal weighted strategy.
        if (ch is INPC npc && npc.AIs.Any(x => x is HollowAI) &&
            grapple.Target.Body.Limbs.Any(limb => grapple.Target.Body.BodypartsForLimb(limb)
                .Any(part => part.Organs.Any(organ => organ is TracheaProto))))
        {
            var strangles = ch.Race.UsableNaturalWeaponAttacks(ch, grapple.Target, false,
                    BuiltInCombatMoveType.StrangleAttack)
                .Where(x => x.Attack.Weighting > 0 &&
                            ch.CanSpendStamina(NaturalAttackMove.MoveStaminaCost(ch, x.Attack)))
                .ToList();
            if (strangles.Count > 0)
            {
                return new StrangleAttack(ch, strangles.GetWeightedRandom(x => x.Attack.Weighting), grapple.Target);
            }
        }
        if (RandomUtilities.DoubleRandom(0.0, 1.0) < Math.Pow(0.5, limbStates.Count(x => x.Grappled)))
        {
            return base.AttemptGrappleInProgress(ch, grapple, limbStates);
        }

        ICharacter tch = grapple.Target;
        List<(INaturalAttack Attack, ITargetLimbWeaponAttack TargetAttack)> possibleAttacks = ch.Race
                                .UsableNaturalWeaponAttacks(ch, tch, false, BuiltInCombatMoveType.WrenchAttack,
                                    BuiltInCombatMoveType.StrangleAttack)
                                .Select(x => (Attack: x, TargetAttack: x.Attack as ITargetLimbWeaponAttack))
                                .Where(x => limbStates.Any(y =>
                                    ((x.TargetAttack != null && y.Limb.LimbType == x.TargetAttack.TargetLimbType) ||
                                     (x.TargetAttack == null && y.Limb.LimbType == LimbType.Head)) && y.Grappled))
                                .ToList();
        List<(INaturalAttack Attack, ITargetLimbWeaponAttack TargetAttack)> attacks = possibleAttacks
                      .Where(x => ch.CanSpendStamina(NaturalAttackMove.MoveStaminaCost(ch, x.Attack.Attack))).ToList();
        if (!attacks.Any())
        {
            if (possibleAttacks.Any())
            {
                return new TooExhaustedMove { Assailant = ch };
            }

            return base.AttemptGrappleInProgress(ch, grapple, limbStates);
        }

        (INaturalAttack attack, ITargetLimbWeaponAttack targetAttack) = attacks.GetWeightedRandom(x => x.Attack.Attack.Weighting);
        if (attack.Attack.MoveType == BuiltInCombatMoveType.WrenchAttack)
        {
            ILimb targetLimb = limbStates.Where(x => x.Grappled && x.Limb.LimbType == targetAttack.TargetLimbType)
                                       .GetRandomElement().Limb;
            IBodypart bodypart = tch.Body.BodypartsForLimb(targetLimb).Where(x => x is JointProto)
                              .GetWeightedRandom(x => x.RelativeHitChance);
            if (bodypart == null)
            {
                return base.AttemptGrappleInProgress(ch, grapple, limbStates);
            }

            return new WrenchingAttack(ch, attack, tch, bodypart);
        }
        else
        {
            return new StrangleAttack(ch, attack, tch);
        }
    }
}