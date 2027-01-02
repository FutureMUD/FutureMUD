using MudSharp.GameItems;
using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Form.Material;
using MudSharp.GameItems.Prototypes;

#nullable enable annotations

namespace MudSharp.GameItems.Components;

public class IVBagGameItemComponent : GameItemComponent, ILiquidContainer, ISwitchable, IConnectable
{
    public enum IVMode
    {
        Neutral,
        Drip,
        Drain
    }

    protected IVBagGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    #region Constructors

    public IVBagGameItemComponent(IVBagGameItemComponentProto proto, IGameItem parent, bool temporary = false) : base(
        parent, proto, temporary)
    {
        _prototype = proto;
        if (_prototype.Closable)
        {
            IsOpen = false;
        }
    }

    public IVBagGameItemComponent(MudSharp.Models.GameItemComponent component, IVBagGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public IVBagGameItemComponent(IVBagGameItemComponent rhs, IGameItem newParent, bool temporary = false) : base(rhs,
        newParent, temporary)
    {
        _prototype = rhs._prototype;
        _isOpen = rhs._isOpen;
        if (rhs.LiquidMixture != null)
        {
            _liquidMixture = new LiquidMixture(rhs.LiquidMixture);
        }
    }

    protected void LoadFromXml(XElement root)
    {
        XAttribute attr = root.Attribute("Open");
        if (attr != null)
        {
            _isOpen = attr.Value == "true";
        }

        XElement lockelem = root.Element("Locks");
        if (lockelem != null)
        {
            foreach (
                IGameItem item in
                lockelem.Elements("Lock")
                        .Select(x => Gameworld.TryGetItem(long.Parse(x.Value), true))
                        .Where(item => item != null && item.IsItemType<ILock>()))
            {
                item.Get(null);
                InstallLock(item.GetItemType<ILock>());
            }
        }

        // Legacy
        attr = root.Attribute("Liquid");
        if (attr != null)
        {
            ILiquid liquid = Gameworld.Liquids.Get(long.Parse(attr.Value));
            if (liquid != null)
            {
                LiquidMixture = new LiquidMixture(new[]
                {
                    new LiquidInstance
                    {
                        Liquid = liquid,
                        Amount = double.Parse(root.Attribute("LiquidQuantity").Value)
                    }
                }, Gameworld);
            }
        }
        // Non-Legacy
        else
        {
            if (root.Element("Mix") != null)
            {
                LiquidMixture = new LiquidMixture(root.Element("Mix"), Gameworld);
            }
        }

        if (root.Element("Transfer") is { } transfer &&
            Guid.TryParse(transfer.Attribute("id")?.Value, out var id) &&
            double.TryParse(transfer.Attribute("volume")?.Value, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var volume) && double.IsFinite(volume) && volume >= 0.0)
        {
            TransferReceipt = (id, volume);
        }

        XElement element = root.Element("ConnectedItems");
        if (element != null)
        {
            foreach (XElement item in element.Elements("Item"))
            {
                if (item.Attribute("independent")?.Value == "false")
                {
                    _pendingDependentLoadTimeConnections.Add(Tuple.Create(long.Parse(item.Attribute("id").Value),
                        LoadSavedConnector(item)));
                }
                else
                {
                    _pendingLoadTimeConnections.Add(Tuple.Create(long.Parse(item.Attribute("id").Value),
                        LoadSavedConnector(item)));
                }
            }
        }
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new IVBagGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition", new XAttribute("Open", IsOpen.ToString().ToLowerInvariant()),
                LiquidMixture?.SaveToXml() ?? new XElement("NoLiquid"),
                TransferReceipt is { } receipt
                    ? new XElement("Transfer", new XAttribute("id", receipt.Id), new XAttribute("volume", receipt.Volume))
                    : null,
                new XElement(
                    "Locks", from thelock in Locks select new XElement("Lock", thelock.Parent.Id)),
                SaveConnections(this, ConnectedItems, _pendingLoadTimeConnections, _pendingDependentLoadTimeConnections)
            )
            .ToString();
    }

    #endregion

    private IVTransferMeter? _meter;
    internal (Guid Id, double Volume)? TransferReceipt { get; private set; }
    internal bool IsMetering(Guid id) => _active && _meter?.Id == id && Mode != IVMode.Neutral;

    // A receipt survives disconnect or reload. Only a live, matching order
    // authorises surgery, including when its last drop was used in priming.
    internal TimeSpan? LiveDripTime(Guid id) =>
        _active && _meter?.Id == id && (Mode == IVMode.Drip || LiquidVolume == 0)
            ? _meter.Elapsed
            : null;

    internal bool TryPrimeDrip(Guid id, ICharacter patient, IDrip drip, ICannula cannula, double amount)
    {
        if (!IsMetering(id) || Mode != IVMode.Drip || _meter is null || _meter.Transferred != 0 ||
            !double.IsFinite(amount) || amount <= 0 ||
            _meter.Limit(Mode, patient, drip, cannula, LiquidVolume, amount) < amount)
        {
            return false;
        }

        var dose = RemoveLiquidAmount(amount, null, "hospitalanesthesia");
        RecordTransfer(dose.TotalVolume);
        patient.Body.HealthStrategy.InjectedLiquid(patient, dose);
        return true;
    }

    internal bool TryMeter(IVTransferMeter meter)
    {
        if (!_active || Mode == IVMode.Neutral || _meter is not null)
        {
            return false;
        }

        _meter = meter;
        TransferReceipt = (meter.Id, 0.0);
        Changed = true;
        return true;
    }

    internal void EndMetering(Guid id)
    {
        if (TransferReceipt?.Id != id)
        {
            return;
        }

        Mode = IVMode.Neutral;
        TransferReceipt = null;
        _meter = null;
        Changed = true;
    }

    // Disconnect may originate on either side and the bag may leave the
    // room before the worker runs. Keep the receipt, release the live order.
    private void StopMeteredTransfer()
    {
        if (_meter is not null)
        {
            Mode = IVMode.Neutral;
            _meter = null;
        }
    }

    private void RecordTransfer(double volume)
    {
        if (_meter is null)
        {
            return;
        }

        if (_meter.Record(volume))
        {
            Mode = IVMode.Neutral;
        }

        TransferReceipt = (_meter.Id, _meter.Transferred);
        Changed = true;
    }

    private bool _active;

    public IVMode Mode { get; protected set; }
    public bool CanBeEmptiedWhenInRoom => true;
    private LiquidMixture _liquidMixture;

    public LiquidMixture LiquidMixture
    {
        get => _liquidMixture;
        set
        {
            _liquidMixture = value;
            Changed = true;
        }
    }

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
            LiquidMixture = otherMixture;
        }
        else
        {
            LiquidMixture.AddLiquid(otherMixture);
        }

        if (LiquidMixture.IsEmpty)
        {
            LiquidMixture = null;
        }

        Changed = true;
    }

    public LiquidMixture RemoveLiquidAmount(double amount, ICharacter who, string action)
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

        return newMixture;
    }

    public double LiquidVolume => LiquidMixture?.TotalVolume ?? 0.0;

    public double LiquidCapacity => _prototype.LiquidCapacity;
    public override int DecorationPriority => -1;

    public override void Delete()
    {
        _active = false;
        StopMeteredTransfer();
        EndHeartbeat();
        foreach (var peer in _connectedItems.Select(x => x.Item2).Distinct().ToArray()) RawDisconnect(peer, true);
        base.Delete();
        foreach (ILock item in Locks.ToList())
        {
            _locks.Remove(item);
            item.Parent.Delete();
        }
    }

    public override void Login()
    {
        FinaliseLoad();
        if (_active || Parent.Deleted) return;
        _active = true;
        if (_connectedItems.Any(x => x.Item2 is ICannula or IDrip)) StartHeartbeat();
    }

    public override void Quit()
    {
        _active = false;
        StopMeteredTransfer();
        EndHeartbeat();
        foreach (ILock item in Locks.ToArray())
        {
            item.Quit();
        }
    }

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return ((IsOpen || _prototype.Transparent) &&
                (type == DescriptionType.Contents || type == DescriptionType.Short)) ||
               type == DescriptionType.Full || type == DescriptionType.Evaluate;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        switch (type)
        {
            case DescriptionType.Contents:
                if (LiquidMixture?.IsEmpty == false)
                {
                    return string.Format(voyeur, "\n\nIt is approximately {0:P0} full of {1}.",
                        Math.Round(20 * LiquidMixture.TotalVolume / LiquidCapacity) / 20,
                        LiquidMixture.Describe(voyeur, longDescription: true));
                }

                return description + "\n\nIt is currently empty.";
            case DescriptionType.Short:
                if (LiquidMixture?.IsEmpty == false && !flags.HasFlag(PerceiveIgnoreFlags.IgnoreLiquidsAndFlags))
                {
                    return $"{description} filled with {LiquidMixture.Describe(voyeur)}";
                }

                return description;
            case DescriptionType.Full:
                StringBuilder sb = new();
                sb.AppendLine(description);
                sb.AppendLine($"The flow setting is {Mode.DescribeEnum().ColourName()}.");
                if (Locks.Any())
                {
                    sb.AppendLine("It has the following locks:");
                    foreach (ILock thelock in Locks)
                    {
                        sb.AppendLineFormat("\t{0}", thelock.Parent.HowSeen(voyeur));
                    }

                    sb.AppendLine();
                }

                sb.AppendLine(
                    $"It connects to {(_prototype.Connections.Count == 1 ? "a connector" : "connectors")} of type {_prototype.Connections.Select(x => $"{x.ConnectionType.Colour(Telnet.Green)} ({Gendering.Get(x.Gender).GenderClass(true)})").ListToString()}.");
                if (ConnectedItems.Any())
                {
                    sb.AppendLine();
                }

                foreach (Tuple<ConnectorType, IConnectable> item in ConnectedItems)
                {
                    sb.AppendLine(
                        $"It is currently connected to {item.Item2.Parent.HowSeen(voyeur)} by a {item.Item1.ConnectionType.Colour(Telnet.Green)} connection.");
                }

                if (LiquidMixture?.IsEmpty == false)
                {
                    sb.AppendLine(string.Format(voyeur, "It is approximately {0:P0} full of {1}.",
                        Math.Round(20 * LiquidMixture.TotalVolume / LiquidCapacity) / 20,
                        LiquidMixture.Describe(voyeur, longDescription: true)));
                }

                return sb.ToString();
            case DescriptionType.Evaluate:
                return
                    $"{description}\nIt can hold {Gameworld.UnitManager.DescribeMostSignificantExact(LiquidCapacity, Framework.Units.UnitType.FluidVolume, voyeur).ColourValue()} of liquid.";
        }

        return description;
    }

    public override double ComponentWeight => Locks.Sum(x => x.Parent.Weight) +
                   (LiquidMixture?.TotalWeight ?? 0.0);

    public override double ComponentBuoyancy(double fluidDensity)
    {
        return Locks.Sum(x => x.Parent.Buoyancy(fluidDensity)) +
            LiquidMixture?.Instances.Sum(x => (fluidDensity - x.Liquid.Density) * x.Amount * x.Liquid.Density) ?? 0.0;
    }

    public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
    {
        ILockable newItemLockable = newItem?.GetItemType<ILockable>();
        if (newItemLockable != null)
        {
            foreach (ILock thelock in Locks)
            {
                newItemLockable.InstallLock(thelock);
            }
        }
        else
        {
            foreach (ILock thelock in Locks)
            {
                if (location == null)
                {
                    thelock.Parent.Delete();
                    continue;
                }

                InsertAtParentSpatialLocation(thelock.Parent, location);
                thelock.Parent.ContainedIn = null;
            }
        }

        _locks.Clear();

        if (LiquidMixture == null)
        {
            return false;
        }

        ILiquidContainer newItemLiquid = newItem?.GetItemType<ILiquidContainer>();
        if (newItemLiquid != null)
        {
            newItemLiquid.LiquidMixture = LiquidMixture;
            newItemLiquid.Changed = true;
        }

        return false;
    }

    public override bool SwapInPlace(IGameItem existingItem, IGameItem newItem)
    {
        if (_locks.Any(x => x.Parent == existingItem) && newItem.IsItemType<ILock>())
        {
            _locks[_locks.IndexOf(existingItem.GetItemType<ILock>())] = newItem.GetItemType<ILock>();
            existingItem.ContainedIn = null;
            newItem.ContainedIn = Parent;
            Changed = true;
            return true;
        }

        return false;
    }

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (IVBagGameItemComponentProto)newProto;
        if (LiquidMixture != null && LiquidMixture.TotalVolume > LiquidCapacity)
        {
            LiquidMixture.SetLiquidVolume(LiquidCapacity);
        }

        if (_prototype.Closable && IsOpen)
        {
            IsOpen = false;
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

    #region IOpenable Members

    private bool _isOpen = true;

    public bool IsOpen
    {
        get => _isOpen;
        protected set
        {
            _isOpen = value;
            Changed = true;
        }
    }

    public bool CanOpen(IBody opener)
    {
        return _prototype.Closable && !IsOpen && Locks.All(x => !x.IsLocked) &&
               Parent.EffectsOfType<IOverrideLockEffect>().All(x => !x.Applies(opener?.Actor));
    }

    public WhyCannotOpenReason WhyCannotOpen(IBody opener)
    {
        if (!_prototype.Closable)
        {
            return WhyCannotOpenReason.NotOpenable;
        }

        if (IsOpen)
        {
            return WhyCannotOpenReason.AlreadyOpen;
        }

        return Locks.Any(x => x.IsLocked) ||
               Parent.EffectsOfType<IOverrideLockEffect>().Any(x => x.Applies(opener?.Actor))
            ? WhyCannotOpenReason.Locked
            : WhyCannotOpenReason.Unknown;
    }

    public void Open()
    {
        IsOpen = true;
        OnOpen?.Invoke(this);
    }

    public bool CanClose(IBody closer)
    {
        return _prototype.Closable && IsOpen;
    }

    public WhyCannotCloseReason WhyCannotClose(IBody closer)
    {
        if (!_prototype.Closable)
        {
            return WhyCannotCloseReason.NotOpenable;
        }

        if (!IsOpen)
        {
            return WhyCannotCloseReason.AlreadyClosed;
        }

        return WhyCannotCloseReason.Unknown;
    }

    public void Close()
    {
        IsOpen = false;
        OnClose?.Invoke(this);
    }

    public event OpenableEvent OnOpen;
    public event OpenableEvent OnClose;

    #endregion

    #region ILockable Members

    private readonly List<ILock> _locks = new();
    public IEnumerable<ILock> Locks => _locks;

    public bool InstallLock(ILock theLock, ICharacter? actor = null)
    {
        _locks.Add(theLock);
        if (_noSave)
        {
            theLock.Parent.LoadTimeSetContainedIn(Parent);
        }
        else
        {
            theLock.Parent.ContainedIn = Parent;
        }

        Changed = true;
        return true;
    }

    public bool RemoveLock(ILock theLock)
    {
        if (_locks.Contains(theLock))
        {
            theLock.Parent.ContainedIn = null;
            _locks.Remove(theLock);
            Changed = true;
            return true;
        }

        return false;
    }

    #endregion

    #region Implementation of ISwitchable

    public IEnumerable<string> SwitchSettings { get; } = new[] { "drip", "drain", "neutral" };

    // Predict the two first-compatible port choices made by Connect. A
    // generic connection on the wrong port cannot drive this bag's heartbeat.
    internal bool SupportsFlowThrough(IDrip drip, ICannula cannula)
    {
        var ports = drip.FreeConnections.ToList();
        var outlet = FreeConnections.FirstOrDefault(x => ports.Any(y => y.CompatibleWith(x)));
        if (!IsFlowPort(outlet))
        {
            return false;
        }

        ports.RemoveAt(ports.FindIndex(x => x.CompatibleWith(outlet)));
        return IsFlowPort(ports.FirstOrDefault(x => cannula.FreeConnections.Any(y => y.CompatibleWith(x))));
    }

    private static bool IsFlowPort(ConnectorType? port) =>
        port is { Gender: Gender.Male } && port.ConnectionType.EqualTo("cannula");

    public bool CanSwitch(ICharacter actor, string setting)
    {
        if (_meter is not null && !setting.EqualTo("neutral"))
        {
            return false;
        }

		if (!ItemManipulationGuard.CanManipulate(actor, out _, Parent))
		{
			return false;
		}

        ICannula cannula;
        if (_connectedItems
            .FirstOrDefault(x => IsFlowPort(x.Item1))
            ?.Item2 is IDrip drip)
        {
            cannula = drip.ConnectedItems
                          .FirstOrDefault(x => IsFlowPort(x.Item1))
                          ?.Item2 as ICannula;
        }
        else
        {
            cannula = _connectedItems
                      .FirstOrDefault(x => IsFlowPort(x.Item1))
                      ?.Item2 as ICannula;
        }

        ICharacter tch = cannula?.InstalledBody?.Actor;
        if (tch == null)
        {
            return false;
        }

        if (!setting.In("drip", "drain", "neutral"))
        {
            return false;
        }

        return true;
    }

    public string WhyCannotSwitch(ICharacter actor, string setting)
    {
        if (_meter is not null && !setting.EqualTo("neutral"))
        {
            return "This IV bag is already being used for a measured transfer.";
        }

		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
		{
			return manipulationReason;
		}

        ICannula cannula;
        if (_connectedItems
            .FirstOrDefault(x => IsFlowPort(x.Item1))
            ?.Item2 is IDrip drip)
        {
            cannula = drip.ConnectedItems
                          .FirstOrDefault(x => IsFlowPort(x.Item1))
                          ?.Item2 as ICannula;
        }
        else
        {
            cannula = _connectedItems
                      .FirstOrDefault(x => IsFlowPort(x.Item1))
                      ?.Item2 as ICannula;
        }

        ICharacter tch = cannula?.InstalledBody?.Actor;
        if (tch == null)
        {
            return "IV Bags can only be switched into positions when connected to a patient.";
        }

        if (!setting.In("drip", "drain", "neutral"))
        {
            return "The valid options for switching this item are drip, drain and neutral.";
        }

        throw new ApplicationException("Unknown WhyCannotSwitch reason in IVBagGameItemComponent");
    }

    public bool Switch(ICharacter actor, string setting)
    {
		if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
		{
			return false;
		}

        if (!CanSwitch(actor, setting))
        {
            actor.Send(WhyCannotSwitch(actor, setting));
            return false;
        }

        if (_meter is null && !setting.EqualTo("neutral"))
        {
            TransferReceipt = null;
        }

        switch (setting.ToLowerInvariant())
        {
            case "drip":
                SetDrip(actor);
                break;
            case "drain":
                SetDrain(actor);
                break;
            case "neutral":
                SetNeutral(actor);
                break;
        }

        return true;
    }

    private void SetNeutral(ICharacter actor)
    {
        Mode = IVMode.Neutral;
        Changed = true;
        _initialMessageSent = false;
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ adjust|adjusts $0 until it is in a position that will neither drip feed nor drain from its attached patient.",
            actor, Parent)));
    }

    private void SetDrain(ICharacter actor)
    {
        Mode = IVMode.Drain;
        Changed = true;
        _initialMessageSent = false;
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ adjust|adjusts $0 until it is in a position that will drain fluids from its attached patient.", actor,
            Parent)));
    }

    private void SetDrip(ICharacter actor)
    {
        Mode = IVMode.Drip;
        Changed = true;
        _initialMessageSent = false;
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ adjust|adjusts $0 until it is in a position that will drip feed its contents into its attached patient.",
            actor, Parent)));
    }

    private bool _initialMessageSent;

    private void StartHeartbeat()
    {
        if (!_active) return;
        Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat -= HeartbeatManagerOnFuzzyFiveSecondHeartbeat;
        Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat += HeartbeatManagerOnFuzzyFiveSecondHeartbeat;
        _initialMessageSent = false;
    }

    private void HeartbeatManagerOnFuzzyFiveSecondHeartbeat()
    {
        if (!_active || Mode == IVMode.Neutral)
        {
            return;
        }

        IDrip drip = _connectedItems
                   .FirstOrDefault(x => IsFlowPort(x.Item1))
                   ?.Item2 as IDrip;
        ICannula cannula;
        if (drip != null)
        {
            cannula = drip.ConnectedItems
                          .FirstOrDefault(x => IsFlowPort(x.Item1))
                          ?.Item2 as ICannula;
        }
        else
        {
            cannula = _connectedItems
                      .FirstOrDefault(x => IsFlowPort(x.Item1))
                      ?.Item2 as ICannula;
        }

        ICharacter tch = cannula?.InstalledBody?.Actor;
        var limit = double.PositiveInfinity;
        if (_meter is not null)
        {
            limit = _meter.Limit(Mode, tch, drip, cannula, LiquidVolume, (drip?.RatePerMinute ?? 0.0) / 12.0);
            if (limit <= 0.0)
            {
                if (!_meter.Paused)
                {
                    Mode = IVMode.Neutral;
                }
                return;
            }
        }

        if (tch == null)
        {
            return;
        }

        if (!_initialMessageSent)
        {
            if (Mode == IVMode.Drain)
            {
                if ((LiquidMixture?.TotalVolume ?? 0.0) <= LiquidCapacity &&
                    tch.Body.BloodLiquid != null &&
                    (LiquidMixture == null || LiquidMixture.CanMerge(tch.Body.BloodLiquid)) &&
                    tch.Body.CurrentBloodVolumeLitres > 0.0)
                {
                    tch.OutputHandler.Handle(new EmoteOutput(new Emote(
                        $"{tch.Body.BloodLiquid.MaterialDescription.Colour(tch.Body.BloodLiquid.DisplayColour)} begins to flow from @ via $0 into $1.",
                        tch, cannula.Parent, Parent)));
                    _initialMessageSent = true;
                }
            }
            else if (Mode == IVMode.Drip)
            {
                if ((LiquidMixture?.TotalVolume ?? 0) > 0.0 && tch.Body.BloodLiquid != null &&
                    LiquidMixture.CanMerge(tch.Body.BloodLiquid))
                {
                    tch.OutputHandler.Handle(new EmoteOutput(new Emote(
                        "$2 begins to flow into @ via $0 from $1.",
                        tch, cannula.Parent, Parent, DummyPerceivable.ForLiquid(LiquidMixture))));
                    _initialMessageSent = true;
                }
            }
        }

        if (Mode == IVMode.Drain)
        {
            double rate = drip?.RatePerMinute / 12 ??
                       tch.Body.CurrentBloodVolumeLitres / Gameworld.UnitManager.BaseFluidToLitres * 0.001;
            rate = Math.Min(rate, limit);
            if (rate > LiquidCapacity - (LiquidMixture?.TotalVolume ?? 0))
            {
                rate = LiquidCapacity - (LiquidMixture?.TotalVolume ?? 0);
            }

            if (rate <= 0.0)
            {
                return;
            }

            // An unwounded character at full volume has no healing heartbeat.
            // Start the normal health strategy on the first loss, just as login
            // would, without doing a fresh organ evaluation on every drip.
            var startHealing = tch.Body.CurrentBloodVolumeLitres >= tch.Body.TotalBloodVolumeLitres ||
                               _meter is { Transferred: 0.0 };
            MergeLiquid(new LiquidMixture(new BloodLiquidInstance(tch, rate), Gameworld), null, "ivdrain");
            tch.Body.CurrentBloodVolumeLitres -= rate * Gameworld.UnitManager.BaseFluidToLitres;
            RecordTransfer(rate);
            if (startHealing)
            {
                tch.Body.StartHealthTick();
            }
        }
        else
        {
            double rate = drip?.RatePerMinute / 12 ?? (LiquidMixture?.TotalVolume ?? 0.0) * 0.01;
            if (rate <= 0.0 || (LiquidMixture?.TotalVolume ?? 0.0) <= 0.0)
            {
                return;
            }

            // A drug order is already limited by the current dose deficit.
            // The full-blood-volume slowdown is for ordinary fluid delivery.
            if (_meter?.ControlledDose != true && tch.Body.CurrentBloodVolumeLitres >= tch.Body.TotalBloodVolumeLitres)
            {
                rate *= 0.1;
            }

            if (rate > LiquidMixture.TotalVolume)
            {
                rate = LiquidMixture.TotalVolume;
            }

            var delivered = RemoveLiquidAmount(Math.Min(rate, limit), null, "ivdrip");
            RecordTransfer(delivered.TotalVolume);
            tch.Body.HealthStrategy.InjectedLiquid(tch, delivered);
        }
    }

    private void EndHeartbeat()
    {
        Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat -= HeartbeatManagerOnFuzzyFiveSecondHeartbeat;
        _initialMessageSent = false;
    }

    #endregion

    #region Implementation of IConnectable

    private readonly List<Tuple<ConnectorType, IConnectable>> _connectedItems =
        new();

    private readonly List<Tuple<long, ConnectorType>> _pendingLoadTimeConnections =
        new();

    private readonly List<Tuple<long, ConnectorType>> _pendingDependentLoadTimeConnections =
        new();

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

    public override bool Take(IGameItem item)
    {
        if (ConnectedItems.Any(x => x.Item2.Parent == item))
        {
            RawDisconnect(item.GetItemType<IConnectable>(), true);
        }

        return false;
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
        return true; // TODO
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

        return other.FreeConnections.Any(x => _prototype.Connections.Any(x.CompatibleWith)) &&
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
        if (other is ICannula || other is IDrip)
        {
            StartHeartbeat();
            Mode = IVMode.Neutral;
            Changed = true;
        }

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
        if (other is IDrip or ICannula && _connectedItems.Any(x => x.Item2 == other))
        {
            StopMeteredTransfer();
        }

        if (handleEvents)
        {
            other.RawDisconnect(this, false);
            foreach (Tuple<ConnectorType, IConnectable> connection in _connectedItems.Where(x => x.Item2 == other).ToList())
            {
                Parent.DisconnectedItem(other, connection.Item1);
                other.Parent.DisconnectedItem(this, connection.Item1);
                if (connection.Item2 is ICannula || other is IDrip)
                {
                    EndHeartbeat();
                    Mode = IVMode.Neutral;
                    Changed = true;
                }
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
        return true; // TODO - reasons why this might be false
    }

    #endregion
}
