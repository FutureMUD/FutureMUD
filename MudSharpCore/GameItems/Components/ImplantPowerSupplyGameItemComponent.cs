using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

public class ImplantPowerSupplyGameItemComponent : GameItemComponent, IImplantPowerSupply
{
    protected ImplantPowerSupplyGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ImplantPowerSupplyGameItemComponentProto)newProto;
    }

    #region Constructors

    public ImplantPowerSupplyGameItemComponent(ImplantPowerSupplyGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ImplantPowerSupplyGameItemComponent(MudSharp.Models.GameItemComponent component,
        ImplantPowerSupplyGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ImplantPowerSupplyGameItemComponent(ImplantPowerSupplyGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        _powerPlantId = long.Parse(root.Element("PowerPlantId").Value);
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ImplantPowerSupplyGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("PowerPlantId", _powerPlantId)
        ).ToString();
    }

    #endregion

    #region IProducePower Implementation

    public bool PrimaryLoadTimePowerProducer => true;
    public bool PrimaryExternalConnectionPowerProducer => false;
    public double FuelLevel => 1.0;

    private long _powerPlantId;
    private IImplantPowerPlant _powerPlant;
    private IImplantPowerPlant _registeredPowerPlant;
    private bool _active;

    public IImplantPowerPlant PowerPlant
    {
        get => _powerPlant;
        set
        {
            if (ReferenceEquals(_powerPlant, value)) return;
            _powerPlant = value;
            _powerPlantId = value?.Id ?? 0;
            Changed = true;
            RefreshRegistration();
        }
    }

    private readonly List<IConsumePower> _connectedConsumers = new();
    public bool ProducingPower => PowerPlant?.ProducingPower ?? false;
    public double MaximumPowerInWatts => PowerPlant?.MaximumPowerInWatts ?? 0.0;

    public bool CanBeginDrawDown(double wattage)
    {
        return PowerPlant?.CanBeginDrawDown(wattage) ?? false;
    }

    public void BeginDrawdown(IConsumePower item)
    {
        if (item == null || ReferenceEquals(item, this) || _connectedConsumers.Contains(item)) return;
        _connectedConsumers.Add(item);
        if (!_active || _powerPlant == null) return;
        if (ReferenceEquals(_registeredPowerPlant, _powerPlant))
        {
            _registeredPowerPlant.BeginDrawdown(item);
            return;
        }
        RefreshRegistration();
    }

    public void EndDrawdown(IConsumePower item)
    {
        if (!_connectedConsumers.Remove(item)) return;
        _registeredPowerPlant?.EndDrawdown(item);
        if (_connectedConsumers.Count == 0) ReleaseRegistration();
    }

    private void RefreshRegistration()
    {
        if (!_active) return;
        if (ReferenceEquals(_registeredPowerPlant, _powerPlant)) return;
        ReleaseRegistration();
        if (_powerPlant == null) return;
        _registeredPowerPlant = _powerPlant;
        foreach (var consumer in _connectedConsumers.ToList())
        {
            if (_registeredPowerPlant == null) break;
            var source = _registeredPowerPlant;
            source.BeginDrawdown(consumer);
            if (!ReferenceEquals(source, _registeredPowerPlant)) source.EndDrawdown(consumer);
        }
    }

    private void ReleaseRegistration()
    {
        var source = _registeredPowerPlant;
        _registeredPowerPlant = null;
        if (source == null) return;
        foreach (var consumer in _connectedConsumers.ToList()) source.EndDrawdown(consumer);
    }

    private void ResolvePowerPlant()
    {
        IImplantPowerPlant resolved = null;
        if (_powerPlantId != 0 && Parent.GetItemType<IImplant>()?.InstalledBody is { } body)
        {
            resolved = body.Implants
                .SelectNotNull(x => x.Parent.GetItemType<IImplantPowerPlant>())
                .FirstOrDefault(x => x.Id == _powerPlantId && !ReferenceEquals(x, this));
        }

        if (ReferenceEquals(_powerPlant, resolved)) return;
        _powerPlant = resolved;
        RefreshRegistration();
    }

    public bool CanDrawdownSpike(double wattage)
    {
        return PowerPlant?.CanDrawdownSpike(wattage) ?? false;
    }

    public bool DrawdownSpike(double wattage)
    {
        return PowerPlant?.DrawdownSpike(wattage) ?? false;
    }

	public bool CanDrawdownSpike(double wattage, TimeSpan duration) =>
		double.IsFinite(wattage) && wattage >= 0.0 && duration > TimeSpan.Zero &&
		(PowerPlant?.CanDrawdownSpike(wattage, duration) ?? false);

	public bool DrawdownSpike(double wattage, TimeSpan duration) =>
		double.IsFinite(wattage) && wattage >= 0.0 && duration > TimeSpan.Zero &&
		(PowerPlant?.DrawdownSpike(wattage, duration) ?? false);

    #endregion

    #region Overrides of GameItemComponent

    public override void FinaliseLoad()
    {
        ResolvePowerPlant();
    }

    public override void Login()
    {
        base.Login();
        _active = true;
        ResolvePowerPlant();
        RefreshRegistration();
    }

    public override void Quit()
    {
        _active = false;
        ReleaseRegistration();
        base.Quit();
    }

    public override void Delete()
    {
        Quit();
        base.Delete();
    }

    #endregion
}
