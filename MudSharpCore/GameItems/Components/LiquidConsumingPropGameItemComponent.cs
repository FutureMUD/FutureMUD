using MudSharp.GameItems;
#nullable enable
using MudSharp.Body;
using MudSharp.Form.Material;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

public class LiquidConsumingPropGameItemComponent : GameItemComponent, ILiquidContainer, IConnectable
{
    protected LiquidConsumingPropGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    private LiquidMixture? _liquidMixture;
    private readonly List<Tuple<ConnectorType, IConnectable>> _connectedItems = [];
    private readonly List<Tuple<long, ConnectorType>> _pendingLoadTimeConnections = [];
    private readonly List<Tuple<long, ConnectorType>> _pendingDependentLoadTimeConnections = [];
    private bool _heartbeatOn;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (LiquidConsumingPropGameItemComponentProto)newProto;
        if (LiquidMixture != null && LiquidMixture.TotalVolume > LiquidCapacity)
        {
            LiquidMixture.SetLiquidVolume(LiquidCapacity);
        }
    }

    public LiquidConsumingPropGameItemComponent(LiquidConsumingPropGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public LiquidConsumingPropGameItemComponent(Models.GameItemComponent component,
        LiquidConsumingPropGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public LiquidConsumingPropGameItemComponent(LiquidConsumingPropGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
        if (rhs.LiquidMixture != null)
        {
            LiquidMixture = new LiquidMixture(rhs.LiquidMixture);
        }
    }

    private void LoadFromXml(XElement root)
    {
        if (root.Element("Mix") != null)
        {
            LiquidMixture = new LiquidMixture(root.Element("Mix")!, Gameworld);
        }
        else if (root.Element("NoLiquid") == null && root.Element("Liquid") != null)
        {
            ILiquid? liquid = Gameworld.Liquids.Get(long.Parse(root.Element("Liquid")!.Value));
            if (liquid != null)
            {
                LiquidMixture = new LiquidMixture(new[]
                {
                    new LiquidInstance
                    {
                        Liquid = liquid,
                        Amount = double.Parse(root.Element("LiquidQuantity")?.Value ?? "0.0")
                    }
                }, Gameworld);
            }
        }

        XElement? connectors = root.Element("ConnectedItems");
        if (connectors != null)
        {
            foreach (XElement item in connectors.Elements("Item"))
            {
                ConnectorType connector = LoadSavedConnector(item);
                if (item.Attribute("independent")?.Value == "false")
                {
                    _pendingDependentLoadTimeConnections.Add(Tuple.Create(long.Parse(item.Attribute("id")!.Value), connector));
                }
                else
                {
                    _pendingLoadTimeConnections.Add(Tuple.Create(long.Parse(item.Attribute("id")!.Value), connector));
                }
            }
        }
    }

    internal override IEnumerable<ConnectorType> PendingPorts(long peerId, bool independent) =>
        (independent ? _pendingLoadTimeConnections : _pendingDependentLoadTimeConnections)
        .Where(x => x.Item1 == peerId).Select(x => x.Item2);

    public override void FinaliseLoad()
    {
        RestorePendingConnections(this, _pendingLoadTimeConnections, loadMissingItems: false);
        RestorePendingConnections(this, _pendingDependentLoadTimeConnections, loadMissingItems: true);
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new LiquidConsumingPropGameItemComponent(this, newParent, temporary);
    }

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            LiquidMixture?.SaveToXml() ?? new XElement("NoLiquid"),
            SaveConnections(this, ConnectedItems, _pendingLoadTimeConnections, _pendingDependentLoadTimeConnections)
        ).ToString();
    }

    private void CheckHeartbeat()
    {
        if (_heartbeatOn && (LiquidMixture?.IsEmpty != false || ConsumptionPerSecond <= 0.0))
        {
            EndHeartbeat();
            return;
        }

        if (!_heartbeatOn && LiquidMixture?.IsEmpty == false && ConsumptionPerSecond > 0.0)
        {
            StartHeartbeat();
        }
    }

    private void StartHeartbeat()
    {
        if (_heartbeatOn)
        {
            return;
        }

        Gameworld.HeartbeatManager.SecondHeartbeat += HeartbeatManagerOnSecondHeartbeat;
        _heartbeatOn = true;
    }

    private void HeartbeatManagerOnSecondHeartbeat()
    {
        if (LiquidMixture?.IsEmpty != false)
        {
            CheckHeartbeat();
            return;
        }

        ReduceLiquidQuantity(Math.Min(ConsumptionPerSecond, LiquidVolume), null!, "consumed");
        CheckHeartbeat();
    }

    private void EndHeartbeat()
    {
        if (!_heartbeatOn)
        {
            return;
        }

        Gameworld.HeartbeatManager.SecondHeartbeat -= HeartbeatManagerOnSecondHeartbeat;
        _heartbeatOn = false;
    }

    public override void Delete()
    {
        foreach (var peer in _connectedItems.Select(x => x.Item2).Distinct().ToArray()) RawDisconnect(peer, true);
        base.Delete();
        EndHeartbeat();
        _connectedItems.Clear();
    }

    public override void Quit()
    {
        base.Quit();
        EndHeartbeat();
    }

    public override void Login()
    {
        FinaliseLoad();
        base.Login();
        CheckHeartbeat();
    }

    public LiquidMixture? LiquidMixture
    {
        get => _liquidMixture;
        set
        {
            _liquidMixture = value;
            Changed = true;
            CheckHeartbeat();
        }
    }

    public double LiquidCapacity => _prototype.LiquidCapacity;
    public bool CanBeEmptiedWhenInRoom => _prototype.CanBeEmptiedWhenInRoom;
    public double ConsumptionPerSecond => _prototype.ConsumptionPerSecond;
    public bool Transparent => _prototype.Transparent;
    public string ContentsPreposition => _prototype.ContentsPreposition;
    public double LiquidVolume => LiquidMixture?.TotalVolume ?? 0.0;

    private void AdjustLiquidQuantity(double amount, ICharacter who, string action)
    {
        if (LiquidMixture == null)
        {
            return;
        }

        LiquidMixture.AddLiquidVolume(amount);
        if (LiquidMixture.IsEmpty)
        {
            LiquidMixture = null;
        }

        Changed = true;
        CheckHeartbeat();
    }

    public void AddLiquidQuantity(double amount, ICharacter who, string action)
    {
        if (LiquidMixture == null)
        {
            return;
        }

        if (LiquidMixture.TotalVolume + amount > LiquidCapacity)
        {
            amount = LiquidCapacity - LiquidMixture.TotalVolume;
        }

        if (LiquidMixture.TotalVolume + amount < 0)
        {
            amount = -1 * LiquidMixture.TotalVolume;
        }

        AdjustLiquidQuantity(amount, who, action);
    }

    public void ReduceLiquidQuantity(double amount, ICharacter who, string action)
    {
        if (LiquidMixture == null)
        {
            return;
        }

        if (LiquidMixture.TotalVolume - amount > LiquidCapacity)
        {
            amount = (LiquidCapacity - LiquidMixture.TotalVolume) * -1;
        }

        if (LiquidMixture.TotalVolume - amount < 0)
        {
            amount = LiquidMixture.TotalVolume;
        }

        AdjustLiquidQuantity(amount * -1, who, action);
    }

    public void MergeLiquid(LiquidMixture otherMixture, ICharacter who, string action)
    {
        if (otherMixture == null)
        {
            return;
        }

        if (LiquidMixture == null)
        {
            LiquidMixture = otherMixture.Clone(Math.Min(otherMixture.TotalVolume, LiquidCapacity));
        }
        else
        {
            double remainingCapacity = LiquidCapacity - LiquidMixture.TotalVolume;
            if (remainingCapacity <= 0.0)
            {
                return;
            }

            LiquidMixture.AddLiquid(otherMixture.Clone(Math.Min(otherMixture.TotalVolume, remainingCapacity)));
        }

        if (LiquidMixture.IsEmpty)
        {
            LiquidMixture = null;
        }

        Changed = true;
        CheckHeartbeat();
    }

    public LiquidMixture? RemoveLiquidAmount(double amount, ICharacter who, string action)
    {
        if (LiquidMixture == null)
        {
            return null;
        }

        LiquidMixture newMixture = LiquidMixture.RemoveLiquidVolume(amount);
        Changed = true;
        if (LiquidMixture.IsEmpty)
        {
            LiquidMixture = null;
        }

        CheckHeartbeat();
        return newMixture;
    }

    public bool IsOpen => true;
    public bool CanOpen(IBody opener)
    {
        return false;
    }

    public WhyCannotOpenReason WhyCannotOpen(IBody opener)
    {
        return WhyCannotOpenReason.NotOpenable;
    }

    public void Open()
    {
    }
    public bool CanClose(IBody closer)
    {
        return false;
    }

    public WhyCannotCloseReason WhyCannotClose(IBody closer)
    {
        return WhyCannotCloseReason.NotOpenable;
    }

    public void Close()
    {
    }
    #pragma warning disable CS0067 // Liquid-consuming props satisfy IOpenable but do not raise open/close events.
    public event OpenableEvent? OnOpen;
    public event OpenableEvent? OnClose;
    #pragma warning restore CS0067

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Contents || type == DescriptionType.Full || type == DescriptionType.Evaluate;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        switch (type)
        {
            case DescriptionType.Contents:
                if (LiquidMixture?.IsEmpty == false)
                {
                    return $"It is currently filled with {LiquidMixture.Describe(voyeur, longDescription: true)}.";
                }

                return $"{description}\n\nIt is currently empty.";
            case DescriptionType.Evaluate:
                return $"{description}\nIt can hold {Gameworld.UnitManager.DescribeMostSignificantExact(LiquidCapacity, Framework.Units.UnitType.FluidVolume, voyeur).ColourValue()} and consumes {ConsumptionPerSecond:N2} units per second.";
            case DescriptionType.Full:
                StringBuilder sb = new();
                sb.AppendLine(description);
                sb.AppendLine(
                    $"It can hold {Gameworld.UnitManager.DescribeMostSignificantExact(LiquidCapacity, Framework.Units.UnitType.FluidVolume, voyeur).ColourValue()} and consumes {ConsumptionPerSecond:N2} units per second.");
                sb.AppendLine(
                    $"It is {(Transparent ? "transparent".ColourValue() : "not transparent".ColourError())} and can {(CanBeEmptiedWhenInRoom ? "" : "not ")}be emptied when in the room.");
                if (LiquidMixture?.IsEmpty == false)
                {
                    sb.AppendLine($"It currently contains {LiquidMixture.Describe(voyeur, longDescription: true)}.");
                }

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
        return true;
    }

    public bool CanConnect(ICharacter? actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out _, Parent, other.Parent))
		{
			return false;
		}

        if (!FreeConnections.Any() || !other.FreeConnections.Any())
        {
            return false;
        }

        return other.FreeConnections.Any(x => _prototype.Connections.Any(x.CompatibleWith)) &&
               other.CanBeConnectedTo(this);
    }

    public void Connect(ICharacter? actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other.Parent))
		{
			actor?.OutputHandler.Send(manipulationReason);
			return;
		}

        ConnectorType? connection = FreeConnections.FirstOrDefault(x => other.FreeConnections.Any(y => y.CompatibleWith(x)));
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
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other.Parent))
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

        if (!other.FreeConnections.Any(x => _prototype.Connections.Any(x.CompatibleWith)))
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
		if (!ItemManipulationGuard.CanManipulate(actor, out _, Parent, other.Parent))
		{
			return false;
		}

        return _connectedItems.Any(x => x.Item2 == other);
    }

    public void Disconnect(ICharacter actor, IConnectable other)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other.Parent))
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
            foreach (Tuple<ConnectorType, IConnectable>? connection in _connectedItems.Where(x => x.Item2 == other).ToList())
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
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent, other.Parent))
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
}
