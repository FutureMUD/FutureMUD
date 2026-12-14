using MudSharp.GameItems;
using MudSharp.Construction;
using MudSharp.Framework.Units;
using MudSharp.GameItems.Prototypes;

#nullable enable annotations

namespace MudSharp.GameItems.Components;

public class DripGameItemComponent : GameItemComponent, IDrip, ISelectable
{
    protected DripGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (DripGameItemComponentProto)newProto;
    }

    #region Constructors

    public DripGameItemComponent(DripGameItemComponentProto proto, IGameItem parent, bool temporary = false) : base(
        parent, proto, temporary)
    {
        _prototype = proto;
        RatePerMinute = 0.0012 / Gameworld.UnitManager.BaseFluidToLitres;
        Changed = true;
    }

    public DripGameItemComponent(MudSharp.Models.GameItemComponent component, DripGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public DripGameItemComponent(DripGameItemComponent rhs, IGameItem newParent, bool temporary = false) : base(rhs,
        newParent, temporary)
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

        RatePerMinute = (double)root.Element("RatePerMinute");
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new DripGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            SaveConnections(this, ConnectedItems, _pendingLoadTimeConnections, _pendingDependentLoadTimeConnections),
            new XElement("RatePerMinute", RatePerMinute)
        ).ToString();
    }

    #endregion

    #region Overrides of GameItemComponent

    internal override IEnumerable<ConnectorType> PendingPorts(long peerId, bool independent) =>
        (independent ? _pendingLoadTimeConnections : _pendingDependentLoadTimeConnections)
        .Where(x => x.Item1 == peerId).Select(x => x.Item2);

    public override void Login() => FinaliseLoad();

    public override void Delete()
    {
        foreach (var peer in _connectedItems.Select(x => x.Item2).Distinct().ToArray()) RawDisconnect(peer, true);
        base.Delete();
    }

    public override void FinaliseLoad()
    {
        RestorePendingConnections(this, _pendingLoadTimeConnections, loadMissingItems: false);
        RestorePendingConnections(this, _pendingDependentLoadTimeConnections, loadMissingItems: true);
    }

    public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
    {
        foreach (Tuple<ConnectorType, IConnectable> connectable in ConnectedItems.ToList())
        {
            RawDisconnect(connectable.Item2, true);
        }

        return false;
    }

    /// <summary>
    ///     This property indicates whether this IGameItemComponent acts as a decorator for the IGameItem's description
    /// </summary>
    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Full;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        switch (type)
        {
            case DescriptionType.Full:
                StringBuilder sb = new();
                sb.AppendLine(description);
                sb.AppendLine();
                sb.AppendLine(
                    $"It has a flow rate adjuster that can be set to a fluid volume of flow per minute using the {"select".ColourCommand()} command.");
                sb.AppendLine(
                    $"It is currently set to a rate of {$"{Gameworld.UnitManager.DescribeMostSignificantExact(RatePerMinute, UnitType.FluidVolume, voyeur)} per minute".Colour(Telnet.Green)}");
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

                return sb.ToString();
        }

        return description;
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
        return true; // TODO - reasons why this might be false
    }

    #endregion

    #region Implementation of IDrip

    public double RatePerMinute { get; protected set; }

    #endregion

    #region Implementation of ISelectable

    public bool CanSelect(ICharacter character, string argument)
    {
		if (!ItemManipulationGuard.CanManipulate(character, out _, Parent))
		{
			return false;
		}

        Gameworld.UnitManager.GetBaseUnits(argument, UnitType.FluidVolume, out bool success);
        if (!success)
        {
            return false;
        }

        return true;
    }

	internal bool TrySetRate(ICharacter character, double amount, out string reason)
	{
		if (!ItemManipulationGuard.CanManipulate(character, out reason, Parent))
		{
			return false;
		}

		if (!double.IsFinite(amount) || amount <= 0.0)
		{
			reason = "That is not a valid rate of fluid transfer per minute. Please enter a valid liquid quantity.";
			return false;
		}

		RatePerMinute = amount;
		Changed = true;
		return true;
	}

	public bool Select(ICharacter character, string argument, IEmote playerEmote, bool silent = false)
	{
		var amount = Gameworld.UnitManager.GetBaseUnits(argument, UnitType.FluidVolume, out var success);
		if (!TrySetRate(character, success ? amount : 0.0, out var reason))
		{
			if (!silent && !string.IsNullOrEmpty(reason))
			{
				character.OutputHandler.Send(reason);
			}

			return false;
		}

		if (!silent)
		// TODO - localise this for viewers
		{
			character.OutputHandler.Handle(
				new MixedEmoteOutput(new Emote(
					$"@ adjust|adjusts the flow rate on $0 to {$"{Gameworld.UnitManager.DescribeMostSignificantExact(amount, UnitType.FluidVolume, character)} per minute".Colour(Telnet.Green)}.",
					character, Parent)).Append(playerEmote));
		}

		return true;
	}

    #endregion
}
