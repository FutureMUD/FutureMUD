using MudSharp.Body;
using MudSharp.Body.PartProtos;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.RPG.Checks;

namespace MudSharp.Health.Infections;

public abstract class Infection : LateInitialisingItem, IInfection
{
    public sealed override string FrameworkItemType => "Infection";
    protected double _intensity;
	private bool _active;
	private bool _initialisationQueued;
	private bool _deleted;

    protected Infection(Difficulty virulenceDifficulty, double intensity, IBody owner, IWound wound,
        IBodypart bodypart, double virulence)
    {
        Gameworld = owner.Gameworld;
        VirulenceDifficulty = virulenceDifficulty;
        _intensity = intensity;
        Owner = owner;
        Wound = wound;
        Bodypart = bodypart;
        Virulence = virulence;
    }

    protected Infection(MudSharp.Models.Infection infection, IBody owner, IWound wound, IBodypart bodypart)
    {
        Gameworld = owner.Gameworld;
        _id = infection.Id;
        IdInitialised = true;
        Owner = owner;
        Wound = wound;
        Bodypart = bodypart;
        VirulenceDifficulty = (Difficulty)infection.Virulence;
        Virulence = infection.VirulenceMultiplier <= 0.0 ? 1.0 : infection.VirulenceMultiplier;
        _intensity = infection.Intensity;
        _immunity = infection.Immunity;
    }

    public IBody Owner { get; set; }

	// A candidate is inert until its body or wound actually takes ownership.
	internal void Activate()
	{
		if (_active || _deleted)
		{
			return;
		}

		_active = true;
		if (!IdInitialised && !_initialisationQueued)
		{
			_initialisationQueued = true;
			Gameworld.SaveManager.AddInitialisation(this);
		}

		HandleInfectionSideEffects();
	}

	internal void Suspend()
	{
		if (!_active)
		{
			return;
		}

		_active = false;
		RemoveInfectionSideEffects();
	}

	protected virtual void RemoveInfectionSideEffects()
	{
	}

    public void Delete()
    {
		if (_deleted)
		{
			return;
		}

		Suspend();
        Changed = false;
        OnDelete();
        Gameworld.SaveManager.Abort(this);
		if (_id == 0)
		{
			_deleted = true;
			return;
		}

        using (new FMDB())
        {
            if (_id != 0)
            {
                Models.Infection infection = FMDB.Context.Infections.Find(Id);
                if (infection != null)
                {
                    FMDB.Context.Infections.Remove(infection);
                    FMDB.Context.SaveChanges();
                }
            }
        }
		_deleted = true;
    }

    public override void Save()
    {
        Models.Infection dbitem = FMDB.Context.Infections.Find(Id);
        if (dbitem != null)
        {
            dbitem.OwnerId = Owner.Id;
            dbitem.BodypartId = Bodypart?.Id;
            dbitem.Wound = FMDB.Context.Wounds.Find(Wound?.Id ?? 0);
            dbitem.Virulence = (int)VirulenceDifficulty;
            dbitem.VirulenceMultiplier = Virulence;
            dbitem.Intensity = Intensity;
            dbitem.Immunity = Immunity;
            dbitem.ExtraInformation = SaveExtraInformation();
        }

        Changed = false;
    }

    protected virtual string SaveExtraInformation() => null;

    public abstract InfectionType InfectionType { get; }
    public abstract InfectionStage InfectionStage { get; set; }
    public IWound Wound { get; set; }
    public IBodypart Bodypart { get; set; }

    public void RemapTo(IBody newOwner, IWound newWound, IBodypart newBodypart)
    {
		var reactivate = _active;
		Suspend();
		Owner = newOwner;
		Wound = newWound;
		Bodypart = newBodypart;
		Changed = true;
		if (reactivate && newOwner is not null)
		{
			Activate();
		}
    }

    public double Intensity
    {
        get => _intensity;
        set
        {
			_intensity = value;
			if (_active || IdInitialised)
			{
				Changed = true;
			}
        }
    }

    private double _immunity;

    public double Immunity
    {
        get => _immunity;
        set
        {
			_immunity = value;
			if (_active || IdInitialised)
			{
				Changed = true;
			}
        }
    }

    public double Virulence { get; protected set; }

    public Difficulty VirulenceDifficulty { get; set; }

    public abstract double Pain { get; }

    public virtual void InfectionTick()
    {
        if (Immunity >= 1.0)
        {
            double old = Intensity;
            Intensity -= Gameworld.GetStaticDouble("InfectionIntensityLossPerTickOnceImmune");
            UpdateInfectionStage(old);
            HandleInfectionSideEffects();
            return;
        }

        ICheck check = Gameworld.GetCheck(CheckType.InfectionHeartbeat);
        double externalBonus = 0.0;
        // Antibiotic effects
        externalBonus +=
            Owner.CombinedEffectsOfType<IInfectionResistanceEffect>()
                 .Where(x => x.Applies() && x.AppliesToType(InfectionType))
                 .Select(x => x.InfectionResistanceBonus)
                 .DefaultIfEmpty(0)
                 .Sum() +
            Owner.CombinedEffectsOfType<IImmuneBonusEffect>()
                 .Where(x => x.Applies())
                 .Select(x => x.ImmuneBonus)
                 .DefaultIfEmpty(0)
                 .Sum();

        // Having a damaged spleen or liver hurts immunity
        double spleenFunction = Owner.OrganFunction<SpleenProto>();
        if (spleenFunction < 1.0)
        {
            externalBonus += (1.0 - spleenFunction) * Gameworld.GetStaticDouble("InfectionBonusPerSpleenFunction");
        }

        double liverFunction = Owner.OrganFunction<LiverProto>();
        if (liverFunction < 1.0)
        {
            externalBonus += (1.0 - liverFunction) * Gameworld.GetStaticDouble("InfectionBonusPerLiverFunction");
        }

        // Resting and Sleeping helps the immune system
        Difficulty checkDifficulty = VirulenceDifficulty;
        if (Owner.Actor.PositionState.CompareTo(PositionLounging.Instance) != PositionHeightComparison.Higher)
        {
            checkDifficulty = checkDifficulty.StageDown(1);
        }

        if (Owner.Actor.State.HasFlag(CharacterState.Sleeping))
        {
            checkDifficulty = checkDifficulty.StageDown(1);
        }

        CheckOutcome result = check.Check(Owner.Actor, checkDifficulty, default(ICharacter), null, externalBonus);

        Immunity += result.SuccessDegrees() * Gameworld.GetStaticDouble("ImmunityGainPerSuccess");
        double oldIntensity = Intensity;
        Intensity += Gameworld.GetStaticDouble("InfectionIntensityGainPerTick") * Virulence *
                     GetIntensityGainMultiplier();
        UpdateInfectionStage(oldIntensity);
        HandleInfectionSideEffects();

        if (InfectionIsDamaging())
        {
            Owner.SufferDamage(GetInfectionDamage());
        }

        if (InfectionCanSpread())
        {
            ICheck spreadCheck = Gameworld.GetCheck(CheckType.InfectionSpread);
            CheckOutcome spreadResult = spreadCheck.Check(Owner.Actor, checkDifficulty, default(ICharacter), null,
                externalBonus + Owner.ImmuneFatigueBonus);
            if (spreadResult.IsPass())
            {
                return;
            }

            Spread(spreadResult);
        }
    }

    public override object DatabaseInsert()
    {
        Models.Infection dbitem = new();
        FMDB.Context.Infections.Add(dbitem);
        dbitem.OwnerId = Owner.Id;
        dbitem.BodypartId = Bodypart?.Id;
        dbitem.Wound = FMDB.Context.Wounds.Find(Wound?.Id ?? 0);
        dbitem.Virulence = (int)VirulenceDifficulty;
        dbitem.VirulenceMultiplier = Virulence;
        dbitem.Intensity = Intensity;
        dbitem.InfectionType = (int)InfectionType;
        dbitem.Immunity = Immunity;
        dbitem.ExtraInformation = SaveExtraInformation();
        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        Models.Infection item = (MudSharp.Models.Infection)dbitem;
        _id = item.Id;
    }

    public static IInfection LoadNewInfection(InfectionType type, Difficulty virulenceDifficulty, double intensity,
        IBody owner, IWound wound, IBodypart bodypart, double virulence)
    {
        switch (type)
        {
            case InfectionType.Simple:
                return new SimpleInfection(virulenceDifficulty, intensity, owner, wound, bodypart, virulence);
            case InfectionType.Necrotic:
                return new NecroticInfection(virulenceDifficulty, intensity, owner, wound, bodypart, virulence);
            case InfectionType.Infectious:
                return new InfectiousInfection(virulenceDifficulty, intensity, owner, wound, bodypart, virulence);
            case InfectionType.Gangrene:
                return new Gangrene(virulenceDifficulty, intensity, owner, wound, bodypart, virulence);
            case InfectionType.FungalGrowth:
                return new FungalInfection(virulenceDifficulty, intensity, owner, wound, bodypart, virulence);
            case InfectionType.SownSickness:
                return new SownSicknessInfection(virulenceDifficulty, intensity, owner, wound, bodypart, virulence);
        }

        throw new ApplicationException("Unknown Infection Type");
    }

    public static IInfection LoadInfection(MudSharp.Models.Infection infection, IBody body)
    {
		var wound = infection.WoundId is { } woundId ? body.Wounds.FirstOrDefault(x => x.Id == woundId) : null;
		var part = infection.BodypartId is { } partId
			? body.Bodyparts.Concat(body.Organs).Concat(body.Bones).FirstOrDefault(x => x.Id == partId)
			: null;
		return LoadInfection(infection, body, wound, part);
	}

	internal static IInfection LoadInfection(MudSharp.Models.Infection infection, IBody body, IWound wound, IBodypart bodypart)
	{
		// Missing explicit targets must never fall through to a whole-body infection.
		if (infection.SeveredItemId.HasValue || infection.WoundId != wound?.Id || infection.BodypartId != bodypart?.Id ||
		    wound is not null && (wound.Infection is not null || wound.Bodypart?.Id != infection.BodypartId) ||
		    (InfectionType)infection.InfectionType == InfectionType.Configured && (wound is not null || bodypart is not null))
		{
			return null;
		}

        switch ((InfectionType)infection.InfectionType)
        {
            case InfectionType.Configured:
                return new ConfiguredInfection(infection, body);
            case InfectionType.Simple:
                return new SimpleInfection(infection, body, wound, bodypart);
            case InfectionType.Necrotic:
                return new NecroticInfection(infection, body, wound, bodypart);
            case InfectionType.Infectious:
                return new InfectiousInfection(infection, body, wound, bodypart);
            case InfectionType.Gangrene:
                return new Gangrene(infection, body, wound, bodypart);
            case InfectionType.FungalGrowth:
                return new FungalInfection(infection, body, wound, bodypart);
            case InfectionType.SownSickness:
                return new SownSicknessInfection(infection, body, wound, bodypart);
        }

        throw new ApplicationException("Unknown Infection Type");
    }

    //Return true if the infection is due to be cleared out due to being healed enough to go away.
    public virtual bool InfectionHealed()
    {
        return Immunity >= 1.0 && InfectionStage == InfectionStage.StageZero;
    }

    //Call anytime the Intensity is changed
    //Returns true if the stage changed
    protected abstract bool UpdateInfectionStage(double oldIntensity);

    //Call anytime the Stage is changed
    protected abstract void SendIntensityMessage(bool improving);

    //Call to get a wound tag to append to infected wounds
    public abstract string WoundTag(WoundExaminationType examType, Outcome outcome);

    public abstract bool InfectionIsDamaging();
    public abstract bool InfectionCanSpread();
    public abstract IDamage GetInfectionDamage();

    protected virtual double GetIntensityGainMultiplier()
    {
        return 1.0;
    }

    protected virtual void HandleInfectionSideEffects()
    {
    }

    protected virtual void OnDelete()
    {
    }

    protected InfectionStage DetermineStandardStage(double intensity)
    {
        if (intensity < Gameworld.GetStaticDouble("InfectionStageZeroUpperThreshold"))
        {
            return InfectionStage.StageZero;
        }

        if (intensity < Gameworld.GetStaticDouble("InfectionStageOneUpperThreshold"))
        {
            return InfectionStage.StageOne;
        }

        if (intensity < Gameworld.GetStaticDouble("InfectionStageTwoUpperThreshold"))
        {
            return InfectionStage.StageTwo;
        }

        if (intensity < Gameworld.GetStaticDouble("InfectionStageThreeUpperThreshold"))
        {
            return InfectionStage.StageThree;
        }

        if (intensity < Gameworld.GetStaticDouble("InfectionStageFourUpperThreshold"))
        {
            return InfectionStage.StageFour;
        }

        if (intensity < Gameworld.GetStaticDouble("InfectionStageFiveUpperThreshold"))
        {
            return InfectionStage.StageFive;
        }

        return InfectionStage.StageSix;
    }

    protected virtual IInfection CreateSpreadInfection(IBody owner, IWound wound, IBodypart bodypart,
        double? intensity = null)
    {
        return LoadNewInfection(InfectionType, VirulenceDifficulty,
            intensity ?? Gameworld.GetStaticDouble("BaseInfectionInitialIntensity"), owner, wound, bodypart,
            Virulence);
    }

    public virtual void Spread(Outcome outcome)
    {
        if (Wound == null)
        {
            if (Bodypart == null)
            {
                SpreadFromBody(outcome);
                return;
            }

            if (Bodypart is IOrganProto)
            {
                SpreadFromOrgan(outcome);
                return;
            }

            SpreadFromBodypart(outcome);
            return;
        }

        SpreadFromWound(outcome);
    }

    protected virtual void SpreadFromWound(Outcome outcome)
    {
        switch (outcome)
        {
            case Outcome.MajorFail:
                // Could spread to the whole body
                if (!Owner.PartInfections.Any(x => x.Bodypart == null && x.InfectionType == InfectionType))
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, null));
                    return;
                }

                goto case Outcome.Fail;
            case Outcome.Fail:
                // Check parent bodypart first
                if (!Owner.PartInfections.Any(x => x.Bodypart == Wound.Bodypart && x.InfectionType == InfectionType))
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, Wound.Bodypart));
                    return;
                }

                goto case Outcome.MinorFail;
            case Outcome.MinorFail:
                // Then check wounds on the same bodypart
                IWound wound =
                    Owner.Wounds.Where(x => x.Bodypart == Wound.Bodypart && x.EligableForInfection())
                         .GetRandomElement();
                if (wound != null)
                {
                    wound.Infection = CreateSpreadInfection(Owner, wound, Wound.Bodypart);
                    return;
                }

                // Check wounds on the same limb next
                wound =
                    Owner.GetWoundsForLimb(Owner.GetLimbFor(Wound.Bodypart))
                         .Where(x => x.EligableForInfection())
                         .GetRandomElement();
                if (wound != null)
                {
                    wound.Infection = CreateSpreadInfection(Owner, wound, wound.Bodypart);
                    return;
                }

                // Any wound is up for grabs finally
                wound = Owner.Wounds.Where(x => x.EligableForInfection()).GetRandomElement();
                if (wound != null)
                {
                    wound.Infection = CreateSpreadInfection(Owner, wound, wound.Bodypart);
                    return;
                }

                return;
        }
    }

    protected virtual void SpreadFromBodypart(Outcome outcome)
    {
        switch (outcome)
        {
            case Outcome.MajorFail:
                // Could spread to the whole body
                if (!Owner.PartInfections.Any(x => x.Bodypart == null && x.InfectionType == InfectionType))
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, null));
                    return;
                }

                // Could spread to any organ
                IOrganProto organ =
                    Owner.Organs
                         .Where(x => Owner.PartInfections.All(y => y.Bodypart != x))
                         .GetWeightedRandom(x =>
                             x.RelativeInfectability *
                             (Bodypart.Organs.Contains(x)
                                 ? Gameworld.GetStaticDouble("InfectionSameBodypartOrganSpreadWeightMultiplier")
                                 : 1));
                if (organ == null)
                {
                    goto case Outcome.MinorFail;
                }

                Owner.AddInfection(CreateSpreadInfection(Owner, null, organ));
                return;
            case Outcome.Fail:
                // Spreads to organs on the same bodypart
                organ = Bodypart.OrganInfo
                                .Select(x => x.Key)
								.Where(Owner.Organs.Contains)
                                .Where(x => !Owner.PartInfections.Any(y => y.Bodypart == x && y.InfectionType == InfectionType))
                                .GetWeightedRandom(x => x.RelativeInfectability);
                if (organ == null)
                {
                    goto case Outcome.MinorFail;
                }

                Owner.AddInfection(CreateSpreadInfection(Owner, null, organ));
                return;
            case Outcome.MinorFail:
                // Check adjacent bodyparts first
                IBodypart bodypart = Owner.Bodyparts
                                    .Where(x => x.UpstreamConnection?.CountsAs(Bodypart) == true ||
                                                Bodypart.UpstreamConnection?.CountsAs(x) == true)
                                    .Where(x => Owner.PartInfections.All(y => y.Bodypart != x || y.InfectionType != InfectionType))
                                    .GetRandomElement();
                if (bodypart != null)
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, bodypart));
                    return;
                }

                // Then check wounds on the same bodypart
                IWound wound =
                    Owner.Wounds.Where(x => x.Bodypart == Bodypart && x.EligableForInfection()).GetRandomElement();
                if (wound != null)
                {
                    wound.Infection = CreateSpreadInfection(Owner, wound, Bodypart);
                    return;
                }

                // Check wounds on the same limb next
                wound =
                    Owner.GetWoundsForLimb(Owner.GetLimbFor(Bodypart))
                         .Where(x => x.EligableForInfection())
                         .GetRandomElement();
                if (wound != null)
                {
                    wound.Infection = CreateSpreadInfection(Owner, wound, wound.Bodypart);
                    return;
                }

                // Any wound is up for grabs finally
                wound = Owner.Wounds.Where(x => x.EligableForInfection()).GetRandomElement();
                if (wound != null)
                {
                    wound.Infection = CreateSpreadInfection(Owner, wound, wound.Bodypart);
                    return;
                }

                break;
        }
    }

    protected virtual void SpreadFromOrgan(Outcome outcome)
    {
        switch (outcome)
        {
            case Outcome.MajorFail:
                // Could spread to the whole body
                if (!Owner.PartInfections.Any(x => x.Bodypart == null && x.InfectionType == InfectionType))
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, null));
                    return;
                }

                // Could spread to any organ
                IOrganProto organ =
                    Owner.Organs
                         .Where(x => Owner.PartInfections.All(y => y.Bodypart != x))
                         .GetWeightedRandom(x => x.RelativeInfectability);
                if (organ == null)
                {
                    goto case Outcome.MinorFail;
                }

                Owner.AddInfection(CreateSpreadInfection(Owner, null, organ));
                return;
            case Outcome.Fail:
                // Spreads to organs on the same bodypart
                organ = Owner.Bodyparts.Where(x => x.OrganInfo.Any(y => y.Key.CountsAs(Bodypart)))
                             .SelectMany(x => x.OrganInfo)
                             .Select(x => x.Key)
                             .Distinct()
							 .Where(x => x != Bodypart && Owner.Organs.Contains(x))
							 .Where(x => Owner.PartInfections.All(y => y.Bodypart != x || y.InfectionType != InfectionType))
                             .GetWeightedRandom(x => x.RelativeInfectability);
                if (organ == null)
                {
                    goto case Outcome.MinorFail;
                }

                Owner.AddInfection(CreateSpreadInfection(Owner, null, organ));
                return;
            case Outcome.MinorFail:
                // Spread to parent bodypart first
                IBodypart bodypart = Owner.Bodyparts.Where(x => x.OrganInfo.Any(y => y.Key.CountsAs(Bodypart)))
                                    .Where(x => Owner.PartInfections.All(y => y.Bodypart != x || y.InfectionType != InfectionType))
                                    .GetRandomElement();
                if (bodypart != null)
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, bodypart));
                    return;
                }

                // Spread to a bodypart on the same limb as a parent
                bodypart = Owner.Bodyparts.Where(x => x.OrganInfo.Any(y => y.Key.CountsAs(Bodypart)))
                                .Select(x => Owner.GetLimbFor(x))
                                .Distinct()
                                .SelectMany(x => Owner.BodypartsForLimb(x))
                                .Distinct()
                                .Where(x => Owner.PartInfections.All(y => y.Bodypart != x || y.InfectionType != InfectionType))
                                .GetRandomElement();
                if (bodypart != null)
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, bodypart));
                    return;
                }

                // They're pretty heavily infected as it is
                return;
        }
    }

    protected virtual void SpreadFromBody(Outcome outcome)
    {
        switch (outcome)
        {
            case Outcome.MajorFail:
            case Outcome.Fail:
                // Could spread to any organ
                IOrganProto organ =
                    Owner.Organs
                         .Where(x => Owner.PartInfections.All(y => y.Bodypart != x || y.InfectionType != InfectionType))
                         .GetWeightedRandom(x => x.RelativeInfectability);
                if (organ == null)
                {
                    goto case Outcome.MinorFail;
                }

                Owner.AddInfection(CreateSpreadInfection(Owner, null, organ));
                return;
            case Outcome.MinorFail:
                // Could spread to any bodypart
                IBodypart bodypart = Owner.Bodyparts.Where(x => Owner.PartInfections.All(y => y.Bodypart != x || y.InfectionType != InfectionType))
                                    .GetRandomElement();
                if (bodypart != null)
                {
                    Owner.AddInfection(CreateSpreadInfection(Owner, null, bodypart));
                }

                return;
        }
    }
}
