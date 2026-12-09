using MudSharp.Body.Traits.Improvement;
using MudSharp.Database;
using MudSharp.Logging;
using MudSharp.RPG.Checks;

namespace MudSharp.Body.Traits.Subtypes;

public class TheoreticalSkill : Trait
{
    public TheoreticalSkill(TheoreticalSkillDefinition definition, double value, IHaveTraits owner)
    {
        _definition = definition;
        _value = value;
        PracticalValue = value;
        TheoreticalValue = value;
        _owner = owner;
    }

    public TheoreticalSkill(TheoreticalSkillDefinition defintion, MudSharp.Models.Trait trait, IHaveTraits owner)
        : base(trait, owner)
    {
        _definition = defintion;
        PracticalValue = trait.Value;
        TheoreticalValue = trait.AdditionalValue;
    }

    #region Overrides of Item

    protected IImprovementModel Improver => _definition.Improver;

    #endregion

    #region Overrides of Trait

    public double PracticalValue { get; private set; }

    public double TheoreticalValue { get; private set; }

    internal bool ApplyTheoryLesson(double gain, double ceiling)
    {
        if (!double.IsFinite(gain) || gain <= 0.0 || TheoreticalValue >= ceiling)
        {
            return false;
        }

        double oldValue = Value;
        TheoreticalValue = Math.Min(TheoreticalValue + gain, ceiling);

        Changed = true;
        if (oldValue != Value)
        {
            TraitChanged(oldValue, Value);
        }

        return true;
    }

    private readonly TheoreticalSkillDefinition _definition;
    public override ITraitDefinition Definition => _definition;
    public override double MaxValue => _definition.Cap?.Evaluate(Owner) ?? base.MaxValue;

    public override double Value
    {
        get
        {
            return _definition.ValueExpression.EvaluateDoubleWith(("theory", TheoreticalValue),
                ("practical", PracticalValue));
        }
        set
        {
            double oldValue = Value;
            PracticalValue = value;
            TheoreticalValue = value;
            TraitChanged(oldValue, Value);
            Changed = true;
        }
    }

    public override bool TraitUsed(IHaveTraits user, Outcome result, Difficulty difficulty, TraitUseType usetype, IEnumerable<Tuple<string, double>> bonuses)
    {
        using var learning = CheckLearningScope.EnterIfNeeded(user);
        if (!CheckLearningScope.CanContinue(user)) return false;
        Gameworld.LogManager.CustomLogEntry(LogEntryType.SkillUse, user, Definition, result, difficulty, usetype, bonuses);
        double oldValue = Value;
        var improvement = usetype is TraitUseType.Practical or TraitUseType.Theoretical
            ? Improver.GetImprovement(user, this, difficulty, result, usetype) : 0.0;
        if (!CheckLearningScope.CanContinue(user)) return false;
        switch (usetype)
        {
            case TraitUseType.Practical:
                PracticalValue += improvement;
                break;
            case TraitUseType.Theoretical:
                TheoreticalValue += improvement;
                break;
        }

        Changed = true;
        TraitChanged(oldValue, Value);
        return oldValue != Value;
    }

    public override void Save()
    {
        if (Owner == null || Definition == null)
        {
            Changed = false;
            return;
        }

        if (Definition.OwnerScope == TraitOwnerScope.Character && Owner is MudSharp.Character.ICharacter character)
        {
            var ownerIdentityId = MudSharp.Character.CharacterInstanceIdentityComparer.IdentityId(character);
            Models.CharacterTrait dbcharactertrait = FMDB.Context.CharacterTraits.Find(ownerIdentityId, Definition.Id);
            if (dbcharactertrait is null)
            {
                dbcharactertrait = new Models.CharacterTrait
                {
                    CharacterId = ownerIdentityId,
                    TraitDefinitionId = Definition.Id,
                    Value = 0.0,
                    AdditionalValue = 0.0
                };
                FMDB.Context.CharacterTraits.Add(dbcharactertrait);
            }

            dbcharactertrait.Value = PracticalValue;
            dbcharactertrait.AdditionalValue = TheoreticalValue;
            Changed = false;
            return;
        }

        Models.Trait dbtrait = FMDB.Context.Traits.Find(_owner.Id, Definition.Id);
        if (dbtrait is null)
        {
            dbtrait = new Models.Trait
            {
                BodyId = Owner.Id,
                TraitDefinitionId = Definition.Id,
                Value = 0.0,
                AdditionalValue = 0.0
            };
            FMDB.Context.Traits.Add(dbtrait);
        }
        dbtrait.Value = PracticalValue;
        dbtrait.AdditionalValue = TheoreticalValue;
        Changed = false;
    }

    #endregion
}
