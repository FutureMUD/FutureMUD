using JetBrains.Annotations;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Combat;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public abstract partial class WeaponAttackMove : CombatMoveBase, IWeaponAttackMove
{
    protected WeaponAttackMove(IWeaponAttack attack)
    {
        Attack = attack;
    }

    public IMeleeWeapon Weapon { get; init; }

    public virtual double BloodSprayMultiplier => 0.0;

	/// <summary>Modify only damage delivered to the selected body, leaving shared equipment/self damage intact.</summary>
	protected virtual IDamage PrepareTargetDamage(IDamage damage) => damage;
	protected virtual double TargetPenetrationBonus => 0.0;
	protected Outcome RollTargetPenetration(IPerceivable target, IUseTrait tool = null,
		CheckType check = CheckType.MeleeWeaponPenetrateCheck) =>
		Gameworld.GetCheck(check).Check(Assailant, GetPenetrationDifficulty(Attack.Profile.DamageType),
			target, tool, externalBonus: ReferenceEquals(target, PrimaryCharacterTarget) ? TargetPenetrationBonus : 0.0);

    protected static double EvaluateAttackFormula(ITraitExpression formula, IHaveTraits owner,
        TraitBonusContext context, object degree, object quality)
    {
        return MudSharp.NPC.AI.CommandExecutionScope.EvaluateCallback(
            () => formula.EvaluateWith(owner, null, context, ("degree", degree), ("quality", quality)), 0.0);
    }

    protected IReadOnlyList<IMagicWeaponEnhancementEffect> ApplicableWeaponEnhancements(
        IGameItem weapon, IPerceivable target)
    {
        var result = new List<IMagicWeaponEnhancementEffect>();
        foreach (var effect in weapon.EffectsOfType<IMagicWeaponEnhancementEffect>().ToArray())
        {
            if (!CanContinueCommand()) break;
            var applies = effect.AppliesToWeaponAttack(Assailant, target, weapon);
            if (!CanContinueCommand()) break;
            if (applies && weapon.EffectsOfType<IMagicWeaponEnhancementEffect>().Contains(effect)) result.Add(effect);
        }
        return result;
    }

    protected void CheckLodged(IEnumerable<IWound> wounds)
    {
        foreach ((IGameItem Item, IBodypart Bodypart, IHaveWounds Owner) item in wounds.Where(x => x.Lodged != null)
                                   .Select(x => (Item: x.Lodged, Bodypart: x.Bodypart, Owner: x.Parent)).ToList())
        {
            Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(
                $"@ has become lodged in {(item.Bodypart != null ? $"$0's {item.Bodypart.FullDescription()}" : "$0")}!",
                item.Item, item.Owner)));
            item.Item.InInventoryOf?.Take(item.Item);
        }
    }

    protected double CalculateRelativeHardnessForWeapon(IMeleeWeapon weapon, DamageType damageType, Outcome outcome,
        IPerceivable target, [CanBeNull] IBodypart targetBodypart)
    {
        double damageTypeMultiplier = 0.0;
        switch (damageType)
        {
            case DamageType.Slashing:
            case DamageType.Chopping:
            case DamageType.Shearing:
                damageTypeMultiplier = 5.0;
                break;
            case DamageType.Crushing:
                break;
            case DamageType.Piercing:
                damageTypeMultiplier = 1.0;
                break;
            case DamageType.Ballistic:
            case DamageType.BallisticArmourPiercing:
            case DamageType.ArmourPiercing:
            case DamageType.Wrenching:
            case DamageType.Bite:
            case DamageType.Claw:
                damageTypeMultiplier = 10.0;
                break;
            case DamageType.Burning:
            case DamageType.Freezing:
            case DamageType.Chemical:
            case DamageType.Shockwave:
            case DamageType.Electrical:
            case DamageType.Hypoxia:
            case DamageType.Cellular:
            case DamageType.Sonic:
            case DamageType.Shrapnel:
            case DamageType.Necrotic:
            case DamageType.Falling:
            case DamageType.Eldritch:
            case DamageType.Arcane:
                // All of these damage types shouldn't use any physical relative hardness, they are different kinds of energy/interaction
                return 1.0;
        }

        double successMultiplier = 1.0;
        switch (outcome)
        {
            case Outcome.MajorFail:
                successMultiplier = 1.0;
                break;
            case Outcome.Fail:
                successMultiplier = 2.0;
                break;
            case Outcome.MinorFail:
                successMultiplier = 3.0;
                break;
            case Outcome.MinorPass:
                successMultiplier = 5.0;
                break;
            case Outcome.Pass:
                successMultiplier = 10.0;
                break;
            case Outcome.MajorPass:
                successMultiplier = 15.0;
                break;
        }

        double attackerAverageHardness = weapon.Parent.Material.Density;

        double defenderAverageHardness = target is ICharacter tch && targetBodypart != null
            ? tch.Body.WornItemsProfilesFor(targetBodypart)
                 .Where(x => !x.Item2.NoArmour && x.Item1.IsItemType<IArmour>())
                 .SelectNotNull(x => x.Item1.Material as ISolid)
                 .Plus(tch.Body.GetMaterial(targetBodypart) as ISolid)
                 .Max(x => x?.Density ?? 0)
            : (target as IGameItem)?.Material.Density ?? 0;

        return attackerAverageHardness * (successMultiplier + damageTypeMultiplier) /
               (attackerAverageHardness * (successMultiplier + damageTypeMultiplier) + defenderAverageHardness);
    }

    //Return a factor that compares the hardness of the attacking material and the target material
    protected double CalculateRelativeHardness(ICharacter assailant, IPerceivable target,
        IBodypart attackingBodypart, IBodypart targetBodypart, ISolid targetMaterial,
        Outcome attackOutcome, DamageType damageType)
    {
        double attackerAverageHardness = Assailant.Body.WornItemsProfilesFor(attackingBodypart)
                                               .Where(x => !x.Item2.NoArmour && x.Item1.IsItemType<IArmour>())
                                               .SelectNotNull(x => x.Item1.Material as ISolid)
                                               .Plus(Assailant.Body.GetMaterial(attackingBodypart) as ISolid)
                                               .Max(x => x?.Density ?? 1.0);

        double successMultiplier = 1.0;
        switch (attackOutcome)
        {
            case Outcome.MajorFail:
                successMultiplier = 0.5;
                break;
            case Outcome.Fail:
                successMultiplier = 1.0;
                break;
            case Outcome.MinorFail:
                successMultiplier = 1.5;
                break;
            case Outcome.MinorPass:
                successMultiplier = 2.75;
                break;
            case Outcome.Pass:
                successMultiplier = 4.0;
                break;
            case Outcome.MajorPass:
                successMultiplier = 10.0;
                break;
        }

        double defenderAverageHardness = target is ICharacter targetCharacter && targetBodypart != null
            ? targetCharacter.Body.WornItemsProfilesFor(targetBodypart)
                    .Where(x => !x.Item2.NoArmour && x.Item1.IsItemType<IArmour>())
                    .SelectNotNull(x => x.Item1.Material as ISolid)
                    .Plus(targetCharacter.Body.GetMaterial(targetBodypart) as ISolid)
                    .Max(x => x?.Density ?? 0)
            : targetMaterial?.Density ?? 0;

        double relativeHardness = 1.0;
        switch (damageType)
        {
            case DamageType.Crushing:
                relativeHardness = attackerAverageHardness * successMultiplier /
                                   (attackerAverageHardness * successMultiplier + defenderAverageHardness);
                break;
            case DamageType.Claw:
                relativeHardness = attackerAverageHardness * successMultiplier * 20 /
                                   (attackerAverageHardness * successMultiplier * 20 + defenderAverageHardness);
                break;
        }

        return relativeHardness;
    }

    protected (IDamage TargetDamage, IDamage SelfDamage) GetDamagePlusSelfDamageForWeapon(IMeleeWeapon weapon,
        Outcome outcome,
        OpposedOutcomeDegree degree, IPerceivable target, [CanBeNull] IBodypart targetBodypart, double attackAngle)
    {
        double relativeHardness =
            CalculateRelativeHardnessForWeapon(weapon, Attack.Profile.DamageType, outcome, target, targetBodypart);

        var magicEnhancements = ApplicableWeaponEnhancements(weapon.Parent, target);
        if (!CanContinueCommand()) return (null, null);
        var effectiveQuality = (int)weapon.Parent.Quality + (int)Math.Round(magicEnhancements.Sum(x => x.QualityBonus));

        double frenzyDamageBonus = CombatFrenzyMeleeDamageBonus(Attack.MoveType, Attack.Profile.DamageType);
        double damageResult =
            EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant, TraitBonusContext.ArmedDamageCalculation,
                (int)degree, effectiveQuality) +
            magicEnhancements.Sum(x => x.DamageBonus);
        double stunResult =
            EvaluateAttackFormula(Attack.Profile.StunExpression, Assailant, TraitBonusContext.ArmedDamageCalculation,
                (int)degree, effectiveQuality) +
            magicEnhancements.Sum(x => x.StunBonus);
        double painResult =
            EvaluateAttackFormula(Attack.Profile.PainExpression, Assailant, TraitBonusContext.ArmedDamageCalculation,
                (int)degree, effectiveQuality) +
            magicEnhancements.Sum(x => x.PainBonus);

        if (!Gameworld.GetStaticBool("WeaponsTakeDamageFromAttacks"))
        {
            return (new Damage
            {
                ActorOrigin = Assailant,
                LodgableItem = null,
                ToolOrigin = weapon.Parent,
                AngleOfIncidentRadians = attackAngle,
                Bodypart = targetBodypart,
                DamageAmount = damageResult * 2.0 * attackAngle / Math.PI + frenzyDamageBonus,
                DamageType = Attack.Profile.DamageType,
                PainAmount = painResult * 2.0 * attackAngle / Math.PI,
                PenetrationOutcome =
                        RollTargetPenetration(target),
                ShockAmount = 0,
                StunAmount = stunResult * 2.0 * attackAngle / Math.PI
            },
                null);
        }

        Damage finalDamage = new()
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = weapon.Parent,
            AngleOfIncidentRadians = attackAngle,
            Bodypart = targetBodypart,
            DamageAmount = damageResult * relativeHardness * 2.0 * attackAngle / Math.PI + frenzyDamageBonus,
            DamageType = Attack.Profile.DamageType,
            PainAmount = painResult * relativeHardness * 2.0 * attackAngle / Math.PI,
            PenetrationOutcome =
                RollTargetPenetration(target),
            ShockAmount = 0,
            StunAmount = stunResult * relativeHardness * 2.0 * attackAngle / Math.PI
        };

        Damage selfDamage = new()
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = null,
            AngleOfIncidentRadians = attackAngle,
            DamageAmount = damageResult * (1.0 - relativeHardness) * 2 * attackAngle / Math.PI,
            DamageType = DamageType.Crushing,
            PainAmount = painResult * (1.0 - relativeHardness) * 2 * attackAngle / Math.PI,
            PenetrationOutcome = new CheckOutcome { Outcome = Outcome.MajorFail },
            ShockAmount = 0,
            StunAmount = stunResult * (1.0 - relativeHardness) * 2 * attackAngle / Math.PI
        };

        return (finalDamage, selfDamage);
    }

    protected Tuple<IDamage, IDamage> GetDamagePlusSelfDamage(IPerceivable target,
        IBodypart attackingBodypart, IBodypart targetBodypart, ISolid targetMaterial,
        Outcome attackOutcome, DamageType damageType, double attackAngle, INaturalAttack attack,
        OpposedOutcomeDegree degree)
    {
        double relativeHardness = CalculateRelativeHardness(Assailant, target, attackingBodypart, targetBodypart,
            targetMaterial, attackOutcome, damageType);

        int quality = (int)Assailant.NaturalWeaponQuality(attack);

        double frenzyDamageBonus = CombatFrenzyMeleeDamageBonus(Attack.MoveType, attack.Attack.Profile.DamageType);
        double damageResult =
            EvaluateAttackFormula(attack.Attack.Profile.DamageExpression, Assailant,
                TraitBonusContext.UnarmedDamageCalculation, (int)degree, quality);
		double stunResult =
			EvaluateAttackFormula(attack.Attack.Profile.StunExpression, Assailant,
				TraitBonusContext.UnarmedDamageCalculation, (int)degree, quality);
		double painResult =
			EvaluateAttackFormula(attack.Attack.Profile.PainExpression, Assailant,
				TraitBonusContext.UnarmedDamageCalculation, (int)degree, quality);

        Damage finalDamage = new()
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = null,
            AngleOfIncidentRadians = attackAngle,
            Bodypart = targetBodypart,
            DamageAmount = damageResult * relativeHardness * 2 * attackAngle / Math.PI + frenzyDamageBonus,
            DamageType = attack.Attack.Profile.DamageType,
            PainAmount = painResult * relativeHardness * 2 * attackAngle / Math.PI,
            PenetrationOutcome =
                RollTargetPenetration(target, check: Attack.MoveType is BuiltInCombatMoveType.RangedNaturalAttack or
					BuiltInCombatMoveType.BreathWeaponAttack or BuiltInCombatMoveType.SpitNaturalAttack or
					BuiltInCombatMoveType.ExplosiveNaturalAttack or BuiltInCombatMoveType.BuffetingNaturalAttack
						? CheckType.RangedWeaponPenetrateCheck : CheckType.MeleeWeaponPenetrateCheck),
            ShockAmount = 0,
            StunAmount = stunResult * relativeHardness * 2 * attackAngle / Math.PI
        };

        Damage selfDamage = new()
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = null,
            AngleOfIncidentRadians = attackAngle,
            Bodypart = attackingBodypart,
            DamageAmount = damageResult * (1.0 - relativeHardness) * 2 * attackAngle / Math.PI,
            DamageType = DamageType.Crushing,
            PainAmount = painResult * (1.0 - relativeHardness) * 2 * attackAngle / Math.PI,
            PenetrationOutcome = new CheckOutcome { Outcome = Outcome.MajorFail },
            ShockAmount = 0,
            StunAmount =
                stunResult * (1.0 - relativeHardness) * 2 * attackAngle / Math.PI
        };

        return new Tuple<IDamage, IDamage>(finalDamage, selfDamage);
    }

	internal double CombatFrenzyMeleeDamageBonus(BuiltInCombatMoveType moveType, DamageType damageType)
	{
		if (moveType is BuiltInCombatMoveType.RangedWeaponAttack or BuiltInCombatMoveType.AdvanceAndFire or
			BuiltInCombatMoveType.StandAndFire or BuiltInCombatMoveType.SkirmishAndFire or
			BuiltInCombatMoveType.RangedNaturalAttack or BuiltInCombatMoveType.BreathWeaponAttack or
			BuiltInCombatMoveType.SpitNaturalAttack or BuiltInCombatMoveType.ExplosiveNaturalAttack or
			BuiltInCombatMoveType.BuffetingNaturalAttack or BuiltInCombatMoveType.MagicPowerAttack or
			BuiltInCombatMoveType.BeamAttack or BuiltInCombatMoveType.ScreechAttack)
		{
			return 0.0;
		}

		if (damageType is not (DamageType.Slashing or DamageType.Chopping or DamageType.Crushing or
			DamageType.Piercing or DamageType.Ballistic or DamageType.Bite or DamageType.Claw or
			DamageType.Shearing or DamageType.Wrenching or DamageType.Shrapnel or DamageType.ArmourPiercing or
			DamageType.BallisticArmourPiercing))
		{
			return 0.0;
		}

		return Assailant.EffectsOfType<IFixedMeleeDamageBonusEffect>()
			.Where(effect => effect.Applies(Assailant))
			.Sum(x => x.MeleeDamageBonus);
	}

    protected void SelectWardFreeAttack(ICharacter counterAttacker, ICharacter target, WardResult wardResult,
        ref IWeaponAttack weaponAttack, ref INaturalAttack naturalAttack)
    {
        var wardWeapon = wardResult.WardWeapon;
        if (!WardCounterIsCurrent(counterAttacker, wardWeapon?.Parent)) return;
        List<IWeaponAttack> weaponAttacks = wardWeapon?.WeaponType.UsableAttacks(
            counterAttacker, wardWeapon.Parent,
            target, wardWeapon.HandednessForWeapon(counterAttacker), false,
            BuiltInCombatMoveType.WardFreeAttack).ToList();
        if (!WardCounterIsCurrent(counterAttacker, wardWeapon?.Parent)) return;
        List<INaturalAttack> naturalAttacks = counterAttacker.Race.UsableNaturalWeaponAttacks(counterAttacker, target, false,
            BuiltInCombatMoveType.WardFreeUnarmedAttack).ToList();
        if (!WardCounterIsCurrent(counterAttacker, wardWeapon?.Parent)) return;

        //Check attack preference flags
        List<IWeaponAttack> preferredWeapon = weaponAttacks
                              ?.Where(x => x.Intentions.HasFlag(counterAttacker.CombatSettings.PreferredIntentions))
                              .ToList();
        if (preferredWeapon?.Any() == true && Dice.Roll(1, 2) == 1)
        {
            weaponAttacks = preferredWeapon;
        }

        List<INaturalAttack> preferredNatural = naturalAttacks
                               .Where(x => x.Attack.Intentions.HasFlag(counterAttacker.CombatSettings
                                   .PreferredIntentions)).ToList();
        if (preferredNatural.Any() && Dice.Roll(1, 2) == 1)
        {
            naturalAttacks = preferredNatural;
        }

        //Get our random attacks
        IWeaponAttack wAttack = weaponAttacks?.GetWeightedRandom(x => x.Weighting);
        INaturalAttack nAttack = naturalAttacks.GetWeightedRandom(x => x.Attack.Weighting);

        //If we have both options now, respect percentage settings
        if (wAttack != null && nAttack != null)
        {
            //Try weapon
            double roll = Constants.Random.NextDouble();
            if (counterAttacker.CombatSettings.WeaponUsePercentage > 0 &&
                roll <= counterAttacker.CombatSettings.WeaponUsePercentage)
            {
                weaponAttack = wAttack;
                return;
            }

            //Try natural attack
            roll -= counterAttacker.CombatSettings.WeaponUsePercentage;
            if (counterAttacker.CombatSettings.NaturalWeaponPercentage > 0 &&
                roll <= counterAttacker.CombatSettings.NaturalWeaponPercentage)
            {
                naturalAttack = nAttack;
            }
        }
        else
        {
            weaponAttack = wAttack;
            naturalAttack = nAttack;
        }
    }

    //Execute a weapon based ward counter attack
    //Sticking to the conventions in ProcessWardFreeAttack(), aggressor is the one that attacked the
    //warder and defender is the warder taking their free counter attack. I.e., defender is attacking
    //aggressor in the following code.
    protected IEnumerable<IWound> AttemptWardFreeWeaponAttack(ICharacter aggressor, ICharacter defender,
        WardResult wardResult, IWeaponAttack weaponAttack)
    {
        bool Current() => WardCounterIsCurrent(defender, wardResult.WardWeapon.Parent);
        if (!Current()) return Enumerable.Empty<IWound>();
        IBodypart targetBodypart = aggressor.Body.RandomBodyPartGeometry(weaponAttack.Orientation,
            weaponAttack.Alignment, Facing.Front);
        UnseenCombatOpening.Consume(defender, aggressor);
        CheckOutcome attackRoll = CombatCheck.For(Gameworld, CheckType.MeleeWeaponCheck)
                                  .Check(defender, weaponAttack.Profile.BaseAttackerDifficulty,
                                      wardResult.WardWeapon.WeaponType.AttackTrait, aggressor);
        if (!Current()) return Enumerable.Empty<IWound>();
        CheckOutcome defenseRoll = CombatCheck.For(Gameworld, CheckType.DodgeCheck)
                                   .Check(aggressor, weaponAttack.Profile.BaseDodgeDifficulty, defender);
        if (!Current()) return Enumerable.Empty<IWound>();
        OpposedOutcome result = new(attackRoll, defenseRoll);
        string attackEmote = Gameworld.CombatMessageManager
                                   .GetMessageFor(defender, aggressor,
                                       wardResult.WardWeapon.Parent, weaponAttack,
                                       BuiltInCombatMoveType.WardFreeAttack,
                                       attackRoll, null);
        if (!Current()) return Enumerable.Empty<IWound>();

        if (result.Outcome == OpposedOutcomeDirection.Opponent)
        {
            string dodgeEmote =
                Gameworld.CombatMessageManager.GetMessageFor(
                    aggressor, defender, null, weaponAttack, BuiltInCombatMoveType.Dodge, defenseRoll,
                    null);
            if (!Current()) return Enumerable.Empty<IWound>();
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(dodgeEmote, "", targetBodypart.FullDescription())}"
                            .Fullstop(), defender,
                        defender, aggressor, wardResult.WardWeapon.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            if (!Current()) return Enumerable.Empty<IWound>();
            (wardResult.WardWeapon as IConditionDegradingComponent)?.UseCondition(
                new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll, (int)result.Degree));
            return Enumerable.Empty<IWound>();
        }
        else
        {
            string dodgeEmote =
                Gameworld.CombatMessageManager.GetFailMessageFor(
                    aggressor, defender, null, weaponAttack, BuiltInCombatMoveType.Dodge, defenseRoll,
                    null);
            if (!Current()) return Enumerable.Empty<IWound>();
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(dodgeEmote, "", targetBodypart.FullDescription())}".Fullstop(),
                        defender,
                        defender, aggressor, wardResult.WardWeapon.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
        }
#if DEBUG
        Console.WriteLine(
            $"WeaponAttackMove ProcessWardFreeAttack Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        int finalDegree = result.Outcome == OpposedOutcomeDirection.Opponent ? 0 : (int)result.Degree;
        double angleMultiplier = 1.0;
        switch (result.Degree)
        {
            case OpposedOutcomeDegree.None:
                angleMultiplier = 0.5;
                break;
            case OpposedOutcomeDegree.Marginal:
                angleMultiplier = 0.6;
                break;
            case OpposedOutcomeDegree.Minor:
                angleMultiplier = 0.7;
                break;
            case OpposedOutcomeDegree.Moderate:
                angleMultiplier = 0.8;
                break;
            case OpposedOutcomeDegree.Major:
                angleMultiplier = 0.9;
                break;
            case OpposedOutcomeDegree.Total:
                angleMultiplier = 1.0;
                break;
        }

        double finalAngle = weaponAttack.Profile.BaseAngleOfIncidence * angleMultiplier;
        int quality = (int)wardResult.WardWeapon.Parent.Quality;

        Damage finalDamage = new()
        {
            ActorOrigin = defender,
            LodgableItem = null,
            ToolOrigin = wardResult.WardWeapon.Parent,
            AngleOfIncidentRadians = finalAngle,
            Bodypart = targetBodypart,
            DamageAmount =
                EvaluateAttackFormula(weaponAttack.Profile.DamageExpression, defender,
                    TraitBonusContext.ArmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI,
            DamageType = weaponAttack.Profile.DamageType,
            PainAmount =
                EvaluateAttackFormula(weaponAttack.Profile.PainExpression, defender,
                    TraitBonusContext.ArmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI,
            PenetrationOutcome =
                Gameworld.GetCheck(CheckType.MeleeWeaponPenetrateCheck)
                         .Check(defender, GetPenetrationDifficulty(weaponAttack.Profile.DamageType),
                             wardResult.WardWeapon.WeaponType.AttackTrait, aggressor),
            ShockAmount = 0,
            StunAmount =
                EvaluateAttackFormula(weaponAttack.Profile.StunExpression, defender,
                    TraitBonusContext.ArmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI
        };

        if (!Current()) return Enumerable.Empty<IWound>();
        (wardResult.WardWeapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll, (int)result.Degree));
        if (!CanContinueWardExchange()) return Enumerable.Empty<IWound>();
        List<IWound> wounds = aggressor.CommandSufferDamage(finalDamage).ToList();
        defender.Body?.SetExertionToMinimumLevel(weaponAttack.ExertionLevel);
        return wounds;
    }

    //Execute a natural weapon based ward counter attack
    //Sticking to the conventions in ProcessWardFreeAttack(), aggressor is the one that attacked the
    //warder and defender is the warder taking their free counter attack. I.e., defender is attacking
    //aggressor in the following code.
    protected IEnumerable<IWound> AttemptWardFreeNaturalAttack(ICharacter aggressor, ICharacter defender,
        WardResult wardResult, INaturalAttack naturalAttack)
    {
        bool Current() => WardCounterIsCurrent(defender, wardResult.WardWeapon?.Parent, naturalAttack.Bodypart);
        if (!Current()) return Enumerable.Empty<IWound>();
        IBodypart targetBodypart = aggressor.Body.RandomBodyPartGeometry(naturalAttack.Attack.Orientation,
            naturalAttack.Attack.Alignment, Facing.Front);
        UnseenCombatOpening.Consume(defender, aggressor);
        CheckOutcome attackRoll = CombatCheck.For(Gameworld, CheckType.NaturalWeaponAttack)
                                  .Check(defender, naturalAttack.Attack.Profile.BaseAttackerDifficulty, aggressor);
        if (!Current()) return Enumerable.Empty<IWound>();
        CheckOutcome defenseRoll = CombatCheck.For(Gameworld, CheckType.DodgeCheck)
                                   .Check(aggressor, naturalAttack.Attack.Profile.BaseDodgeDifficulty, defender);
        if (!Current()) return Enumerable.Empty<IWound>();
        OpposedOutcome result = new(attackRoll, defenseRoll);

        string attackEmote = string.Format(Gameworld.CombatMessageManager
                                                 .GetMessageFor(defender, aggressor,
                                                     null, naturalAttack.Attack,
                                                     BuiltInCombatMoveType.WardFreeUnarmedAttack,
                                                     attackRoll, naturalAttack.Bodypart),
            naturalAttack.Bodypart.FullDescription(),
            targetBodypart.FullDescription()).Replace("@hand",
            naturalAttack.Bodypart.Alignment.LeftRightOnly().Describe().ToLowerInvariant());
        if (!Current()) return Enumerable.Empty<IWound>();

        if (result.Outcome == OpposedOutcomeDirection.Opponent)
        {
            //Counter attack got dodged
            string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(
                aggressor, defender, null, naturalAttack.Attack, BuiltInCombatMoveType.Dodge,
                defenseRoll, naturalAttack.Bodypart);

            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(dodgeEmote, naturalAttack.Bodypart.FullDescription(), targetBodypart.FullDescription())}"
                            .Fullstop(),
                        defender, defender, aggressor, null, null, null),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            return Enumerable.Empty<IWound>();
        }
        else
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetFailMessageFor(
                aggressor, defender, null, naturalAttack.Attack, BuiltInCombatMoveType.Dodge, defenseRoll,
                naturalAttack.Bodypart);

            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(dodgeEmote, naturalAttack.Bodypart.FullDescription(), targetBodypart.FullDescription())}"
                            .Fullstop(),
                        defender, defender, aggressor, null, null, null),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));

#if DEBUG
            Console.WriteLine(
                $"WeaponAttackMove ProcessWardFreeAttack Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif

            int finalDegree = result.Outcome == OpposedOutcomeDirection.Opponent ? 0 : (int)result.Degree;
            double angleMultiplier = 1.0;
            switch (result.Degree)
            {
                case OpposedOutcomeDegree.None:
                    angleMultiplier = 0.5;
                    break;
                case OpposedOutcomeDegree.Marginal:
                    angleMultiplier = 0.6;
                    break;
                case OpposedOutcomeDegree.Minor:
                    angleMultiplier = 0.7;
                    break;
                case OpposedOutcomeDegree.Moderate:
                    angleMultiplier = 0.8;
                    break;
                case OpposedOutcomeDegree.Major:
                    angleMultiplier = 0.9;
                    break;
                case OpposedOutcomeDegree.Total:
                    angleMultiplier = 1.0;
                    break;
            }

            double finalAngle = naturalAttack.Attack.Profile.BaseAngleOfIncidence * angleMultiplier;
            int quality = (int)defender.NaturalWeaponQuality(naturalAttack);

            double relativeHardness = CalculateRelativeHardness(defender, aggressor, naturalAttack.Bodypart,
                targetBodypart,
                null, attackRoll, naturalAttack.Attack.Profile.DamageType);

            Damage finalDamage = new()
            {
                ActorOrigin = defender,
                LodgableItem = null,
                ToolOrigin = null,
                AngleOfIncidentRadians = finalAngle,
                Bodypart = targetBodypart,
                DamageAmount =
                    EvaluateAttackFormula(naturalAttack.Attack.Profile.DamageExpression, defender,
                        TraitBonusContext.UnarmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI *
                    relativeHardness,
                DamageType = naturalAttack.Attack.Profile.DamageType,
                PainAmount =
                    EvaluateAttackFormula(naturalAttack.Attack.Profile.PainExpression, defender,
                        TraitBonusContext.UnarmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI *
                    relativeHardness,
                PenetrationOutcome = Gameworld.GetCheck(CheckType.MeleeWeaponPenetrateCheck)
                                              .Check(defender,
                                                  GetPenetrationDifficulty(naturalAttack.Attack.Profile.DamageType),
                                                  aggressor),
                ShockAmount = 0,
                StunAmount =
                    EvaluateAttackFormula(naturalAttack.Attack.Profile.StunExpression, defender,
                        TraitBonusContext.UnarmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI *
                    relativeHardness
            };

            Damage selfDamage = new()
            {
                ActorOrigin = defender,
                LodgableItem = null,
                ToolOrigin = null,
                AngleOfIncidentRadians = finalAngle,
                Bodypart = naturalAttack.Bodypart,
                DamageAmount =
                    EvaluateAttackFormula(naturalAttack.Attack.Profile.DamageExpression, defender,
                        TraitBonusContext.UnarmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI *
                    (1.0 - relativeHardness),
                DamageType = DamageType.Crushing,
                PainAmount =
                    EvaluateAttackFormula(naturalAttack.Attack.Profile.PainExpression, defender,
                        TraitBonusContext.UnarmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI *
                    (1.0 - relativeHardness),
                PenetrationOutcome = new CheckOutcome { Outcome = Outcome.MajorFail },
                ShockAmount = 0,
                StunAmount =
                    EvaluateAttackFormula(naturalAttack.Attack.Profile.StunExpression, defender,
                        TraitBonusContext.UnarmedDamageCalculation, finalDegree, quality) * 2 * finalAngle / Math.PI *
                    (1.0 - relativeHardness)
            };

            //Apply self-inflicted natural weapon wounds here, since this whole exchange is happening instantly within
            //an entirely unrelated CombatMove and won't be applied elsewhere
            if (!Current()) return Enumerable.Empty<IWound>();
            defender.CommandSufferDamage(selfDamage);

            if (!CanContinueWardExchange()) return Enumerable.Empty<IWound>();
            List<IWound> wounds = aggressor.CommandSufferDamage(finalDamage).ToList();
            defender.Body?.SetExertionToMinimumLevel(naturalAttack.Attack.ExertionLevel);
            return wounds;
        }
    }

    //For this function, the aggressor is the person who attacked the warding individual,
    //defender is the one who was warding who got a chance to counter attack. So the attack is
    //coming from the defender toward the aggressor
    protected IEnumerable<IWound> ProcessWardFreeAttack(ICharacter aggressor, ICharacter defender,
        WardResult wardResult)
    {
		using var independent = MudSharp.NPC.AI.CommandExecutionScope.EnterIndependent();
        if (wardResult == null || wardResult.WardAttack == false || !CanContinueWardExchange())
        {
            return Enumerable.Empty<IWound>();
        }

        IWeaponAttack weaponAttack = null;
        INaturalAttack naturalAttack = null;

        SelectWardFreeAttack(defender, aggressor, wardResult, ref weaponAttack, ref naturalAttack);

        if (weaponAttack != null)
        {
            return AttemptWardFreeWeaponAttack(aggressor, defender, wardResult, weaponAttack);
        }


        if (naturalAttack != null)
        {
            return AttemptWardFreeNaturalAttack(aggressor, defender, wardResult, naturalAttack);
        }


        return Enumerable.Empty<IWound>();
    }

    protected WardResult ResolveWard(WardDefenseMove ward)
    {
        if (!WardIsReady(ward)) return null;
        if (ward.TracksResolution)
        {
            ward.RecordResponse(ward);
            MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
        }
        Difficulty warderDifficulty = ward.GetWarderDifficulty(this);
        Dictionary<Difficulty, CheckOutcome> wardCheck = CombatCheck.For(Gameworld, CheckType.Ward)
                                 .CheckAgainstAllDifficulties(ward.Assailant, warderDifficulty, null, Assailant,
                                     ward.Assailant.DefensiveAdvantage -
                                     GetPositionPenalty(Assailant.GetFacingFor(ward.Assailant)));
        if (!WardIsReady(ward)) return null;
        ward.Assailant.DefensiveAdvantage = 0;
        string wardEmote = Gameworld.CombatMessageManager.GetMessageFor(ward.Assailant, Assailant,
            ward.WardWeapon?.Parent, Attack, BuiltInCombatMoveType.WardDefense, wardCheck[warderDifficulty], null);
        if (!WardIsReady(ward)) return null;
        Difficulty wardeeDifficulty = ward.GetWardeeDifficulty(this);
        Dictionary<Difficulty, CheckOutcome> wardOpponentCheck = CombatCheck.For(Gameworld, CheckType.WardDefense)
                                         .CheckAgainstAllDifficulties(Assailant, wardeeDifficulty, null,
                                             ward.Assailant);
        if (!WardIsReady(ward)) return null;
        OpposedOutcome result = new(wardCheck, wardOpponentCheck, warderDifficulty, wardeeDifficulty);
        string wardDefenseEmote;
        if (result.Outcome == OpposedOutcomeDirection.Proponent || result.Outcome == OpposedOutcomeDirection.Stalemate)
        {
            CheckOutcome wardIgnoreCheck = Gameworld.GetCheck(CheckType.WardIgnore)
                                           .Check(Assailant, Difficulty.Normal, ward.Assailant);
            if (!WardIsReady(ward)) return null;
            if (Assailant.CombatSettings.ForbiddenIntentions.HasFlag(CombatMoveIntentions.Aggressive) ||
                Assailant.CombatSettings.ForbiddenIntentions.HasFlag(CombatMoveIntentions.Risky) ||
                wardIgnoreCheck.IsFail())
            {
                wardDefenseEmote = Gameworld.CombatMessageManager.GetFailMessageFor(ward.Assailant, Assailant,
                    ward.WardWeapon?.Parent, Attack, BuiltInCombatMoveType.WardCounter, wardCheck[warderDifficulty],
                    null);
                if (!WardIsReady(ward)) return null;
                (ward.WardWeapon as IConditionDegradingComponent)?.UseCondition(
                    new ItemConditionUseContext(ItemConditionUseKind.Parry, wardCheck[warderDifficulty], (int)result.Degree));
                if (!WardIsReady(ward)) return null;
                return new WardResult
                {
                    WardAttack = false,
                    WardEmotes = $"{wardEmote}{wardDefenseEmote}",
                    WardSucceeded = true,
                    WardWeapon = ward.WardWeapon
                };
            }

            // If we get this far, they are ignoring the ward and the attacker gets a counter attack
            wardDefenseEmote = Gameworld.CombatMessageManager.GetMessageFor(ward.Assailant, Assailant,
                ward.WardWeapon?.Parent, Attack, BuiltInCombatMoveType.WardCounter, wardCheck[warderDifficulty], null);
            if (!WardIsReady(ward)) return null;
            (ward.WardWeapon as IConditionDegradingComponent)?.UseCondition(
                new ItemConditionUseContext(ItemConditionUseKind.Parry, wardCheck[warderDifficulty], (int)result.Degree));
            if (!WardIsReady(ward)) return null;
            return new WardResult
            {
                WardAttack = true,
                WardEmotes = $"{wardEmote}{wardDefenseEmote}",
                WardSucceeded = false,
                WardWeapon = ward.WardWeapon
            };
        }

        wardDefenseEmote = Gameworld.CombatMessageManager.GetMessageFor(ward.Assailant, Assailant,
            ward.WardWeapon?.Parent, Attack, BuiltInCombatMoveType.WardCounter, wardCheck[warderDifficulty], null);
        if (!WardIsReady(ward)) return null;
        (ward.WardWeapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.Parry, wardCheck[warderDifficulty], (int)result.Degree));
        if (!WardIsReady(ward)) return null;
        return new WardResult
        {
            WardAttack = false,
            WardEmotes = $"{wardEmote}{wardDefenseEmote}",
            WardSucceeded = false,
            WardWeapon = ward.WardWeapon
        };
    }

    protected class WardResult
    {
        public bool WardSucceeded { get; init; }
        public IMeleeWeapon WardWeapon { get; init; }
        public string WardEmotes { get; init; }
        public bool WardAttack { get; init; }
    }

    #region Implementation of IWeaponAttackMove

    public IWeaponAttack Attack { get; init; }
    public IBodypart TargetBodypart { get; set; }
    public abstract int Reach { get; }

    public abstract BuiltInCombatMoveType MoveType { get; }

    #endregion

    protected Difficulty GetPenetrationDifficulty(DamageType type)
    {
        switch (type)
        {
            case DamageType.Slashing:
                return Difficulty.Hard;
            case DamageType.Chopping:
                return Difficulty.Normal;
            case DamageType.Crushing:
                return Difficulty.ExtremelyHard;
            case DamageType.Piercing:
                return Difficulty.Easy;
            case DamageType.Ballistic:
                return Difficulty.Hard;
            case DamageType.BallisticArmourPiercing:
            case DamageType.ArmourPiercing:
                return Difficulty.VeryEasy;
            case DamageType.Burning:
                return Difficulty.ExtremelyHard;
            case DamageType.Freezing:
                return Difficulty.ExtremelyHard;
            case DamageType.Chemical:
                return Difficulty.ExtremelyHard;
            case DamageType.Shockwave:
                return Difficulty.ExtremelyHard;
            case DamageType.Bite:
                return Difficulty.Easy;
            case DamageType.Eldritch:
            case DamageType.Arcane:
            case DamageType.Claw:
                return Difficulty.Normal;
            case DamageType.Electrical:
                return Difficulty.ExtremelyHard;
            case DamageType.Hypoxia:
                return Difficulty.Insane;
            case DamageType.Cellular:
                return Difficulty.Insane;
            case DamageType.Shearing:
                return Difficulty.ExtremelyHard;
            case DamageType.Sonic:
                return Difficulty.Insane;
            case DamageType.Wrenching:
                return Difficulty.Impossible;
            case DamageType.Shrapnel:
                return Difficulty.ExtremelyHard;
            case DamageType.Necrotic:
                return Difficulty.Impossible;
            case DamageType.Falling:
                return Difficulty.Impossible;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }

    public virtual void ResolveBloodSpray(CombatMoveResult result)
    {
        //check the result and add blood to the weapon if appropriate. 
        if (Weapon?.Parent == null)
        {
            return;
        }

        WeaponPoisonDeliveryHelper.DeliverFromWeapon(Assailant, Weapon.Parent, result.WoundsCaused);

        foreach (IWound curWound in result.WoundsCaused)
        {
            if (curWound.BleedStatus == BleedStatus.Bleeding || (curWound.Severity >= WoundSeverity.VerySevere &&
                                                                 curWound.DamageType == DamageType.Crushing))
            {
                IBody bloodSource = (curWound.Parent as ICharacter)?.Body;

                if (bloodSource == null)
                {
                    return;
                }

                double bloodVolume = 0;

                switch (curWound.Severity)
                {
                    case WoundSeverity.Moderate:
                        bloodVolume = 0.010;
                        break;
                    case WoundSeverity.Severe:
                        bloodVolume = 0.020;
                        break;
                    case WoundSeverity.VerySevere:
                        bloodVolume = 0.035;
                        break;
                    case WoundSeverity.Grievous:
                        bloodVolume = 0.05;
                        break;
                    case WoundSeverity.Horrifying:
                        bloodVolume = 0.1;
                        break;
                    default:
                        break;
                }

                bloodVolume *= BloodSprayMultiplier;
                if (bloodVolume > 0.0)
                {
                    Weapon.Parent.ExposeToLiquid(
                        new LiquidMixture(new BloodLiquidInstance(bloodSource.Actor, bloodVolume), Gameworld), null,
                        LiquidExposureDirection.Irrelevant);
                }
            }
        }
    }

    protected void DetermineTargetBodypart(ICombatMove move, Outcome outcome)
    {
        ICharacter target = move.Assailant;
        if (target.Body == null)
        {
            return;
        }

        if (Weapon is not null && Attack.BodypartShape is not null)
        {
            TargetBodypart = target.Body.Bodyparts
                                   .Where(x => x.Shape == Attack.BodypartShape && x.RelativeHitChance > 0.0)
                                   .GetWeightedRandom(x => x.RelativeHitChance);
            return;
        }

        if (Assailant.TargettedBodypart is not null && !target.Body.Bodyparts.Contains(Assailant.TargettedBodypart))
        {
            Assailant.TargettedBodypart = null;
        }

        bool defending = !(move is TooExhaustedMove) &&
                        !(move is HelplessDefenseMove) &&
                        !(this is ClinchAttackMove) &&
                        !(this is ClinchNaturalAttackMove) &&
                        !target.IsHelpless &&
                        target.Race.CombatSettings.CanDefend;

        if (Assailant.TargettedBodypart == null)
        {
            Facing facing = Assailant.GetFacingFor(target, true);
            if (!Assailant.Combat.Friendly && target.IsHelpless)
            {
                TargetBodypart = target.Body.RandomVitalBodypart(facing);
            }
            else
            {
                TargetBodypart =
                    target.Body.RandomBodyPartGeometry(Attack.Orientation, Attack.Alignment, facing, defending);
            }
#if DEBUG
            Console.WriteLine(
                $"Target Bodypart = {TargetBodypart?.Name ?? "none"} - {facing.Describe()} {Attack.Orientation.Describe()} {Attack.Alignment.Describe()}");
#endif
            return;
        }

        if (!defending && outcome != Outcome.MajorFail)
        {
            TargetBodypart = Assailant.TargettedBodypart;
            return;
        }

        switch (outcome)
        {
            case Outcome.MinorPass:
                TargetBodypart =
                    target.Body.RandomBodyPartGeometry(
                        Assailant.TargettedBodypart.Orientation.RaiseUp(Dice.Roll(1, 2) == 1 ? 1 : -1),
                        Assailant.TargettedBodypart.Alignment, Assailant.GetFacingFor(target, true), false);
                return;
            case Outcome.Pass:
                TargetBodypart =
                    target.Body.RandomBodyPartGeometry(Assailant.TargettedBodypart.Orientation,
                        Assailant.TargettedBodypart.Alignment, Assailant.GetFacingFor(target, true), false);
                return;
            case Outcome.MajorPass:
                TargetBodypart = Assailant.TargettedBodypart;
                return;
            default:
                if (!Assailant.Combat.Friendly && !target.IsHelpless)
                {
                    TargetBodypart = target.Body.RandomVitalBodypart(Assailant.GetFacingFor(target, true));
                }
                else
                {
                    TargetBodypart = target.Body.RandomBodyPartGeometry(Attack.Orientation, Attack.Alignment,
                        Assailant.GetFacingFor(target, true), defending);
                }

                return;
        }
    }
}
