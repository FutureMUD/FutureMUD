using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Logging;
using MudSharp.Models;
using MudSharp.RPG.Merits.Interfaces;
using System.Collections;
using System.Collections.Concurrent;
using TraitExpression = MudSharp.Body.Traits.TraitExpression;

namespace MudSharp.RPG.Checks;

public class StandardCheck : FrameworkItem, ICheck
{
    private static int _bonusesPerDifficultyLevel;

    /// <summary>
    ///     A Dictionary of Difficulty Modifiers to the roll
    /// </summary>
    protected readonly Dictionary<Difficulty, double> Modifiers = new();

    public StandardCheck(Check check, IFuturemud game)
    {
        Gameworld = game;
        _id = check.Type + 1;
        TargetNumberExpression = game.TraitExpressions.Get(check.TraitExpressionId);
        Type = (CheckType)check.Type;
        ImproveTraits = check.CheckTemplate.ImproveTraits;
        FailIfTraitMissing = (FailIfTraitMissingType)check.CheckTemplate.FailIfTraitMissingMode;
        CanTraitBranchIfMissing = check.CheckTemplate.CanBranchIfTraitMissing;
        CheckTemplateName = check.CheckTemplate.Name;
        foreach (CheckTemplateDifficulty difficulty in check.CheckTemplate.CheckTemplateDifficulties)
        {
            Modifiers.Add((Difficulty)difficulty.Difficulty, difficulty.Modifier);
        }

		if (check.CheckTemplate.CheckMethod == "Standard" &&
		    AllDifficulties.All(x => Modifiers.TryGetValue(x, out var value) && double.IsFinite(value)))
		{
			StandardRollProfile = string.Join(",", AllDifficulties.Select(x =>
				Modifiers[x].ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
		}

        foreach (Difficulty difficulty in Enum.GetValues(typeof(Difficulty)).OfType<Difficulty>())
        {
            if (!Modifiers.ContainsKey(difficulty))
            {
                Console.WriteLine(
                    $"Critical Warning: Check \"{Type}\" Template \"{check.CheckTemplate.Name}\" is missing Difficulty for {difficulty.Describe()}.");
                Modifiers[difficulty] = 0;
            }
        }

        MaximumDifficultyForImprovement = (Difficulty)check.MaximumDifficultyForImprovement;
    }

    public static int BonusesPerDifficultyLevel
    {
        get
        {
            if (_bonusesPerDifficultyLevel == 0)
            {
                _bonusesPerDifficultyLevel =
                    Futuremud.Games.First().GetStaticInt("CheckBonusPerDifficultyLevel");
            }

            return _bonusesPerDifficultyLevel;
        }
    }

    public Difficulty MaximumDifficultyForImprovement { get; protected set; }

    /// <summary>
    ///     Whether or not this check should call TraitUsed on any targeted traits
    /// </summary>
    public bool ImproveTraits { get; protected set; }

    public bool CanTraitBranchIfMissing { get; protected set; }

    public FailIfTraitMissingType FailIfTraitMissing { get; protected set; }

    /// <summary>
    ///     A TraitExpression representing the Target Number of the check
    /// </summary>
    public ITraitExpression TargetNumberExpression { get; protected set; }

    /// <summary>
    ///     Name of the Check Template that this check uses
    /// </summary>
    public string CheckTemplateName { get; set; }

	public string StandardRollProfile { get; }

    public override string FrameworkItemType => "StandardCheck";

    /// <summary>
    ///     The CheckType which is covered by this Check
    /// </summary>
    public CheckType Type { get; protected set; }

    #region IHaveFuturemud Members

    public IFuturemud Gameworld { get; }

	// Formula edits may retain historical parameter rows. For BF, only traits still
	// referenced by the formula may fail a check, improve or branch. A constant must
	// never retain a phantom skill requirement or learning opportunity.
	private IEnumerable<TraitExpressionParameter> CheckedParameters => (Type == CheckType.BlindFightingCheck
		? TargetNumberExpression.Parameters.Where(x => TargetNumberExpression.Formula.ParameterNames
			.Any(name => name.EqualTo(x.Key))).Select(x => x.Value)
		: TargetNumberExpression.Parameters.Values).Where(x => !x.IsTarget);

    #endregion

    protected CheckOutcome HandleStandardCheck(IPerceivableHaveTraits checkee, IPerceivable target, Outcome outcome,
        Difficulty difficulty, ITraitDefinition trait, bool permitBranchingAndImprovement = true,
        TraitUseType traitUseType = TraitUseType.Practical, IEnumerable<Tuple<string, double>> bonuses = null)
    {
        using var learning = CheckLearningScope.EnterIfNeeded(checkee);
        bool abject = false;
		permitBranchingAndImprovement &= !CheckImprovementScope.Suppresses(checkee, Type);
        // Handle checks that specify traits must be possessed by the owner
        if (CheckedParameters.Any() &&
            ((FailIfTraitMissing == FailIfTraitMissingType.FailIfAnyMissing &&
              CheckedParameters.Any(x => !checkee.HasTrait(x.Trait))) ||
             (FailIfTraitMissing == FailIfTraitMissingType.FailIfAllMissing &&
              CheckedParameters.All(x => !checkee.HasTrait(x.Trait)))))
        {
            outcome = Outcome.MajorFail;
            abject = true;
        }

        if (trait != null && FailIfTraitMissing != FailIfTraitMissingType.DoNotFail && !checkee.HasTrait(trait))
        {
            outcome = Outcome.MajorFail;
            abject = true;
        }

        if (trait != null && !TargetNumberExpression.Formula.ParameterNames.Any(x => x.EqualTo("variable")))
        {
            trait = null;
        }

        ITrait chTrait = trait != null ? checkee.GetTrait(trait) : null;
        // Handle Trait Improvement if applicable
        List<ITraitDefinition> improvedTraits = new();
        if (ImproveTraits && permitBranchingAndImprovement)
        {
            foreach (
                ITrait tr in CheckedParameters.Where(x => x.CanImprove)
                                                .Select(x => checkee.GetTrait(x.Trait)).Where(tr => tr != null))
            {
                if (!CheckLearningScope.CanContinue(checkee)) break;
                if (tr.TraitUsed(checkee, outcome, difficulty.Lowest(MaximumDifficultyForImprovement), traitUseType, bonuses))
                {
                    improvedTraits.Add(tr.Definition);
                }
            }

            if (CheckLearningScope.CanContinue(checkee) && (chTrait?.TraitUsed(checkee, outcome, difficulty.Lowest(MaximumDifficultyForImprovement),
                    traitUseType, bonuses) ?? false))
            {
                improvedTraits.Add(chTrait.Definition);
            }
        }

        if (!CanTraitBranchIfMissing ||
            (CheckedParameters.All(x => checkee.HasTrait(x.Trait)) &&
             (trait == null || chTrait != null)))
        {
            return new CheckOutcome
            {
                IsAbjectFailure = abject,
                AcquiredTraits = Enumerable.Empty<ITraitDefinition>(),
                ImprovedTraits = improvedTraits,
                Outcome = outcome
            };
        }

        ICharacter checkeeAsCharacter = checkee as ICharacter ?? (checkee as IBody)?.Actor;
        List<ITraitDefinition> newTraits = new();
        if (permitBranchingAndImprovement)
        {
            foreach (TraitExpressionParameter item in CheckedParameters.Where(
                         x => x.CanBranch && !checkee.HasTrait(x.Trait)))
            {
                if (!CheckLearningScope.CanContinue(checkee)) break;
                ISkillDefinition itemAsSkill = item.Trait as ISkillDefinition;
                if (itemAsSkill?.CanLearn(checkeeAsCharacter) != true || !CheckLearningScope.CanContinue(checkee))
                {
                    continue;
                }

                CheckOutcome branchCheckOutcome = Gameworld.GetCheck(CheckType.TraitBranchCheck)
                                                  .Check(checkee, difficulty, item.Trait, target);
                Outcome branchOutcome = branchCheckOutcome.Outcome;
                Gameworld.LogManager.CustomLogEntry(LogEntryType.SkillBranch, checkee, itemAsSkill,
                    branchCheckOutcome);
                if (branchOutcome.IsPass())
                {
                    var openingValue = branchOutcome.SuccessDegrees() * Gameworld.GetStaticDouble("SkillBranchBaseValue");
                    if (!CheckLearningScope.CanContinue(checkee) || !checkee.AddTrait(item.Trait, openingValue)) continue;
                    checkee.RemoveAllEffects(x =>
                        x.GetSubtype<IncreasedBranchChance>()?.BranchSkill(itemAsSkill) == true);
                    newTraits.Add(item.Trait);
                }
            }

            if (trait != null && chTrait == null && CheckLearningScope.CanContinue(checkee))
            {
                ISkillDefinition itemAsSkill = trait as ISkillDefinition;
                if (itemAsSkill?.CanLearn(checkeeAsCharacter) != true || !CheckLearningScope.CanContinue(checkee))
                {
                    return new CheckOutcome
                    {
                        IsAbjectFailure = abject,
                        AcquiredTraits = newTraits,
                        ImprovedTraits = improvedTraits,
                        Outcome = outcome
                    };
                }

                CheckOutcome branchCheckOutcome = Gameworld.GetCheck(CheckType.TraitBranchCheck)
                                                  .Check(checkee, difficulty, itemAsSkill, target);
                Outcome branchOutcome = branchCheckOutcome.Outcome;
                Gameworld.LogManager.CustomLogEntry(LogEntryType.SkillBranch, checkee, itemAsSkill,
                    branchCheckOutcome);
                if (!branchOutcome.IsPass())
                {
                    return new CheckOutcome
                    {
                        IsAbjectFailure = abject,
                        AcquiredTraits = newTraits,
                        ImprovedTraits = improvedTraits,
                        Outcome = outcome
                    };
                }

                var openingValue = branchOutcome.SuccessDegrees() * Gameworld.GetStaticDouble("SkillBranchBaseValue");
                if (CheckLearningScope.CanContinue(checkee) && checkee.AddTrait(trait, openingValue))
                {
                    newTraits.Add(trait);
                    checkee.RemoveAllEffects(x => x.GetSubtype<IncreasedBranchChance>()?.BranchSkill(itemAsSkill) == true);
                }
            }
        }

        return new CheckOutcome
        {
            IsAbjectFailure = abject,
            AcquiredTraits = newTraits,
            ImprovedTraits = improvedTraits,
            Outcome = outcome
        };
    }

    public virtual bool WouldBeAbjectFailure(IPerceivableHaveTraits checkee, ITraitDefinition trait)
    {
        if (CheckedParameters.Any() &&
            ((FailIfTraitMissing == FailIfTraitMissingType.FailIfAnyMissing &&
              CheckedParameters.Any(x => !checkee.HasTrait(x.Trait))) ||
             (FailIfTraitMissing == FailIfTraitMissingType.FailIfAllMissing &&
              CheckedParameters.All(x => !checkee.HasTrait(x.Trait)))))
        {
            return true;
        }

        if (trait != null && FailIfTraitMissing != FailIfTraitMissingType.DoNotFail &&
            !checkee.HasTrait(trait))
        {
            return true;
        }

        return false;
    }

    protected virtual Outcome RollAgainst(double target, out List<double> rolls)
    {
        return GetOutcome(RandomUtilities.ConsecutiveRoll(100.0, target, 3, out rolls));
    }

    protected virtual Outcome RollAgainst(double target)
    {
        return GetOutcome(RandomUtilities.ConsecutiveRoll(100.0, target, 3));
    }

    protected virtual Outcome GetOutcome(int successes)
    {
        switch (successes)
        {
            case -3:
                return Outcome.MajorFail;
            case -2:
                return Outcome.Fail;
            case -1:
                return Outcome.MinorFail;
            case 1:
                return Outcome.MinorPass;
            case 2:
                return Outcome.Pass;
            case 3:
                return Outcome.MajorPass;
            default:
                return Outcome.NotTested;
        }
    }

    public static ICheck LoadCheck(Check check, IFuturemud game)
    {
        switch (check.CheckTemplate.CheckMethod)
        {
            case "Standard":
                return new StandardCheck(check, game);
            case "OGL":
                return new OGLCheck(check, game);
            case "Timebound":
                return new TimeboundCheck(check, game);
            case "Limb":
                return new LimbCheck(check, game);
            case "Static":
                return new StaticCheck(check, game);
            case "Branch":
                return new BranchCheck(check, game);
            case "PassivePerception":
            case "Passive Perception":
                return new PassivePerceptionCheck(check, game);
            case "BonusAbsent":
                return new BonusAbsentCheck(check, game);
            default:
                return null;
        }
    }

    #region ICheck Members

    public static Difficulty[] AllDifficulties =
    {
        Difficulty.Automatic,
        Difficulty.Trivial,
        Difficulty.ExtremelyEasy,
        Difficulty.VeryEasy,
        Difficulty.Easy,
        Difficulty.Normal,
        Difficulty.Hard,
        Difficulty.VeryHard,
        Difficulty.ExtremelyHard,
        Difficulty.Insane,
        Difficulty.Impossible
    };

    public virtual Dictionary<Difficulty, CheckOutcome> CheckAgainstAllDifficulties(IPerceivableHaveTraits checkee,
        Difficulty referenceDifficulty, ITraitDefinition trait,
        IPerceivable target = null, double externalBonus = 0.0, TraitUseType traitUseType = TraitUseType.Practical,
        params (string Parameter, object value)[] customParameters)
    {
        using var learning = CheckLearningScope.Enter(checkee);
        return ResolveAllDifficulties(checkee, referenceDifficulty, trait, target, externalBonus, traitUseType,
            customParameters);
    }

    internal virtual Func<Difficulty, double[], Outcome> PrepareAllDifficultyPreview(IPerceivableHaveTraits checkee,
        params (string Parameter, object value)[] customParameters)
    {
        var targets = ResolveAllDifficulties(checkee, null, null, null, 0.0, TraitUseType.Practical, customParameters);
        return (difficulty, rolls) => targets[difficulty].IsAbjectFailure
            ? Outcome.MajorFail
            : OutcomeForRolls(rolls, targets[difficulty].TargetNumber);
    }

    protected Outcome OutcomeForRolls(double[] rolls, double targetNumber) =>
        GetOutcome(RandomUtilities.EvaluateConsecutiveSuccesses(rolls, targetNumber));

    private Dictionary<Difficulty, CheckOutcome> ResolveAllDifficulties(IPerceivableHaveTraits checkee,
        Difficulty? referenceDifficulty, ITraitDefinition trait, IPerceivable target, double externalBonus,
        TraitUseType traitUseType, (string Parameter, object value)[] customParameters)
    {
        Dictionary<Difficulty, CheckOutcome> results = new();

        ICharacter checkeeAsCharacter = checkee as ICharacter ?? (checkee as IBody)?.Actor;

        // Final difficulty
        List<Tuple<string, double>> bonuses = new();

        double innateBonus = checkee.GetCurrentBonusLevel();
        if (innateBonus != 0)
        {
            bonuses.Add(Tuple.Create("innate", innateBonus));
        }

        if (externalBonus != 0)
        {
            bonuses.Add(Tuple.Create("external", externalBonus));
        }

        bonuses.AddRange(checkee.EffectsOfType<ICheckBonusEffect>()
                                .Where(x => x.AppliesToCheck(Type) && (x is not IContextualCheckBonusEffect || x.Applies(checkee)))
                                .ToList()
                                .Select(x => Tuple.Create(x.ToString(), x is IContextualCheckBonusEffect contextual ? contextual.CheckBonusFor(Type) : x.CheckBonus)));

        bonuses.AddRange(checkee.Merits.OfType<ICheckBonusMerit>()
                                .Where(x => x.Applies(checkee, target))
                                .Select(x => Tuple.Create(x.ToString(), x.CheckBonus(checkeeAsCharacter, target, Type))));

        double bonus = bonuses.Sum(x => x.Item2);
        // Roll versus target number w/difficulty mods, store outcome
        double targetNumber = CheckEvaluationContext.EvaluateForCheck(TargetNumberExpression, checkee, trait, Type, target, customParameters);
        var abjectPreview = referenceDifficulty is null && WouldBeAbjectFailure(checkee, trait);
        double[] rolls = referenceDifficulty is null ? [] :
        [
            Constants.Random.NextDouble() * 100.0,
            Constants.Random.NextDouble() * 100.0,
            Constants.Random.NextDouble() * 100.0
        ];
        foreach (Difficulty evaluatedDifficulty in AllDifficulties)
        {
            Difficulty originalDifficulty = evaluatedDifficulty;
            double originalModifier = Modifiers[originalDifficulty];
            Difficulty difficulty = bonus switch
            {
                > 0 => originalDifficulty.StageDown((int)(bonus / BonusesPerDifficultyLevel)),
                < 0 => originalDifficulty.StageUp((int)(-bonus / BonusesPerDifficultyLevel)),
                _ => originalDifficulty
            };

            Difficulty difficultyplusburden = difficulty;

            int burden = 0;
            if (checkeeAsCharacter != null && Type.IsOffensiveCombatAction())
            {
                burden = checkeeAsCharacter.CombatBurdenOffense;
                difficultyplusburden = difficultyplusburden.StageUp(burden);
            }
            else if (checkeeAsCharacter != null && Type.IsDefensiveCombatAction())
            {
                burden = checkeeAsCharacter.CombatBurdenDefense;
                difficultyplusburden = difficultyplusburden.StageUp(burden);
            }


            difficultyplusburden = CheckEvaluationContext.Constrain(difficultyplusburden, customParameters);
            double difficultyModifier = Modifiers[difficultyplusburden];
            CheckOutcome result = referenceDifficulty is null
                ? new CheckOutcome { IsAbjectFailure = abjectPreview }
                : HandleStandardCheck(checkee, target, OutcomeForRolls(rolls, targetNumber + difficultyModifier),
                    difficulty, trait, evaluatedDifficulty == referenceDifficulty, traitUseType, bonuses);

            result.CheckTemplateName = CheckTemplateName;
            result.CheckType = Type;
            result.FinalBonus = bonus;
            result.ActiveBonuses = bonuses;
            result.OriginalDifficulty = originalDifficulty;
            result.OriginalDifficultyModifier = originalModifier;
            result.FinalDifficulty = difficultyplusburden;
            result.FinalDifficultyModifier = difficultyModifier;
            result.Burden = burden;
            result.TargetNumber = targetNumber + difficultyModifier;
            result.Rolls = rolls;

            results[evaluatedDifficulty] = result;
        }

        return results;
    }

    public virtual Tuple<CheckOutcome, CheckOutcome> MultiDifficultyCheck(IPerceivableHaveTraits checkee,
        Difficulty difficulty1, Difficulty difficulty2, IPerceivable target = null, ITraitDefinition trait = null,
        double externalBonus = 0.0, TraitUseType traitUseType = TraitUseType.Practical,
        params (string Parameter, object value)[] customParameters)
    {
        using var learning = CheckLearningScope.Enter(checkee);
        ICharacter checkeeAsCharacter = checkee as ICharacter ?? (checkee as IBody)?.Actor;
        // Final difficulty

        List<Tuple<string, double>> bonuses = new();

        double innateBonus = checkee.GetCurrentBonusLevel();
        if (innateBonus != 0)
        {
            bonuses.Add(Tuple.Create("innate", innateBonus));
        }

        if (externalBonus != 0)
        {
            bonuses.Add(Tuple.Create("external", externalBonus));
        }

        bonuses.AddRange(checkee.EffectsOfType<ICheckBonusEffect>()
                                .Where(x => x.AppliesToCheck(Type) && (x is not IContextualCheckBonusEffect || x.Applies(checkee)))
                                .ToList()
                                .Select(x => Tuple.Create(x.ToString(), x is IContextualCheckBonusEffect contextual ? contextual.CheckBonusFor(Type) : x.CheckBonus)));

        bonuses.AddRange(checkee.Merits.OfType<ICheckBonusMerit>()
                                .Where(x => x.Applies(checkee, target))
                                .Select(x => Tuple.Create(x.ToString(), x.CheckBonus(checkeeAsCharacter, target, Type))));

        double bonus = bonuses.Sum(x => x.Item2);

        double oldBonus =
            checkee.GetCurrentBonusLevel() +
            checkee.EffectsOfType<ICheckBonusEffect>()
                   .Where(x => x.AppliesToCheck(Type) && (x is not IContextualCheckBonusEffect || x.Applies(checkee)))
                   .ToList()
                   .Sum(x => x is IContextualCheckBonusEffect contextual ? contextual.CheckBonusFor(Type) : x.CheckBonus) +
            checkee.Merits
                   .OfType<ICheckBonusMerit>()
                   .Where(x => x.Applies(checkee, target))
                   .Sum(x => x.CheckBonus(checkeeAsCharacter, target, Type)) +
            externalBonus;

#if DEBUG
        if (oldBonus != bonus)
        {
            throw new ApplicationException("New bonus math doesn't match old.");
        }
#endif
        Difficulty originalDifficulty1 = difficulty1;
        double originalDifficultyModifier1 = Modifiers[originalDifficulty1];
        Difficulty originalDifficulty2 = difficulty2;
        double originalDifficultyModifier2 = Modifiers[originalDifficulty2];
        difficulty1 = bonus > 0
            ? difficulty1.StageDown((int)(bonus / BonusesPerDifficultyLevel))
            : difficulty1.StageUp((int)(-1 * bonus / BonusesPerDifficultyLevel));

        difficulty2 = bonus > 0
            ? difficulty2.StageDown((int)(bonus / BonusesPerDifficultyLevel))
            : difficulty2.StageUp((int)(-1 * bonus / BonusesPerDifficultyLevel));

        Difficulty difficulty1plusburden = difficulty1;
        Difficulty difficulty2plusburden = difficulty2;

        int burden = 0;
        if (checkeeAsCharacter != null && Type.IsOffensiveCombatAction())
        {
            burden = checkeeAsCharacter.CombatBurdenOffense;
            difficulty1plusburden = difficulty1plusburden.StageUp(burden);
            difficulty2plusburden = difficulty2plusburden.StageUp(burden);
        }
        else if (checkeeAsCharacter != null && Type.IsDefensiveCombatAction())
        {
            burden = checkeeAsCharacter.CombatBurdenDefense;
            difficulty1plusburden = difficulty1plusburden.StageUp(burden);
            difficulty2plusburden = difficulty2plusburden.StageUp(burden);
        }

        double[] rolls = new[]
        {
            Constants.Random.NextDouble() * 100.0,
            Constants.Random.NextDouble() * 100.0,
            Constants.Random.NextDouble() * 100.0
        };

        double basetarget = CheckEvaluationContext.EvaluateForCheck(TargetNumberExpression, checkee, trait, Type, target, customParameters);
        difficulty1plusburden = CheckEvaluationContext.Constrain(difficulty1plusburden, customParameters);
        difficulty2plusburden = CheckEvaluationContext.Constrain(difficulty2plusburden, customParameters);
        double difficultyModifier1 = Modifiers[difficulty1plusburden];
        double difficultyModifier2 = Modifiers[difficulty2plusburden];

        int successes1 = RandomUtilities.EvaluateConsecutiveSuccesses(rolls, basetarget + difficultyModifier1);

        int successes2 = RandomUtilities.EvaluateConsecutiveSuccesses(rolls, basetarget + difficultyModifier2);
        Outcome outcome1 = GetOutcome(successes1);
        Outcome outcome2 = GetOutcome(successes2);

        CheckOutcome result1 = HandleStandardCheck(checkee, target, outcome1, difficulty1, trait, true, traitUseType);
        CheckOutcome result2 = HandleStandardCheck(checkee, target, outcome2, difficulty2, trait, true, traitUseType);

        result1.CheckTemplateName = CheckTemplateName;
        result1.CheckType = Type;
        result1.FinalBonus = bonus;
        result1.ActiveBonuses = bonuses;
        result1.OriginalDifficulty = originalDifficulty1;
        result1.OriginalDifficultyModifier = originalDifficultyModifier1;
        result1.FinalDifficulty = difficulty1plusburden;
        result1.FinalDifficultyModifier = difficultyModifier1;
        result1.Burden = burden;
        result1.TargetNumber = basetarget + difficultyModifier1;
        result1.Rolls = rolls.Select(x => (double)x).ToList();

        result2.CheckTemplateName = CheckTemplateName;
        result2.CheckType = Type;
        result2.FinalBonus = bonus;
        result2.ActiveBonuses = bonuses;
        result2.OriginalDifficulty = originalDifficulty2;
        result2.OriginalDifficultyModifier = originalDifficultyModifier2;
        result2.FinalDifficulty = difficulty2plusburden;
        result2.FinalDifficultyModifier = difficultyModifier2;
        result2.Burden = burden;
        result2.TargetNumber = basetarget + difficultyModifier2;
        result2.Rolls = rolls.Select(x => (double)x).ToList();

        return Tuple.Create(result1, result2);
    }

    public virtual CheckOutcome Check(IPerceivableHaveTraits checkee, Difficulty difficulty,
        IPerceivable target = null, IUseTrait tool = null, double externalBonus = 0.0,
        TraitUseType traitUseType = TraitUseType.Practical,
        params (string Parameter, object value)[] customParameters)
    {
        using var learning = CheckLearningScope.Enter(checkee);
        return Check(checkee, difficulty, tool?.Trait, target, externalBonus, traitUseType, customParameters);
    }

    public virtual double TargetNumber(IPerceivableHaveTraits checkee, Difficulty difficulty,
        ITraitDefinition trait,
        IPerceivable target = null, double externalBonus = 0.0,
        params (string Parameter, object value)[] customParameters)
    {
        ICharacter checkeeAsCharacter = checkee as ICharacter ?? (checkee as IBody)?.Actor;
        // Final difficulty
        double bonus =
            checkee.GetCurrentBonusLevel() +
            checkee.EffectsOfType<ICheckBonusEffect>()
                   .Where(x => x.AppliesToCheck(Type) && (x is not IContextualCheckBonusEffect || x.Applies(checkee)))
                   .ToList()
                   .Sum(x => x is IContextualCheckBonusEffect contextual ? contextual.CheckBonusFor(Type) : x.CheckBonus) +
            checkee.Merits
                   .OfType<ICheckBonusMerit>()
                   .Where(x => x.Applies(checkee, target))
                   .Sum(x => x.CheckBonus(checkeeAsCharacter, target, Type)) +
            externalBonus;

        difficulty = bonus > 0
            ? difficulty.StageDown((int)(bonus / BonusesPerDifficultyLevel))
            : difficulty.StageUp((int)(-1 * bonus / BonusesPerDifficultyLevel));

        Difficulty difficultyplusburden = difficulty;

        if (checkeeAsCharacter != null && Type.IsOffensiveCombatAction())
        {
            difficultyplusburden = difficultyplusburden.StageUp(checkeeAsCharacter.CombatBurdenOffense);
        }
        else if (checkeeAsCharacter != null && Type.IsDefensiveCombatAction())
        {
            difficultyplusburden = difficultyplusburden.StageUp(checkeeAsCharacter.CombatBurdenDefense);
        }

        return CheckEvaluationContext.EvaluateForCheck(TargetNumberExpression, checkee, trait, Type, target, customParameters) +
               Modifiers[CheckEvaluationContext.Constrain(difficultyplusburden, customParameters)];
    }

    public virtual CheckOutcome Check(IPerceivableHaveTraits checkee, Difficulty difficulty, ITraitDefinition trait,
        IPerceivable target = null, double externalBonus = 0.0,
        TraitUseType traitUseType = TraitUseType.Practical,
        params (string Parameter, object value)[] customParameters)
    {
        using var learning = CheckLearningScope.Enter(checkee);
        ICharacter checkeeAsCharacter = checkee as ICharacter ?? (checkee as IBody)?.Actor;
        // Final difficulty

        List<Tuple<string, double>> bonuses = new();

        double innateBonus = checkee.GetCurrentBonusLevel();
        if (innateBonus != 0)
        {
            bonuses.Add(Tuple.Create("innate", innateBonus));
        }

        if (externalBonus != 0)
        {
            bonuses.Add(Tuple.Create("external", externalBonus));
        }

        bonuses.AddRange(checkee.EffectsOfType<ICheckBonusEffect>()
                                .Where(x => x.AppliesToCheck(Type) && (x is not IContextualCheckBonusEffect || x.Applies(checkee)))
                                .ToList()
                                .Select(x => Tuple.Create(x.ToString(), x is IContextualCheckBonusEffect contextual ? contextual.CheckBonusFor(Type) : x.CheckBonus)));

        bonuses.AddRange(checkee.Merits.OfType<ICheckBonusMerit>()
                                .Where(x => x.Applies(checkee, target))
                                .Select(x => Tuple.Create(x.ToString(), x.CheckBonus(checkeeAsCharacter, target, Type))));

        if (Type.IsVisionInfluencedCheck() && checkeeAsCharacter is not null &&
            CheckEvaluationContext.Find(customParameters)?.SuppressVisionPenalty != true)
        {
            double visionPercentage = checkeeAsCharacter.VisionPercentage;
            if (visionPercentage < 1.0)
            {
                bonuses.Add(Tuple.Create("vision",
                    Gameworld.GetStaticDouble("BlindnessCheckBonus") * (1.0 - visionPercentage)));
            }
        }

        if (Type.IsPhysicalActivityCheck() && checkeeAsCharacter is not null)
        {
            bonuses.Add(Tuple.Create("physical", checkeeAsCharacter.GetPhysicalBonusLevel()));
        }

        double bonus = bonuses.Sum(x => x.Item2);

        Difficulty originalDifficulty = difficulty;
        double originalModifier = Modifiers[originalDifficulty];
        difficulty = bonus > 0
            ? difficulty.StageDown((int)(bonus / BonusesPerDifficultyLevel))
            : difficulty.StageUp((int)(-1 * bonus / BonusesPerDifficultyLevel));

        Difficulty difficultyplusburden = difficulty;

        int burden = 0;
        if (checkeeAsCharacter != null && Type.IsOffensiveCombatAction())
        {
            burden = checkeeAsCharacter.CombatBurdenOffense;
            difficultyplusburden = difficultyplusburden.StageUp(burden);
        }
        else if (checkeeAsCharacter != null && Type.IsDefensiveCombatAction())
        {
            burden = checkeeAsCharacter.CombatBurdenDefense;
            difficultyplusburden = difficultyplusburden.StageUp(burden);
        }

        // Roll versus target number w/difficulty mods, store outcome
        double targetNumber = CheckEvaluationContext.EvaluateForCheck(TargetNumberExpression, checkee, trait, Type, target, customParameters);
        difficultyplusburden = CheckEvaluationContext.Constrain(difficultyplusburden, customParameters);
        double difficultyModifier = Modifiers[difficultyplusburden];
        Outcome outcome = RollAgainst(targetNumber + difficultyModifier, out List<double> rolls);

        CheckOutcome result = HandleStandardCheck(checkee, target, outcome, difficulty, trait, true, traitUseType, bonuses);

        result.CheckTemplateName = CheckTemplateName;
        result.CheckType = Type;
        result.FinalBonus = bonus;
        result.ActiveBonuses = bonuses;
        result.OriginalDifficulty = originalDifficulty;
        result.OriginalDifficultyModifier = originalModifier;
        result.FinalDifficulty = difficultyplusburden;
        result.FinalDifficultyModifier = difficultyModifier;
        result.Burden = burden;
        result.TargetNumber = targetNumber + difficultyModifier;
        result.Rolls = rolls;

        return result;
    }

    #endregion
}

public static class StandardCheckExtensions
{
    public static Difficulty ApplyBonus(this Difficulty difficulty, double bonus)
    {
        return difficulty.StageDown((int)(bonus / StandardCheck.BonusesPerDifficultyLevel));
    }
}
