using MudSharp.GameItems;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Economy.Civil;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.Framework.Save;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.RPG.Checks;
using MudSharp.Work.Butchering;
using System.Globalization;

namespace MudSharp.GameItems.Components;

public class CorpseGameItemComponent : GameItemComponent, ICorpse, ILazyLoadDuringIdleTime,
    IItemTimeRateSensitive
{
    protected CorpseGameItemComponentProto _prototype;
    private BodyRemainsContext _remainsContext = BodyRemainsContext.FinalCharacterDeath;
    private bool _decayListenerOn;
    private DateTime _lastDecayResolvedUtc;

    public override bool PreventsMerging(IGameItemComponent component)
    {
        // Corpses never merge
        return true;
    }

    public override bool WarnBeforePurge => OriginalBody?.AllItems.Any() ?? true;

    public override IGameItemComponentProto Prototype => _prototype;

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new CorpseGameItemComponent(this, newParent, temporary);
    }

    public override int DecorationPriority => 1;

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Short || type == DescriptionType.Full ||
               type == DescriptionType.Contents;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (flags.HasFlag(PerceiveIgnoreFlags.IgnoreLoadThings))
        {
            return "a corpse";
        }

        var body = OriginalBody;
        var character = OriginalCharacter;
        if (body is null || character is null) return "an unidentifiable corpse";
        return Model.Describe(type, Decay, character, body, voyeur,
                   EatenWeight / (Model.EdiblePercentage * body.Weight)) +
               (Skinned && type == DescriptionType.Short ? " (Skinned)".Colour(Telnet.Red) : "");
    }

    public override double ComponentWeight => OriginalBody is { } body
        ? body.Weight + body.ExternalItems.Sum(x => x.Weight) + body.Implants.Sum(x => x.Parent.Weight) +
          body.Prosthetics.Sum(x => x.Parent.Weight) - EatenWeight : 0.0;

    public override double ComponentBuoyancy(double fluidDensity)
    {
        const double tissueDensityKgPerCubicMetre = 1010.0;
        return OriginalBody is { } body ? (fluidDensity - tissueDensityKgPerCubicMetre) * (body.Weight - EatenWeight) +
               body.AllItems.Sum(x => x.Buoyancy(fluidDensity)) : 0.0;
    }

    public override bool OverridesMaterial => OverridenMaterial != null;

    public override ISolid OverridenMaterial => Model.CorpseMaterial(_decayPoints);

    #region Overrides of GameItemComponent

    public override bool WrapFullDescription => false;

    #endregion

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (CorpseGameItemComponentProto)newProto;
    }

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("OriginalCharacter", _originalCharacterId),
            new XElement("OriginalBody", _originalBodyId),
            new XElement("RemainsContext", (int)RemainsContext),
            new XElement("Model", Model?.Id ?? 0),
            new XElement("DecayPoints", DecayPoints),
            new XElement("DecayState", (int)Decay),
            new XElement("EatenWeight", EatenWeight),
            new XElement("Skinned", Skinned),
            new XElement("ButcheredSubcategories",
                from item in ButcheredSubcategories
                select new XElement("Subcategory", item)
            ),
            new XElement("TimeOfDeath", new XText(TimeOfDeath.ToString(CultureInfo.InvariantCulture)))
        ).ToString();
    }

    private void LoadFromXml(XElement definition)
    {
        _originalCharacterId = long.Parse(definition.Element("OriginalCharacter").Value);
        _originalBodyId = long.Parse(definition.Element("OriginalBody")?.Value ?? "0");
        _remainsContext = (BodyRemainsContext)int.Parse(definition.Element("RemainsContext")?.Value ?? "0");
        Model = Gameworld.CorpseModels.Get(long.Parse(definition.Element("Model").Value));
        DecayPoints = double.Parse(definition.Element("DecayPoints").Value);
        Decay = (DecayState)int.Parse(definition.Element("DecayState").Value);
        TimeOfDeath = DateTime.Parse(definition.Element("TimeOfDeath").Value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal);
        EatenWeight = double.Parse(definition.Element("EatenWeight")?.Value ?? "0.0");
        _skinned = bool.Parse(definition.Element("Skinned")?.Value ?? "false");
        _butcheredSubcategories.AddRange(
            definition.Element("ButcheredSubcategories")?.Elements("Subcategory")
                      .Select(x => x.Value.NormaliseButcherySubcategory())
                      .Where(x => !string.IsNullOrWhiteSpace(x)) ?? Enumerable.Empty<string>());
    }

    #region Constructors

    public CorpseGameItemComponent(CorpseGameItemComponentProto proto, IGameItem parent, bool temporary = false)
        : base(parent, proto, temporary)
    {
        _prototype = proto;
        Decay = DecayState.Fresh;
        TimeOfDeath = DateTime.UtcNow;
    }

    public CorpseGameItemComponent(MudSharp.Models.GameItemComponent component, CorpseGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        if (RepresentsFinalCharacterDeath && Gameworld is not Futuremud { LoadingOfflineMaintenanceItems: true })
        {
            Gameworld.SaveManager.AddLazyLoad(this);
        }
        _noSave = false;
    }

    public CorpseGameItemComponent(CorpseGameItemComponent rhs, IGameItem newParent, bool temporary = false) : base(rhs,
        newParent, temporary)
    {
        _prototype = rhs._prototype;
        _originalCharacterId = rhs._originalCharacterId;
        _originalCharacter = rhs._originalCharacter;
        _originalBodyId = rhs._originalBodyId;
        _originalBody = rhs._originalBody;
        _remainsContext = rhs._remainsContext;
        Model = rhs.Model;
        Decay = rhs.Decay;
        DecayPoints = rhs.DecayPoints;
        TimeOfDeath = rhs.TimeOfDeath;
        Skinned = rhs.Skinned;
        _butcheredSubcategories.AddRange(rhs._butcheredSubcategories);
    }

    private void SetupDecayListener()
    {
        if (_decayListenerOn)
        {
            return;
        }

        _lastDecayResolvedUtc = RuntimeClock.UtcNow;
        Gameworld.HeartbeatManager.MinuteHeartbeat += HeartbeatManagerOnMinuteHeartbeat;
        _decayListenerOn = true;
    }

    private void HeartbeatManagerOnMinuteHeartbeat()
    {
        ResolveTimeRate(RuntimeClock.UtcNow);
    }

    public void ResolveTimeRate(DateTime utcNow)
    {
        if (_lastDecayResolvedUtc == default)
        {
            _lastDecayResolvedUtc = utcNow;
            return;
        }

        var elapsed = utcNow - _lastDecayResolvedUtc;
        _lastDecayResolvedUtc = utcNow;
        if (elapsed <= TimeSpan.Zero)
        {
            return;
        }

        if (Parent.AffectedBy<ICorpsePreservationEffect>())
        {
            return;
        }

        if (!Parent.TrueLocations.Any())
        {
			if (DeathReturnService.IsWalkingBody(Parent)) return;
            Console.WriteLine("Corpse did not have any true location.");
            return;
        }

        DecayPoints += Model.DecayRate(
            Parent.Location != null
                ? Parent.Location.CurrentOverlay.Terrain
                : Parent.TrueLocations.First().CurrentOverlay.Terrain
        ) * elapsed.TotalMinutes * Parent.TimeRateMultiplier(ItemTimeRateType.BiologicalDecay);
    }

    private void ReleaseDecayListener()
    {
        if (!_decayListenerOn)
        {
            return;
        }

        Gameworld.HeartbeatManager.MinuteHeartbeat -= HeartbeatManagerOnMinuteHeartbeat;
        _decayListenerOn = false;
    }

    public override void Delete()
    {
        ICharacter originalCharacter = OriginalCharacter;
        IBody originalBody = OriginalBody;
        bool finalDeath = RepresentsFinalCharacterDeath;
        if (finalDeath && originalCharacter?.Corpse == this)
        {
            originalCharacter.Corpse = null;
        }

        base.Delete();
        ReleaseDecayListener();
        // If a final-death corpse is deleted and its owner is still dead (i.e. hasn't been resurrected), delete the inventory.
        // Non-final remains own their physical contents independently of the surviving character, so deleting the remains
        // deletes the old body's inventory too.
        if (originalBody is not null && (!finalDeath || originalCharacter?.Status == CharacterStatus.Deceased))
        {
            foreach (IGameItem item in originalBody.ExternalItems.ToList())
            {
                if (!ReferenceEquals(item.InInventoryOf, originalBody) || item.ContainedIn is not null ||
                    ComponentItemTransfer.DirectLocationOf(item) is not null) continue;
                item.Delete();
                if (!item.Deleted && ReferenceEquals(item.InInventoryOf, originalBody))
                    throw new InvalidOperationException($"Remains #{Parent.Id} still own item #{item.Id} after deletion.");
            }
        }

        if (!finalDeath && originalBody is not null && originalCharacter is not null)
        {
            originalCharacter.TryCleanupRetiredBody(originalBody, Parent);
        }
    }

    public override void Quit()
    {
        base.Quit();
        ReleaseDecayListener();
    }

    public override void Login()
    {
        base.Login();
        SetupDecayListener();
    }

    public override bool Take(IGameItem item)
    {
        if (OriginalBody?.ExternalItems.Contains(item) == true)
        {
            OriginalBody.Take(item);
            return true;
        }

        return false;
    }

    #endregion

    #region ICorpse Members

    private long _originalCharacterId;
    private ICharacter _originalCharacter;
    private long _originalBodyId;
    private IBody _originalBody;

    private double _eatenWeight;

    public double EatenWeight
    {
        get => _eatenWeight;
        set
        {
            _eatenWeight = value;
            Changed = true;
        }
    }

    public double RemainingEdibleWeight => OriginalBody is { } body ? body.Weight * Model.EdiblePercentage - EatenWeight : 0.0;

    public BodyRemainsContext RemainsContext
    {
        get => _remainsContext;
        set
        {
            if (_remainsContext == value)
            {
                return;
            }

            _remainsContext = value;
            Changed = true;
        }
    }

    public bool RepresentsFinalCharacterDeath => RemainsContext == BodyRemainsContext.FinalCharacterDeath;

    private void LoadOriginalReferences(bool viaSaveManager)
    {
        // World items can be inspected before characters can be loaded. Keep the
        // original IDs and the scheduled lazy load for the character-loading phase.
        if (Gameworld is Futuremud { CharacterMaterialisationBootPhase: CharacterMaterialisationBootPhase.Disallowed })
        {
            return;
        }

        _originalCharacter = Gameworld.TryGetCharacter(_originalCharacterId, true);
        if (RepresentsFinalCharacterDeath)
        {
            _originalCharacter?.Corpse = this;
        }

        _originalBody = RemainsBodyReferenceResolver.Resolve(Gameworld, _originalCharacter, _originalBodyId, RepresentsFinalCharacterDeath);
        if (_originalBody == null && _originalCharacter != null &&
            _originalBodyId == 0 && RepresentsFinalCharacterDeath)
        {
            _originalBody = _originalCharacter.Body;
            _originalBodyId = _originalBody.Id;
        }

        if (!viaSaveManager)
        {
            Gameworld.SaveManager.AbortLazyLoad(this);
        }
    }

    public ICharacter OriginalCharacter
    {
        get
        {
            if (_originalCharacter == null)
            {
                LoadOriginalReferences(false);
            }

            return _originalCharacter;
        }
        set
        {
            _originalCharacter = value;
            _originalCharacterId = CharacterInstanceIdentityComparer.IdentityId(value);
            if (_originalBody == null && value != null)
            {
                OriginalBody = value.Body;
            }
            Changed = true;
        }
    }

    // Inspection must not materialise an offline character or assign its Corpse pointer.
    internal long OriginalCharacterId => _originalCharacterId;
    internal bool ReferencesResolved => _originalCharacter is not null && _originalBody is not null;

    public long OriginalBodyId => _originalBodyId;

    public MudSharp.Character.Heritage.IRace OriginalRace => OriginalBody?.Race;

    public IBody OriginalBody
    {
        get
        {
            if (_originalBody == null)
            {
                LoadOriginalReferences(false);
            }

            return _originalBody;
        }
        set
        {
            _originalBody = value;
            _originalBodyId = value?.Id ?? 0;
            Changed = true;
        }
    }

    public ICorpseModel Model { get; set; }

    private double _decayPoints;
    private double _nextSaveDecayPoints;

    public double DecayPoints
    {
        get => _decayPoints;
        set
        {
            if (value == _decayPoints)
            {
                return;
            }

            _decayPoints = value;
            Decay = Model.GetDecayState(_decayPoints);
            if (_nextSaveDecayPoints == 0)
            {
                _nextSaveDecayPoints = _decayPoints + 50 + Constants.Random.NextDouble() * 100.0;
            }

            if (_decayPoints >= _nextSaveDecayPoints)
            {
                //We only save body part decay point changes when the decayPoints have changed
                //by between 50-150 points in order to avoid hammering the save manager with
                //every severed body part all at once. 
                _nextSaveDecayPoints = _decayPoints + 50 + Constants.Random.NextDouble() * 100.0;
                Changed = true;
            }
        }
    }

    public DecayState Decay { get; set; }

    public DateTime TimeOfDeath { get; set; }

    private bool _skinned;

    public bool Skinned
    {
        get => _skinned;
        set
        {
            _skinned = value;
            Changed = true;
        }
    }

    public IEnumerable<IBodypart> Parts => OriginalBody?.Bodyparts ?? Enumerable.Empty<IBodypart>();

    private readonly List<string> _butcheredSubcategories = new();
    public IEnumerable<string> ButcheredSubcategories => _butcheredSubcategories;

    public bool Butcher(ICharacter butcher, string subcategory = null)
    {
		if (OriginalBody is null || OriginalRace?.ButcheryProfile is null) return false;
		if (!ItemManipulationGuard.CanManipulate(butcher, out var manipulationReason, Parent))
		{
			return false;
		}

        StringBuilder productSB = new();
        List<IGameItem> products = new();
        int count = 0;

        void LoadItem(IGameItemProto proto, int quantity)
        {
            if (proto.Components.Any(x => x is StackableGameItemComponentProto))
            {
                IGameItem newItem = proto.CreateNew(butcher);
                newItem.GetItemType<IStackable>().Quantity = quantity;
                Gameworld.Add(newItem);
                ButcherySpatialPlacement.Place(newItem, butcher, Parent.RoomLayer);
                newItem.HandleEvent(EventType.ItemFinishedLoading, newItem);
                newItem.Login();
                productSB.AppendLine($"\t${count++} has been produced.");
                products.Add(newItem);
                return;
            }

            for (int i = 0; i < quantity; i++)
            {
                IGameItem newItem = proto.CreateNew(butcher);
                Gameworld.Add(newItem);
                ButcherySpatialPlacement.Place(newItem, butcher, Parent.RoomLayer);
                newItem.HandleEvent(EventType.ItemFinishedLoading, newItem);
                newItem.Login();
                productSB.AppendLine($"\t${count++} has been produced.");
                products.Add(newItem);
            }
        }

        ICheck check = Gameworld.GetCheck(CheckType.ButcheryCheck);
        Butchering effect = butcher.EffectsOfType<Butchering>().First();
        foreach (IButcheryProduct product in OriginalRace.ButcheryProfile.Products.Where(x =>
                     !x.IsPelt && x.AppliesTo(this) && x.CanProduce(butcher, Parent) &&
                     x.MatchesButcherySubcategory(subcategory, ButcheredSubcategories)))
        {
            List<IBodypart> productParts = product.MatchingBodyparts(this).ToList();
            double totalHitpoints = productParts.Sum(x => OriginalBody.HitpointsForBodypart(x));
            double damageRatio = totalHitpoints <= 0.0
                ? 1.0
                : Parent.Wounds.Where(x => productParts.Any(y => x.Bodypart.ButcheryBodypartMatches(y)))
                        .Sum(x => x.CurrentDamage) /
                  totalHitpoints;

            foreach (IButcheryProductItem item in product.ProductItems)
            {
                CheckOutcome result = check.Check(butcher, effect.CheckDifficulty, effect.Trait);
                if (ButcheryExtensions.ShouldUseDamagedButcheryProduct(damageRatio, item.DamagedThreshold,
	                    result.Outcome))
                {
                    if (item.DamagedProto != null)
                    {
                        LoadItem(item.DamagedProto, item.DamagedQuantity);
                        continue;
                    }
                }

                LoadItem(item.NormalProto, item.NormalQuantity);
            }

            foreach (IBodypart part in product.RequiredBodyparts)
            {
                foreach (IGameItem item in OriginalBody.AllItemsAtOrDownstreamOfPart(part).ToList())
                {
                    OriginalBody.Take(item);
                    ButcherySpatialPlacement.Place(item, butcher, Parent.RoomLayer);
                }
            }
        }

        if (productSB.Length > 0)
        {
            Parent.OutputHandler.Handle(
                new EmoteOutput(new Emote(productSB.ToString(), Parent, products.ToArray<IPerceivable>()), style: OutputStyle.NoNewLine));
        }

        if (!string.IsNullOrEmpty(subcategory))
        {
            _butcheredSubcategories.Add(subcategory.NormaliseButcherySubcategory());
            Changed = true;
            return false;
        }

        foreach (IGameItem item in OriginalBody.AllItems.ToList())
        {
            OriginalBody.Take(item);
            ButcherySpatialPlacement.Place(item, butcher, Parent.RoomLayer);
        }

        return true;
    }

    public void Skin(ICharacter skinner)
    {
		if (OriginalBody is null || OriginalRace?.ButcheryProfile is null) return;
		if (!ItemManipulationGuard.CanManipulate(skinner, out var manipulationReason, Parent))
		{
			return;
		}

        void LoadItem(IGameItemProto proto, int quantity)
        {
            if (proto.Components.Any(x => x is StackableGameItemComponentProto))
            {
                IGameItem newItem = proto.CreateNew(skinner);
                newItem.GetItemType<IStackable>().Quantity = quantity;
                Gameworld.Add(newItem);
                ButcherySpatialPlacement.Place(newItem, skinner, Parent.RoomLayer);
                newItem.HandleEvent(EventType.ItemFinishedLoading, newItem);
                newItem.Login();
                return;
            }

            for (int i = 0; i < quantity; i++)
            {
                IGameItem newItem = proto.CreateNew(skinner);
                Gameworld.Add(newItem);
                ButcherySpatialPlacement.Place(newItem, skinner, Parent.RoomLayer);
                newItem.HandleEvent(EventType.ItemFinishedLoading, newItem);
                newItem.Login();
            }
        }

        ICheck check = Gameworld.GetCheck(CheckType.SkinningCheck);
        Skinning effect = skinner.EffectsOfType<Skinning>().First();
        foreach (IButcheryProduct product in OriginalRace.ButcheryProfile.Products.Where(x =>
                     x.IsPelt && x.AppliesTo(this) && x.CanProduce(skinner, Parent)))
        {
            List<IBodypart> productParts = product.MatchingBodyparts(this).ToList();
            double totalHitpoints = productParts.Sum(x => OriginalBody.HitpointsForBodypart(x));
            double damageRatio = totalHitpoints <= 0.0
                ? 1.0
                : Parent.Wounds.Where(x => productParts.Any(y => x.Bodypart.ButcheryBodypartMatches(y)))
                        .Sum(x => x.CurrentDamage) /
                  totalHitpoints;

            foreach (IButcheryProductItem item in product.ProductItems)
            {
                CheckOutcome result = check.Check(skinner, effect.CheckDifficulty, effect.Trait);
                if (ButcheryExtensions.ShouldUseDamagedButcheryProduct(damageRatio, item.DamagedThreshold,
	                    result.Outcome))
                {
                    if (item.DamagedProto != null)
                    {
                        LoadItem(item.DamagedProto, item.DamagedQuantity);
                        continue;
                    }
                }

                LoadItem(item.NormalProto, item.NormalQuantity);
            }
        }

        Skinned = true;
    }

    void ILazyLoadDuringIdleTime.DoLoad()
    {
        LoadOriginalReferences(true);
    }

    IBody IHaveABody.Body => OriginalBody;

    double IHaveWeight.Weight
    {
        set { if (OriginalBody is { } body) body.Weight = value; }
        get => OriginalBody?.Weight ?? 0.0;
    }

    double IHaveHeight.Height
    {
        set { if (OriginalBody is { } body) body.Height = value; }
        get => OriginalBody?.Height ?? 0.0;
    }

    Alignment IHaveABody.Handedness => OriginalBody?.Handedness ?? Alignment.Irrelevant;
    #endregion

    #region IOverrideItemWoundBehaviour Implementation

    public IHealthStrategy HealthStrategy => OriginalBody?.HealthStrategy;
    public IEnumerable<IWound> Wounds => OriginalBody?.Wounds ?? Enumerable.Empty<IWound>();

    public IEnumerable<IWound> VisibleWounds(IPerceiver voyeur, WoundExaminationType examinationType)
    {
        return OriginalBody?.VisibleWounds(voyeur, examinationType) ?? Enumerable.Empty<IWound>();
    }

    public IEnumerable<IWound> SufferDamage(IDamage damage)
    {
        return OriginalBody?.SufferDamage(damage) ?? Enumerable.Empty<IWound>();
    }

    public IEnumerable<IWound> PassiveSufferDamage(IDamage damage)
    {
        return OriginalBody?.PassiveSufferDamage(damage) ?? Enumerable.Empty<IWound>();
    }

    public IEnumerable<IWound> PassiveSufferDamage(IExplosiveDamage damage, Proximity proximity, Facing facing)
    {
        return OriginalBody?.PassiveSufferDamage(damage, proximity, facing) ?? Enumerable.Empty<IWound>();
    }

    public void ProcessPassiveWound(IWound wound)
    {
        OriginalBody?.ProcessPassiveWound(wound);
    }

    public WoundSeverity GetSeverityFor(IWound wound)
    {
        return OriginalBody?.GetSeverityFor(wound) ?? default;
    }

    public double GetSeverityFloor(WoundSeverity severity, bool usePercentageModel = false)
    {
        return OriginalBody?.GetSeverityFloor(severity, usePercentageModel) ?? 0.0;
    }

    public void EvaluateWounds()
    {
        OriginalBody?.EvaluateWounds();
    }

    public void CureAllWounds()
    {
        OriginalBody?.CureAllWounds();
    }

    public void StartHealthTick(bool initial = false)
    {
        OriginalBody?.StartHealthTick(initial);
    }

    public void EndHealthTick()
    {
        OriginalBody?.EndHealthTick();
    }

    public void AddWound(IWound wound)
    {
        OriginalBody?.AddWound(wound);
    }

    public void AddWounds(IEnumerable<IWound> wounds)
    {
        OriginalBody?.AddWounds(wounds);
    }

    public bool TryTransferWoundTo(IWound wound, IHaveWounds newOwner, IBodypart newBodypart,
        IBodypart newSeveredBodypart = null)
    {
        return OriginalBody?.TryTransferWoundTo(wound, newOwner, newBodypart, newSeveredBodypart) ?? false;
    }

    #endregion
}
