using MudSharp.Body;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Components;

public class ImplantPowerRouterGameItemComponent : GameItemComponent, IImplantPowerPlant, IImplantReportStatus, IReportPowerDemand, IRefreshPowerDemand
{
    protected ImplantPowerRouterGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ImplantPowerRouterGameItemComponentProto)newProto;
    }

    #region Constructors

    public ImplantPowerRouterGameItemComponent(ImplantPowerRouterGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ImplantPowerRouterGameItemComponent(MudSharp.Models.GameItemComponent component,
        ImplantPowerRouterGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ImplantPowerRouterGameItemComponent(ImplantPowerRouterGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
        if (!temporary)
        {
            Gameworld.SaveManager.AddInitialisation(this);
        }
        else
        {
            _noSave = true;
        }
    }

    protected void LoadFromXml(XElement root)
    {
        // TODO
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ImplantPowerRouterGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition").ToString();
    }

    #endregion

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
        RefreshPowerPlants();
    }

    public void RemoveImplant()
    {
        ReleaseUpstream();
        OnPowerCutOut();
        InstalledBody = null;
        OverridenBodypart = null;
        _connectedPowerPlants.Clear();
    }

    #endregion

    #region IConsumePower Implementation

    private bool _powered;

    private double EfficiencyMultiplier =>
        _prototype.BaseEfficiencyMultiplier - (int)Parent.Quality * _prototype.EfficiencyGainPerQuality;

    public double PowerConsumptionInWatts => _powerUsers.Sum(x => x.PowerConsumptionInWatts) * EfficiencyMultiplier;

    public double RequestedPowerInWatts => _connectedConsumers.Sum(x => x.GetRequestedPowerInWatts()) *
                                          EfficiencyMultiplier;

    #endregion

    public void OnPowerCutIn()
    {
        if (_powered) return;
        _powered = true;
        foreach (IConsumePower item in _connectedConsumers.ToList()) AdmitConsumer(item);
    }

    public void OnPowerCutOut()
    {
        var wasPowered = _powered;
        _powered = false;
        var previousUsers = _powerUsers.ToList();
        _powerUsers.Clear();
        foreach (IConsumePower item in previousUsers) item.OnPowerCutOut();
        if (wasPowered) TryFailoverToPoweredPlant();
    }

    private void TryFailoverToPoweredPlant()
    {
        if (!_active || _registeredPowerPlant == null) return;
        var failed = _registeredPowerPlant;
        var alternate = _connectedPowerPlants.FirstOrDefault(x => !ReferenceEquals(x, failed) &&
            x.ProducingPower && x.CanBeginDrawDown(RequestedPowerInWatts));
        if (alternate == null) return;
        _registeredPowerPlant = alternate;
        failed.EndDrawdown(this);
        if (ReferenceEquals(alternate, _registeredPowerPlant)) alternate.BeginDrawdown(this);
    }

    private void RefreshPowerPlants()
    {
        if (InstalledBody == null)
        {
            _connectedPowerPlants.Clear();
            ReleaseUpstream();
            OnPowerCutOut();
            return;
        }

        var installed = InstalledBody.Implants.OfType<IImplantPowerPlant>()
            .Where(x => x is not ImplantPowerRouterGameItemComponent)
            .ToList();
        _connectedPowerPlants.Clear();
        _connectedPowerPlants.AddRange(installed);
        if (_registeredPowerPlant != null && !_connectedPowerPlants.Contains(_registeredPowerPlant))
        {
            var old = _registeredPowerPlant;
            _registeredPowerPlant = null;
            old.EndDrawdown(this);
            OnPowerCutOut();
        }

        if (_active && _connectedConsumers.Count > 0) EnsureUpstreamRegistration();
    }

    private void EnsureUpstreamRegistration()
    {
        if (!_active || _registeredPowerPlant != null) return;
        var eligible = _connectedPowerPlants.FirstOrDefault(x => !ReferenceEquals(x, this) &&
            x.ProducingPower && x.CanBeginDrawDown(RequestedPowerInWatts));
        var plant = eligible ?? _connectedPowerPlants.FirstOrDefault(x => !ReferenceEquals(x, this));
        if (plant == null) return;
        _registeredPowerPlant = plant;
        plant.BeginDrawdown(this);
    }

    private void ReleaseUpstream()
    {
        var source = _registeredPowerPlant;
        _registeredPowerPlant = null;
        source?.EndDrawdown(this);
    }

    public override void FinaliseLoad()
    {
        RefreshPowerPlants();
    }

    public override void Login()
    {
        base.Login();
        _active = true;
        RefreshPowerPlants();
        EnsureUpstreamRegistration();
    }

    public override void Quit()
    {
        _active = false;
        ReleaseUpstream();
        OnPowerCutOut();
        base.Quit();
    }

    public override void Delete()
    {
        Quit();
        base.Delete();
    }

    #region IProducePower Members

    private readonly List<IImplantPowerPlant> _connectedPowerPlants = new();
    private IImplantPowerPlant _registeredPowerPlant;
    private bool _active;
    public bool ProducingPower => _powered;
    private readonly List<IConsumePower> _connectedConsumers = new();
    private readonly List<IConsumePower> _powerUsers = new();
    public double MaximumPowerInWatts => _registeredPowerPlant?.MaximumPowerInWatts ?? 0.0;

    public bool CanBeginDrawDown(double wattage)
    {
        RefreshPowerPlants();
        return _connectedPowerPlants.Any(x => x.CanBeginDrawDown(wattage));
    }

    public void BeginDrawdown(IConsumePower item)
    {
        if (item == null || ReferenceEquals(item, this) || _connectedConsumers.Contains(item)) return;
        _connectedConsumers.Add(item);
        EnsureUpstreamRegistration();
        RefreshDemand(() => AdmitConsumer(item));
    }

    public void EndDrawdown(IConsumePower item)
    {
        if (!_connectedConsumers.Remove(item)) return;
        if (_powerUsers.Remove(item)) item.OnPowerCutOut();
        if (_connectedConsumers.Count == 0)
        {
            ReleaseUpstream();
        }
        else
        {
            RefreshDemand(() => { });
        }
    }

    private void AdmitConsumer(IConsumePower item)
    {
        if (!_powered || !_connectedConsumers.Contains(item) || _powerUsers.Contains(item)) return;
        _powerUsers.Add(item);
        item.OnPowerCutIn();
    }

    public void RefreshPowerDemand(Action afterAllocation) => RefreshDemand(afterAllocation);

    private void RefreshDemand(Action afterAllocation)
    {
        var source = _registeredPowerPlant;
        if (source is IRefreshPowerDemand refreshable)
        {
            refreshable.RefreshPowerDemand(() =>
            {
                if (ReferenceEquals(source, _registeredPowerPlant)) afterAllocation();
            });
            return;
        }

        afterAllocation();
    }

    public bool CanDrawdownSpike(double wattage)
    {
        RefreshPowerPlants();
        return _connectedPowerPlants.Any(x => x.CanDrawdownSpike(wattage));
    }

    public bool DrawdownSpike(double wattage)
    {
        RefreshPowerPlants();
        foreach (IImplantPowerPlant parent in _connectedPowerPlants)
        {
            if (parent.CanDrawdownSpike(wattage))
            {
                parent.DrawdownSpike(wattage);
                return true;
            }
        }

        return false;
    }

    #endregion

    #region IImplantReportStatus

	public bool CanDrawdownSpike(double wattage, TimeSpan duration)
	{
		if (!double.IsFinite(wattage) || wattage < 0.0 || duration <= TimeSpan.Zero) return false;
		RefreshPowerPlants();
		return _connectedPowerPlants.Any(x => x.CanDrawdownSpike(wattage, duration));
	}

	public bool DrawdownSpike(double wattage, TimeSpan duration)
	{
		if (!double.IsFinite(wattage) || wattage < 0.0 || duration <= TimeSpan.Zero) return false;
		RefreshPowerPlants();
		foreach (var plant in _connectedPowerPlants)
		{
			if (plant.CanDrawdownSpike(wattage, duration)) return plant.DrawdownSpike(wattage, duration);
		}
		return false;
	}

    public string ReportStatus()
    {
        RefreshPowerPlants();
        if (!_powered)
        {
            return "\t* Implant is unpowered and non-functional.";
        }

        StringBuilder sb = new();
        sb.AppendLine($"Implant is a power router, which routes power between implants and power plants.");
        sb.AppendLine(
            $"\t* Implant is powered and functioning at {FunctionFactor.ToString("P2", InstalledBody.Actor)} capacity.");
        if (_registeredPowerPlant is { } selected)
        {
            IImplantRespondToCommands iirtc = selected as IImplantRespondToCommands;
            sb.AppendLine(
                $"\t* Connected to power plant {selected.Parent.HowSeen(InstalledBody.Actor)}{(iirtc?.AliasForCommands != null ? $" [{iirtc.AliasForCommands.Colour(Telnet.BoldWhite)}]" : "")}." );
        }

        sb.AppendLine(
            $"\t* Consumers are drawing {$"{_powerUsers.Sum(x => x.PowerConsumptionInWatts).ToString("N2", InstalledBody.Actor)} watts.".ColourValue()}.");

        foreach (IImplant consumer in _connectedConsumers.OfType<IImplant>())
        {
            IImplantRespondToCommands iirtc = consumer as IImplantRespondToCommands;
            sb.AppendLine(
                $"\t\t* Power connection to {consumer.Parent.HowSeen(InstalledBody.Actor)}{(iirtc != null ? $" [{iirtc.AliasForCommands.Colour(Telnet.BoldWhite)}]" : "")}");
        }

        return sb.ToString();
    }

    #endregion
}
