using ExpressionEngine;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Character.Heritage;
using MudSharp.Communication.Language;
using MudSharp.Database;
using MudSharp.Form.Characteristics;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.Work.Projects.Impacts;
using CharacteristicValue = MudSharp.Form.Characteristics.CharacteristicValue;

namespace MudSharp.Character;

public partial class Character
{
    #region IUseTools Members

    public Difficulty GetDifficultyForTool(IGameItem tool, Difficulty baseDifficulty)
    {
        Difficulty difficulty = baseDifficulty;
        // Penalty for off-handedness
        if (!tool.DesignedForOffhandUse)
        {
            IBodypart loc = Body.HoldOrWieldLocFor(tool);
            if (loc != null && !Merits.OfType<IAmbidextrousMerit>().Any(x => x.Applies(this)) &&
                ((Handedness.LeftRightOnly() != loc.Alignment.LeftRightOnly() &&
                  Handedness.LeftRightOnly() != Alignment.Irrelevant) ||
                 (Handedness.FrontRearOnly() != loc.Alignment.FrontRearOnly() &&
                  Handedness.FrontRearOnly() != Alignment.Irrelevant)
                ))
            {
                difficulty = difficulty.StageUp(Gameworld.GetStaticInt("NonDominantHandToolDifficultyPenalty"));
            }
        }

        return difficulty;
    }

    #endregion

    #region IPerceivableHaveTraits Members

    private static Expression _overworkExpression;

    private static Expression OverworkExpression
    {
        get
        {
            if (_overworkExpression is null)
            {
                _overworkExpression =
                    new Expression(Futuremud.Games.First().GetStaticConfiguration("OverworkExpression"));
            }

            return _overworkExpression;
        }
    }

    public double GetCurrentBonusLevel()
    {
        // TODO - things that affect current bonus level
        return Body.GetCurrentBonusLevel()
               + OverworkExpression.EvaluateDoubleWith(("workload", ActiveJobs.Sum(x => x.FullTimeEquivalentRatio)))
            ;
    }

    public double GetPhysicalBonusLevel()
    {
        return Body.GetPhysicalBonusLevel()
            // TODO - what else?
            ;
    }

    #endregion IPerceivableHaveTraits Members

    #region IHaveMerits Members

    private bool _meritsChanged;

    public bool MeritsChanged
    {
        get => _meritsChanged;
        set
        {
            if (!_meritsChanged && value)
            {
                Changed = true;
            }

            _meritsChanged = value;
        }
    }

    private void SaveMerits(MudSharp.Models.Character character)
    {
        ICollection<PerceiverMerit> characterMerits = character.PerceiverMerits;
        List<PerceiverMerit> meritsToRemove =
            characterMerits.Where(x => _merits.All(y => y.Id != x.MeritId))
                           .ToList();
        FMDB.Context.PerceiverMerits.RemoveRange(meritsToRemove);
        List<PerceiverMerit> meritsToAdd = new();
        foreach (IMerit merit in _merits.Where(merit => characterMerits.All(x => x.MeritId != merit.Id)))
        {
            PerceiverMerit newMerit = new()
            {
                Character = character,
                MeritId = merit.Id
            };
            meritsToAdd.Add(newMerit);
        }

        if (meritsToAdd.Any())
        {
            FMDB.Context.PerceiverMerits.AddRange(meritsToAdd);
        }

        FMDB.Context.SaveChanges();
        _meritsChanged = false;
    }

    private readonly List<IMerit> _merits = new();
    public IEnumerable<IMerit> ExplicitMerits => _merits;
	public IEnumerable<IMerit> Merits
	{
		get
		{
			var inherited = Body?.Merits ?? Enumerable.Empty<IMerit>();
			if (_merits.Count == 0 && inherited.TryGetNonEnumeratedCount(out var count) && count == 0)
				return Array.Empty<IMerit>();
			return _merits.Concat(inherited).DistinctBy(x => x.Id);
		}
	}

    public bool AddMerit(IMerit merit)
    {
		PhysiologyMeritEffects.SettleBeforeMeritChange(Gameworld, merit);
        if (merit == null || Merits.Contains(merit) || merit.MeritScope != MeritScope.Character ||
            merit is IMarketMemoryMerit && Merits.OfType<IMarketMemoryMerit>().Any())
        {
            return false;
        }

		_merits.Add(merit);
		if (merit is IAdditionalBodyFormMerit bodyFormMerit)
		{
			EnsureProvisionedFormFromMerit(bodyFormMerit);
			RefreshForcedTransformationHeartbeatRegistration();
			ReevaluateForcedBodyTransformation();
		}

		MeritsChanged = true;
		if (merit is IMagicCapabilityMerit) CheckResources();
		if (merit is ITraitBonusMerit) Gameworld.MagicCasting?.NotifyCapacityChange(this);
		return true;
    }

    public bool RemoveMerit(IMerit merit)
    {
		PhysiologyMeritEffects.SettleBeforeMeritChange(Gameworld, merit);
        if (merit == null || !_merits.Contains(merit))
        {
            return false;
		}

		_merits.Remove(merit);
		if (merit is IAdditionalBodyFormMerit)
		{
			RefreshForcedTransformationHeartbeatRegistration();
			ReevaluateForcedBodyTransformation();
		}

		MeritsChanged = true;
		if (merit is IMagicCapabilityMerit) CheckResources();
		if (merit is ITraitBonusMerit) Gameworld.MagicCasting?.NotifyCapacityChange(this);
		return true;
	}

    #endregion

    #region IHaveCharacteristics Members

    public IEnumerable<ICharacteristicDefinition> CharacteristicDefinitions => Body.CharacteristicDefinitions;

    public IEnumerable<ICharacteristicValue> RawCharacteristicValues => Body.RawCharacteristicValues;

    public IEnumerable<(ICharacteristicDefinition Definition, ICharacteristicValue Value)> RawCharacteristics =>
        Body.RawCharacteristics;

    public ICharacteristicValue GetCharacteristic(string type, IPerceiver voyeur)
    {
        return Body.GetCharacteristic(type, voyeur);
    }

    public ICharacteristicValue GetCharacteristic(ICharacteristicDefinition type, IPerceiver voyeur)
    {
        return Body.GetCharacteristic(type, voyeur);
    }

    public void SetCharacteristic(ICharacteristicDefinition type, ICharacteristicValue value)
    {
        Body.SetCharacteristic(type, value);
    }

    public string DescribeCharacteristic(ICharacteristicDefinition definition, IPerceiver voyeur,
        CharacteristicDescriptionType type = CharacteristicDescriptionType.Normal)
    {
        return Body.DescribeCharacteristic(definition, voyeur, type);
    }

    public string DescribeCharacteristic(string type, IPerceiver voyeur)
    {
        return Body.DescribeCharacteristic(type, voyeur);
    }

    public IObscureCharacteristics GetObscurer(ICharacteristicDefinition type, IPerceiver voyeur)
    {
        return Body.GetObscurer(type, voyeur);
    }

    public Tuple<ICharacteristicDefinition, CharacteristicDescriptionType> GetCharacteristicDefinition(
        string pattern)
    {
        return Body.GetCharacteristicDefinition(pattern);
    }

    public void ExpireDefinition(ICharacteristicDefinition definition)
    {
        Body.ExpireDefinition(definition);
    }

    public void RecalculateCharacteristicsDueToExternalChange()
    {
        Body.RecalculateCharacteristicsDueToExternalChange();
    }

    #endregion

    #region IHaveTraits Members

    private readonly List<ITrait> _characterTraits = new();
	private Character CanonicalTraitOwner => Identity?.PrimaryInstance as Character ?? this;

    public bool AddTrait(ITraitDefinition trait, double value)
    {
		if (trait.OwnerScope == TraitOwnerScope.Character && !ReferenceEquals(CanonicalTraitOwner, this)) return CanonicalTraitOwner.AddTrait(trait, value);
        if (trait.OwnerScope == TraitOwnerScope.Body)
        {
            return Body.AddTrait(trait, value);
        }

        if (_characterTraits.Any(x => x.Definition == trait))
        {
            return false;
        }

		var bonusClaims = EffectsOfType<MudSharp.Effects.Concrete.RoleSkillBonusClaims>().SingleOrDefault();
		var opening = bonusClaims?.Opening(trait.Id, value) ?? value;
        _characterTraits.Add(trait.NewTrait(this, opening));
		bonusClaims?.Consume(trait.Id);
        Changed = true;
		foreach (ILanguage language in Gameworld.Languages.Where(x => x.LinkedTrait == trait))
		{
			foreach (var instance in Identity?.Instances ?? [this]) instance.LearnLanguage(language);
		}
		foreach (var language in Gameworld.SignedLanguages.Where(x => x.LinkedTrait == trait))
		{
			foreach (var instance in Identity?.Instances ?? [this]) instance.LearnSignedLanguage(language);
		}

        return true;
    }

    public bool RemoveTrait(ITraitDefinition trait)
    {
		if (trait.OwnerScope == TraitOwnerScope.Character && !ReferenceEquals(CanonicalTraitOwner, this)) return CanonicalTraitOwner.RemoveTrait(trait);
        if (trait.OwnerScope == TraitOwnerScope.Body)
        {
            return Body.RemoveTrait(trait);
        }

        if (_characterTraits.All(x => x.Definition != trait))
        {
            return false;
        }

        _characterTraits.RemoveAll(x => x.Definition == trait);
        Changed = true;
		foreach (ILanguage language in Languages.Where(x => x.LinkedTrait == trait).ToList())
		{
			foreach (var instance in Identity?.Instances ?? [this]) instance.ForgetLanguage(language);
		}
		foreach (var language in SignedLanguages.Where(x => x.LinkedTrait == trait).ToList())
		{
			foreach (var instance in Identity?.Instances ?? [this]) instance.ForgetSignedLanguage(language);
		}

        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            Models.CharacterTrait dbtrait = FMDB.Context.CharacterTraits.Find(Id, trait.Id);
            if (dbtrait != null)
            {
                FMDB.Context.CharacterTraits.Remove(dbtrait);
                FMDB.Context.SaveChanges();
            }
        }

        return true;
    }

    public bool SetTraitValue(ITraitDefinition trait, double value)
    {
		if (trait.OwnerScope == TraitOwnerScope.Character && !ReferenceEquals(CanonicalTraitOwner, this)) return CanonicalTraitOwner.SetTraitValue(trait, value);
        if (trait.OwnerScope == TraitOwnerScope.Body)
        {
            return Body.SetTraitValue(trait, value);
        }

        ITrait characterTrait = _characterTraits.FirstOrDefault(x => x.Definition == trait);
        if (characterTrait == null)
        {
            AddTrait(trait, value);
            return true;
        }

        characterTrait.Value = value;
        Changed = true;
        return true;
    }

    public double TraitValue(ITraitDefinition trait, TraitBonusContext context = TraitBonusContext.None)
    {
		if (MudSharp.Effects.Concrete.PsychicSuppressionEffect.Suppresses(this, "skill", trait.Id)) return 0;
        if (trait.OwnerScope == TraitOwnerScope.Body)
        {
            return Body.TraitValue(trait, context);
        }

        ITrait characterTrait = CanonicalTraitOwner._characterTraits.FirstOrDefault(x => x.Definition == trait);
        double baseValue = characterTrait is Skill skill ? skill.ValueFor(this) : characterTrait?.Value ?? 0.0;
        baseValue +=
            Merits.OfType<ITraitBonusMerit>().Where(x => x.Applies(this))
                  .Sum(x => x.BonusForTrait(trait, context));
        baseValue +=
            EffectsOfType<ITraitBonusEffect>()
                .Where(x => x.Applies(this))
                .Where(x => x.AppliesToTrait(characterTrait))
                .Sum(x => x.GetBonus(characterTrait));
        baseValue += MudSharp.Magic.EquippedItemBonuses.BonusFor(this, MudSharp.Magic.EquippedItemBonusKind.Trait, trait.Id);
        baseValue += Body.ExternalItems.SelectMany(x => x.GetItemTypes<IChangeTraitsInInventory>())
                              .Sum(x => x.BonusForTrait(trait, context));
        baseValue += CurrentProject.Labour?.LabourImpacts.Where(x => x.Applies(this))
                         .OfType<ILabourImpactTraits>().Sum(x => x.EffectOnTrait(characterTrait, context)) ?? 0.0;
        return baseValue;
    }

    public double TraitRawValue(ITraitDefinition trait)
    {
        if (trait.OwnerScope == TraitOwnerScope.Body) return Body.TraitRawValue(trait);
        var characterTrait = CanonicalTraitOwner._characterTraits.FirstOrDefault(x => x.Definition == trait);
        return characterTrait is Skill skill ? skill.ValueFor(this) : characterTrait?.Value ?? 0.0;
    }

    public double TraitMaxValue(ITraitDefinition trait)
    {
        return Body.TraitMaxValue(trait);
    }

    public double TraitMaxValue(ITrait trait)
    {
        return Body.TraitMaxValue(trait);
    }

    public bool HasTrait(ITraitDefinition trait)
    {
        return trait.OwnerScope == TraitOwnerScope.Body
            ? Body.HasTrait(trait)
            : CanonicalTraitOwner._characterTraits.Any(x => x.Definition == trait);
    }

    public ITrait GetTrait(ITraitDefinition definition)
    {
        return definition.OwnerScope == TraitOwnerScope.Body
            ? Body.GetTrait(definition)
            : CanonicalTraitOwner._characterTraits.FirstOrDefault(x => x.Definition == definition);
    }

    public IEnumerable<ITrait> Traits => Body.Traits;

    public string GetTraitDecorated(ITraitDefinition trait)
    {
        return Body.GetTraitDecorated(trait);
    }

    public IEnumerable<ITrait> TraitsOfType(TraitType type)
    {
        return Traits.Where(x => x.Definition.TraitType == type);
    }

    #endregion IHaveTraits Members

    #region IHaveContextualSizeCategoryMembers

    public SizeCategory SizeStanding => Body.SizeStanding;

    public SizeCategory SizeProne => Body.SizeProne;

    public SizeCategory SizeSitting => Body.SizeSitting;

    public SizeCategory CurrentContextualSize(SizeContext context)
    {
        return Body.CurrentContextualSize(context);
    }

    #endregion
}
