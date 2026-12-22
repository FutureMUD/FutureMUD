#nullable enable

using System.Collections.Generic;
using System.Linq;
using MudSharp.Economy.Property;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Commands.Modules;

internal partial class PropertyModule
{
	internal static List<IPropertyKey> CollectablePropertyKeys(IProperty property, ICharacter actor)
	{
		if (property.Lease is not null
			    ? !property.IsAuthorisedLeaseHolder(actor)
			    : !property.IsAuthorisedOwner(actor))
		{
			return [];
		}

		// The hotel needs the keys for its listed rooms even between bookings.
		return PropertyRekeying.LeaseKeys(property).Where(key => key.IsReturned).ToList();
	}

	internal static bool CanCollectRoomKeys(IHotelRoom room, ICharacter actor)
	{
		return room.ActiveRental?.GuestId == CharacterInstanceIdentityComparer.IdentityId(actor) &&
		       room.Property.PropertyLocations.Contains(actor.Location) && room.Keys.Any(key => key.IsReturned);
	}

	internal static void GivePropertyKeys(ICharacter actor, IProperty property, bool explicitClaim = false)
	{
		var keys = CollectablePropertyKeys(property, actor);
		if (keys.Count == 0)
		{
			if (explicitClaim)
			{
				actor.OutputHandler.Send($"There are no keys to collect for the {property.Name.ColourName()} property.");
			}

			return;
		}

		var item = TryHandOverKeys(actor, keys);
		if (item is null)
		{
			var command = $"property claimkeys \"{property.Name}\"".ColourCommand();
			actor.OutputHandler.Send($"The conveyancing office is holding the key{(keys.Count == 1 ? "" : "s")} for {property.Name.ColourName()}. Free a hand and use {command} there.");
			return;
		}

		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ claim|claims the keys for $2, and are|is given $1.",
			actor, actor, item, new DummyPerceivable($"the property {property.Name.ColourName()}"))));
	}

	private static void GiveRoomKeys(ICharacter actor, IHotelRoom room)
	{
		var keys = room.Keys.Where(key => key.IsReturned).ToList();
		if (keys.Count == 0)
		{
			return;
		}

		var item = CanCollectRoomKeys(room, actor) ? TryHandOverKeys(actor, keys) : null;
		if (item is null)
		{
			actor.OutputHandler.Send($"{room.Property.Name.ColourName()} is holding the {room.Name.ColourName()} room key{(keys.Count == 1 ? "" : "s")} for you. At the hotel, free a hand and use {"roomrent claim here".ColourCommand()}.");
			return;
		}

		actor.OutputHandler.Send($"You collect {item.HowSeen(actor)} for {room.Name.ColourName()}.");
	}

	internal static IGameItem? TryHandOverKeys(ICharacter actor, IReadOnlyList<IPropertyKey> keys)
	{
		// Payment (including change) can use the customer's last hand. Do not issue
		// keys until the exact item or bundle is held, and never retrieve a stale
		// registration from a character, room or container.
		if (keys.Count == 0 || keys.Any(key => !key.IsReturned || !ComponentItemTransfer.IsDetached(key.GameItem)))
		{
			return null;
		}

		var bundle = keys.Count > 1;
		if (bundle && !actor.Body.CanGet(keys[0].GameItem, 0))
		{
			return null;
		}

		var item = bundle
			? PileGameItemComponentProto.CreateNewBundle(keys.Select(key => key.GameItem), activate: false)
			: keys[0].GameItem;
		item.RoomLayer = actor.RoomLayer;
		if (actor.Body.GetWithoutMerge(item) != item)
		{
			if (bundle && ComponentItemTransfer.IsDetached(item))
			{
				item.GetItemType<PileGameItemComponent>().DissolveUnissuedBundle();
			}

			return null;
		}

		foreach (var key in keys)
		{
			key.IsReturned = false;
		}

		if (bundle)
		{
			actor.Gameworld.Add(item);
		}

		item.Login();
		if (bundle && !item.Deleted)
		{
			item.HandleEvent(EventType.ItemFinishedLoading, item);
		}

		return item;
	}
}
