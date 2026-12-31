#nullable enable

using MudSharp.Construction;
using MudSharp.Form.Shape;
using MudSharp.GameItems;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>
/// The reservation owns the one physical vessel throughout the craft. The product
/// only describes the fill. Even deleting unfinished work must return the item.
/// </summary>
internal sealed class ReservedVessel : ICraftInputDataWithItems
{
	private readonly BaseInput.SimpleItemInputData _reservation;
	private readonly IRoom? _origin;
	private readonly RoomLayer _layer;

	internal ReservedVessel(IGameItem vessel)
	{
		_origin = vessel.TrueLocations.FirstOrDefault() ??
		          throw new InvalidOperationException("The vessel must be within reach at the work site.");
		_layer = vessel.RoomLayer;
		_reservation = new BaseInput.SimpleItemInputData([vessel], 1);
	}

	internal ReservedVessel(XElement xml, IFuturemud gameworld)
	{
		_origin = gameworld.Rooms.Get((long)xml.Element("VesselRoom")!);
		_layer = (RoomLayer)(int)xml.Element("VesselLayer")!;
		_reservation = new BaseInput.SimpleItemInputData(xml, gameworld);
	}

	internal IGameItem? Vessel => _reservation.ConsumedItems.SingleOrDefault();
	// A task receipt still needs the item ID after it leaves the reservation.
	// The returned item no longer participates in Quit, Delete or persistence.
	internal IGameItem? Returned { get; private set; }
	public IEnumerable<IGameItem> ConsumedItems => Returned is { } item ? [item] : _reservation.ConsumedItems;
	public IPerceivable Perceivable => _reservation.Perceivable;
	public ItemQuality InputQuality => _reservation.InputQuality;

	public XElement SaveToXml()
	{
		var xml = _reservation.SaveToXml();
		xml.Add(new XElement("VesselRoom", _origin?.Id ?? 0), new XElement("VesselLayer", (int)_layer));
		return xml;
	}

	public void FinaliseLoadTimeTasks() => _reservation.FinaliseLoadTimeTasks();
	public void Quit() => _reservation.Quit();

	public void ReleaseItemsAtCraftCompletion(IRoom location, RoomLayer layer) => Return(null, location, layer);
	public void ReleaseItemsAtCraftCompletion(ILocateable source, IRoom location, RoomLayer layer) =>
		Return(source, location, layer);

	public void Delete() => Return(null, _origin, _layer);

	private void Return(ILocateable? source, IRoom? location, RoomLayer layer)
	{
		if (Vessel is not { Deleted: false, Destroyed: false } vessel || location is null ||
		    vessel is GameItem { HasSupersedingInstance: true }) return;

		_reservation.ConsumedItems.Clear();
		Returned = vessel;
		// A detached item loaded from XML has no saved Login registration flag.
		// A live reservation and a reloaded one must both publish the same instance.
		if (vessel.Gameworld is { } world && world.Items.Get(vessel.Id) is null) world.Add(vessel);
		if (ComponentItemTransfer.IsDetached(vessel) && !ComponentItemTransfer.HasDirectBodyCustody(vessel))
		{
			vessel.RoomLayer = layer;
			if (source?.Location == location) vessel.InsertAtSource(source, newStack: true);
			else location.Insert(vessel, true);
		}
		vessel.Login();
	}
}
