using MudSharp.Body;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Components;

public class ImplantBaseGameItemComponent : GameItemComponent, IImplant
{
    protected ImplantBaseGameItemComponentProto _implantPrototype;
    public override IGameItemComponentProto Prototype => _implantPrototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _implantPrototype = (ImplantBaseGameItemComponentProto)newProto;
    }

    #region Constructors

    public ImplantBaseGameItemComponent(ImplantBaseGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _implantPrototype = proto;
    }

    public ImplantBaseGameItemComponent(MudSharp.Models.GameItemComponent component,
        ImplantBaseGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _implantPrototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ImplantBaseGameItemComponent(ImplantBaseGameItemComponent rhs, IGameItem newParent, bool temporary = false) :
        base(rhs, newParent, temporary)
    {
        _implantPrototype = rhs._implantPrototype;
        OverridenBodypart = rhs.OverridenBodypart;
    }

    protected virtual void LoadFromXml(XElement root)
    {
        XElement element = root.Element("OverridenBodypart");
        if (element != null)
        {
            IBodypart part = Gameworld.BodypartPrototypes.Get(long.Parse(element.Value));
            if (part != null)
            {
                OverridenBodypart = part;
            }
        }
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ImplantBaseGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition", new XElement("OverridenBodypart", OverridenBodypart?.Id ?? 0)).ToString();
    }

    protected XElement SaveToXmlNoTextConversion()
    {
        return new XElement("Definition", new XElement("OverridenBodypart", OverridenBodypart?.Id ?? 0));
    }

    #endregion

    #region IImplant Members

    public double ImplantSpaceOccupied => _implantPrototype.ImplantSpaceOccupied;
    public Difficulty InstallDifficulty => _implantPrototype.InstallDifficulty;

    public double FunctionFactor
    {
        get
        {
            if (!_powered)
            {
                return 0.0;
            }

            double health = Parent.HealthStrategy.CurrentHealthPercentage(Parent);
            if (health >= 1.0 - _implantPrototype.ImplantDamageFunctionGrace)
            {
                return 1.0;
            }

            return health * (1.0 - _implantPrototype.ImplantDamageFunctionGrace);
        }
    }

    public bool External => _implantPrototype.External;
    public string ExternalDescription => _implantPrototype.ExternalDescription;
    public IBodyPrototype TargetBody => _implantPrototype.TargetBody;
    protected IBodypart OverridenBodypart;

    public IBodypart TargetBodypart
    {
        get => OverridenBodypart ?? _implantPrototype.TargetBodypart;
        set
        {
            OverridenBodypart = value;
            Changed = true;
        }
    }

    private IBody _installedBody;
    private bool _active;
    private IProducePower _powerSource;

    internal bool CanDetachFromRemains => _powerSource is null && !_powered;

    internal override Action CaptureCustodyRollback()
    {
        if (!CanDetachFromRemains || base.CaptureCustodyRollback() is not { } restore) return null;
        var body = _installedBody;
        var part = OverridenBodypart;
        return () =>
        {
            restore();
            _installedBody = body;
            OverridenBodypart = part;
        };
    }

    public IBody InstalledBody
    {
        get => _installedBody;
        set
        {
            if (ReferenceEquals(_installedBody, value))
            {
                return;
            }

            ReleasePowerSource();
            _installedBody = value;
            if (value == null)
            {
                OverridenBodypart = null;
                Changed = true;
            }
            else
            {
                ConnectPowerSource();
            }
        }
    }

    public void InstallImplant(IBody body)
    {
        InstalledBody = body;
        Changed = true;
    }

    public void RemoveImplant()
    {
        InstalledBody = null;
        Changed = true;
    }

    public virtual double PowerConsumptionInWatts => _implantPrototype.PowerConsumptionInWatts -
                                                     _implantPrototype.PowerConsumptionDiscountPerQuality *
                                                     (int)Parent.Quality;

    protected bool _powered;

    public virtual void OnPowerCutIn()
    {
        _powered = true;
		if (this is IImplantTraitChange && InstalledBody?.Actor is { } actor) actor.Gameworld.MagicCasting?.NotifyCapacityChange(actor);
    }

    public virtual void OnPowerCutOut()
    {
        _powered = false;
		if (this is IImplantTraitChange && InstalledBody?.Actor is { } actor) actor.Gameworld.MagicCasting?.NotifyCapacityChange(actor);
    }

    #endregion

    #region Overrides of GameItemComponent

    public override void Quit()
    {
        _active = false;
        ReleasePowerSource();
        base.Quit();
    }

    public override void Delete()
    {
        _active = false;
        ReleasePowerSource();
        base.Delete();
    }

    public override void Login()
    {
        base.Login();
        _active = true;
        ConnectPowerSource();
    }

    private void ConnectPowerSource()
    {
        if (!_active || InstalledBody == null || _powerSource != null)
        {
            return;
        }

        _powerSource = Parent.GetItemType<IProducePower>();
        _powerSource?.BeginDrawdown(this);
    }

    private void ReleasePowerSource()
    {
        var source = _powerSource;
        _powerSource = null;
        source?.EndDrawdown(this);
        if (_powered)
        {
            OnPowerCutOut();
        }
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (type == DescriptionType.Short)
        {
            if (InstalledBody != null && External)
            {
                return ExternalDescription;
            }
        }

        return base.Decorate(voyeur, name, description, type, colour, flags);
    }

    public override int DecorationPriority => int.MaxValue;

    public override bool DescriptionDecorator(DescriptionType type)
    {
        if (type == DescriptionType.Short)
        {
            return InstalledBody != null && External;
        }

        return base.DescriptionDecorator(type);
    }

    #endregion
}
