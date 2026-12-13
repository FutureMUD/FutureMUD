using MudSharp.Body;
using MudSharp.Construction.Grids;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Components;

public class ImplantPowerPlantGameItemComponent : GameItemComponent, IImplantPowerPlant, IImplantReportStatus, IReportPowerDemand, IRefreshPowerDemand,
    IImplantRespondToCommands
{
    protected ImplantPowerPlantGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    #region IImplant Implementation

    public double ImplantSpaceOccupied => _prototype.ImplantSpaceOccupied;
    public Difficulty InstallDifficulty => _prototype.InstallDifficulty;
    public double FunctionFactor => _powered ? 1.0 : 0.0;

    public bool External => _prototype.External;

    public string ExternalDescription => _prototype.ExternalDescription;

    public IBodyPrototype TargetBody => _prototype.TargetBody;

    protected IBodypart OverridenBodypart;

    public IBodypart TargetBodypart
    {
        get => OverridenBodypart ?? _prototype.TargetBodypart;
        set
        {
            OverridenBodypart = value;
            Changed = true;
        }
    }

    public IBody InstalledBody { get; set; }

    public void InstallImplant(IBody body)
    {
        InstalledBody = body;
    }

    public void RemoveImplant()
    {
        ReleaseUpstream();
        OnPowerCutOut();
        InstalledBody = null;
        OverridenBodypart = null;
        Changed = true;
    }

    #endregion

    #region IConsumePower Implementation

    private bool _powered;
    private bool _upstreamAllocationReceived;

    private double EfficiencyMultiplier =>
        _prototype.BaseEfficiencyMultiplier - (int)Parent.Quality * _prototype.EfficiencyGainPerQuality;

    public double PowerConsumptionInWatts => _powerUsers.Sum(x => x.PowerConsumptionInWatts) * EfficiencyMultiplier;

    public double RequestedPowerInWatts => _connectedConsumers.Sum(x => x.GetRequestedPowerInWatts()) *
                                          EfficiencyMultiplier;

    #endregion

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ImplantPowerPlantGameItemComponentProto)newProto;
    }

    public void OnPowerCutIn()
    {
        _upstreamAllocationReceived = true;
        ActivateAfterAllocation();
    }

    private void ActivateAfterAllocation()
    {
        if (_powered || _parentProducePower == null || !HasLocalAllocationCapacity) return;
        _powered = true;
        foreach (IConsumePower item in _connectedConsumers.ToList()) AdmitConsumer(item);
    }

    public void OnPowerCutOut()
    {
        _upstreamAllocationReceived = false;
        DeactivateConsumers();
    }

    private void DeactivateConsumers()
    {
        if (!_powered && _powerUsers.Count == 0) return;
        _powered = false;
        var previousUsers = _powerUsers.ToList();
        _powerUsers.Clear();
        foreach (IConsumePower item in previousUsers) item.OnPowerCutOut();
    }

    #region Constructors

    public ImplantPowerPlantGameItemComponent(ImplantPowerPlantGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ImplantPowerPlantGameItemComponent(MudSharp.Models.GameItemComponent component,
        ImplantPowerPlantGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ImplantPowerPlantGameItemComponent(ImplantPowerPlantGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        AliasForCommands = root.Element("AliasForCommands").Value;
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ImplantPowerPlantGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition", new XElement("AliasForCommands", new XCData(AliasForCommands ?? "")))
            .ToString();
    }

    #endregion

    public override void FinaliseLoad()
    {
        var siblings = Parent.Components.Except(this).ToList();
        if (siblings.OfType<IImplantPowerSupply>().Any())
        {
            _parentProducePower = null;
            return;
        }

        var producers = siblings.OfType<IProducePower>()
            .Where(x => x.PrimaryLoadTimePowerProducer || x is PowerSupplyGameItemComponent)
            .ToList();
        if (producers.Count != 1)
        {
            _parentProducePower = null;
            return;
        }

        if (producers[0] is PowerSupplyGameItemComponent &&
            !siblings.OfType<IConnectable>().Any(x => x.Connections.Any(connection => connection.Powered)))
        {
            _parentProducePower = null;
            return;
        }

        _parentProducePower = producers[0];
    }

    public override void Quit()
    {
        ReleaseUpstream();
        OnPowerCutOut();
        base.Quit();
    }

    private void ReleaseUpstream()
    {
        if (!_registeredUpstream || _parentProducePower == null) return;
        _registeredUpstream = false;
        _parentProducePower.EndDrawdown(this);
    }

    public override void Delete()
    {
        Quit();
        base.Delete();
    }

    public override void Login()
    {
        base.Login();
        if (_registeredUpstream || _parentProducePower == null) return;
        _registeredUpstream = true;
        _parentProducePower.BeginDrawdown(this);
    }

    #region IProducePower Members

    private IProducePower _parentProducePower;
    private bool _registeredUpstream;
    public bool ProducingPower => _powered;
    public double MaximumPowerInWatts => _parentProducePower?.MaximumPowerInWatts ?? 0.0;
    private readonly List<IConsumePower> _connectedConsumers = new();
    private readonly List<IConsumePower> _powerUsers = new();

    public bool CanBeginDrawDown(double wattage)
    {
        return _parentProducePower?.CanBeginDrawDown(wattage) ?? false;
    }

    public void BeginDrawdown(IConsumePower item)
    {
        if (item == null || ReferenceEquals(item, this) || _connectedConsumers.Contains(item)) return;
        _connectedConsumers.Add(item);
        RefreshDemand(() => AdmitConsumer(item));
    }

    public void EndDrawdown(IConsumePower item)
    {
        if (!_connectedConsumers.Remove(item)) return;
        if (_powerUsers.Remove(item)) item.OnPowerCutOut();
        RefreshDemand(() => { });
    }

    private bool HasLocalAllocationCapacity =>
        _parentProducePower is not GridPowerSupplyGameItemComponent gridSupply ||
        gridSupply.CanBeginDrawDown(0.0);

    private void AdmitConsumer(IConsumePower item)
    {
        if (!_powered || !_connectedConsumers.Contains(item) || _powerUsers.Contains(item)) return;
        if (_parentProducePower == null || !HasLocalAllocationCapacity)
        {
            DeactivateConsumers();
            return;
        }
        _powerUsers.Add(item);
        item.OnPowerCutIn();
    }

    public void RefreshPowerDemand(Action afterAllocation) => RefreshDemand(afterAllocation);

    private void RefreshDemand(Action afterAllocation)
    {
        var source = _parentProducePower;
        if (!_registeredUpstream || source == null)
        {
            afterAllocation();
            return;
        }

        if (source is IRefreshPowerDemand refreshable)
        {
            refreshable.RefreshPowerDemand(() =>
            {
                if (_registeredUpstream && ReferenceEquals(source, _parentProducePower))
                {
                    if (!_powered && _upstreamAllocationReceived && source is GridPowerSupplyGameItemComponent &&
                        source.ProducingPower && HasLocalAllocationCapacity) ActivateAfterAllocation();
                    afterAllocation();
                }
            });
            return;
        }

        if (source is ICanConnectToElectricalGrid { ElectricalGrid: { } grid })
        {
            grid.RecalculateGrid(() =>
            {
                if (_registeredUpstream && ReferenceEquals(source, _parentProducePower))
                {
                    if (!_powered && _upstreamAllocationReceived && source is GridPowerSupplyGameItemComponent &&
                        source.ProducingPower && HasLocalAllocationCapacity) ActivateAfterAllocation();
                    afterAllocation();
                }
            });
            return;
        }

        afterAllocation();
    }

    public bool CanDrawdownSpike(double wattage)
    {
        return _parentProducePower?.CanDrawdownSpike(wattage) ?? false;
    }

    public bool DrawdownSpike(double wattage)
    {
        return _parentProducePower?.DrawdownSpike(wattage) ?? false;
    }

	public bool CanDrawdownSpike(double wattage, TimeSpan duration) =>
		double.IsFinite(wattage) && wattage >= 0.0 && duration > TimeSpan.Zero &&
		(_parentProducePower?.CanDrawdownSpike(wattage, duration) ?? false);

	public bool DrawdownSpike(double wattage, TimeSpan duration) =>
		double.IsFinite(wattage) && wattage >= 0.0 && duration > TimeSpan.Zero &&
		(_parentProducePower?.DrawdownSpike(wattage, duration) ?? false);

    #endregion

    #region IImplantReportStatus

    public string ReportStatus()
    {
        if (_parentProducePower == null)
        {
            return "Implant power plant is unpowered because it has no compatible power source.";
        }

        if (!_powered)
        {
            return "Implant power plant is waiting for power and is currently non-functional.";
        }

        StringBuilder sb = new();
        sb.AppendLine($"Implant is a power plant, which powers other items to which it is connected.");
        sb.AppendLine(
            $"\t* Implant is powered and functioning at {FunctionFactor.ToString("P2", InstalledBody.Actor)} capacity.");
        sb.AppendLine(
            $"\t* Power source is at {(_parentProducePower?.FuelLevel ?? 0.0).ToString("P2", InstalledBody.Actor)} fuel load.");
        sb.AppendLine(
            $"\t* Consumers are drawing {$"{_connectedConsumers.Sum(x => x.PowerConsumptionInWatts).ToString("N2", InstalledBody.Actor)} watts.".ColourValue()}.");
        foreach (IImplant consumer in _connectedConsumers.OfType<IImplant>())
        {
            IImplantRespondToCommands iirtc = consumer as IImplantRespondToCommands;
            sb.AppendLine(
                $"\t\t* Power connection to {consumer.Parent.HowSeen(InstalledBody.Actor)}{(iirtc != null ? $" [{iirtc.AliasForCommands.Colour(Telnet.BoldWhite)}]" : "")}");
        }

        return sb.ToString();
    }

    #endregion

    #region IImplantRespondToCommands

    private string _aliasForCommands;

    public string AliasForCommands
    {
        get => _aliasForCommands;
        set
        {
            _aliasForCommands = value;
            Changed = true;
        }
    }

    public IEnumerable<string> Commands => new[] { "on", "off" };

    public string CommandHelp =>
        $"You can issue the commands {"on".ColourCommand()} and {"off".ColourCommand()}, which switch this power plant on and off.";

    public void IssueCommand(string command, StringStack arguments)
    {
        if (command.EqualTo("on"))
        {
            DoCommandOn();
            return;
        }

        if (command.EqualTo("off"))
        {
            DoCommandOff();
            return;
        }

        InstalledBody.Actor.OutputHandler.Send("That is not a valid command for this implant.");
        return;
    }

    private void DoCommandOn()
    {
        if (_parentProducePower == null || !(_parentProducePower is IOnOff ioo))
        {
            InstalledBody.Actor.OutputHandler.Send(
                "There was a problem issuing the power-on command: the power module did not respond. It may not have support for switching on and off.");
            return;
        }

        if (ioo.SwitchedOn)
        {
            InstalledBody.Actor.OutputHandler.Send(
                "The power-on command reports that the power module is already switched on.");
            return;
        }

        ioo.SwitchedOn = true;
        InstalledBody.Actor.OutputHandler.Send("Successfully issued the power-on command.");
    }

    private void DoCommandOff()
    {
        if (_parentProducePower == null || !(_parentProducePower is IOnOff ioo))
        {
            InstalledBody.Actor.OutputHandler.Send(
                "There was a problem issuing the power-off command: the power module did not respond. It may not have support for switching on and off.");
            return;
        }

        if (!ioo.SwitchedOn)
        {
            InstalledBody.Actor.OutputHandler.Send(
                "The power-of command reports that the power module is already switched off.");
            return;
        }

        ioo.SwitchedOn = false;
        InstalledBody.Actor.OutputHandler.Send("Successfully issued the power-off command.");
    }

    #endregion
}
