#nullable enable

using System;
using System.Linq;
using MudSharp.Framework;

namespace MudSharp.Body.Implementations;

public partial class Body
{
	// The remains transfer owns the enclosing transaction. Defer limb and effect
	// recalculation until the room, body joins and all custody changes are committed.
	internal void DetachDeadProsthetic(MudSharp.GameItems.Interfaces.IProsthetic part)
	{
		if (!Actor.State.HasFlag(MudSharp.Character.CharacterState.Dead) || !_prosthetics.Remove(part))
			throw new InvalidOperationException("The dead body no longer has that prosthetic.");
		part.RemoveProsthetic();
		ProstheticsChanged = true;
	}

	internal Action CaptureCustodyInventoryRollback()
	{
		var implants = _implants.ToArray();
		var prosthetics = _prosthetics.ToArray();
		var held = _heldItems.ToArray(); var wielded = _wieldedItems.ToArray(); var worn = _wornItems.ToArray();
		var restorePosition = ((PerceivedItem)Actor).CaptureCustodyPositionRollback();
		var restoreBodyPosition = CaptureCustodyPositionRollback();
		return () =>
		{
			_implants.Clear();
			_implants.AddRange(implants);
			_prosthetics.Clear();
			_prosthetics.UnionWith(prosthetics);
			_heldItems.Clear(); _heldItems.AddRange(held);
			_wieldedItems.Clear(); _wieldedItems.AddRange(wielded);
			_wornItems.Clear(); _wornItems.AddRange(worn);
			restorePosition();
			restoreBodyPosition();
			_inventoryChanged = true; Changed = true;
		};
	}
}
