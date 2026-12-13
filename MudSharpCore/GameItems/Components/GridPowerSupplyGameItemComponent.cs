#nullable enable annotations

using MudSharp.Construction.Grids;
using MudSharp.Construction.Boundary;
using MudSharp.Form.Shape;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Body;
using MudSharp.Movement;

namespace MudSharp.GameItems.Components;

public class GridPowerSupplyGameItemComponent : GameItemComponent, IProducePower, IConsumePower, IReportPowerDemand,
    IRefreshPowerDemand,
    ICanConnectToElectricalGrid
{
    protected GridPowerSupplyGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (GridPowerSupplyGameItemComponentProto)newProto;
    }

    private IElectricalGrid _grid;
    private bool _gridActive;
    private IElectricalGrid _registeredGrid;
    private ICharacter _carrier;

    public IElectricalGrid ElectricalGrid
    {
        get => _grid;
        set
        {
            if (ReferenceEquals(_grid, value)) return;
            _grid = value;
            Changed = true;
            if (!_gridActive) return;
            UpdateGridRegistration();
        }
    }

    public override void Login()
    {
        base.Login();
        if (_gridActive) return;
        _gridActive = true;
        Parent.OnInventoryChange += Parent_OnInventoryChange;
        Parent.OnLocationChanged += Parent_OnLocationChanged;
        UpdateCarrierSubscription();
        UpdateGridRegistration();
        _grid?.RecalculateGrid();
    }

    public override void Quit()
    {
        if (!_gridActive) return;
        _gridActive = false;
        Parent.OnInventoryChange -= Parent_OnInventoryChange;
        Parent.OnLocationChanged -= Parent_OnLocationChanged;
        _carrier?.OnMoved -= Carrier_OnMoved;
        _carrier?.OnLocationChanged -= Carrier_OnLocationChanged;
        _carrier = null;
        if (_powered) OnPowerCutOut();
        _registeredGrid?.LeaveGrid((IConsumePower)this);
        _registeredGrid = null;
        base.Quit();
    }

    public override void Delete()
    {
        Quit();
        ElectricalGrid = null;
        base.Delete();
    }

    #region Constructors

    public GridPowerSupplyGameItemComponent(GridPowerSupplyGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public GridPowerSupplyGameItemComponent(MudSharp.Models.GameItemComponent component,
        GridPowerSupplyGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public GridPowerSupplyGameItemComponent(GridPowerSupplyGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        XElement element = root.Element("Grid");
        if (element != null)
        {
            ElectricalGrid = Gameworld.Grids.Get(long.Parse(element.Value)) as IElectricalGrid;
        }
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new GridPowerSupplyGameItemComponent(this, newParent, temporary);
    }

    #endregion

    private void Parent_OnInventoryChange(InventoryState oldState, InventoryState newState, IGameItem item)
    {
        UpdateCarrierSubscription();
        UpdateGridRegistration();
    }

    private void Parent_OnLocationChanged(ILocateable locatable, IRoomExit exit) => UpdateGridRegistration();

    private void Carrier_OnLocationChanged(ILocateable locatable, IRoomExit exit) => UpdateGridRegistration();

    private void Carrier_OnMoved(object sender, MoveEventArgs e) => UpdateGridRegistration();

    private void UpdateCarrierSubscription()
    {
        var carrier = Parent.InInventoryOf?.Actor;
        if (ReferenceEquals(carrier, _carrier)) return;
        if (_carrier is not null) _carrier.OnMoved -= Carrier_OnMoved;
        if (_carrier is not null) _carrier.OnLocationChanged -= Carrier_OnLocationChanged;
        _carrier = carrier;
        if (_gridActive && _carrier is not null)
        {
            _carrier.OnMoved += Carrier_OnMoved;
            _carrier.OnLocationChanged += Carrier_OnLocationChanged;
        }
    }

    private void UpdateGridRegistration()
    {
        var target = _gridActive && _grid is not null &&
                     GameItemComponent.PhysicalLocations(Parent).Any(location => _grid.Locations.Any(x => ReferenceEquals(x, location)))
            ? _grid
            : null;
        if (ReferenceEquals(target, _registeredGrid)) return;
        _registeredGrid?.LeaveGrid((IConsumePower)this);
        _registeredGrid = target;
        _registeredGrid?.JoinGrid((IConsumePower)this);
    }

    public void RefreshPowerDemand(Action afterAllocation)
    {
        ArgumentNullException.ThrowIfNull(afterAllocation);
        var grid = _registeredGrid;
        if (!_gridActive || grid is null)
        {
            afterAllocation();
            return;
        }

        grid.RecalculateGrid(() =>
        {
            if (_gridActive && ReferenceEquals(grid, _registeredGrid) && ReferenceEquals(grid, _grid))
            {
                afterAllocation();
            }
        });
    }

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition", new XElement("Grid", ElectricalGrid?.Id ?? 0)).ToString();
    }

    #endregion

    #region Implementation of IProducePower

    public bool PrimaryLoadTimePowerProducer => true;
    public bool PrimaryExternalConnectionPowerProducer => false;
    public double FuelLevel => 1.0;
    private readonly List<IConsumePower> _connectedConsumers = new();
    private readonly List<IConsumePower> _powerUsers = new();
    private bool _powered;

    public void BeginDrawdown(IConsumePower item)
    {
        if (!_connectedConsumers.Contains(item))
        {
            _connectedConsumers.Add(item);
        }

        ElectricalGrid?.RecalculateGrid(() =>
        {
            if (!ProducingPower || !_connectedConsumers.Contains(item) || _powerUsers.Contains(item)) return;
            _powerUsers.Add(item);
            item.OnPowerCutIn();
        });
    }

    public void EndDrawdown(IConsumePower item)
    {
        _connectedConsumers.Remove(item);
        if (_powerUsers.Remove(item))
        {
            item.OnPowerCutOut();
        }
        ElectricalGrid?.RecalculateGrid();
    }

    public bool CanBeginDrawDown(double wattage)
    {
        return RequestedPowerInWatts + wattage <= MaximumPowerInWatts;
    }

    public bool CanDrawdownSpike(double wattage)
    {
        return ProducingPower && RequestedPowerInWatts + wattage <= MaximumPowerInWatts &&
               ElectricalGrid.CanDrawdownSpike(wattage);
    }

    public bool DrawdownSpike(double wattage)
    {
        return CanDrawdownSpike(wattage) && ElectricalGrid.DrawdownSpike(wattage);
    }

    public double MaximumPowerInWatts => _prototype.Wattage *
                                         Parent.EffectsOfType<IMagicPowerOrFuelEnhancementEffect>(x =>
                                                   x.AppliesToPoweredItem(Parent))
                                               .Aggregate(1.0,
                                                   (current, effect) => current *
                                                                        effect.PowerProductionMultiplier);

    public bool ProducingPower => ElectricalGrid != null && _powered;

    private double CurrentDrawdown => _powerUsers.Sum(x => x.PowerConsumptionInWatts);

    #endregion

    #region IConsumePower Implementation

    public double PowerConsumptionInWatts => CurrentDrawdown;
    public double RequestedPowerInWatts => _connectedConsumers.Sum(x => x.GetRequestedPowerInWatts());

    public void OnPowerCutIn()
    {
        if (_powered) return;
        _powered = true;
        foreach (IConsumePower item in _connectedConsumers.ToArray())
        {
            if (!_powered) break;
            if (!_connectedConsumers.Contains(item) || _powerUsers.Contains(item)) continue;
            _powerUsers.Add(item);
            item.OnPowerCutIn();
        }
    }

    public void OnPowerCutOut()
    {
        if (!_powered && _powerUsers.Count == 0) return;
        _powered = false;
        var previousPowerUsers = _powerUsers.ToList();
        _powerUsers.Clear();
        foreach (IConsumePower item in previousPowerUsers)
        {
            item.OnPowerCutOut();
        }
    }

    #endregion

    #region ICanConnectToGrid Implementation

    string ICanConnectToGrid.GridType => "Electrical";

    IGrid? ICanConnectToGrid.Grid
    {
        get => ElectricalGrid;
        set => ElectricalGrid = value as IElectricalGrid;
    }

    #endregion
}
