using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Needs;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character.Name;
using MudSharp.Community.Boards;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Estates;
using MudSharp.Email;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Health.Breathing;
using MudSharp.Framework.Scheduling;
using MudSharp.Menus;
using MudSharp.Models;
using MudSharp.PerceptionEngine.Handlers;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using Chargen = MudSharp.CharacterCreation.Chargen;

namespace MudSharp.Character;

public partial class Character
{
    #region IMortal Members

    public ICorpse Corpse { get; set; }

    public event PerceivableEvent OnDeath;

	protected virtual bool SuppressNativeRemains => false;

    public virtual IGameItem Die()
    {
        if (IsArchived) return null;
        if (State.HasFlag(CharacterState.Dead)) return Corpse?.Parent;
        // Reasons why character can't die
        if (IsAdministrator())
        {
            return null;
        }

        if (IsPrimaryInstance)
        {
			MudSharp.Magic.PsychometricRecorder.Record(this, MudSharp.Magic.ImpressionKind.Death, "a death", this);
            RemoveAllEffects<IAstralProjectionEffect>(x => x.AnchorInstanceId == InstanceId, true);
            RemoveAllEffects<IMagicalCopyEffect>(x => x.AnchorInstanceId == InstanceId, true);
            RemoveAllEffects<IPhysicalCloneEffect>(x => x.AnchorInstanceId == InstanceId, true);
            CharacterInstanceService.RemovePossessedBodyEffectsForAnchor(this);
            PossessionControlService.RemovePossessionEffectsForAnchor(this);
        }

        RemoveAllEffects<IPossessedBodyEffect>(x => x.SourceTargetInstanceId == InstanceId, true);
        PossessionControlService.RemoveLiveBodyPossessionEffectsForTarget(this);

        if (TryTransferToBodyBackupOnDeath(out IGameItem backupRemains))
        {
            return backupRemains;
        }

        MudSharp.Health.InfluenceInjuryFacts.Died(this);
        AutomaticCrimeExtensions.CheckMurderForDeath(this);

        IBoard deathBoard = Gameworld.Boards.Get(Gameworld.GetStaticLong("DeathsBoardId"));
        if (deathBoard != null)
        {
            FutureProg.IFutureProg deathProg = Gameworld.FutureProgs.Get(Gameworld.GetStaticLong("PostToDeathsProg"));
            if (deathProg?.ExecuteBool(this) != false)
            {
                ICalendar calendar = Location.Calendars.First();
                IClock clock = Location.Clocks.First();
                deathBoard.MakeNewPost(default(IAccount),
                    $"{Id} - {PersonalName.GetName(NameStyle.FullWithNickname)} - {calendar.DisplayDate(Location.Date(calendar), CalendarDisplayMode.Short)} {clock.DisplayTime(Location.Time(clock), TimeDisplayTypes.Short)}",
                    $"Character #{Id} ({PersonalName.GetName(NameStyle.FullWithNickname)}) died at Location #{Location.Id} ({Location.CurrentOverlay.RoomName})\n\nBlood: {Body.CurrentBloodVolumeLitres / Body.TotalBloodVolumeLitres:P2}\nHad wounds from the following people:\n{Body.Wounds.Select(x => x.ActorOrigin).Where(x => x != this && x != null).Distinct().Select(x => $"  #{x.Id} ({x.PersonalName.GetName(NameStyle.FullWithNickname)})").ListToString(conjunction: "", twoItemJoiner: "\n", separator: "\n")}\n\nActive Drugs:\n{Body.ActiveDrugDosages.Select(x => $"  {x.Drug.Name} - {x.Grams:N3}g - {x.OriginalVector.Describe()}").ListToString(conjunction: "", twoItemJoiner: "\n", separator: "\n")}"
                );
            }
        }

        if (IsPlayerCharacter)
        {
            Gameworld.DiscordConnection.NotifyDeath(this);
            Gameworld.GameStatistics.UpdatePlayerDeath();
        }
        else
        {
            Gameworld.GameStatistics.UpdateNonPlayerDeath();
        }

        OnDeath?.Invoke(this);
        HandleEvent(Events.EventType.CharacterDies, this);
        foreach (IHandleEvents witness in Location.EventHandlersFor(this))
        {
            if (witness == this)
            {
                continue;
            }

            witness.HandleEvent(Events.EventType.CharacterDiesWitness, this, witness);
        }

        foreach (ICharacter ch in (Combat?.Combatants.OfType<ICharacter>().Where(x => x.CombatTarget == this) ??
                            Enumerable.Empty<ICharacter>())
                 .ToList())
        {
            ch.HandleEvent(Events.EventType.TargetSlain, ch, this);
        }

        State = CharacterState.Dead;
		MunicipalService.OnMunicipalDeath(this);
        if (IsPrimaryInstance)
        {
            foreach (var membership in ClanMemberships.Where(x => !x.IsArchivedMembership).ToList())
            {
                foreach (var appointment in membership.Appointments.Where(x =>
                             x.IsAppointedByElection && x.ElectionTerm == TimeSpan.Zero).ToList())
                {
                    foreach (var election in appointment.Elections.Where(x => !x.IsFinalised).ToList())
                    {
                        election.WithdrawNomination(membership);
                    }
                    membership.Clan.DismissAppointment(membership, appointment);
                }
            }
        }
        foreach (var companion in Gameworld.NPCs.OfType<MudSharp.NPC.INPC>().Where(x =>
                     IsPrimaryInstance && x.BodyguardingCharacterID == CharacterInstanceIdentityComparer.IdentityId(this) &&
                     MudSharp.NPC.NpcCompanionLifecycle.FollowsHandler(x)).ToList())
        {
            companion.BodyguardingCharacterID = null;
            companion.CeaseFollowing();
        }
        _status = CharacterStatus.Deceased;
        StopNeedsHeartbeat();
        ClearForcedTransformationHeartbeatRegistration();
        PauseMagicResourceGeneratorHeartbeats();
        MudSharp.RPG.AIStorytellers.AIStoryteller.HandleCharacterStateInRoomEvent(this,
            MudSharp.RPG.AIStorytellers.AIStorytellerStateTriggerType.Dead);

        if (!IsGuest && IsPlayerCharacter)
        {
            EmailHelper.Instance.SendEmail(EmailTemplateTypes.CharacterDeath, Account.EmailAddress, Account.Name,
                PersonalName.GetName(NameStyle.FullName), Gender.Subjective(),
                Location.Date(Birthday.Calendar).YearsDifference(Birthday).ToString("N0", this));
        }

        // TODO - race or even character specific death echoes?
        OutputHandler.Handle(new EmoteOutput(new Emote(Gameworld.GetStaticString("RegularDeathEmote"), this, this)));
        PositionState = PositionSprawled.Instance;
        Party?.LeaveParty();
        Combat?.LeaveCombat(this);
        Movement?.CancelForMoverOnly(this);
        IPerceiver combatTarget = CombatTarget;
        CombatTarget = null;
        combatTarget?.CheckCombatStatus();

        // Set HealthModel to Dead
        IGameItem corpse = null;
        ICorpseModel corpseModel = Race.CorpseModel; // TODO - overriding this
        if (corpseModel?.CreateCorpse == true && !SuppressNativeRemains)
        {
            corpse = CorpseGameItemComponentProto.CreateNewCorpse(this);
            Corpse = corpse.GetItemType<ICorpse>();
            Gameworld.Add(corpse);
            corpse.RoomLayer = RoomLayer;
            corpse.InsertAtSource(this);
        }

		CourtService.ReturnOnDeath(this);
		var estates = MudSharp.Economy.Estates.Estate.CreateEstatesForCharacterDeath(this, corpse?.Id ?? 0).ToList();
		MortuaryService.RecordDeath(this, corpse, estates);

        Location.Leave(this);

        if (Controller != null)
        {
            IOutputHandler oldOutputHandler = OutputHandler;
            Register(new NonPlayerOutputHandler());
            OutputHandler.Register(this);
            oldOutputHandler.Send(Gameworld.GetStaticString("DeathMessage"), false, true);
            _nextContext = new LoggedInMenu(Account, Gameworld);
            Controller.SetContext(_nextContext);
            _nextContext = null;
        }

        StopNeedsHeartbeat();
        Body.Die();
        using (new FMDB())
        {
            Models.Character dbchar = FMDB.Context.Characters.Find(Id);
            SaveMinutes(null);
            dbchar.State = (int)CharacterState.Dead;
            dbchar.Status = (int)CharacterStatus.Deceased;
            dbchar.DeathTime = RuntimeClock.UtcNow;
            dbchar.NeedsModel = "NoNeeds";
            SaveCompatibilityWorldPresence(dbchar);
            SavePrimaryInstance(dbchar);
            NeedsModel = new NoNeedsModel();
            FMDB.Context.SaveChanges();
        }

        Gameworld.Destroy(this);
        Changed = true;
        return corpse;
    }

    public ICharacter Resurrect(IRoom location)
    {
        if (IsArchived) return null;
        Location?.Leave(this);
        Location = location;
        location.Enter(this);

        using (new FMDB())
        {
            Models.Character dbchar = FMDB.Context.Characters.Find(Id);
            if (dbchar == null)
            {
                throw new ApplicationException("Tried to resurrect a non-existent character ID " + Id);
            }

            dbchar.State = (int)CharacterState.Awake;
            dbchar.Status = (int)CharacterStatus.Active;
            _status = CharacterStatus.Active;
            State = CharacterState.Awake;
            dbchar.NeedsModel = Chargen.NeedsModelProg != null
                ? (string)Chargen.NeedsModelProg.Execute(this)
                : "NoNeeds";
            dbchar.DeathTime = null;
            NeedsModel = NeedsModelFactory.LoadNeedsModel(dbchar, this);
            SaveInstanceResurrectionState(dbchar);
            FMDB.Context.SaveChanges();
        }

        LoginDateTime = RuntimeClock.UtcNow;
        LastMinutesUpdate = LoginDateTime;
        StartNeedsHeartbeat();
        ResumeMagicResourceGeneratorHeartbeats();
        RefreshForcedTransformationHeartbeatRegistration();

		MortuaryService.Revived(this);
        Body.Resurrect(location);
        Corpse = null;
		Gameworld?.Influences?.Refresh(this);
        return this;
    }

    public void CheckHealthStatus()
    {
        Body.CheckHealthStatus();
    }

    public event WoundEvent OnWounded
    {
        add => Body.OnWounded += value;
        remove => Body.OnWounded -= value;
    }

    public event WoundEvent OnHeal
    {
        add => Body.OnHeal += value;
        remove => Body.OnHeal -= value;
    }

    public event WoundEvent OnRemoveWound
    {
        add => Body.OnRemoveWound += value;
        remove => Body.OnRemoveWound -= value;
    }

    #endregion

    #region IBreathe Members

    public bool NeedsToBreathe => Body.NeedsToBreathe;
    public bool IsBreathing => Body.IsBreathing;
    public bool CanBreathe => Body.CanBreathe;

    public TimeSpan HeldBreathTime
    {
        get => Body.HeldBreathTime;
        set => Body.HeldBreathTime = value;
    }

    public double HeldBreathPercentage => Body.HeldBreathPercentage;

    public IFluid BreathingFluid => Body.BreathingFluid;

    public IBreathingStrategy BreathingStrategy => Body.BreathingStrategy;

    #endregion

    #region IHaveWounds Members

    public IHealthStrategy HealthStrategy => Body.HealthStrategy;

    public IEnumerable<IWound> Wounds => Body.Wounds;

    public IEnumerable<IWound> VisibleWounds(IPerceiver voyeur, WoundExaminationType examinationType)
    {
        return Body.VisibleWounds(voyeur, examinationType);
    }

    public void EvaluateWounds()
    {
        Body.EvaluateWounds();
    }

    public void ProcessPassiveWound(IWound wound)
    {
        Body.ProcessPassiveWound(wound);
    }

    public void AddWound(IWound wound)
    {
        Body.AddWound(wound);
    }

    public void AddWounds(IEnumerable<IWound> wounds)
    {
        Body.AddWounds(wounds);
    }

    public bool TryTransferWoundTo(IWound wound, IHaveWounds newOwner, IBodypart newBodypart,
        IBodypart newSeveredBodypart = null)
    {
        return Body.TryTransferWoundTo(wound, newOwner, newBodypart, newSeveredBodypart);
    }

    public IEnumerable<IWound> PassiveSufferDamage(IDamage damage)
    {
        return Body.PassiveSufferDamage(damage);
    }

    public IEnumerable<IWound> PassiveSufferDamage(IExplosiveDamage damage, Proximity proximity, Facing facing)
    {
        return Body.PassiveSufferDamage(damage, proximity, facing);
    }

    public IEnumerable<IWound> SufferDamage(IDamage damage)
    {
        return Body.SufferDamage(damage);
    }

    public WoundSeverity GetSeverityFor(IWound wound)
    {
        return Body.GetSeverityFor(wound);
    }

    public double GetSeverityFloor(WoundSeverity severity, bool usePercentageModel = false)
    {
        return Body.GetSeverityFloor(severity, usePercentageModel);
    }

    public void StartHealthTick(bool initial = false)
    {
        Body.StartHealthTick(initial);
    }

    public void EndHealthTick()
    {
        Body.EndHealthTick();
    }

    public void CureAllWounds()
    {
        Body.CureAllWounds();
    }

    #endregion
}
