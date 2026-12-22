#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Property;

internal static class PropertyRekeying
{
	// Mechanical keys compare both the style (case insensitive) and the cut.
	private readonly record struct Cut(string Style, int Pattern)
	{
		public static Cut For(IKey key) => new(key.LockType.ToUpperInvariant(), key.Pattern);
		public static Cut For(ILock item) => new(item.LockType.ToUpperInvariant(), item.Pattern);
	}

	private static IEnumerable<IKey> Keys(IPropertyKey registration)
	{
		var key = registration.GameItem?.GetItemType<IKey>();
		if (key is IKeyring and IContainer ring)
		{
			return ring.Contents.Select(item => item.GetItemType<IKey>()).Where(IsCut);
		}

		return key is not null && IsCut(key) ? [key] : [];

		static bool IsCut(IKey? key) => key is { Pattern: not 0 } and not IKeyring &&
		                               !string.IsNullOrWhiteSpace(key.LockType);
	}

	private static IEnumerable<IHotelRoom> ReservedRooms(IProperty property) =>
		property.HotelRooms.Where(room => room.ActiveRental is not null || (property.IsApprovedHotel && room.Listed));

	internal static IEnumerable<IPropertyKey> LeaseKeys(IProperty property)
	{
		var reserved = ReservedRooms(property).SelectMany(room => room.Keys).Select(key => key.Id).ToHashSet();
		return property.PropertyKeys.Where(key => !reserved.Contains(key.Id));
	}

	internal static void EndLease(IProperty property, MudDateTime now)
	{
		var excluded = ReservedRooms(property).Select(room => room.Room).ToHashSet();
		Rotate(property, LeaseKeys(property).ToList(), property.PropertyLocations, excluded, now);
	}

	internal static decimal ReplaceMissingRoomKeys(IHotelRoom room)
	{
		var keys = room.Keys.ToList();
		var missing = keys.Where(key => !key.IsReturned).ToList();
		if (missing.Count == 0)
		{
			return 0M;
		}

		var others = room.Property.HotelRooms.Where(other => other != room).ToList();
		var shared = others.SelectMany(other => other.Keys).ToHashSet();
		var exclusive = keys.Where(key => !shared.Contains(key)).ToList();
		Rotate(room.Property, exclusive, [room.Room], others.Select(other => other.Room).ToHashSet(), null);
		foreach (var key in missing.Where(shared.Contains))
		{
			ReplaceMissingKey(key);
		}

		return missing.Sum(key => key.CostToReplace);
	}

	private static IEnumerable<ILock> Locks(IProperty property, IEnumerable<IRoom> rooms, HashSet<IRoom> excluded)
	{
		foreach (var room in rooms.Where(room => !excluded.Contains(room)))
		{
			foreach (var exit in room.ExitsFor(null, true))
			{
				if (excluded.Contains(exit.Destination) || exit.Exit?.Door is not { } door)
				{
					continue;
				}

				if (door is ILock integrated)
				{
					yield return integrated;
				}

				foreach (var attached in door.Locks)
				{
					yield return attached;
				}
			}

			var tills = room.Shop?.TillItems.ToHashSet<IGameItem>(ReferenceEqualityComparer.Instance);
			foreach (var item in room.GameItems.SelectMany(item => item.ShallowItems))
			{
				if (!item.IsOwnedBy(property) && tills?.Contains(item) != true)
				{
					continue;
				}

				foreach (var component in item.Components.OfType<ILock>()
					         .Concat(item.Components.OfType<ILockable>().SelectMany(holder => holder.Locks)))
				{
					yield return component;
				}
			}
		}
	}

	private static void Rotate(IProperty property, List<IPropertyKey> keys, IEnumerable<IRoom> rooms,
		HashSet<IRoom> excluded, MudDateTime? turnover)
	{
		if (keys.Count == 0)
		{
			return;
		}

		// Snapshot the original groups before editing either end. A door can be
		// reached from both rooms and a container can expose the same lock twice.
		var locks = Locks(property, rooms, excluded)
			.Where(IsMechanical)
			.Distinct()
			.ToLookup(Cut.For);
		var reserved = property.Gameworld.Properties
			.SelectMany(other => other.PropertyKeys)
			.SelectMany(Keys)
			.Select(key => key.Pattern)
			.Concat(locks.Select(group => group.Key.Pattern))
			.ToHashSet();

		// At checkout, only lost cuts rotate. Any spare copies of those cuts
		// must still work, including spares on a returned keyring.
		var rotations = keys.Where(key => turnover is not null || !key.IsReturned)
			.SelectMany(Keys)
			.Select(Cut.For)
			.Distinct()
			.Where(locks.Contains)
			.ToDictionary(cut => cut, _ => NextPattern(reserved));
		var replacements = new List<IGameItem>();
		foreach (var key in keys)
		{
			if (key.GameItem is null)
			{
				continue;
			}

			if (!key.IsReturned || !ComponentItemTransfer.IsDetached(key.GameItem))
			{
				replacements.Add(ReplaceAtDesk(key, locks.Contains));
			}

			foreach (var component in Keys(key))
			{
				if (rotations.TryGetValue(Cut.For(component), out var pattern))
				{
					component.Pattern = pattern;
				}
			}

			if (turnover is not null)
			{
				// A later issue belongs to the next tenant, even if the prior
				// tenant has yet to collect their bond.
				key.AddedToPropertyOnDate = turnover;
			}
		}

		foreach (var (cut, pattern) in rotations)
		{
			foreach (var item in locks[cut])
			{
				item.Pattern = pattern;
			}
		}

		// Quit can flush the save manager. Set every registration and lock first.
		foreach (var replacement in replacements)
		{
			replacement.Quit();
		}
	}

	private static int NextPattern(HashSet<int> reserved)
	{
		int pattern;
		do
		{
			pattern = Random.Shared.Next(1, int.MaxValue);
		} while (!reserved.Add(pattern));

		return pattern;
	}

	internal static void ReplaceMissingKey(IPropertyKey key)
	{
		if (!key.IsReturned && key.GameItem is not null)
		{
			var cuts = key.GameItem.GetItemType<IKey>() is IKeyring
				? Locks(key.Property, key.Property.PropertyLocations, [])
					.Where(IsMechanical)
					.Select(Cut.For)
					.ToHashSet()
				: [];
			ReplaceAtDesk(key, cuts.Contains).Quit();
		}
	}

	private static bool IsMechanical(ILock item) => item is not ProgLockGameItemComponent &&
	                                              item.Pattern != 0 && !string.IsNullOrWhiteSpace(item.LockType);

	private static IGameItem ReplaceAtDesk(IPropertyKey key, Func<Cut, bool> matchesLock)
	{
		// Keep the registry entry. Only reproduce ring members that actually
		// fit the premises, never arbitrary keys added by the holder.
		var replacement = NewItem(key.GameItem);
		if (replacement.GetItemType<IKey>() is IKeyring and IContainer ring)
		{
			foreach (var child in Keys(key).Where(child => matchesLock(Cut.For(child))))
			{
				ring.Put(null, NewItem(child.Parent), allowMerge: false);
			}
		}

		key.GameItem = replacement;
		key.IsReturned = true;
		return replacement;
	}

	private static IGameItem NewItem(IGameItem original)
	{
		var replacement = original.Prototype.CreateNew();
		replacement.Skin = original.Skin;
		replacement.OverrideSdesc = original.OverrideSdesc;
		replacement.OverrideDesc = original.OverrideDesc;
		replacement.CopyOwnerFrom(original);
		if (original.GetItemType<IKey>() is { } source and not IKeyring && replacement.GetItemType<IKey>() is { } copy)
		{
			copy.Pattern = source.Pattern;
		}

		replacement.Gameworld.Add(replacement);
		return replacement;
	}
}
