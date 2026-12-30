#nullable enable

using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

/// <summary>A fixed cut in the ground. Soil cover can only be changed by a completed grave craft.</summary>
public class GraveGameItemComponent : ContainerGameItemComponent, IOpenable, IContainer
{
	private readonly GraveGameItemComponentProto _gravePrototype;
	public long ZoneId { get; private set; }
	public long RoomId { get; private set; }
	public int Number { get; private set; }
	public string Reference { get; private set; } = "unassigned";

	public GraveGameItemComponent(GraveGameItemComponentProto proto, IGameItem parent, bool temporary = false)
		: base(proto, parent, temporary)
	{
		_gravePrototype = proto;
		IsOpen = true;
	}

	public GraveGameItemComponent(MudSharp.Models.GameItemComponent component, GraveGameItemComponentProto proto,
		IGameItem parent) : base(component, proto, parent)
	{
		_gravePrototype = proto;
		var root = XElement.Parse(component.Definition);
		ZoneId = (long?)root.Element("GraveZone") ?? 0;
		RoomId = (long?)root.Element("GraveRoom") ?? 0;
		Number = (int?)root.Element("GraveNumber") ?? 0;
		Reference = (string?)root.Element("GraveReference") ?? "unassigned";
	}

	public GraveGameItemComponent(GraveGameItemComponent rhs, IGameItem parent, bool temporary = false)
		: base(rhs, parent, temporary)
	{
		_gravePrototype = rhs._gravePrototype;
		// A copied item must never inherit the original plot's identity.
		IsOpen = true;
	}

	public override IGameItemComponentProto Prototype => _gravePrototype;
	public override IGameItemComponent Copy(IGameItem parent, bool temporary = false) => new GraveGameItemComponent(this, parent, temporary);
	public override bool PreventsRepositioning() => true;
	public override string WhyPreventsRepositioning() => "A grave is cut into the ground and cannot be moved.";
	public override bool PreventsMerging(IGameItemComponent component) => true;

	internal void Initialise(long zoneId, long roomId, int number, string reference)
	{
		ZoneId = zoneId;
		RoomId = roomId;
		Number = number;
		Reference = reference;
		IsOpen = true;
		Changed = true;
	}

	internal void SetCover(bool open)
	{
		IsOpen = open;
		Changed = true;
	}

	protected override string SaveToXml()
	{
		var root = XElement.Parse(base.SaveToXml());
		root.Add(new XElement("GraveZone", ZoneId), new XElement("GraveRoom", RoomId),
			new XElement("GraveNumber", Number), new XElement("GraveReference", Reference));
		return root.ToString();
	}

	// Ordinary container operations must never circumvent the grave commands or cover.
	public override bool CanPut(IGameItem item) => false;
	public override int CanPutAmount(IGameItem item) => 0;
	public override void Put(ICharacter? putter, IGameItem item, bool allowMerge = true) { }
	public override WhyCannotPutReason WhyCannotPut(IGameItem item) =>
		IsOpen ? WhyCannotPutReason.NotCorrectItemType : WhyCannotPutReason.ContainerClosed;
	public override bool CanTake(ICharacter taker, IGameItem item, int quantity) => false;
	public override IGameItem Take(ICharacter taker, IGameItem item, int quantity) =>
		throw new InvalidOperationException("Grave contents must be lifted using the grave command.");
	public override bool Take(IGameItem item) => false;
	public override void Empty(ICharacter emptier, IContainer intoContainer, IEmote? playerEmote = null) { }
	public override bool InstallLock(ILock theLock, ICharacter? actor = null) => false;
	public override void Open() { }
	public override void Close() { }
	bool IContainer.Transparent => false;
	bool IOpenable.CanOpen(IBody opener) => false;
	bool IOpenable.CanClose(IBody closer) => false;
	WhyCannotOpenReason IOpenable.WhyCannotOpen(IBody opener) => WhyCannotOpenReason.NotOpenable;
	WhyCannotCloseReason IOpenable.WhyCannotClose(IBody closer) => WhyCannotCloseReason.NotOpenable;

	public override bool DescriptionDecorator(DescriptionType type) => type == DescriptionType.Full || type == DescriptionType.Evaluate;
	public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
		bool colour, PerceiveIgnoreFlags flags)
	{
		if (type is not (DescriptionType.Full or DescriptionType.Evaluate)) return description;
		var marker = BurialService.Marker(Gameworld, ZoneId, Parent.Id);
		return description + $"\n\nIt is marked {Reference} and is {(IsOpen ? "open" : "covered with earth")}." +
		       (marker is null ? string.Empty : $" Its marker reads {marker}.") + DeathReturnService.GraveSign(this);
	}

	private BurialPlot? CurrentOpenPlot(ICharacter actor, BurialPlot plot)
	{
		if (!IsOpen || actor.Location is null || !BurialService.Reachable(actor, Parent) ||
		    !BurialService.CanUseGround(actor, BurialService.Ground(actor, actor.Location)) ||
		    plot.ItemId != Parent.Id || plot.RoomId != actor.Location.Id || plot.ZoneId != ZoneId) return null;
		return BurialService.Plots(actor.Gameworld).FirstOrDefault(x =>
			x.ZoneId == ZoneId && x.RoomId == RoomId && x.Number == Number && x.ItemId == Parent.Id &&
			x.Open && BurialService.Available(actor.Gameworld, Parent.Id));
	}

	private bool CanLower(ICharacter actor, IGameItem item, BurialPlot plot, out string reason)
	{
		reason = "The grave is closed, reserved or no longer at its recorded site.";
		var current = CurrentOpenPlot(actor, plot);
		if (current is null) return false;
		if (CivilProtection.IsHeld(item)) { reason = "That item is held for another purpose."; return false; }
		var corpse = item.GetItemType<ICorpse>();
		if (corpse is not null)
		{
			if (Contents.Any(x => x.GetItemType<ICorpse>() is not null))
			{ reason = "This grave already holds a set of remains."; return false; }
			if (current.EverOccupied) { reason = "A keeper must release this used plot before it can be used again."; return false; }
			if (!CivilProtection.CanBury(actor, item, out reason)) return false;
		}
		else
		{
			var shroud = item.Prototype.Id == _gravePrototype.ShroudPrototypeId;
			if (item.Quantity != 1 || item.GetItemType<IContainer>() is not null || item.IsItemType<IBodyRemains>() ||
			    item.HasOwner && !item.IsOwnedBy(actor) ||
			    (shroud ? Contents.Any(x => x.Prototype.Id == _gravePrototype.ShroudPrototypeId)
				    : item.Weight > 2000 || !BurialService.IsDedicated(actor, ZoneId, Parent.Id, item.Id)))
			{
				reason = "Only one shroud and individual small burial tokens dedicated by you may accompany the remains.";
				return false;
			}
		}
		if (Contents.Contains(item) || item == Parent || item.Deleted || item.Destroyed) return false;

		var source = item.ContainedIn;
		var inBody = item.InInventoryOf == actor.Body;
		var local = item.Location == actor.Location && item.RoomLayer == actor.RoomLayer && source is null && item.InInventoryOf is null;
		if (source is not null)
		{
			var sourceContainer = source.GetItemType<IContainer>();
			local = source.Location == actor.Location && source.RoomLayer == actor.RoomLayer &&
			        source.GetItemType<IDragAid>() is not null && sourceContainer is not null &&
			        source.GetItemType<IOpenable>()?.IsOpen != false && sourceContainer.Contents.Contains(item);
		}
		if (!local && !inBody) { reason = "The item must be here, in your hands or on a local litter."; return false; }
		if (inBody && !actor.CanManipulateItem(item).Truth) { reason = "You cannot handle that item."; return false; }
		if (local && !actor.Location.CanGet(source ?? item, actor)) { reason = "You cannot reach that item."; return false; }
		reason = string.Empty;
		return true;
	}

	internal bool TryLower(ICharacter actor, IGameItem item, BurialPlot plot, out string reason)
	{
		if (!CanLower(actor, item, plot, out reason)) return false;
		try
		{
			BurialService.Transfer(actor, plot, item, () =>
			{
				if (!CanLower(actor, item, plot, out var failure)) throw new InvalidOperationException(failure);
				if (item is not GameItem native || Parent is not GameItem grave)
					throw new InvalidOperationException("The item cannot be transferred safely.");
				native.EnlistLendingCustody();
				grave.EnlistLendingCustody();
				using var permission = CivilProtection.AuthoriseTransfer(item);
				var corpse = item.GetItemType<ICorpse>();
				if (corpse is not null && !CivilProtection.PrepareBurial(actor, item))
					throw new InvalidOperationException("The effects on these remains still need accounting for.");
				var sourceContainer = item.ContainedIn?.GetItemType<IContainer>();
				if (sourceContainer is not null) sourceContainer.Take(actor, item, 0);
				else if (item.InInventoryOf == actor.Body) actor.Body.Take(item);
				else item.Get(null);
				if (!ComponentItemTransfer.IsDetached(item) || !BurialService.Reachable(actor, Parent) || !IsOpen)
					throw new InvalidOperationException("The item could not be lowered safely.");
				base.Put(actor, item, false);
				if (!ReferenceEquals(item.ContainedIn, Parent) || !_contents.Contains(item))
					throw new InvalidOperationException("The item could not be lowered safely.");
				if (corpse is null) BurialService.ConsumeDedication(actor.Gameworld, ZoneId, Parent.Id, item.Id);
				else BurialService.Lowered(actor, plot);
			});
			reason = string.Empty;
			return true;
		}
		catch (Exception error) when (error is InvalidOperationException || LoanService.IsDatabaseFailure(error))
		{
			reason = "The item could not be lowered safely. Check the grave and the item's custody before trying again.";
			return false;
		}
	}

	internal void RiseFromOpenGrave(IGameItem item, BurialPlot plot)
	{
		if (!LoanService.GuardingSettlement || Parent is not GameItem grave || item is not GameItem native ||
		    !IsOpen || !plot.Open || !plot.Occupied || plot.ItemId != Parent.Id || plot.RoomId != Parent.Location?.Id ||
		    !Contents.Contains(item) || item.ContainedIn != Parent || CivilProtection.IsCourtHeld(item) ||
		    !BurialService.Available(Gameworld, Parent.Id))
			throw new InvalidOperationException("The open grave or its contents changed.");
		native.EnlistLendingCustody();
		grave.EnlistLendingCustody();
		using var permission = CivilProtection.AuthoriseTransfer(item);
		if (!base.Take(item)) throw new InvalidOperationException("The body is no longer in this grave.");
		item.ContainedIn = null;
		if (!ComponentItemTransfer.IsDetached(item))
			throw new InvalidOperationException("The remains cannot leave the grave.");
		BurialService.Lifted(null, plot, item);
	}

	internal bool TryLift(ICharacter actor, IGameItem item, BurialPlot plot, out string reason)
	{
		reason = "The grave must be open and within reach.";
		if (CurrentOpenPlot(actor, plot) is null || !Contents.Contains(item)) return false;
		if (CivilProtection.IsCourtHeld(item)) { reason = "Those remains are held for another purpose."; return false; }
		try
		{
			BurialService.Transfer(actor, plot, item, () =>
			{
				if (CurrentOpenPlot(actor, plot) is null || !Contents.Contains(item) || CivilProtection.IsCourtHeld(item) ||
				    item is not GameItem native || Parent is not GameItem grave || actor.Location is not Room room)
					throw new InvalidOperationException("The grave or its contents changed.");
				native.EnlistLendingCustody();
				grave.EnlistLendingCustody();
				using var permission = CivilProtection.AuthoriseTransfer(item);
				var removed = base.Take(actor, item, 0);
				if (!ReferenceEquals(removed, item) || !ComponentItemTransfer.IsDetached(item))
					throw new InvalidOperationException("The item could not be lifted safely.");
				var point = new MudSharp.Framework.SpatialLocation(room, actor.RoomLayer, actor.RoutePositionMetres);
				LoanService.OnRollback(((ICustodyRollbackLocation)room).CaptureCustodyMembershipRollback([item]));
				native.SetLendingPosition(point);
				room.SetPreparedCurrencyRoomMembership(item, true);
				room.ContentsChanged = true;
				LoanService.AfterCommit(() =>
				{
					MudSharp.Construction.RouteSpatialService.Instance.TrackPerceivable(item);
					room.FinishPreparedCurrencyInsertion(item, point);
				});
				if (item.GetItemType<ICorpse>() is not null) BurialService.Lifted(actor, plot, item);
			});
			reason = string.Empty;
			return true;
		}
		catch (Exception error) when (error is InvalidOperationException || LoanService.IsDatabaseFailure(error))
		{
			reason = "The item could not be lifted safely. Check the grave and the item's custody before trying again.";
			return false;
		}
	}

	public override void Delete()
	{
		// Preserve the remains if a builder removes the fixed grave or a lifecycle action deletes it.
		var location = Parent.Location ?? Parent.TrueLocations.FirstOrDefault();
		if (_contents.Count > 0 && location is null)
			throw new InvalidOperationException("Cannot delete an occupied grave without a location for its contents.");
		foreach (var item in _contents.ToArray())
		{
			_contents.Remove(item);
			item.ContainedIn = null;
			item.RoomLayer = Parent.RoomLayer;
			location!.Insert(item);
		}
		base.Delete();
	}

	public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
	{
		var room = location ?? Parent.Location ?? Parent.TrueLocations.FirstOrDefault();
		if (_contents.Count > 0 && room is null)
			throw new InvalidOperationException("Cannot transform an occupied grave without a location.");
		foreach (var item in _contents.ToArray())
		{
			_contents.Remove(item);
			item.ContainedIn = null;
			item.RoomLayer = Parent.RoomLayer;
			room!.Insert(item);
		}
		return false;
	}
}
