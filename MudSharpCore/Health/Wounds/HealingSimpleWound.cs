using MudSharp.Body;
using MudSharp.Body.Needs;
using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.Logging;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace MudSharp.Health.Wounds;

public class HealingSimpleWound : PerceivedItem, IContinuousExposureWound, IInfluenceInjuryWound
{
	public string ExposureKey { get; set; }
    private SurgicalProcedureType? _scarSurgicalProcedureType;
    private int _scarSurgeryCheckDegrees;
    private IBody _ownerBody;

    public HealingSimpleWound(IHaveWounds parent, Wound wound, IFuturemud gameworld, IBody ownerBody = null)
    {
        Gameworld = gameworld;
        _parent = parent;
        _ownerBody = ownerBody ?? (parent as ICharacter)?.Body;
        LoadFromDb(wound);
        //LoadEffects(wound.Effects);
        _internal = !(_bodypart == null || _bodypart is IExternalBodypart);
    }

    public HealingSimpleWound(IFuturemud gameworld, IHaveWounds owner, double damage, DamageType damageType,
        IBodypart bodypart, IGameItem lodged, IGameItem toolOrigin, ICharacter actorOrigin, IBody ownerBody = null)
		: this(gameworld, owner, damage, damageType, bodypart, lodged, toolOrigin, actorOrigin, ownerBody, 0.0) { }

	public HealingSimpleWound(IFuturemud gameworld, IHaveWounds owner, double damage, DamageType damageType,
		IBodypart bodypart, IGameItem lodged, IGameItem toolOrigin, ICharacter actorOrigin, IBody ownerBody, double stun)
    {
		_currentStun = double.IsFinite(stun) ? Math.Max(0.0, stun) : 0.0;
        if (owner == null)
        {
            throw new ArgumentNullException(nameof(owner));
        }
#if DEBUG
        if (bodypart == null && owner is ICharacter)
        {
            throw new ApplicationException("Character wound with no bodypart.");
        }
#endif
        Gameworld = gameworld;
        _parent = owner;
        _ownerBody = ownerBody ?? (owner as ICharacter)?.Body;
        _currentDamage = Math.Max(0.0,
            Math.Min(damage * bodypart.DamageModifier, (_ownerBody ?? CharacterParent.Body).HitpointsForBodypart(bodypart)));
        _originalDamage = _currentDamage;
        DamageType = damageType;
        _bodypart = bodypart;
        _lodged = lodged;
        _actorOriginId = MudSharp.Character.CharacterInstanceIdentityComparer.IdentityId(actorOrigin);
        _toolOriginId = toolOrigin?.Id ?? 0;
        RealTimeOfWound = RuntimeClock.UtcNow;
        BleedStatus = BleedStatus.NeverBled;
        if (actorOrigin?.Combat?.Friendly == true)
        {
            IsFriendlyWound = true;
        }

        _damageDescription = SimpleOrganicWound.GetWoundDescription(damageType, Severity);
        Gameworld.SaveManager.AddInitialisation(this);
        _internal = !(_bodypart == null || _bodypart is IExternalBodypart);
    }

    public ICharacter CharacterParent
    {
        get
        {
            if (_parent is ICharacter ch)
            {
                return ch;
            }

            return ((IGameItem)_parent).GetItemType<ISeveredBodypart>().OriginalCharacter;
        }
    }

    private bool IsNecroticDamage => DamageType == DamageType.Necrotic;

    public override void Register(IOutputHandler handler)
    {
        // Do nothing
    }

    public override string FrameworkItemType => "Wound";

    public override void Save()
    {
        Wound dbitem = FMDB.Context.Wounds.Find(Id);
        dbitem.BodyId = _ownerBody?.Id;
        dbitem.GameItemId = (Parent as IGameItem)?.Id;
        dbitem.BodypartProtoId = Bodypart?.Id;
        dbitem.CurrentDamage = CurrentDamage;
		dbitem.CurrentStun = CurrentStun;
        dbitem.OriginalDamage = OriginalDamage;
        dbitem.LodgedItem = FMDB.Context.GameItems.Find(Lodged?.Id);
        dbitem.ExtraInformation = SaveExtras();
        base.Save();
    }

    internal long? StoredActorOriginId => _actorOriginId == 0 ? null : _actorOriginId;
    internal long? StoredToolOriginId => _toolOriginId == 0 ? null : _toolOriginId;

    public string InfluenceOccurrence { get; set; }

    public string SaveExtras()
    {
        return new XElement("Definition",
			ExposureKey is null ? null : new XElement("ExposureKey", ExposureKey),
            new XElement("DamageDescription", _damageDescription),
            new XElement("BleedStatus", (int)BleedStatus),
            new XElement("Tended", (int)_tended),
            new XElement("ScarSurgicalProcedureType", _scarSurgicalProcedureType.HasValue ? (int)_scarSurgicalProcedureType.Value : -1),
            new XElement("ScarSurgeryCheckDegrees", _scarSurgeryCheckDegrees),
            new XElement("TreatmentAttempts", _unsuccessfulTreatmentAttempts),
            InfluenceOccurrence is null ? null : new XElement("InfluenceOccurrence", InfluenceOccurrence),
            new XElement("IsFriendlyWound", IsFriendlyWound)
        ).ToString();
    }

    public void Delete(bool ignoreDatabaseDeletion = false)
    {
        _noSave = true;
        Changed = false;
        Gameworld.SaveManager.Abort(this);
        Lodged?.Delete();
        if (!IdInitialised || ignoreDatabaseDeletion)
        {
            return;
        }

        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            Wound dbitem = FMDB.Context.Wounds.Find(Id);
            if (dbitem != null)
            {
                FMDB.Context.Wounds.Remove(dbitem);
                FMDB.Context.SaveChanges();
            }
        }
    }

    public bool Repairable => true;

    private double GetOfflineTendAmount()
    {
        return _tended switch
        {
            Outcome.Fail => Gameworld.GetStaticDouble("WoundOfflineTendMultiplierFail"),
            Outcome.MinorFail => Gameworld.GetStaticDouble("WoundOfflineTendMultiplierMinorFail"),
            Outcome.MinorPass => Gameworld.GetStaticDouble("WoundOfflineTendMultiplierMinorPass"),
            Outcome.Pass => Gameworld.GetStaticDouble("WoundOfflineTendMultiplierPass"),
            Outcome.MajorPass => Gameworld.GetStaticDouble("WoundOfflineTendMultiplierMajorPass"),
            _ => 1.0
        };
    }

    private double GetHealingTendAmount()
    {
        return _tended switch
        {
            Outcome.Fail => Gameworld.GetStaticDouble("WoundHealingTendMultiplierFail"),
            Outcome.MinorFail => Gameworld.GetStaticDouble("WoundHealingTendMultiplierMinorFail"),
            Outcome.MinorPass => Gameworld.GetStaticDouble("WoundHealingTendMultiplierMinorPass"),
            Outcome.Pass => Gameworld.GetStaticDouble("WoundHealingTendMultiplierPass"),
            Outcome.MajorPass => Gameworld.GetStaticDouble("WoundHealingTendMultiplierMajorPass"),
            _ => 1.0
        };
    }

    private double GetNeedHealingMultiplier(NeedsResult needStatus)
    {
        double multiplier = 1.0;
        if (needStatus.HasFlag(NeedsResult.Parched))
        {
            multiplier -= Gameworld.GetStaticDouble("WoundHealingNeedPenaltyParched");
        }
        else if (needStatus.HasFlag(NeedsResult.Thirsty))
        {
            multiplier -= Gameworld.GetStaticDouble("WoundHealingNeedPenaltyThirsty");
        }

        if (needStatus.HasFlag(NeedsResult.Starving))
        {
            multiplier -= Gameworld.GetStaticDouble("WoundHealingNeedPenaltyStarving");
        }
        else if (needStatus.HasFlag(NeedsResult.Hungry))
        {
            multiplier -= Gameworld.GetStaticDouble("WoundHealingNeedPenaltyHungry");
        }

        return multiplier;
    }

    private void RecoverOfflineStun(ICharacter ch, double amountModifier, double externalCheckBonus,
        TimeSpan timePassed)
    {
		if (!NaturalRecoveryRules.CanRecoverStun(ch)) return;
        if (CurrentStun <= 0.0)
        {
            return;
        }

        ICheck stunCheck = Gameworld.GetCheck(CheckType.StunRecoveryCheck);
        double amount =
            Math.Max(0, Parent.HealthStrategy.GetHealingTickAmount(this, Outcome.MinorPass, HealthDamageType.Stun) *
                        amountModifier * Math.Max(Gameworld.GetStaticDouble("WoundHealingMinimumTargetNumberFactor"),
                            stunCheck.TargetNumber(ch, Difficulty.Normal, null, externalBonus: externalCheckBonus) *
                            0.01) *
                        timePassed.TotalMinutes);
        CurrentStun = Math.Max(CurrentStun - amount, 0);
    }

    private void RecoverActiveStun(ICharacter ch, double amountModifier, double externalCheckBonus)
    {
		if (!NaturalRecoveryRules.CanRecoverStun(ch)) return;
        if (CurrentStun <= 0.0)
        {
            return;
        }

        ICheck stunCheck = Gameworld.GetCheck(CheckType.StunRecoveryCheck);
        CheckOutcome result = stunCheck.Check(ch, Difficulty.Normal, externalBonus: externalCheckBonus);
        if (!result.IsPass())
        {
            return;
        }

        CurrentStun =
            Math.Max(
                CurrentStun -
                Parent.HealthStrategy.GetHealingTickAmount(this, result, HealthDamageType.Stun) *
                amountModifier, 0);
    }

    private bool CanNaturalHealingProceed(ICharacter ch)
    {
        if (ch.Combat != null)
        {
            Gameworld.LogManager.CustomLogEntry(LogEntryType.HealingTick, Parent, Severity, OriginalDamage,
                CurrentDamage, CurrentPain, CurrentStun, DamageType, WoundHealingTickResult.NoHealInCombat,
                Outcome.NotTested);
            return false;
        }

        if (Lodged != null)
        {
            Gameworld.LogManager.CustomLogEntry(LogEntryType.HealingTick, Parent, Severity, OriginalDamage,
                CurrentDamage, CurrentPain, CurrentStun, DamageType, WoundHealingTickResult.NoHealLodged,
                Outcome.NotTested);
            return false;
        }

        if (ch.NeedsToBreathe && !ch.IsBreathing)
        {
            Gameworld.LogManager.CustomLogEntry(LogEntryType.HealingTick, Parent, Severity, OriginalDamage,
                CurrentDamage, CurrentPain, CurrentStun, DamageType, WoundHealingTickResult.NoHealCantBreathe,
                Outcome.NotTested);
            return false;
        }

        if (!IsNecroticDamage)
        {
            return true;
        }

        Gameworld.LogManager.CustomLogEntry(LogEntryType.HealingTick, Parent, Severity, OriginalDamage,
            CurrentDamage, CurrentPain, CurrentStun, DamageType, WoundHealingTickResult.NoHealNecrotic,
            Outcome.NotTested);
        return false;
    }

    private void HealDamageTick(ICharacter ch, double amountModifier, double externalCheckBonus)
    {
		if (!NaturalRecoveryRules.CanRecoverDamage(ch)) return;
        double multiplier = GetNeedHealingMultiplier(ch.Body.NeedsModel.Status);
        Difficulty difficulty = CanBeTreated(TreatmentType.Mend).StageUp(_tended != Outcome.None ? -1 : 0);
        if (_currentDamage <= 0 || ch.Body.CurrentExertion > ExertionLevel.Rest)
        {
            return;
        }

        ICheck healthCheck = Gameworld.GetCheck(CheckType.HealingCheck);
        CheckOutcome healthResult = healthCheck.Check(ch, difficulty, externalBonus: externalCheckBonus);
        if (!healthResult.IsPass())
        {
            return;
        }

        double healing = Parent.HealthStrategy.GetHealingTickAmount(this, healthResult, HealthDamageType.Damage) *
                      amountModifier * multiplier;
        CurrentDamage = Math.Max(_currentDamage - healing, 0);
        ch.Body.NeedsModel.FulfilNeeds(new NeedFulfiller
        {
            ThirstPoints = Gameworld.GetStaticDouble("WoundHealingThirstPointsPerDamageHundred") * CurrentDamage /
                           100,
            WaterLitres = Gameworld.GetStaticDouble("WoundHealingWaterLitresPerDamageHundred") * CurrentDamage / 100,
            SatiationPoints = Gameworld.GetStaticDouble("WoundHealingSatiationPointsPerDamageHundred") *
                              CurrentDamage / 100
        }, true);
        Gameworld.LogManager.CustomLogEntry(LogEntryType.HealingTick, Parent, Severity, OriginalDamage,
            CurrentDamage, CurrentPain, CurrentStun, DamageType, WoundHealingTickResult.Healed, healthResult,
            healing);
    }

    public void DoOfflineHealing(TimeSpan timePassed, double externalRateMultiplier, double externalCheckBonus)
    {
        if (Lodged != null || !(_parent is ICharacter ch) || IsNecroticDamage)
        {
            return;
        }

        double amountModifier = GetOfflineTendAmount() * externalRateMultiplier;
        RecoverOfflineStun(ch, amountModifier, externalCheckBonus, timePassed);
		if (!NaturalRecoveryRules.CanRecoverDamage(ch)) return;

        Difficulty difficulty = CanBeTreated(TreatmentType.Mend).StageUp(_tended != Outcome.None ? -1 : 0);
        if (_currentDamage > 0)
        {
            ICheck healthCheck = Gameworld.GetCheck(CheckType.HealingCheck);
            double amount =
                Math.Max(0,
                    Parent.HealthStrategy.GetHealingTickAmount(this, Outcome.MinorPass, HealthDamageType.Damage) *
                    amountModifier * Math.Max(Gameworld.GetStaticDouble("WoundHealingMinimumTargetNumberFactor"),
                        healthCheck.TargetNumber(ch, difficulty, null, externalBonus: externalCheckBonus) * 0.01) *
                    Gameworld.GetStaticDouble("WoundOfflineHealingRateMultiplier") *
                    timePassed.TotalMinutes);
            CurrentDamage = Math.Max(_currentDamage - amount, 0);
            // TODO - hunger and thirst?
        }
    }

    public bool EligableForInfection()
    {
        return false;
    }

    public DamageType DamageType { get; set; }

    public IInfection Infection
    {
        get => null;
        set { }
    }

    private string _damageDescription;

    public string TextForAdminWoundsCommand => "";

    #region IFutureProgVariable Implementation

    public override ProgVariableTypes Type => ProgVariableTypes.Error;

    #endregion

    public override object DatabaseInsert()
    {
        if (Parent.Id == 0)
        {
            return null;
        }

        Wound dbitem = new();
        FMDB.Context.Wounds.Add(dbitem);
        dbitem.WoundType = "HealingSimple";
        dbitem.BodyId = _ownerBody?.Id;
        dbitem.GameItemId = (Parent as IGameItem)?.Id;
        dbitem.OriginalDamage = OriginalDamage;
        dbitem.CurrentDamage = _currentDamage;
		dbitem.CurrentStun = CurrentStun;
        dbitem.DamageType = (int)DamageType;
        dbitem.BodypartProtoId = Bodypart?.Id;
        dbitem.LodgedItemId = Lodged?.Id;
        dbitem.ActorOriginId = _actorOriginId != 0 ? _actorOriginId : default(long?);
        dbitem.ToolOriginId = _toolOriginId != 0 ? _toolOriginId : default(long?);
        dbitem.RealTimeOfWound = RealTimeOfWound;
        dbitem.ExtraInformation = SaveExtras();
        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        _id = ((Wound)dbitem)?.Id ?? 0;
    }

    public override InitialisationPhase InitialisationPhase => InitialisationPhase.AfterFirstDatabaseHit;

    private void LoadFromDb(Wound wound)
    {
        _id = wound.Id;
        IdInitialised = wound.Id != 0;
        _noSave = !IdInitialised;
        _name = string.Empty;
        _currentDamage = wound.CurrentDamage;
		_currentStun = double.IsFinite(wound.CurrentStun) ? Math.Max(0.0, wound.CurrentStun) : 0.0;
        _originalDamage = wound.OriginalDamage;
        DamageType = (DamageType)wound.DamageType;
        _bodypart = Gameworld.BodypartPrototypes.Get(wound.BodypartProtoId ?? 0);
        if (wound.LodgedItemId.HasValue)
        {
            _lodged = Gameworld.TryGetItem(wound.LodgedItemId ?? 0, true);
        }

        _actorOriginId = wound.ActorOriginId ?? 0;
        _toolOriginId = wound.ToolOriginId ?? 0;
        RealTimeOfWound = wound.RealTimeOfWound;
        XElement root = XElement.Parse(wound.ExtraInformation ?? "<Empty/>");
		ExposureKey = (string)root.Element("ExposureKey");
        InfluenceOccurrence = (string)root.Element("InfluenceOccurrence");
        IsFriendlyWound = bool.Parse(root.Element("IsFriendlyWound")?.Value ?? "false");
        if (int.TryParse(root.Element("ScarSurgicalProcedureType")?.Value, out int scarSurgeryType) &&
            scarSurgeryType >= 0)
        {
            _scarSurgicalProcedureType = (SurgicalProcedureType)scarSurgeryType;
        }

        _scarSurgeryCheckDegrees = int.Parse(root.Element("ScarSurgeryCheckDegrees")?.Value ?? "0");
    }

    #region IWound Members

    public bool IsFriendlyWound { get; protected set; }
    public DateTime? RealTimeOfWound { get; protected set; }

    public void SetNewOwner(IHaveWounds newOwner)
    {
        using (new FMDB())
        {
            Wound dbwound = FMDB.Context.Wounds.Find(Id);
            if (dbwound == null)
            {
                return;
            }

            dbwound.BodyId = (newOwner as ICharacter)?.Body?.Id;
            dbwound.GameItemId = (newOwner as IGameItem)?.Id;
            FMDB.Context.SaveChanges();
        }

        _parent = newOwner;
        _ownerBody = (newOwner as ICharacter)?.Body;
    }

    public void RemapTo(IHaveWounds newOwner, IBodypart newBodypart, IBodypart newSeveredBodypart)
    {
        _parent = newOwner;
        _ownerBody = (newOwner as ICharacter)?.Body;
        _bodypart = newBodypart;
        SeveredBodypart = newSeveredBodypart;
        Changed = true;
    }

    public bool UseDamagePercentageSeverities => false;

    public void SufferAdditionalDamage(IDamage damage)
    {
        OriginalDamage += damage.DamageAmount;
        CurrentDamage += damage.DamageAmount;
		if (Parent.HealthStrategy is MudSharp.Health.Strategies.BrainHitpointsStrategy { UseStun: true }) CurrentStun += damage.StunAmount;
        _tended = Outcome.None;
        _unsuccessfulTreatmentAttempts = 0;
        Changed = true;
    }

	public void SufferAdditionalExposureDamage(IDamage damage)
	{
		SufferAdditionalDamage(new Damage(damage) { DamageAmount = Math.Max(0, damage.DamageAmount * Bodypart.DamageModifier) });
		_damageDescription = SimpleOrganicWound.GetWoundDescription(DamageType, Severity);
	}

    public void OnWoundSuffered()
    {
        // Do nothing
    }

    public bool ShouldWoundBeRemoved()
    {
        return _currentDamage <= 0.0 && CurrentStun <= 0.0 && _lodged == null;
    }

    public BleedStatus BleedStatus
    {
        get => BleedStatus.NeverBled;
        set { }
    }

    private long _toolOriginId;

    public IGameItem ToolOrigin
    {
        get => Gameworld.TryGetItem(_toolOriginId);
        set
        {
            _toolOriginId = value?.Id ?? 0;
            Changed = true;
        }
    }

    private long _actorOriginId;

    public ICharacter ActorOrigin
    {
        get => Gameworld.TryGetCharacter(_actorOriginId, true);
        set
        {
            _actorOriginId = MudSharp.Character.CharacterInstanceIdentityComparer.IdentityId(value);
            Changed = true;
        }
    }

    private IGameItem _lodged;

    public IGameItem Lodged
    {
        get => _lodged;
        set
        {
            _lodged = value;
            Changed = true;
        }
    }

    public double CurrentPain
    {
        get => 0;
        set { }
    }

	private double _currentStun;
    public double CurrentStun
    {
		get => _currentStun;
		set { _currentStun = double.IsFinite(value) ? Math.Max(0.0, value) : 0.0; Changed = true; }
    }

    public double CurrentShock
    {
        get => 0;
        set { }
    }

    private double _originalDamage;

    public double OriginalDamage
    {
        get => _originalDamage;
        set
        {
            _originalDamage = value;
            Changed = true;
        }
    }

    private double _currentDamage;

    public double CurrentDamage
    {
        get => _currentDamage;
        set
        {
			if (value < _currentDamage && Parent?.HealthStrategy is IHitPointHealingCeiling ceiling &&
				(_ownerBody is null || ReferenceEquals((_parent as ICharacter)?.Body, _ownerBody)))
				value = ceiling.ConstrainHealedDamage(this, Math.Max(0.0, value));
            _currentDamage = Math.Max(0.0, value);
            Changed = true;
			(Parent as MudSharp.GameItems.GameItem)?.NotifyImplantAttributeCapacityChange();
        }
    }

    public IBodypart SeveredBodypart { get; set; }
    public Outcome BestTendedOutcome => _tended;
    public SurgicalProcedureType? ScarSurgicalProcedureType => _scarSurgicalProcedureType;
    public int ScarSurgeryCheckDegrees => _scarSurgeryCheckDegrees;

    public void MarkScarFromSurgery(SurgicalProcedureType type, int checkDegrees)
    {
        _scarSurgicalProcedureType = type;
        _scarSurgeryCheckDegrees = checkDegrees;
        Changed = true;
    }

    public WoundSeverity Severity => Parent.GetSeverityFor(this);

    private bool _internal;
    public bool Internal => _internal;

    private Outcome _tended = Outcome.None;

    private IHaveWounds _parent;

    public IHaveWounds Parent
    {
        get => _parent;
        set => _parent = value;
    }

    private IBodypart _bodypart;

    public IBodypart Bodypart
    {
        get => _bodypart;
        set
        {
            _bodypart = value;
            Changed = true;
        }
    }

    public string Describe(WoundExaminationType type, Outcome outcome)
    {
        if (type == WoundExaminationType.Glance)
        {
            // Depending on the outcome, glances might not see certain levels of wounds
            int i = outcome.IsPass() ? 3 - outcome.SuccessDegrees() : 3 + outcome.FailureDegrees();
            if (Severity.StageDown(i) == WoundSeverity.None)
            {
                return "";
            }
        }

        if (Severity == WoundSeverity.None && type != WoundExaminationType.Self)
        {
            return "";
        }

        return $"{Severity.Describe()} {_damageDescription}".A_An().ToLowerInvariant();
    }

    public string WoundTypeDescription => _damageDescription;

    public Difficulty CanBeTreated(TreatmentType type)
    {
        if (!(_parent is ICharacter ch))
        {
            return Difficulty.Impossible;
        }

        if (Severity == WoundSeverity.None)
        {
            return Difficulty.Impossible;
        }

        switch (type)
        {
            case TreatmentType.Repair:
            case TreatmentType.Relocation:
            case TreatmentType.Set:
            case TreatmentType.Clean:
            case TreatmentType.Antiseptic:
            case TreatmentType.Close:
            case TreatmentType.Trauma:
                return Difficulty.Impossible;
            case TreatmentType.AntiInflammatory:
                return Difficulty.Impossible;
        }

        if (type == TreatmentType.Remove && Lodged == null)
        {
            return Difficulty.Impossible;
        }

        if (type == TreatmentType.Tend && _tended == Outcome.MajorPass)
        {
            return Difficulty.Impossible;
        }

        Difficulty difficulty = Difficulty.Impossible;
        switch (Severity)
        {
            case WoundSeverity.Superficial:
                difficulty = Difficulty.Automatic;
                break;
            case WoundSeverity.Minor:
                difficulty = Difficulty.Trivial;
                break;
            case WoundSeverity.Small:
                difficulty = Difficulty.ExtremelyEasy;
                break;
            case WoundSeverity.Moderate:
                difficulty = Difficulty.VeryEasy;
                break;
            case WoundSeverity.Severe:
                difficulty = Difficulty.Easy;
                break;
            case WoundSeverity.VerySevere:
                difficulty = Difficulty.Normal;
                break;
            case WoundSeverity.Grievous:
                difficulty = Difficulty.Hard;
                break;
            case WoundSeverity.Horrifying:
                difficulty = Difficulty.VeryHard;
                break;
        }

        if (type == TreatmentType.Tend)
        {
            switch (DamageType)
            {
                case DamageType.Claw:
                case DamageType.Chopping:
                    difficulty = difficulty.StageUp(1);
                    break;
                case DamageType.Ballistic:
                case DamageType.Bite:
                    difficulty = difficulty.StageUp(2);
                    break;
                case DamageType.Shearing:
                case DamageType.Slashing:
                    difficulty = difficulty.StageUp(3);
                    break;
            }
        }

        if (difficulty == Difficulty.Impossible)
        {
            difficulty = Difficulty.Insane;
        }

        if (_unsuccessfulTreatmentAttempts > 0)
        {
            difficulty = difficulty.StageUp(_unsuccessfulTreatmentAttempts /
                                           Math.Max(1, Gameworld.GetStaticInt("WoundTreatmentAttemptPenaltyInterval")));
        }

        return difficulty;
    }

    public string WhyCannotBeTreated(TreatmentType type)
    {
        if (!(_parent is ICharacter ch))
        {
            return "Wounds on severed bodyparts cannot be treated.";
        }

        switch (type)
        {
            case TreatmentType.Repair:
            case TreatmentType.Relocation:
            case TreatmentType.Set:
            case TreatmentType.Clean:
            case TreatmentType.Antiseptic:
            case TreatmentType.Close:
            case TreatmentType.Trauma:
                return "That kind of treatment cannot be applied to that wound.";
            case TreatmentType.AntiInflammatory:
                return "That kind of treatment is not yet implemented.";
        }

        if (type == TreatmentType.Remove && Lodged == null)
        {
            return "There is nothing in that wound that requires removal.";
        }

        if (type == TreatmentType.Tend && _tended == Outcome.MajorPass)
        {
            return "That wound has already been tended as skillfully and successfully as is possible.";
        }

        return "That kind of treatment cannot be applied to that wound.";
    }

    private int _unsuccessfulTreatmentAttempts;

    public void Treat(IPerceiver treater, TreatmentType type, ITreatment treatmentItem, Outcome testOutcome,
        bool silent)
    {
        if (!(_parent is ICharacter ch))
        {
            return;
        }

        // Mending would generally be magical healing
        switch (type)
        {
            case TreatmentType.Mend:
                if (testOutcome.IsFail() && testOutcome != Outcome.MinorFail)
                {
                    _unsuccessfulTreatmentAttempts++;
                    Changed = true;
                    if (treater != null && !silent)
                    {
                        treater.OutputHandler.Handle(new EmoteOutput(new Emote(
                            $"$0's efforts to treat {Describe(WoundExaminationType.Glance, Outcome.MajorPass).Colour(Telnet.Cyan)} have only succeeded in making things worse!",
                            treater, treater)));
                    }
                }
                else if (testOutcome == Outcome.MinorFail)
                {
                    if (treater != null && !silent)
                    {
                        treater.OutputHandler.Handle(new EmoteOutput(new Emote(
                            $"$0's efforts to treat {Describe(WoundExaminationType.Glance, Outcome.MajorPass).Colour(Telnet.Cyan)} has not succeeded.",
                            treater, treater)));
                    }
                }
                else
                {
                    if (treater != null && !silent)
                    {
                        treater.OutputHandler.Handle(new EmoteOutput(new Emote(
                            $"$0's effort to mend {Describe(WoundExaminationType.Glance, Outcome.MajorPass).Colour(Telnet.Cyan)} has been {(testOutcome == Outcome.MajorPass ? "majorly" : testOutcome == Outcome.Pass ? "" : "marginally")} successful.",
                            treater, treater)));
                    }

                    _unsuccessfulTreatmentAttempts = 0;
                    CurrentDamage = Parent.GetSeverityFloor(Severity.StageDown(testOutcome.SuccessDegrees()));
                    CurrentPain = Math.Min(CurrentPain, CurrentDamage);
                    CurrentStun = Math.Min(CurrentStun, CurrentDamage);
                }

                return;
            case TreatmentType.Tend:
                if (treater != null && !silent)
                {
                    if (treatmentItem == null)
                    {
                        treater.OutputHandler.Handle(new EmoteOutput(new Emote(
                            $"$0 have|has finished tending to {Describe(WoundExaminationType.Glance, Outcome.MajorPass)}.",
                            treater, treater)));
                    }
                    else
                    {
                        treater.OutputHandler.Handle(new EmoteOutput(new Emote(
                            $"$0 have|has finished tending to {Describe(WoundExaminationType.Glance, Outcome.MajorPass)} with $1.",
                            treater, treater, treatmentItem.Parent)));
                    }
                }

                treatmentItem?.UseTreatment();
                if (!silent && treater != null)
                {
                    if (testOutcome > _tended)
                    {
                        switch (testOutcome)
                        {
                            case Outcome.MajorFail:
                                treater.Send(
                                    "You're pretty sure you've done a terrible job, but any treatment is better than none right?."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.Fail:
                            case Outcome.MinorFail:
                                treater.Send(
                                    "You're pretty sure you could have done a better job, but the wound is better tended than it was."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.MinorPass:
                            case Outcome.Pass:
                                treater.Send(
                                    "You're pretty sure you've done a good job, and the wound is better tended than it was."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.MajorPass:
                                treater.Send(
                                    "You're pretty sure you've done an excellent job, and the wound won't need any further treatment."
                                        .Colour(Telnet.Yellow));
                                break;
                        }
                    }
                    else if (testOutcome == _tended)
                    {
                        switch (testOutcome)
                        {
                            case Outcome.MajorFail:
                                treater.Send(
                                    "You're pretty sure you've done a terrible job, but at least you haven't made things any worse."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.Fail:
                            case Outcome.MinorFail:
                                treater.Send(
                                    "You're pretty sure you could have done a better job, but the wound is no better off than it was before your efforts."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.MinorPass:
                            case Outcome.Pass:
                                treater.Send(
                                    "You're pretty sure you've done a good job, but the wound is no better off than it was before your efforts."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.MajorPass:
                                treater.Send(
                                    "You're pretty sure you've done an excellent job, but the wound is no better off than it was before your efforts."
                                        .Colour(Telnet.Yellow));
                                break;
                        }
                    }
                    else
                    {
                        switch (testOutcome)
                        {
                            case Outcome.MajorFail:
                                treater.Send(
                                    "You're pretty sure you've done a terrible job, but at least you haven't made things any worse."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.Fail:
                            case Outcome.MinorFail:
                                treater.Send(
                                    "You're pretty sure you could have done a better job, but fortunately someone else has already done a better job than you."
                                        .Colour(Telnet.Yellow));
                                break;
                            case Outcome.MinorPass:
                            case Outcome.Pass:
                                treater.Send(
                                    "You're pretty sure you've done a good job, but fortunately someone else has already done a better job than you."
                                        .Colour(Telnet.Yellow));
                                break;
                        }
                    }
                }

                _tended = _tended.Best(testOutcome);
                Changed = true;
                return;
        }
    }

    public BleedResult Bleed(double currentBloodLitres, ExertionLevel activityExertionLevel,
        double totalBloodLitres)
    {
        return BleedResult.NoBleed;
    }

    public double PeekBleed(double bloodTotal, ExertionLevel activityExertionLevel)
    {
        return 0;
    }

    public double Exert(ExertionType exertion)
    {
        return 0;
    }

    public bool HealingTick(double externalRateMultiplier, double externalCheckBonus)
    {
        if (!(_parent is ICharacter ch))
        {
            return false;
        }

        double amountModifer =
            (ch.State.HasFlag(CharacterState.Sleeping)
                ? Gameworld.GetStaticDouble("WoundHealingSleepingMultiplier")
                : 1.0) * GetHealingTendAmount() * externalRateMultiplier;
        RecoverActiveStun(ch, amountModifer, externalCheckBonus);
        if (!CanNaturalHealingProceed(ch))
        {
            return false;
        }

        HealDamageTick(ch, amountModifer, externalCheckBonus);
        return true;
    }

    public Difficulty ConcentrationDifficulty
    {
        get
        {
            Difficulty difficulty;
            switch (Severity)
            {
                case WoundSeverity.None:
                    difficulty = Difficulty.Automatic;
                    break;
                case WoundSeverity.Superficial:
                    difficulty = Difficulty.Trivial;
                    break;
                case WoundSeverity.Minor:
                    difficulty = Difficulty.ExtremelyEasy;
                    break;
                case WoundSeverity.Small:
                    difficulty = Difficulty.VeryEasy;
                    break;
                case WoundSeverity.Moderate:
                    difficulty = Difficulty.Easy;
                    break;
                case WoundSeverity.Severe:
                    difficulty = Difficulty.Normal;
                    break;
                case WoundSeverity.VerySevere:
                    difficulty = Difficulty.Hard;
                    break;
                case WoundSeverity.Grievous:
                    difficulty = Difficulty.VeryHard;
                    break;
                case WoundSeverity.Horrifying:
                    difficulty = Difficulty.ExtremelyHard;
                    break;
                default:
                    difficulty = Difficulty.Automatic;
                    break;
            }

            return difficulty;
        }
    }

    #endregion
}
