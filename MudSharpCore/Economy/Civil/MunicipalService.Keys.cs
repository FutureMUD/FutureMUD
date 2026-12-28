#nullable enable
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public Dictionary<string, MunicipalKey> Keys { get; init; } = [];
}

internal sealed record MunicipalKey(long Box, long Original, long Prototype, long Station, long[] Locks,
	long[] Appointments, int Seconds = 600);
internal sealed record MunicipalKeyRecord(long Item, long IssuedTo, long Until, long AwaySince, long Revision,
	string Action, long LastBearer, long At);

internal static partial class MunicipalService
{
	private const string KeyKind = "MunicipalKey";
	private const string KeyHistory = "MunicipalKeyHistory";

	private static MunicipalKeyRecord KeyStatus(IFuturemud world, Municipality office, string name, MunicipalKey warrant) =>
		CivilRegistry.For(world).Get<MunicipalKeyRecord>(office.ZoneId, KeyKind, name) ??
		new MunicipalKeyRecord(warrant.Original, 0, 0, 0, 0, "Commissioned", 0, 0);

	private static void SaveKey(IFuturemud world, Municipality office, string name, MunicipalKeyRecord entry)
	{
		var registry = CivilRegistry.For(world);
		registry.Put(office.ZoneId, KeyKind, name, entry);
		registry.Put(office.ZoneId, KeyHistory, $"{name}/{entry.Revision}", entry);
	}

	private static IGameItem? Box(IFuturemud world, MunicipalKey warrant) =>
		world.Items.Get(warrant.Box) is { } box && box.Location?.Id == warrant.Station &&
		box.GetItemType<IContainer>() is not null && box.GetItemType<IOpenable>() is not null &&
		box.GetItemType<ILock>() is not null ? box : null;

	private static void OpenBox(IGameItem box, Action<IContainer> action)
	{
		var lid = box.GetItemType<IOpenable>();
		var bolt = box.GetItemType<ILock>();
		try
		{
			bolt.SetLocked(false, false);
			if (!lid.IsOpen) lid.Open();
			if (lid.IsOpen) action(box.GetItemType<IContainer>());
		}
		finally
		{
			if (lid.IsOpen) lid.Close();
			bolt.SetLocked(true, false);
		}
	}

	private static bool Matches(IGameItem? item, MunicipalKey warrant, ILock[] locks) =>
		item is not null && item.Prototype.Id == warrant.Prototype && item.GetItemType<IKey>() is { } key &&
		locks.Length == warrant.Locks.Length && locks.Length > 0 && locks.All(x => key.Unlocks(x.LockType, x.Pattern));

	private static ILock[] DoorLocks(IFuturemud world, MunicipalKey warrant) =>
		warrant.Locks.Select(x => world.Items.Get(x)?.GetItemType<ILock>()).OfType<ILock>().ToArray();

	private static bool Recut(IFuturemud world, Municipality office, MunicipalKey warrant, string name,
		MunicipalKeyRecord entry, string reason)
	{
		var locks = DoorLocks(world, warrant);
		if (locks.Length == 0 || locks.Length != warrant.Locks.Length || Box(world, warrant) is not { } box ||
		    world.ItemProtos.Get(warrant.Prototype) is not { } proto) return false;
		var item = world.Items.Get(entry.Item);
		if (item?.ContainedIn != box || item.Prototype.Id != warrant.Prototype || item.GetItemType<IKey>() is null)
		{
			// Do not extract from another actor, corpse or offline inventory. The missing bit ceases to turn.
			item = proto.CreateNew();
			if (item.GetItemType<IKey>() is null) throw new InvalidOperationException("Invalid municipal key prototype.");
			world.Add(item);
			item.Login();
			item.HandleEvent(EventType.ItemFinishedLoading, item);
			OpenBox(box, container =>
			{
				if (container.CanPut(item)) container.Put(null, item, false);
			});
			if (item.ContainedIn != box)
			{
				item.Delete();
				return false;
			}
		}
		var bit = item.GetItemType<IKey>();
		if (locks.Any(x => !x.LockType.EqualTo(bit.LockType))) return false;
		int pattern;
		do pattern = Random.Shared.Next(1, int.MaxValue);
		while (locks.Any(x => x.Pattern == pattern));
		foreach (var door in locks) door.Pattern = pattern;
		bit.Pattern = pattern;
		if (!Matches(item, warrant, locks)) throw new InvalidOperationException("Key and lock differ after reissue.");
		world.SaveManager.Flush();
		SaveKey(world, office, name, new MunicipalKeyRecord(item.Id, 0, 0, 0, entry.Revision + 1, reason,
			entry.IssuedTo, Seconds(world, office)));
		return true;
	}

	private static void KeyCommand(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var name = args.PopForSwitch();
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!args.IsFinished || !office.Keys.TryGetValue(name, out var warrant) ||
		    Box(world, warrant) is not { } box || actor.Location.Id != warrant.Station || actor.RoomLayer != box.RoomLayer)
		{
			actor.OutputHandler.Send("Ask for the correct key at its own office.");
			return;
		}

		var entry = KeyStatus(world, office, name, warrant);
		var item = world.Items.Get(entry.Item);
		if (item is null || !Matches(item, warrant, DoorLocks(world, warrant)))
		{
			actor.OutputHandler.Send("The key and lock need reconciliation. The clerk has the serial on file.");
			return;
		}
		if (entry.IssuedTo != 0)
		{
			if (entry.IssuedTo != id || !actor.Body.HeldItems.Contains(item))
			{
				actor.OutputHandler.Send("That key is signed out. Its bearer must present it in hand to return it.");
				return;
			}
			OpenBox(box, _ => actor.Body.Put(item, box, null, silent: true));
			if (item.ContainedIn != box)
			{
				actor.OutputHandler.Send("The return could not be completed.");
				return;
			}
			actor.OutputHandler.Send(Recut(world, office, warrant, name, entry, "Returned")
				? "The clerk receipts the stamped key and changes the wards."
				: "The key was returned. Its receipt is awaiting reconciliation.");
			return;
		}

		if (!warrant.Appointments.Any(x => Officer(actor, x)) || item.ContainedIn != box ||
		    CouncilOnLeave(world, office, id))
		{
			actor.OutputHandler.Send("Only a currently commissioned officer may draw that key.");
			return;
		}
		OpenBox(box, _ =>
		{
			if (actor.Body.CanGet(item, box, 0)) actor.Body.Get(item, box, silent: true);
		});
		if (!actor.Body.HeldItems.Contains(item))
		{
			actor.OutputHandler.Send("Keep a free hand for the key.");
			return;
		}
		world.SaveManager.Flush();
		var now = Seconds(world, office);
		SaveKey(world, office, name, new MunicipalKeyRecord(item.Id, id, now + warrant.Seconds, 0,
			entry.Revision + 1, "Issued", id, now));
		actor.OutputHandler.Send($"The clerk records key {item.Id.ToString("N0", actor)}. Return it in hand here within " +
			$"{TimeSpan.FromSeconds(warrant.Seconds).Describe(actor)} of running time.");
	}

	private static void AuditKeys(IFuturemud world, Municipality office, long lost = 0)
	{
		var now = Seconds(world, office);
		foreach (var (name, warrant) in office.Keys)
		{
			var entry = KeyStatus(world, office, name, warrant);
			if (lost != 0 && entry.IssuedTo != lost) continue;
			var item = world.Items.Get(entry.Item);
			if (entry.IssuedTo == 0)
			{
				if (item?.ContainedIn?.Id == warrant.Box && Matches(item, warrant, DoorLocks(world, warrant))) continue;
			}
			else if (lost == 0 && entry.Until > now)
			{
				var holder = world.Actors.Get(entry.IssuedTo);
				if (holder is not null && (!holder.State.IsAlive() ||
				    !warrant.Appointments.Any(x => Officer(holder, x)) || CouncilOnLeave(world, office, entry.IssuedTo)))
				{
					// A revoked appointment cannot use the reconnection grace period.
				}
				else if (holder is null || holder.State.IsInStatis() || holder.Controller is null)
				{
					if (entry.AwaySince == 0)
						CivilRegistry.For(world).Put(office.ZoneId, KeyKind, name, entry with { AwaySince = Math.Max(1, now) });
					if (entry.AwaySince == 0 || now - entry.AwaySince < 120) continue;
				}
				else if (holder.State.IsAble() && warrant.Appointments.Any(x => Officer(holder, x)) &&
				         item?.InInventoryOf == holder.Body && Matches(item, warrant, DoorLocks(world, warrant)))
				{
					if (entry.AwaySince != 0)
						CivilRegistry.For(world).Put(office.ZoneId, KeyKind, name, entry with { AwaySince = 0 });
					continue;
				}
			}
			if (Recut(world, office, warrant, name, entry, "Lost, recalled or expired")) continue;
			// Keep the other posts and their relief work available even with a damaged key box.
			if (entry.Action == "Reconciliation needed") continue;
			SaveKey(world, office, name, entry with { Action = "Reconciliation needed", Revision = entry.Revision + 1, At = now });
			Notice(world, office, $"The clerk has reported the {name} keys for an inspection.");
		}
	}
}
