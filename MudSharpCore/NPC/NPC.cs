using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Body.Needs;
using MudSharp.CharacterCreation;
using MudSharp.Combat;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Events.Hooks;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.Templates;
using MudSharp.PerceptionEngine.Handlers;

namespace MudSharp.NPC;

public class NPC : Character.Character, INPC
{
    private readonly List<IArtificialIntelligence> _AIs = new();
    public IEnumerable<IArtificialIntelligence> AIs => _AIs;
    private bool _aiChanged = false;

    public bool AIChanged
    {
        get => _aiChanged;
        set
        {
            _aiChanged = value;
            if (value)
            {
                Changed = true;
            }
        }
    }

    private long _npcID;
    private long? _bodyguardingCharacterId;

    public NPC(Models.Npc npc, Models.Character dbchar, IFuturemud gameworld)
        : this(npc, dbchar, gameworld, null) { }

#nullable enable annotations
    internal NPC(Models.Npc npc, Models.Character dbchar, IFuturemud gameworld, IHook? deferredDefaultHook)
#nullable restore annotations
        : base(dbchar, gameworld, false, deferredDefaultHook)
    {
        LoadNPCFromDB(npc);
        var enabledWildlifeNeeds = EnsureProductionWildlifeNeeds();
        RefreshLoadedNpcSecondaryInstances();
        if (dbchar.CurrentCombatSettingId == null || Gameworld.CharacterCombatSettings.Get(dbchar.CurrentCombatSettingId.Value) is null)
        {
            CombatSettings = MudSharp.Combat.CharacterCombatSettingsResolver.ResolveFallback(this, Template);
        }

        NPCController controller = new();
        controller.UpdateControlFocus(this);
        SilentAssumeControl(controller);
        PermissionLevel = PermissionLevel.NPC;
        CommandTree = Gameworld.RetrieveAppropriateCommandTree(this);
        Register(new NonPlayerOutputHandler());
        if (enabledWildlifeNeeds && deferredDefaultHook is null)
        {
            StartNeedsHeartbeat();
        }
    }

    public NPC(IFuturemud gameworld, ICharacterTemplate template, INPCTemplate npcTemplate)
        : this(gameworld, template, npcTemplate, NativeInitialisationMode.Immediate, null)
    {
    }

	internal NPC(IFuturemud gameworld, ICharacterTemplate template, INPCTemplate npcTemplate, bool deferInitialisation)
		: this(gameworld, template, npcTemplate, deferInitialisation ? NativeInitialisationMode.Deferred : NativeInitialisationMode.Immediate, null)
	{
	}

	internal NPC(IFuturemud gameworld, ICharacterTemplate template, INPCTemplate npcTemplate, Action<NPC> insertWithMembership)
		: this(gameworld, template, npcTemplate, NativeInitialisationMode.ExplicitInsert, insertWithMembership)
	{
	}

	private NPC(IFuturemud gameworld, ICharacterTemplate template, INPCTemplate npcTemplate,
		NativeInitialisationMode mode, Action<NPC> insertWithMembership) : base(gameworld, template, mode)
    {
        _AIs.AddRange(npcTemplate.ArtificialIntelligences);
        var enabledWildlifeNeeds = EnsureProductionWildlifeNeeds();
        Template = npcTemplate;
        SetCombatSettingsProvisional(MudSharp.Combat.CharacterCombatSettingsResolver.ResolveProvisional(this, Template));
        if (mode == NativeInitialisationMode.Deferred) return;
        insertWithMembership?.Invoke(this);
        InitialiseNativeController();
        if (enabledWildlifeNeeds)
        {
            StartNeedsHeartbeat();
        }
    }

	private void InitialiseNativeController()
	{
		// Controller focus reads InstanceId. Commit the new identity graph first,
		// without making that read flush every unrelated dirty actor in the world.
		if (!IdHasBeenRegistered && !GetNoSave()) Gameworld.SaveManager.FlushInitialisationQueue();
        NPCController controller = new();
        controller.UpdateControlFocus(this);
        SilentAssumeControl(controller);
        PermissionLevel = PermissionLevel.NPC;
        CommandTree = Gameworld.RetrieveAppropriateCommandTree(this);
        Register(new NonPlayerOutputHandler());
    }

	internal void ActivateCommittedNativeNpc(ICharacterTemplate template, object model)
	{
		ActivateCommittedNativeCharacter(template, model);
		EnsureProductionWildlifeNeeds();
		InitialiseNativeController();
		StartNeedsHeartbeat();
	}

	internal void PrepareCommittedNativeNpc(ICharacterTemplate template, bool noNeeds = false)
	{
		PrepareCommittedNativeCharacter(template);
		if (noNeeds) NeedsModel = new NoNeedsModel();
		InitialiseNativeController();
	}

	internal void BindPreparedNativeNpcIdentity(object model) => BindPreparedNativeCharacterIdentity(model);
	internal void SetPreparedNativeNpcLocation(MudSharp.Framework.SpatialLocation location) => SetPreparedSpatialState(location);

	internal void CommitPreparedNativeNpcIdentity() => CommitPreparedNativeCharacterIdentity();

	internal void ActivatePreparedCommittedNativeNpc()
	{
		ActivatePreparedCommittedNativeCharacter();
		EnsureProductionWildlifeNeeds();
		StartNeedsHeartbeat();
	}

	internal void ReleaseUnpublishedNativeNpc()
	{
		ReleaseEventSubscriptions();
		ReleaseUnpublishedNativeCharacter();
		(Controller as NPCController)?.Dispose();
	}

    public INPCTemplate Template { get; private set; }

	/// <summary>
	/// Gets this NPC's authoritative live group. Older databases can contain duplicate memberships;
	/// the lowest-ID group wins until a builder removes the stale membership.
	/// </summary>
	public IGroupAI GroupAI => Gameworld.GroupAIs
		.Where(x => x.GroupMembers.ContainsPhysicalInstance(this))
		.OrderBy(x => x.Id)
		.FirstOrDefault();

    public override bool IsPlayerCharacter => false;

    public void SetupEventSubscriptions()
    {
		var heartbeat = Gameworld?.HeartbeatManager;
		if (heartbeat is null) return;
        if (State.HasFlag(CharacterState.Dead) || State.HasFlag(CharacterState.Stasis))
        {
            ReleaseEventSubscriptions();
            return;
        }

        if (HandlesEvent(EventType.FiveSecondTick))
        {
            heartbeat.FuzzyFiveSecondHeartbeat -= FiveSecondHeartbeat;
            heartbeat.FuzzyFiveSecondHeartbeat += FiveSecondHeartbeat;
        }

        if (HandlesEvent(EventType.TenSecondTick))
        {
            heartbeat.FuzzyTenSecondHeartbeat -= TenSecondHeartbeat;
            heartbeat.FuzzyTenSecondHeartbeat += TenSecondHeartbeat;
        }

        if (HandlesEvent(EventType.MinuteTick))
        {
            heartbeat.FuzzyMinuteHeartbeat -= MinuteHeartbeat;
            heartbeat.FuzzyMinuteHeartbeat += MinuteHeartbeat;
        }

        if (HandlesEvent(EventType.HourTick))
        {
            heartbeat.FuzzyHourHeartbeat -= HourHeartbeat;
            heartbeat.FuzzyHourHeartbeat += HourHeartbeat;
        }
    }

    public void ReleaseEventSubscriptions()
    {
		var heartbeat = Gameworld?.HeartbeatManager;
		if (heartbeat is null) return;
        heartbeat.FuzzyFiveSecondHeartbeat -= FiveSecondHeartbeat;
        heartbeat.FuzzyTenSecondHeartbeat -= TenSecondHeartbeat;
        heartbeat.FuzzyMinuteHeartbeat -= MinuteHeartbeat;
        heartbeat.FuzzyHourHeartbeat -= HourHeartbeat;
    }

    public override bool Quit(bool silent = false)
    {
        ReleaseEventSubscriptions();
        if (_bodyguardingCharacterId.HasValue)
        {
            if (!Gameworld.CachedBodyguards.ContainsKey(_bodyguardingCharacterId.Value))
            {
                Gameworld.CachedBodyguards[_bodyguardingCharacterId.Value] = new List<ICharacter>();
            }

            var cache = Gameworld.CachedBodyguards[_bodyguardingCharacterId.Value];
            if (!cache.ContainsPhysicalInstance(this))
            {
                cache.Add(this);
            }
        }

        return base.Quit(silent);
    }

    #region Overrides of Character

	protected override bool SuppressNativeRemains => Gameworld.SpellOwnedNpcs?.SuppressNativeRemains(this) == true ||
		DeathReturnService.IsReturn(this);

    public override IGameItem Die()
    {
        MudSharp.NPC.AI.NpcAgentRuntime.Invalidate(this);
        ReleaseEventSubscriptions();
        if (_bodyguardingCharacterId.HasValue)
        {
            _bodyguardingCharacterId = null;
            Changed = true;
        }

		var controller = Controller as NPCController;
		var location = Location;
		var layer = RoomLayer;
		var remains = base.Die();
		if (State.HasFlag(CharacterState.Dead) &&
		    (controller?.Actor is null || ReferenceEquals(controller.Actor, this)))
		{
			controller?.Dispose();
		}
		if (State.HasFlag(CharacterState.Dead)) Gameworld.SpellOwnedNpcs?.ObserveNativeDeath(this, remains);
		if (State.HasFlag(CharacterState.Dead)) remains ??= DeathReturnService.ObserveDeath(this, location, layer);
		return remains;
    }

    #endregion

    public override bool HandleEvent(EventType type, params dynamic[] arguments)
    {
        if (State.HasFlag(CharacterState.Dead) || State.HasFlag(CharacterState.Stasis))
        {
            return false;
        }

        if (EffectsOfType<IPauseAIEffect>().Any())
        // Hooks still fire when AI is paused
        {
            return base.HandleEvent(type, arguments);
        }

        // Observers do not consume events; ordinary AIs retain priority. Regular hooks still fire.
		bool suppressVoluntaryAI = EffectsOfType<PerformanceClaimEffect>().Any() && State.IsAble() && Combat is null;
		bool AIEvents = AIEventDispatcher.HandleEvent(_AIs, type, suppressVoluntaryAI, arguments);
        return base.HandleEvent(type, arguments) || AIEvents;
    }

    public override bool HandlesEvent(params EventType[] types)
    {
        return base.HandlesEvent(types) || AIs.Any(x => x.HandlesEvent(types));
    }

    protected void LoadNPCFromDB(Models.Npc npc)
    {
        _npcID = npc.Id;
        Template = Gameworld.NpcTemplates.Get(npc.TemplateId, npc.TemplateRevnum);
        _bodyguardingCharacterId = npc.BodyguardCharacterId;
        foreach (NpcsArtificialIntelligences ai in npc.NpcsArtificialIntelligences)
        {
            _AIs.Add(Gameworld.AIs.Get(ai.ArtificialIntelligenceId));
        }
    }

    public override object DatabaseInsert()
    {
        object co = base.DatabaseInsert();
        if (UsesProductionWildlifeNeeds)
        {
            var dbcharacter = (Models.Character)co;
            dbcharacter.NeedsModel = NeedsModel.ModelName;
            dbcharacter.AlcoholLitres = NeedsModel.AlcoholLitres;
            dbcharacter.WaterLitres = NeedsModel.WaterLitres;
            dbcharacter.DrinkSatiatedHours = NeedsModel.DrinkSatiatedHours;
            dbcharacter.FoodSatiatedHours = NeedsModel.FoodSatiatedHours;
            dbcharacter.SatiationReserve = NeedsModel.SatiationReserve;
        }

        Npc dbitem = new();
        FMDB.Context.Npcs.Add(dbitem);
        dbitem.Character = (MudSharp.Models.Character)co;
        dbitem.TemplateId = Template.Id;
        dbitem.TemplateRevnum = Template.RevisionNumber;
        foreach (IArtificialIntelligence item in _AIs)
        {
            dbitem.NpcsArtificialIntelligences.Add(new Models.NpcsArtificialIntelligences
            { Npc = dbitem, ArtificialIntelligenceId = item.Id });
        }

        return Tuple.Create(co, dbitem);
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        Tuple<object, Npc> item = (Tuple<object, Models.Npc>)dbitem;
        base.SetIDFromDatabase(item.Item1);
        _npcID = item.Item2.Id;
    }

    internal void InitialiseCombatSimulationIdentity(long characterId, long bodyId, long instanceId, long npcId)
    {
        base.InitialiseCombatSimulationIdentity(characterId, bodyId, instanceId);
        _npcID = npcId;
    }

    protected override ICharacterCombatSettings ResolveCombatSettingsAfterInitialisation()
    {
        return MudSharp.Combat.CharacterCombatSettingsResolver.ResolveFallback(this, Template);
    }

    #region Overrides of Character

    /// <summary>Tells the object to perform whatever save action it needs to do</summary>
    public override void Save()
    {
        if (IsArchived || FMDB.Context.Characters.Any(x => x.Id == Id && x.IsArchived))
        {
            base.Save();
            return;
        }
        if (UsesProductionWildlifeNeeds)
        {
            var dbcharacter = FMDB.Context.Characters.Find(Id);
            if (dbcharacter is not null)
            {
                dbcharacter.NeedsModel = NeedsModel.ModelName;
            }
        }

        Npc dbnpc = FMDB.Context.Npcs.Find(_npcID);
        if (dbnpc != null)
        {
            dbnpc.BodyguardCharacterId = _bodyguardingCharacterId;
            if (AIChanged)
            {
                FMDB.Context.NpcsArtificialIntelligences.RemoveRange(dbnpc.NpcsArtificialIntelligences);
                foreach (IArtificialIntelligence ai in _AIs)
                {
                    dbnpc.NpcsArtificialIntelligences.Add(new NpcsArtificialIntelligences
                    {
                        Npc = dbnpc,
                        ArtificialIntelligenceId = ai.Id
                    });
                }
                _aiChanged = false;
            }
        }

        base.Save();
    }

    #endregion

    public long? BodyguardingCharacterID
    {
        get => _bodyguardingCharacterId;
        set
        {
            _bodyguardingCharacterId = value;
            Changed = true;
        }
    }

    public void AddAI(IArtificialIntelligence ai)
    {
        if (AIControlledAI.AttachmentError(_AIs, ai) is not null)
        {
            return;
        }
        ReleaseEventSubscriptions();
        _AIs.Add(ai);
        if (EnsureProductionWildlifeNeeds())
        {
            StartNeedsHeartbeat();
        }

        RefreshLoadedNpcSecondaryInstances();
        AIChanged = true;
        SetupEventSubscriptions();
    }

    public void RemoveAI(IArtificialIntelligence ai)
    {
        MudSharp.NPC.AI.NpcAgentRuntime.Invalidate(this);
        ReleaseEventSubscriptions();
		if (ai is MonsterAI monster) monster.Detach(this);
		if (ai is IdleEmoterAI or ReactAI) RemoveAllEffects<PendingAmbientAction>(x => x.Definition == ai);
        _AIs.Remove(ai);
        RefreshLoadedNpcSecondaryInstances();
        AIChanged = true;
        SetupEventSubscriptions();
    }

    private bool UsesProductionWildlifeNeeds => _AIs.Any(ai =>
        ai is AnimalAI { UseActiveNeeds: true } or AIControlledAI { UseActiveNeeds: true });

    internal void RefreshActiveNeeds()
    {
        if (!EnsureProductionWildlifeNeeds()) return;
        StartNeedsHeartbeat();
        RefreshLoadedNpcSecondaryInstances();
    }

    private string ProductionWildlifeNeedsModelName =>
        Gameworld.VariableRegister.GetValue(Race, "UseActiveNoThirstNeeds").GetObject is bool useActiveNoThirst && useActiveNoThirst
            ? ActiveNoThirstNeedsModel.ModelNameValue
            : ActiveNeedsModel.ModelNameValue;

    /// <summary>
    /// Production wildlife must gain active survival needs even when a builder used the normal simple
    /// NPC-template workflow, whose template deliberately defaults to <see cref="NoNeedsModel"/>.
    /// Legacy AnimalAI XML opts out unless it contains the explicit UseActiveNeeds setting.
    /// </summary>
    private bool EnsureProductionWildlifeNeeds()
    {
        if (!UsesProductionWildlifeNeeds || NeedsModel.ModelName == ProductionWildlifeNeedsModelName)
        {
            return false;
        }

        NeedsModel = NeedsModelFactory.ConvertNeedsModel(ProductionWildlifeNeedsModelName, this, NeedsModel);
        Changed = true;
        return true;
    }
}
