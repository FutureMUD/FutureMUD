using MudSharp.GameItems;

namespace MudSharp.Construction.Grids;

public class ElectricalGrid : GridBase, IElectricalGrid
{
    public ElectricalGrid(Models.Grid grid, IFuturemud gameworld) : base(grid, gameworld)
    {
        XElement root = XElement.Parse(grid.Definition);
        foreach (XElement element in root.Elements("Consumer"))
        {
            _connectedConsumerIds.Add(EndpointId.FromXml(element));
        }

        foreach (XElement element in root.Elements("Producer"))
        {
            _connectedProducerIds.Add(EndpointId.FromXml(element));
        }
    }

    public ElectricalGrid(IFuturemud gameworld, IRoom initialLocation) : base(gameworld, initialLocation)
    {
    }

    public ElectricalGrid(IElectricalGrid rhs) : base(rhs)
    {
    }

    protected override XElement SaveDefinition()
    {
        XElement @base = base.SaveDefinition();
        foreach (IConsumePower consumer in _connectedConsumers)
        {
            @base.Add(EndpointId.ToXml("Consumer", consumer));
        }

        foreach (IProducePower producer in _connectedProducers)
        {
            @base.Add(EndpointId.ToXml("Producer", producer));
        }

        @base.Add(_connectedConsumerIds.Select(x => x.ToXml("Consumer")));
        @base.Add(_connectedProducerIds.Select(x => x.ToXml("Producer")));
        return @base;
    }

    public override string GridType => "Electrical";

    public override void LoadTimeInitialise()
    {
        base.LoadTimeInitialise();
        foreach (EndpointId endpoint in _connectedConsumerIds.ToArray())
        {
            IConsumePower consumer = FindEndpoint<IConsumePower>(endpoint);
            if (consumer is null) continue;
            _connectedConsumerIds.Remove(endpoint);
            if (RestoreAffiliation(consumer) && !_connectedConsumers.Contains(consumer))
            {
                _connectedConsumers.Add(consumer);
                _idleConsumers.Add(consumer);
            }
        }

        foreach (EndpointId endpoint in _connectedProducerIds.ToArray())
        {
            IProducePower producer = FindEndpoint<IProducePower>(endpoint);
            if (producer is null) continue;
            _connectedProducerIds.Remove(endpoint);
            if (RestoreAffiliation(producer) && !_connectedProducers.Contains(producer))
            {
                _connectedProducers.Add(producer);
            }
        }

        RecalculateGrid();
    }

    public double TotalSupply => _connectedProducers.Sum(x => x.MaximumPowerInWatts);
    public double TotalDrawdown => _connectedConsumers.Except(_idleConsumers)
        .Sum(x => x.GetRequestedPowerInWatts());

    private readonly List<EndpointId> _connectedConsumerIds = new();
    private readonly List<IConsumePower> _connectedConsumers = new();

    private readonly List<EndpointId> _connectedProducerIds = new();
    private readonly List<IProducePower> _connectedProducers = new();

    private readonly List<IConsumePower> _idleConsumers = new();
    private readonly Queue<Action> _afterAllocation = new();
    private bool _deleted;
    private bool _recalculating;
    private bool _recalculationRequested;

    private bool RestoreAffiliation(IGameItemComponent component)
    {
        if (component is not ICanConnectToElectricalGrid endpoint) return true;
        if (endpoint.ElectricalGrid is null) endpoint.ElectricalGrid = this;
        // Configured endpoints join as part of their own activation.
        return false;
    }

    private T FindEndpoint<T>(EndpointId endpoint) where T : class, IGameItemComponent
    {
        if (endpoint.ItemId != 0)
        {
            var item = Gameworld.Items.Get(endpoint.ItemId) ?? Locations.SelectMany(x => x.GameItems)
                .FirstOrDefault(x => x.Id == endpoint.ItemId);
            return item?.GetItemTypes<T>().FirstOrDefault(x => x.Id == endpoint.ComponentId);
        }

        // The historical grid writer stored the component ID as element text.
        return Gameworld.Items.Concat(Locations.SelectMany(x => x.GameItems))
            .SelectMany(x => x.GetItemTypes<T>()).FirstOrDefault(x => x.Id == endpoint.LegacyId);
    }

    public void JoinGrid(IConsumePower consumer)
    {
        if (_deleted || _connectedConsumers.Contains(consumer)) return;
        _idleConsumers.Add(consumer);
        _connectedConsumers.Add(consumer);
        Changed = true;
        RecalculateGrid();
    }

    public void LeaveGrid(IConsumePower consumer)
    {
        if (!_connectedConsumers.Remove(consumer)) return;
        var wasIdle = _idleConsumers.Remove(consumer);
        if (!_deleted) Changed = true;
        if (!wasIdle) consumer.OnPowerCutOut();
        RecalculateGrid();
    }

    public void JoinGrid(IProducePower producer)
    {
        if (_deleted || _connectedProducers.Contains(producer)) return;
        _connectedProducers.Add(producer);
        Changed = true;
        RecalculateGrid();
    }

    public void LeaveGrid(IProducePower producer)
    {
        if (!_connectedProducers.Remove(producer)) return;
        if (!_deleted) Changed = true;
        RecalculateGrid();
    }

    public bool DrawdownSpike(double wattage) => ((IElectricalGrid)this).CanDrawdownSpike(wattage);

    public override void Delete()
    {
        if (_deleted) return;
        base.Delete();
        _deleted = true;
        _afterAllocation.Clear();
        _connectedConsumerIds.Clear();
        _connectedProducerIds.Clear();

        List<Exception> failures = new();
        foreach (IProducePower producer in _connectedProducers.ToArray())
        {
            TryDetach(producer, () => LeaveGrid(producer));
        }

        foreach (IConsumePower consumer in _connectedConsumers.ToArray())
        {
            TryDetach(consumer, () => LeaveGrid(consumer));
        }

        if (failures.Count > 0)
        {
            throw new AggregateException("A power callback failed during electrical grid deletion.", failures);
        }

        void TryDetach(IGameItemComponent component, Action leave)
        {
            try
            {
                if (component is ICanConnectToElectricalGrid endpoint && ReferenceEquals(endpoint.ElectricalGrid, this))
                {
                    endpoint.ElectricalGrid = null;
                }

                leave();
            }
            catch (Exception exception)
            {
                failures.Add(exception);
            }
        }
    }

    private readonly record struct EndpointId(long ItemId, long ComponentId, long LegacyId)
    {
        public static EndpointId FromXml(XElement element)
        {
            if (long.TryParse(element.Attribute("item")?.Value, out var itemId) &&
                long.TryParse(element.Attribute("component")?.Value, out var componentId))
            {
                return new EndpointId(itemId, componentId, 0);
            }

            var legacyId = long.Parse(element.Value);
            return new EndpointId(0, 0, legacyId);
        }

        public XElement ToXml(string name) => ItemId == 0 ? new XElement(name, LegacyId) :
            new XElement(name, new XAttribute("item", ItemId), new XAttribute("component", ComponentId));

        public static XElement ToXml(string name, IGameItemComponent component)
        {
            return new XElement(name, new XAttribute("item", component.Parent.Id),
                new XAttribute("component", component.Id));
        }
    }

    public void RecalculateGrid()
    {
        if (_deleted) return;
        _recalculationRequested = true;
        if (_recalculating) return;

        _recalculating = true;
        try
        {
            // Power callbacks can change demand or membership while the current pass is notifying a device.
            while (!_deleted)
            {
                if (_recalculationRequested)
                {
                    _recalculationRequested = false;
                    AllocatePower();
                    continue;
                }

                if (!_afterAllocation.TryDequeue(out var callback)) break;
                callback();
            }
        }
        finally
        {
            _recalculating = false;
        }
    }

    public void RecalculateGrid(Action afterAllocation)
    {
        if (_deleted) return;
        _afterAllocation.Enqueue(afterAllocation);
        RecalculateGrid();
    }

    private void AllocatePower()
    {
        if (TotalSupply <= 0.0 || TotalDrawdown > TotalSupply)
        {
            foreach (IConsumePower consumer in _connectedConsumers.Except(_idleConsumers)
                         .OrderByDescending(x => x.GetRequestedPowerInWatts())
                         .ThenByDescending(x => x.Id).ToList())
            {
                if (TotalSupply > 0.0 && TotalDrawdown <= TotalSupply) break;
                if (!_connectedConsumers.Contains(consumer) || _idleConsumers.Contains(consumer)) continue;
                _idleConsumers.Add(consumer);
                consumer.OnPowerCutOut();
            }
        }

        if (TotalSupply <= 0.0) return;

        foreach (IConsumePower consumer in _idleConsumers.OrderBy(x => x.GetRequestedPowerInWatts())
                     .ThenBy(x => x.Id).ToList())
        {
            if (!_idleConsumers.Contains(consumer)) continue;
            if (TotalSupply <= 0.0 || TotalDrawdown + consumer.GetRequestedPowerInWatts() > TotalSupply) break;
            _idleConsumers.Remove(consumer);
            consumer.OnPowerCutIn();
        }
    }

    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Grid #{Id.ToString("N0", actor)}");
        sb.AppendLine($"Type: {"Electric".Colour(Telnet.BoldMagenta)}");
        sb.AppendLine($"Locations: {Locations.Count().ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Powered: {(TotalSupply > 0.0).ToColouredString()}");
        sb.AppendLine($"Available supply: {TotalSupply.ToString("N2", actor).ColourValue()} W");
        sb.AppendLine($"Active draw: {TotalDrawdown.ToString("N2", actor).ColourValue()} W");
        var waiting = _idleConsumers.Where(x => x.GetRequestedPowerInWatts() > 0.0).ToList();
        sb.AppendLine($"Waiting for power: {waiting.Count.ToString("N0", actor).ColourValue()} " +
                      $"({waiting.Sum(x => x.GetRequestedPowerInWatts()).ToString("N2", actor).ColourValue()} W)");
        sb.AppendLine($"Connected consumers: {_connectedConsumers.Count.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Producers: {_connectedProducers.Count.ToString("N0", actor).ColourValue()}");
        return sb.ToString();
    }
}
