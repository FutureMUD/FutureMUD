using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Construction;
using MudSharp.Construction.Grids;
using MudSharp.Construction.Boundary;
using MudSharp.Form.Shape;
using MudSharp.GameItems.Prototypes;
using MudSharp.Body;
using MudSharp.Movement;

#nullable enable annotations

namespace MudSharp.GameItems.Components;

public class ElectricGridOutletGameItemComponent : GameItemComponent, IConnectable, IProducePower, IConsumePower,
    IReportPowerDemand,
    ICanConnectToElectricalGrid
{
    protected ElectricGridOutletGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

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
        FinaliseLoad();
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
        PreserveConnectionsForReconnect();
        if (_powered) OnPowerCutOut();
        _registeredGrid?.LeaveGrid((IConsumePower)this);
        _registeredGrid = null;
        base.Quit();
    }

    public override void Delete()
    {
        foreach (var peer in _connectedItems.Select(x => x.Item2).Distinct().ToArray()) RawDisconnect(peer, true);
        _pendingLoadTimeConnections.Clear();
        _pendingDependentLoadTimeConnections.Clear();
        Quit();
        ElectricalGrid = null;
        base.Delete();
    }

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ElectricGridOutletGameItemComponentProto)newProto;
    }

    #region Constructors

    public ElectricGridOutletGameItemComponent(ElectricGridOutletGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ElectricGridOutletGameItemComponent(MudSharp.Models.GameItemComponent component,
        ElectricGridOutletGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ElectricGridOutletGameItemComponent(ElectricGridOutletGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        XElement element = root.Element("ConnectedItems");
        if (element != null)
        {
            foreach (XElement item in element.Elements("Item"))
            {
                var connection = LoadSavedConnector(item);
                if (item.Attribute("independent")?.Value == "false")
                {
                    _pendingDependentLoadTimeConnections.Add(Tuple.Create(long.Parse(item.Attribute("id").Value), connection));
                }
                else
                {
                    _pendingLoadTimeConnections.Add(Tuple.Create(long.Parse(item.Attribute("id").Value), connection));
                }
            }
        }

        element = root.Element("Grid");
        if (element != null)
        {
            ElectricalGrid = Gameworld.Grids.Get(long.Parse(element.Value)) as IElectricalGrid;
        }
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ElectricGridOutletGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("Grid", ElectricalGrid?.Id ?? 0),
            SaveConnections(this, ConnectedItems, _pendingLoadTimeConnections, _pendingDependentLoadTimeConnections)
        ).ToString();
    }

    #endregion

    private readonly List<Tuple<ConnectorType, IConnectable>> _connectedItems =
        new();

    private readonly List<Tuple<long, ConnectorType>> _pendingLoadTimeConnections =
        new();

    private readonly List<Tuple<long, ConnectorType>> _pendingDependentLoadTimeConnections =
        new();

    public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
    {
        ElectricalGrid = null;
        if (!_connectedItems.Any())
        {
            return false;
        }

        foreach (IConnectable connectedItem in _connectedItems.Select(x => x.Item2).ToList())
        {
            connectedItem.RawDisconnect(this, true);
            IConnectable newItemConnectable = newItem?.GetItemType<IConnectable>();
            if (newItemConnectable == null)
            {
                InsertAtParentSpatialLocation(connectedItem.Parent, location);
            }
            else
            {
                if (newItemConnectable.CanConnect(null, connectedItem))
                {
                    newItemConnectable.Connect(null, connectedItem);
                }
                else
                {
                    InsertAtParentSpatialLocation(connectedItem.Parent, location);
                }
            }
        }

        return false;
    }

    public override bool AffectsLocationOnDestruction => true;

    public override bool PreventsMovement()
    {
        return (Parent.InInventoryOf != null && ConnectedItems.Any(x => x.Item2.Independent)) ||
               ConnectedItems.Any(x => x.Item2.Independent && x.Item2.Parent.InInventoryOf != Parent.InInventoryOf);
    }

    public override string WhyPreventsMovement(ICharacter mover)
    {
        List<Tuple<ConnectorType, IConnectable>> preventingItems =
            ConnectedItems.Where(
                              x =>
                                  x.Item2.Independent &&
                                  (x.Item2.Parent.InInventoryOf == null ||
                                   x.Item2.Parent.InInventoryOf != Parent.InInventoryOf))
                          .ToList();
        return
            $"{Parent.HowSeen(mover)} is still connected to {preventingItems.Select(x => x.Item2.Parent.HowSeen(mover)).ListToString()}.";
    }

    public override void ForceMove()
    {
        List<Tuple<ConnectorType, IConnectable>> preventingItems =
            ConnectedItems.Where(
                              x =>
                                  x.Item2.Independent &&
                                  (x.Item2.Parent.InInventoryOf == null ||
                                   x.Item2.Parent.InInventoryOf != Parent.InInventoryOf))
                          .ToList();
        foreach (Tuple<ConnectorType, IConnectable> item in preventingItems)
        {
            RawDisconnect(item.Item2, true);
        }
    }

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
            sb.AppendLine(ElectricalGrid is null
                ? "It is not assigned to an electrical grid."
                : ProducingPower ? "It has power." : "It is waiting for power from the grid.");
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

    public override bool Take(IGameItem item)
    {
        if (_connectedItems.RemoveAll(x => x.Item2.Parent == item) > 0)
        {
            Changed = true;
            return true;
        }

        return false;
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
        _registeredGrid?.LeaveGrid((IConsumePower)this);
        _registeredGrid = target;
        _registeredGrid?.JoinGrid((IConsumePower)this);
    }

    #region Implementation of IConnectable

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
        return true; // The initiating connector checks the physical ports and manipulation permissions.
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

        return other.FreeConnections.Any(x => FreeConnections.Any(x.CompatibleWith)) &&
               other.CanBeConnectedTo(this);
    }

    public void Connect(ICharacter? actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other?.Parent))
		{
			actor?.OutputHandler.Send(manipulationReason);
			return;
		}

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

    #region Implementation of IProducePower

    public bool PrimaryLoadTimePowerProducer => false;
    public bool PrimaryExternalConnectionPowerProducer => true;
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
        return true;
    }

    public bool CanDrawdownSpike(double wattage)
    {
        return ProducingPower && ElectricalGrid.CanDrawdownSpike(wattage);
    }

    public bool DrawdownSpike(double wattage)
    {
        return CanDrawdownSpike(wattage) && ElectricalGrid.DrawdownSpike(wattage);
    }

    public double MaximumPowerInWatts =>
        ElectricalGrid != null ? ElectricalGrid.TotalSupply - ElectricalGrid.TotalDrawdown : 0.0;

    public bool ProducingPower => ElectricalGrid != null && _powered;

    #endregion

    #region Implementation of IConsumePower

    public double PowerConsumptionInWatts => _powerUsers.Sum(x => x.PowerConsumptionInWatts);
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
