using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Construction.Grids;
using MudSharp.Construction.Boundary;
using MudSharp.Form.Shape;
using MudSharp.GameItems.Prototypes;
using MudSharp.Body;
using MudSharp.Movement;

#nullable enable annotations

namespace MudSharp.GameItems.Components;

public class ElectricGridFeederGameItemComponent : GameItemComponent, ICanConnectToElectricalGrid, IConnectable,
    IConsumePower, IProducePower
{
    protected ElectricGridFeederGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ElectricGridFeederGameItemComponentProto)newProto;
    }

    #region Constructors

    public ElectricGridFeederGameItemComponent(ElectricGridFeederGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ElectricGridFeederGameItemComponent(MudSharp.Models.GameItemComponent component,
        ElectricGridFeederGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ElectricGridFeederGameItemComponent(ElectricGridFeederGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        ElectricalGrid = Gameworld.Grids.Get(long.Parse(root.Element("Grid")?.Value ?? "0")) as IElectricalGrid;
        foreach (var entry in root.Element("ConnectedItems")?.Elements("Item") ?? [])
        {
            if (!long.TryParse(entry.Attribute("id")?.Value, out var id) || id <= 0 ||
                entry.Attribute("connectiontype")?.Value is not { } descriptor) continue;
            var pending = entry.Attribute("independent")?.Value == "false"
                ? _pendingDependentLoadTimeConnections
                : _pendingLoadTimeConnections;
            pending.Add(Tuple.Create(id, new ConnectorType(descriptor,
                int.TryParse(entry.Attribute("portindex")?.Value, out var portIndex) ? portIndex : null,
                int.TryParse(entry.Attribute("peerportindex")?.Value, out var peerPortIndex) ? peerPortIndex : null,
                entry.Attribute("portid")?.Value, entry.Attribute("peerportid")?.Value)));
        }
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ElectricGridFeederGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition", new XElement("Grid", ElectricalGrid?.Id ?? 0),
            SaveConnections(this, ConnectedItems, _pendingLoadTimeConnections, _pendingDependentLoadTimeConnections)).ToString();
    }

    #endregion

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Full;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (type == DescriptionType.Full)
        {
            StringBuilder sb = new();
            sb.AppendLine(description);
            sb.AppendLine(
                $"It has {(_prototype.Connections.Count == 1 ? "a connector" : "connectors")} of type {_prototype.Connections.Select(x => $"{x.ConnectionType.Colour(Telnet.Green)} ({Gendering.Get(x.Gender).GenderClass(true)})").ListToString()}.");
            if (ConnectedItems.Any())
            {
                sb.AppendLine();
            }

            foreach (Tuple<ConnectorType, IConnectable> item in ConnectedItems)
            {
                sb.AppendLine(
                    $"It is currently connected to {item.Item2.Parent.HowSeen(voyeur)} by a {item.Item1.ConnectionType.Colour(Telnet.Green)} connection.");
            }

            return sb.ToString();
        }

        return base.Decorate(voyeur, name, description, type, colour, flags);
    }

    #region ICanConnectToElectricalGrid Implementation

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
        if (Parent.Deleted) return;
        _gridActive = true;
        Parent.OnInventoryChange += Parent_OnInventoryChange;
        Parent.OnLocationChanged += Parent_OnLocationChanged;
        UpdateCarrierSubscription();
        FinaliseLoad();
        Parent.OnConnected += Parent_OnConnected;
        Parent.OnDisconnected += Parent_OnDisconnected;
        UpdateGridRegistration();
        foreach (var (port, peer) in _connectedItems.ToArray()) Parent_OnConnected(peer, port);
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
        Parent.OnConnected -= Parent_OnConnected;
        Parent.OnDisconnected -= Parent_OnDisconnected;
        _registeredGrid?.LeaveGrid((IProducePower)this);
        _registeredGrid = null;
        ReleaseSource();
        PreserveConnectionsForReconnect();
        base.Quit();
    }

    public override void Delete()
    {
        Quit();
        foreach (var peer in _connectedItems.Select(x => x.Item2).Distinct().ToArray()) RawDisconnect(peer, true);
        _pendingLoadTimeConnections.Clear();
        _pendingDependentLoadTimeConnections.Clear();
        ElectricalGrid = null;
        base.Delete();
    }

    internal override IEnumerable<ConnectorType> PendingPorts(long peerId, bool independent) =>
        (independent ? _pendingLoadTimeConnections : _pendingDependentLoadTimeConnections)
        .Where(x => x.Item1 == peerId).Select(x => x.Item2);

    internal override void RetainConnectionForReconnect(long peerId, ConnectorType port, bool independent)
    {
        var pending = independent ? _pendingLoadTimeConnections : _pendingDependentLoadTimeConnections;
        if (!pending.Any(x => x.Item1 == peerId && x.Item2.Equals(port)))
        {
            pending.Add(Tuple.Create(peerId, port));
            Changed = true;
        }
    }

    public override void FinaliseLoad()
    {
        RestorePendingConnections(this, _pendingLoadTimeConnections, loadMissingItems: false,
            connectorFilter: x => !x.Powered);
        RestorePendingConnections(this, _pendingDependentLoadTimeConnections, loadMissingItems: true,
            connectorFilter: x => !x.Powered);
        if (Parent is not GameItem { IsActive: true }) return;
        RestoreActivePendingConnections(_pendingLoadTimeConnections, loadMissingItems: false);
        RestoreActivePendingConnections(_pendingDependentLoadTimeConnections, loadMissingItems: true);
    }

    private void RestoreActivePendingConnections(List<Tuple<long, ConnectorType>> pending, bool loadMissingItems)
    {
        foreach (var saved in pending.ToArray())
        {
            if (!saved.Item2.Powered) continue;
            var item = Gameworld.Items.Get(saved.Item1);
            if (item is null && loadMissingItems)
            {
                item = Gameworld.TryGetItem(saved.Item1, true);
                item?.FinaliseLoadTimeTasks();
            }

            if (!pending.Contains(saved) || item is not GameItem { IsActive: true } ||
                (!loadMissingItems && !GameItemComponent.ArePhysicallyReachable(Parent, item))) continue;

            RestoreExactConnection(this, saved.Item2, item.GetItemTypes<IConnectable>()
                .Where(peer => peer is not null && !ReferenceEquals(peer, this) && peer.Independent != loadMissingItems));
        }
    }

    private void PreserveConnectionsForReconnect()
    {
        foreach (var peer in _connectedItems.Where(x => x.Item1.Powered).Select(x => x.Item2).Distinct().ToArray())
        {
            foreach (var ports in GetConnectedPortPairs(this, peer))
            {
                var pending = peer.Independent ? _pendingLoadTimeConnections : _pendingDependentLoadTimeConnections;
                if (!pending.Any(x => x.Item1 == peer.Parent.Id && x.Item2.Equals(ports.Local)))
                {
                    pending.Add(Tuple.Create(peer.Parent.Id, ports.Local));
                    Changed = true;
                }

                if (peer is GameItemComponent peerComponent && ports.Peer is { } peerPort)
                {
                    peerComponent.RetainConnectionForReconnect(Parent.Id, peerPort, Independent);
                }
            }

            RawDisconnect(peer, true);
        }
    }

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

        if (target is null) StopSourceDrawdown();
        _registeredGrid?.LeaveGrid((IProducePower)this);
        _registeredGrid = target;
        _registeredGrid?.JoinGrid((IProducePower)this);
        if (_registeredGrid is not null) StartSourceDrawdown();
    }
    #endregion

    #region Implementation of IConnectable

    private readonly List<Tuple<ConnectorType, IConnectable>> _connectedItems =
        new();

    private readonly List<Tuple<long, ConnectorType>> _pendingLoadTimeConnections =
        new();

    private readonly List<Tuple<long, ConnectorType>> _pendingDependentLoadTimeConnections =
        new();

    public IEnumerable<ConnectorType> Connections => _prototype.Connections;
    public IEnumerable<Tuple<ConnectorType, IConnectable>> ConnectedItems => _connectedItems;

    public IEnumerable<ConnectorType> FreeConnections
    {
        get
        {
            return ConnectableGameItemComponent.GetFreeConnections(Connections, ConnectedItems);
        }
    }

    public bool Independent => true;

    public bool CanBeConnectedTo(IConnectable other)
    {
        return FindPowerSource(other) is not null;
    }

    public bool CanConnect(ICharacter? actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out _, Parent, other?.Parent))
		{
			return false;
		}

        if (!FreeConnections.Any())
        {
            return false;
        }

        if (!other.FreeConnections.Any())
        {
            return false;
        }

        return FindPowerSource(other) is not null &&
               other.FreeConnections.Any(x => FreeConnections.Any(x.CompatibleWith)) &&
               other.CanBeConnectedTo(this);
    }

    public void Connect(ICharacter? actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other?.Parent))
		{
			actor?.OutputHandler.Send(manipulationReason);
			return;
		}

        if (FindPowerSource(other) is null) return;
        ConnectorType connection = FreeConnections.FirstOrDefault(x => other.FreeConnections.Any(y => y.CompatibleWith(x)));
        if (connection == null)
        {
            return;
        }

        var otherConnection = other.FreeConnections.First(x => x.CompatibleWith(connection));

        ConnectPair(this, connection, other, otherConnection);
        Changed = true;
    }

    public void RawConnect(IConnectable other, ConnectorType type)
    {
        _connectedItems.Add(Tuple.Create(type, other));
        ConsumeSavedConnection(this, other.Independent ? _pendingLoadTimeConnections : _pendingDependentLoadTimeConnections,
            other.Parent.Id, type);
        Parent.ConnectedItem(other, type);
        Changed = true;
    }

    public string WhyCannotConnect(ICharacter? actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other?.Parent))
		{
			return manipulationReason;
		}

        if (!FreeConnections.Any())
        {
            return
                $"You cannot connect {Parent.HowSeen(actor)} to {other.Parent.HowSeen(actor)} as the former has no free connection points.";
        }

        if (!other.FreeConnections.Any())
        {
            return
                $"You cannot connect {Parent.HowSeen(actor)} to {other.Parent.HowSeen(actor)} as the latter has no free connection points.";
        }

        if (!other.FreeConnections.Any(x => FreeConnections.Any(x.CompatibleWith)))
        {
            return
                $"You cannot connect {Parent.HowSeen(actor)} to {other.Parent.HowSeen(actor)} as none of the free connection points are compatible.";
        }

        if (FindPowerSource(other) is null)
        {
            return "An electrical grid feeder needs an independent power source, such as a generator socket or a power bank.";
        }

        return !other.CanBeConnectedTo(this)
            ? $"You cannot connect {Parent.HowSeen(actor)} to {other.Parent.HowSeen(actor)} as that item cannot be connected to."
            : $"You cannot connect {Parent.HowSeen(actor)} to {other.Parent.HowSeen(actor)} for an unknown reason.";
    }

    public bool CanDisconnect(ICharacter actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out _, Parent, other?.Parent))
		{
			return false;
		}

        return _connectedItems.Any(x => x.Item2 == other);
    }

    public void Disconnect(ICharacter actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other?.Parent))
		{
			actor?.OutputHandler.Send(manipulationReason);
			return;
		}

        RawDisconnect(other, true);
    }

    public void RawDisconnect(IConnectable other, bool handleEvents)
    {
        if (handleEvents)
        {
            other.RawDisconnect(this, false);
            foreach (Tuple<ConnectorType, IConnectable> connection in _connectedItems.Where(x => x.Item2 == other).ToList())
            {
                Parent.DisconnectedItem(other, connection.Item1);
                other.Parent.DisconnectedItem(this, connection.Item1);
            }
        }

        _connectedItems.RemoveAll(x => x.Item2 == other);
        Changed = true;
    }

    public string WhyCannotDisconnect(ICharacter actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other?.Parent))
		{
			return manipulationReason;
		}

        return _connectedItems.All(x => x.Item2 != other)
            ? $"You cannot disconnect {Parent.HowSeen(actor)} from {other.Parent.HowSeen(actor)} because they are not connected!"
            : $"You cannot disconnect {Parent.HowSeen(actor)} from {other.Parent.HowSeen(actor)} for an unknown reason";
    }

    public bool CanBeDisconnectedFrom(IConnectable other)
    {
        return true;
    }

    #endregion

    #region IProducePower Implementation

    public bool PrimaryLoadTimePowerProducer => false;
    public bool PrimaryExternalConnectionPowerProducer => false;
    public double FuelLevel => _connectedPowerSource?.FuelLevel ?? 0.0;
    public double MaximumPowerInWatts => _connectedPowerSource?.MaximumPowerInWatts ?? 0.0;

    public void BeginDrawdown(IConsumePower item)
    {
    }

    public void EndDrawdown(IConsumePower item)
    {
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

    public bool ProducingPower => _connectedPowerSource?.ProducingPower ?? false;

    private IProducePower _connectedPowerSource;
    private ConnectorType _connectedPowerSourceConnector;
    private bool _sourceDrawdownActive;

    private void Parent_OnConnected(IConnectable other, ConnectorType type)
    {
        if (!_gridActive || !type.Powered || _connectedPowerSource is not null)
        {
            return;
        }

        IProducePower power = FindPowerSource(other);
        if (power == null)
        {
            return;
        }

        _connectedPowerSource = power;
        _connectedPowerSourceConnector = type;
        StartSourceDrawdown();
    }

    private static IProducePower FindPowerSource(IConnectable other) => other.Parent.GetItemTypes<IProducePower>()
        .FirstOrDefault(x => x.PrimaryExternalConnectionPowerProducer && x.CanFeedElectricalGrid);

    private void Parent_OnDisconnected(IConnectable other, ConnectorType type)
    {
        if (other.Parent == _connectedPowerSource?.Parent &&
            (type.Equals(_connectedPowerSourceConnector) || type.CompatibleWith(_connectedPowerSourceConnector)))
        {
            ReleaseSource();
            _grid?.RecalculateGrid();
        }
    }

    private void ReleaseSource()
    {
        var source = _connectedPowerSource;
        StopSourceDrawdown();
        _connectedPowerSource = null;
        _connectedPowerSourceConnector = null;
    }

    private void StartSourceDrawdown()
    {
        if (_sourceDrawdownActive || _connectedPowerSource is null || _registeredGrid is null) return;
        _sourceDrawdownActive = true;
        _connectedPowerSource.BeginDrawdown(this);
    }

    private void StopSourceDrawdown()
    {
        if (!_sourceDrawdownActive) return;
        _sourceDrawdownActive = false;
        _connectedPowerSource?.EndDrawdown(this);
    }

    #endregion

    #region IConsumePower Implementation

    public double PowerConsumptionInWatts => _sourceDrawdownActive ? _connectedPowerSource?.MaximumPowerInWatts ?? 0.0 : 0.0;

    public void OnPowerCutIn()
    {
        ElectricalGrid?.RecalculateGrid();
    }

    public void OnPowerCutOut()
    {
        ElectricalGrid?.RecalculateGrid();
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
