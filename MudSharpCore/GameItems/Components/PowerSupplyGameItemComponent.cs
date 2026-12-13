using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

public class PowerSupplyGameItemComponent : GameItemComponent, IProducePower, IConsumePower, IReportPowerDemand,
    IRefreshPowerDemand
{
    protected PowerSupplyGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (PowerSupplyGameItemComponentProto)newProto;
    }

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition").ToString();
    }

    #endregion

    #region IProducePower Implementation

    public bool PrimaryLoadTimePowerProducer => false;
    public bool PrimaryExternalConnectionPowerProducer => false;
    public double FuelLevel => _connectedPowerSource?.FuelLevel ?? 0.0;
    private readonly List<IConsumePower> _connectedConsumers = new();
    private readonly List<IConsumePower> _powerUsers = new();
    public double MaximumPowerInWatts => _connectedPowerSource?.MaximumPowerInWatts ?? 0.0;

    public void BeginDrawdown(IConsumePower item)
    {
        if (!_connectedConsumers.Contains(item))
        {
            _connectedConsumers.Add(item);
        }

        RefreshPowerDemand(SupplyPower);

        void SupplyPower()
        {
            if (!ProducingPower || !_connectedConsumers.Contains(item) || _powerUsers.Contains(item)) return;
            _powerUsers.Add(item);
            item.OnPowerCutIn();
        }
    }

    public void EndDrawdown(IConsumePower item)
    {
        _connectedConsumers.Remove(item);
        if (_powerUsers.Remove(item))
        {
            item.OnPowerCutOut();
        }

        RefreshPowerDemand(static () => { });
    }

    public bool CanBeginDrawDown(double wattage)
    {
        return _connectedPowerSource?.CanBeginDrawDown(wattage) ?? false;
    }

    public bool CanDrawdownSpike(double wattage)
    {
        return _connectedPowerSource?.CanDrawdownSpike(wattage) ?? false;
    }

    public bool DrawdownSpike(double wattage)
    {
        return _connectedPowerSource?.DrawdownSpike(wattage) ?? false;
    }

	public bool CanDrawdownSpike(double wattage, TimeSpan duration) =>
		double.IsFinite(wattage) && wattage >= 0.0 && duration > TimeSpan.Zero &&
		(_connectedPowerSource?.CanDrawdownSpike(wattage, duration) ?? false);

	public bool DrawdownSpike(double wattage, TimeSpan duration) =>
		double.IsFinite(wattage) && wattage >= 0.0 && duration > TimeSpan.Zero &&
		(_connectedPowerSource?.DrawdownSpike(wattage, duration) ?? false);

    public bool ProducingPower => _receivingPower;

    private IProducePower _connectedPowerSource;
    private ConnectorType _connectedPowerSourceConnector;
    private bool _active;
    private long _connectionEpoch;
    private bool _receivingPower;

    private void Parent_OnConnected(IConnectable other, ConnectorType type)
    {
        if (!_active || !type.Powered || _connectedPowerSource is not null)
        {
            return;
        }

        IProducePower power = other.Parent.GetItemTypes<IProducePower>()
                         .FirstOrDefault(x => x.PrimaryExternalConnectionPowerProducer);
        if (power == null)
        {
            return;
        }

        _connectedPowerSource = power;
        _connectedPowerSourceConnector = type;
        ++_connectionEpoch;
        power.BeginDrawdown(this);
    }

    private void Parent_OnDisconnected(IConnectable other, ConnectorType type)
    {
        if (other.Parent == _connectedPowerSource?.Parent &&
            (type.Equals(_connectedPowerSourceConnector) || type.CompatibleWith(_connectedPowerSourceConnector)))
        {
            ReleasePowerSource();
        }
    }

    private void ReleasePowerSource()
    {
        var source = _connectedPowerSource;
        if (source is null) return;
        ++_connectionEpoch;
        _connectedPowerSource = null;
        _connectedPowerSourceConnector = null;
        OnPowerCutOut();
        source.EndDrawdown(this);
    }

    public void RefreshPowerDemand(Action afterAllocation)
    {
        ArgumentNullException.ThrowIfNull(afterAllocation);
        var source = _connectedPowerSource;
        if (!_active || source is null)
        {
            afterAllocation();
            return;
        }

        var epoch = _connectionEpoch;
        void CompleteRefresh()
        {
            if (_active && epoch == _connectionEpoch && ReferenceEquals(source, _connectedPowerSource))
            {
                afterAllocation();
            }
        }

        if (source is IRefreshPowerDemand refreshable)
        {
            refreshable.RefreshPowerDemand(CompleteRefresh);
            return;
        }

        if (source is ICanConnectToElectricalGrid { ElectricalGrid: { } grid })
        {
            grid.RecalculateGrid(CompleteRefresh);
            return;
        }

        CompleteRefresh();
    }

    #endregion

    #region IConsumePower Implementation

    public double PowerConsumptionInWatts => _powerUsers.Sum(x => x.PowerConsumptionInWatts);
    public double RequestedPowerInWatts => _connectedConsumers.Sum(x => x.GetRequestedPowerInWatts());

    public void OnPowerCutIn()
    {
        if (!_active || _connectedPowerSource is null) return;
        _receivingPower = true;
        foreach (IConsumePower item in _connectedConsumers.ToArray())
        {
            if (!ProducingPower) break;
            if (!_connectedConsumers.Contains(item) || _powerUsers.Contains(item)) continue;
            _powerUsers.Add(item);
            item.OnPowerCutIn();
        }
    }

    public void OnPowerCutOut()
    {
        _receivingPower = false;
        var previousPowerUsers = _powerUsers.ToArray();
        _powerUsers.Clear();
        foreach (IConsumePower item in previousPowerUsers)
        {
            item.OnPowerCutOut();
        }

    }

    #endregion

    #region Constructors

    public override void Login()
    {
        base.Login();
        if (_active) return;
        _active = true;
        Parent.OnConnected += Parent_OnConnected;
        Parent.OnDisconnected += Parent_OnDisconnected;
        foreach (var (port, peer) in Parent.ConnectedItems.ToArray()) Parent_OnConnected(peer, port);
    }

    public override void Quit()
    {
        if (_active)
        {
            _active = false;
            Parent.OnConnected -= Parent_OnConnected;
            Parent.OnDisconnected -= Parent_OnDisconnected;
        }
        ReleasePowerSource();
        base.Quit();
    }

    public override void Delete()
    {
        Quit();
        Parent.OnConnected -= Parent_OnConnected;
        Parent.OnDisconnected -= Parent_OnDisconnected;
        base.Delete();
    }

    public PowerSupplyGameItemComponent(PowerSupplyGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public PowerSupplyGameItemComponent(MudSharp.Models.GameItemComponent component,
        PowerSupplyGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public PowerSupplyGameItemComponent(PowerSupplyGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        // TODO
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new PowerSupplyGameItemComponent(this, newParent, temporary);
    }

    #endregion
}
