using ExpressionEngine;

namespace MudSharp.Body.Traits.Subtypes;

public class TheoreticalSkillDefinition : SkillDefinition, ITheoreticalSkillDefinition
{
    public TheoreticalSkillDefinition(MudSharp.Models.TraitDefinition trait, IFuturemud game) : base(trait, game)
    {
        ValueExpression = new Expression(trait.ValueExpression);
    }

    #region Overrides of TraitDefinition

    public override TraitType TraitType => TraitType.Skill;

    protected override TraitType PersistedTraitType => TraitType.TheoreticalSkill;

    public override ITrait LoadTrait(MudSharp.Models.Trait trait, IHaveTraits owner)
    {
        return new TheoreticalSkill(this, trait, owner);
    }

    protected override ITrait NewTraitBeforeInsert(IHaveTraits owner, double value)
    {
        return new TheoreticalSkill(this, value, owner);
    }

    #endregion

    #region Implementation of ITheoreticalSkillDefinition

    public Expression ValueExpression { get; set; }

    #endregion
}
