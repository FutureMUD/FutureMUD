#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Work.Crafts.Products;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Burial;

public sealed record BurialGround(long ZoneId, long RoomId, string GroupKey, string Prefix,
	int FirstNumber, int Capacity, long KeeperClanId, long[] KeeperAppointmentIds, bool Consecrated, int[]? WarningFreeCounts = null, bool PublicAccess = true);

public sealed record BurialFieldPolicy(long ZoneId, long PhysicalZoneId, long SoilTagId);
public sealed record BurialRegisterAccess(long ZoneId, long RoomId, string GroupKey);
public sealed record BurialPermit(long ZoneId, long RoomId, long ActorId, long IssuerId, string ExpiresAt);
public sealed record BurialNotice(long ZoneId, string GroupKey, int Free, string Date);
public sealed record BurialMarker(long ZoneId, long GraveItemId, string Inscription);
public sealed record BurialReclamation(long ZoneId, long GraveItemId, long ActorId, string Destination, string Date);
public sealed record BurialRemoval(long ZoneId, long GraveItemId, long ItemId, long ActorId, string Date);

public sealed record BurialPlot(long ZoneId, long RoomId, int Number, string Reference, long ItemId,
	string? WorkToken, string? ReservedUntil, bool Open, bool Occupied, bool EverOccupied = false)
{
	// The current removal must remain unambiguous even if several lifts share a date.
	public long LastRemovalItemId { get; init; }
}

public sealed record BurialWarrant(long ZoneId, long GraveItemId, long ActorId, long IssuerId,
	string Reason, string ExpiresAt, bool Used);

public sealed record BurialEntry(long ZoneId, long RoomId, long GraveItemId, string Reference,
	string Event, string PublicName, long ActorId, string Date, bool Consecrated);

public sealed record BurialDedication(long ZoneId, long GraveItemId, long ItemId, long ActorId);
public sealed record BurialWorkReceipt(long ZoneId, long RoomId, long OriginalItemId, string Token, GraveWorkOperation Operation);
public sealed record BurialNameCorrection(long ZoneId, long GraveItemId, string PublicName, long ActorId, string Date, string Token);

/// <summary>Allocation and the permanent register for fixed graves. All mutations are serialised with the craft commit.</summary>
public static partial class BurialService
{
	private static readonly object Gate = new();
	private const string PlotKind = "BurialPlot";
	private const string WarrantKind = "BurialWarrant";
	private const string EntryKind = "BurialEntry";
	private const string DedicationKind = "BurialDedication";

	private static CivilRegistry Registry(IFuturemud world) => CivilRegistry.For(world);
	private static string PlotKey(long roomId, int number) => $"{roomId}:{number}";
	private static string WarrantKey(long graveId, long actorId) => $"{graveId}:{actorId}";

	public static bool ConfigureGround(ICharacter actor, BurialGround ground, out string reason)
	{
		reason = "Only administrators may configure burial grounds.";
		if (!actor.IsAdministrator()) return false;
		if (actor.Gameworld.EconomicZones.Get(ground.ZoneId) is null || actor.Gameworld.Rooms.Get(ground.RoomId) is null ||
		    ground.Capacity is < 1 or > 1000 || ground.FirstNumber < 1 || string.IsNullOrWhiteSpace(ground.GroupKey) ||
		    string.IsNullOrWhiteSpace(ground.Prefix) || ground.Prefix.Length > 12 || !ground.Prefix.All(char.IsLetterOrDigit))
		{ reason = "The zone, room, prefix and capacity must be valid."; return false; }
		var clan = actor.Gameworld.Clans.Get(ground.KeeperClanId);
		if ((ground.KeeperClanId != 0 && clan is null) || (!ground.PublicAccess && clan is null) ||
		    ground.KeeperAppointmentIds.Any(id => clan?.Appointments.Any(x => x.Id == id) != true))
		{ reason = "Choose valid keeper appointments belonging to the keeper clan."; return false; }
		lock (Gate)
		{
			if (Plots(actor.Gameworld).Any(x => x.RoomId == ground.RoomId) ||
			    Entries(actor.Gameworld).Any(x => x.RoomId == ground.RoomId))
			{ reason = "A ground with plots or register history cannot be reconfigured."; return false; }
			var overlap = Grounds(actor.Gameworld).Any(x => x.RoomId != ground.RoomId && x.ZoneId == ground.ZoneId &&
				x.GroupKey.Equals(ground.GroupKey, StringComparison.OrdinalIgnoreCase) &&
				x.Prefix.Equals(ground.Prefix, StringComparison.OrdinalIgnoreCase) &&
				x.FirstNumber < ground.FirstNumber + ground.Capacity && ground.FirstNumber < x.FirstNumber + x.Capacity);
			if (overlap) { reason = "That reference range overlaps another row in the group."; return false; }
			var old = Ground(actor.Gameworld, ground.RoomId);
			if (old is not null && old.ZoneId != ground.ZoneId) Registry(actor.Gameworld).Remove(old.ZoneId, "BurialGround", ground.RoomId.ToString());
			Registry(actor.Gameworld).Put(ground.ZoneId, "BurialGround", ground.RoomId.ToString(), ground);
			reason = string.Empty;
			return true;
		}
	}

	public static bool ClearGround(ICharacter actor)
	{
		if (!actor.IsAdministrator() || actor.Location is null) return false;
		lock (Gate)
		{
			var ground = Ground(actor.Gameworld, actor.Location.Id);
			if (ground is null || Plots(actor.Gameworld).Any(x => x.RoomId == ground.RoomId) ||
			    Entries(actor.Gameworld).Any(x => x.RoomId == ground.RoomId)) return false;
			Registry(actor.Gameworld).Remove(ground.ZoneId, "BurialGround", ground.RoomId.ToString());
			return true;
		}
	}

	public static bool ConfigureField(ICharacter actor, long zoneId, long physicalZoneId, long soilTagId, bool clear, out string reason)
	{
		reason = "Choose valid economic and physical zones and a soil tag.";
		if (!actor.IsAdministrator() || actor.Gameworld.Zones.Get(physicalZoneId) is null ||
		    (!clear && (actor.Gameworld.EconomicZones.Get(zoneId) is null || actor.Gameworld.Tags.Get(soilTagId) is null))) return false;
		lock (Gate)
		{
			var existing = Registry(actor.Gameworld).All<BurialFieldPolicy>("BurialFieldPolicy").FirstOrDefault(x => x.PhysicalZoneId == physicalZoneId);
			if (existing is not null && Plots(actor.Gameworld).Any(x => actor.Gameworld.Rooms.Get(x.RoomId)?.Zone.Id == physicalZoneId))
			{ reason = "The field policy still has allocated graves."; return false; }
			if (existing is not null) Registry(actor.Gameworld).Remove(existing.ZoneId, "BurialFieldPolicy", physicalZoneId.ToString());
			if (!clear) Registry(actor.Gameworld).Put(zoneId, "BurialFieldPolicy", physicalZoneId.ToString(),
				new BurialFieldPolicy(zoneId, physicalZoneId, soilTagId));
			reason = string.Empty;
			return true;
		}
	}

	public static bool ConfigureDesk(ICharacter actor, long zoneId, string group, bool clear)
	{
		if (!actor.IsAdministrator() || actor.Location is null) return false;
		if (clear)
		{
			foreach (var access in Registry(actor.Gameworld).All<BurialRegisterAccess>("BurialRegisterAccess").Where(x => x.RoomId == actor.Location.Id))
				Registry(actor.Gameworld).Remove(access.ZoneId, "BurialRegisterAccess", access.RoomId.ToString());
			return true;
		}
		if (!Grounds(actor.Gameworld).Any(x => x.ZoneId == zoneId && x.GroupKey.Equals(group, StringComparison.OrdinalIgnoreCase))) return false;
		foreach (var access in Registry(actor.Gameworld).All<BurialRegisterAccess>("BurialRegisterAccess").Where(x => x.RoomId == actor.Location.Id))
			Registry(actor.Gameworld).Remove(access.ZoneId, "BurialRegisterAccess", access.RoomId.ToString());
		Registry(actor.Gameworld).Put(zoneId, "BurialRegisterAccess", actor.Location.Id.ToString(),
			new BurialRegisterAccess(zoneId, actor.Location.Id, group));
		return true;
	}

	public static BurialGround? Ground(IFuturemud world, long roomId) =>
		Registry(world).All<BurialGround>("BurialGround").FirstOrDefault(x => x.RoomId == roomId);

	public static BurialGround? Ground(ICharacter actor, IRoom room)
	{
		var ground = Ground(actor.Gameworld, room.Id);
		if (ground is not null) return ground;
		var policy = Registry(actor.Gameworld).All<BurialFieldPolicy>("BurialFieldPolicy")
			.FirstOrDefault(x => x.PhysicalZoneId == room.Zone.Id);
		if (policy is null || actor.Gameworld.Tags.Get(policy.SoilTagId) is not { } soil ||
		    (!room.IsA(soil) && !room.Terrain(actor).IsA(soil)) || room.OutdoorsType(actor) != RoomOutdoorsType.Outdoors ||
		    room.AgricultureField is not null || actor.Gameworld.Properties.Any(x => x.PropertyLocations.Contains(room)))
			return null;
		return new BurialGround(policy.ZoneId, room.Id, $"field:{room.Id}", $"F{room.Id}-", 1, 1, 0, [], false);
	}

	private static MudDateTime Now(IFuturemud world, long zoneId) =>
		world.EconomicZones.Get(zoneId)?.FinancialPeriodReferenceCalendar.CurrentDateTime
		?? throw new InvalidOperationException("The burial jurisdiction is unavailable.");

	private static bool Live(IFuturemud world, BurialPlot plot)
	{
		if (plot.WorkToken is null || plot.ReservedUntil is null) return false;
		return MudDateTime.TryParse(plot.ReservedUntil, world, out var until) && Now(world, plot.ZoneId) < until;
	}

	private static string Deadline(IFuturemud world, long zoneId) =>
		(Now(world, zoneId) + MudTimeSpan.FromDays(1)).GetDateTimeString();

	/// <summary>Reservations prevent a second worker taking the site. Only actual graves trigger notices.</summary>
	internal static (int Capacity, int Allocated, int Reserved) CountPlaces(IFuturemud world,
		IReadOnlyCollection<BurialGround> grounds)
	{
		var rooms = grounds.Select(x => (x.ZoneId, x.RoomId)).ToHashSet();
		var allocated = 0;
		var reserved = 0;
		foreach (var plot in Plots(world).Where(x => rooms.Contains((x.ZoneId, x.RoomId))))
		{
			if (plot.ItemId != 0) allocated++;
			else if (Live(world, plot)) reserved++;
		}

		return (grounds.Sum(x => x.Capacity), allocated, reserved);
	}

	public static bool HasSpace(ICharacter actor, IRoom room)
	{
		var ground = Ground(actor, room);
		if (ground is null || !CanUseGround(actor, ground)) return false;
		lock (Gate)
		{
			return Enumerable.Range(ground.FirstNumber, ground.Capacity).Any(n =>
			{
				var plot = Registry(actor.Gameworld).Get<BurialPlot>(ground.ZoneId, PlotKind, PlotKey(room.Id, n));
				return plot is null || (plot.ItemId == 0 && !Live(actor.Gameworld, plot));
			});
		}
	}

	public static BurialPlot? ReservePlot(IFuturemud world, IRoom room)
	{
		var ground = Ground(world, room.Id);
		if (ground is null)
		{
			var policy = Registry(world).All<BurialFieldPolicy>("BurialFieldPolicy").FirstOrDefault(x => x.PhysicalZoneId == room.Zone.Id);
			if (policy is null) return null;
			ground = new BurialGround(policy.ZoneId, room.Id, $"field:{room.Id}", $"F{room.Id}-", 1, 1, 0, [], false);
		}
		lock (Gate)
		{
			var registry = Registry(world);
			foreach (var n in Enumerable.Range(ground.FirstNumber, ground.Capacity))
			{
				var key = PlotKey(room.Id, n);
				var plot = registry.Get<BurialPlot>(ground.ZoneId, PlotKind, key);
				if (plot is not null && (plot.ItemId != 0 || Live(world, plot))) continue;
				var reserved = new BurialPlot(ground.ZoneId, room.Id, n, $"{ground.Prefix}{n:D2}", 0,
					Guid.NewGuid().ToString("N"), Deadline(world, ground.ZoneId), true, false);
				registry.Put(ground.ZoneId, PlotKind, key, reserved);
				return reserved;
			}
		}
		return null;
	}

	public static bool Reachable(ICharacter actor, IGameItem grave) => actor.Location is { } room &&
		grave.Location == room && grave.RoomLayer == actor.RoomLayer && !grave.Deleted &&
		actor.CanSee(grave) && room.CanGetAccess(grave, actor);

	public static bool Available(IFuturemud world, long itemId)
	{
		lock (Gate)
		{
			var plot = Registry(world).All<BurialPlot>(PlotKind).FirstOrDefault(x => x.ItemId == itemId);
			return plot is not null && !Live(world, plot);
		}
	}

	public static BurialPlot? ReserveGrave(IFuturemud world, long itemId)
	{
		lock (Gate)
		{
			var registry = Registry(world);
			var plot = registry.All<BurialPlot>(PlotKind).FirstOrDefault(x => x.ItemId == itemId);
			if (plot is null || Live(world, plot)) return null;
			var reserved = plot with { WorkToken = Guid.NewGuid().ToString("N"), ReservedUntil = Deadline(world, plot.ZoneId) };
			registry.Put(plot.ZoneId, PlotKind, PlotKey(plot.RoomId, plot.Number), reserved);
			return reserved;
		}
	}

	public static bool Current(IFuturemud world, BurialPlot plot)
	{
		var current = Registry(world).Get<BurialPlot>(plot.ZoneId, PlotKind, PlotKey(plot.RoomId, plot.Number));
		return current is not null && current.WorkToken == plot.WorkToken && current.ItemId == plot.ItemId && Live(world, current);
	}

	public static void Release(IFuturemud world, BurialPlot plot)
	{
		lock (Gate)
		{
			var registry = Registry(world);
			var key = PlotKey(plot.RoomId, plot.Number);
			var current = registry.Get<BurialPlot>(plot.ZoneId, PlotKind, key);
			if (current is null || current.WorkToken != plot.WorkToken) return;
			if (current.ItemId == 0) registry.Remove(plot.ZoneId, PlotKind, key);
			else registry.Put(plot.ZoneId, PlotKind, key, current with { WorkToken = null, ReservedUntil = null });
		}
	}

	// Stage the native row removal with the plot change. Runtime teardown runs only
	// after the database commit, so a failed save leaves the original grave intact.
	private static bool StageEmptyGraveRemoval(ICharacter actor, GraveGameItemComponent grave)
	{
		if (grave.Contents.Any() || grave.Parent is not GameItem native || actor.Location is not Room room ||
		    native.Wounds.Any() || native.Hooks.Any() || native.Components.Any(x => x != grave)) return false;
		var plan = new[] { new GameItem.NativeDeletionNode(native, null, null, []) };
		LoanService.OnRollback(((ICustodyRollbackLocation)room).CaptureCustodyMembershipRollback([native]));
		native.SetLendingPosition(null);
		// The transaction deletes this row. Do not flush a position update against
		// a deleted row. SetLendingPosition's rollback marks the restored item dirty.
		native.Changed = false;
		actor.Gameworld.SaveManager.Abort(native);
		room.SetPreparedCurrencyRoomMembership(native, false);
		room.ContentsChanged = true;
		using (new FMDB()) GameItem.StageOrdinaryDeletion(FMDB.Context, plan);
		LoanService.PublishOnCommit(() => GameItem.PublishOrdinaryDeletion(plan));
		LoanService.AfterCommit(native.Delete);
		return true;
	}

	private const string WorkReceiptKind = "BurialWorkReceipt";

	public static bool Completed(IFuturemud world, BurialPlot plot, GraveWorkOperation operation)
	{
		if (plot.WorkToken is null) return false;
		var receipt = Registry(world).Get<BurialWorkReceipt>(plot.ZoneId, WorkReceiptKind, plot.WorkToken);
		return receipt is not null && receipt.RoomId == plot.RoomId &&
		       receipt.OriginalItemId == plot.ItemId && receipt.Operation == operation;
	}

	public static bool ValidateWork(ICharacter actor, BurialPlot plot, GraveWorkOperation operation, bool illicit, out string reason)
	{
		reason = "The original grave or reservation is no longer available.";
		if (Completed(actor.Gameworld, plot, operation)) return true;
		if (actor.Location?.Id != plot.RoomId || !Current(actor.Gameworld, plot) ||
		    !CanUseGround(actor, GroundForPlot(actor, plot))) return false;
		if (operation == GraveWorkOperation.Dig)
		{
			if (plot.ItemId != 0) return false;
		}
		else
		{
			var item = actor.Gameworld.TryGetItem(plot.ItemId, false);
			if (item?.GetItemType<GraveGameItemComponent>() is not { } grave ||
			    !Reachable(actor, item) || grave.ZoneId != plot.ZoneId || grave.RoomId != plot.RoomId ||
			    grave.Number != plot.Number || grave.IsOpen != (operation == GraveWorkOperation.Fill)) return false;
			if (operation == GraveWorkOperation.Reopen && !CanReopen(actor, plot, illicit, out reason)) return false;
		}
		reason = string.Empty;
		return true;
	}

	private static void RecordCompletion(ICharacter actor, BurialPlot plot, GraveWorkOperation operation)
	{
		if (plot.WorkToken is null) throw new InvalidOperationException("A grave work receipt requires a reservation.");
		Registry(actor.Gameworld).Put(plot.ZoneId, WorkReceiptKind, plot.WorkToken,
			new BurialWorkReceipt(plot.ZoneId, plot.RoomId, plot.ItemId, plot.WorkToken, operation));
	}

	private static bool ReceiptCommitted(IFuturemud world, BurialPlot plot, GraveWorkOperation operation)
	{
		if (plot.WorkToken is null) return false;
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		var receipt = Registry(world).GetFresh<BurialWorkReceipt>(plot.ZoneId, WorkReceiptKind, plot.WorkToken);
		return receipt is not null && receipt.RoomId == plot.RoomId &&
		       receipt.OriginalItemId == plot.ItemId && receipt.Operation == operation;
	}

	public static bool Dig(ICharacter actor, BurialPlot reservation, IGameItemProto proto, out string reason, long workId = 0)
	{
		reason = "The original grave work is no longer available.";
		var world = actor.Gameworld;
		if (Completed(world, reservation, GraveWorkOperation.Dig)) return true;
		if (!ValidateWork(actor, reservation, GraveWorkOperation.Dig, false, out reason) ||
		    actor.Location is not Room room || room is not ICustodyRollbackLocation ||
		    !proto.Components.Any(x => x is GraveGameItemComponentProto)) return false;
		return LoanService.GuardedTransaction(world, () =>
		{
			if (!ValidateWork(actor, reservation, GraveWorkOperation.Dig, false, out _)) return false;
			var grave = new GameItem(proto, actor, proto.BaseItemQuality);
			LoanService.OnRollback(() =>
			{
				world.SaveManager.Abort(grave);
				foreach (var component in grave.Components) world.SaveManager.Abort(component);
			});
			var component = grave.GetItemType<GraveGameItemComponent>();
			if (component is null) throw new InvalidOperationException("The grave prototype changed.");
			component.Initialise(reservation.ZoneId, reservation.RoomId, reservation.Number, reservation.Reference);
			// Identity must exist before the plot and room membership can be written.
			var id = grave.Id;
			if (id == 0) throw new InvalidOperationException("The grave could not be initialised.");
			LoanService.OnRollback(((ICustodyRollbackLocation)room).CaptureCustodyMembershipRollback([grave]));
			grave.SetLendingPosition(new SpatialLocation(room, actor.RoomLayer, actor.RoutePositionMetres));
			room.SetPreparedCurrencyRoomMembership(grave, true);
			room.ContentsChanged = true;
			Registry(world).Put(reservation.ZoneId, PlotKind, PlotKey(reservation.RoomId, reservation.Number),
				reservation with { ItemId = id, WorkToken = null, ReservedUntil = null });
			RecordCompletion(actor, reservation, GraveWorkOperation.Dig);
			MortuaryDispatch.PlotOpened(actor, grave, workId);
			CheckScarcity(actor, GroundForPlot(actor, reservation));
			LoanService.PublishOnCommit(() =>
			{
				world.Add(grave);
				MudSharp.Construction.RouteSpatialService.Instance.TrackPerceivable(grave);
			});
			LoanService.AfterCommit(() =>
			{
				room.FinishPreparedCurrencyInsertion(grave, new SpatialLocation(room, actor.RoomLayer, actor.RoutePositionMetres));
				proto.ExecuteOnLoadProgs(grave, actor);
				grave.HandleEvent(MudSharp.Events.EventType.ItemFinishedLoading, grave);
				grave.Login();
				actor.Send($"The new grave is marked {reservation.Reference.ColourName()}.");
			});
			return true;
		}, result => result && ReceiptCommitted(world, reservation, GraveWorkOperation.Dig));
	}

	public static bool CommitState(ICharacter actor, BurialPlot reservation, bool open, bool illicit, out string reason)
	{
		var operation = open ? GraveWorkOperation.Reopen : GraveWorkOperation.Fill;
		reason = "The grave or its reservation is no longer available.";
		var world = actor.Gameworld;
		if (Completed(world, reservation, operation)) return true;
		if (!ValidateWork(actor, reservation, operation, illicit, out reason)) return false;
		var localReason = string.Empty;
		var result = LoanService.GuardedTransaction(world, () =>
		{
			if (!ValidateWork(actor, reservation, operation, illicit, out localReason) ||
			    world.TryGetItem(reservation.ItemId, false)?.GetItemType<GraveGameItemComponent>() is not { } grave)
				return false;
			var registry = Registry(world);
			var key = PlotKey(reservation.RoomId, reservation.Number);
			var current = registry.Get<BurialPlot>(reservation.ZoneId, PlotKind, key)!;
			var corpse = grave.Contents.FirstOrDefault(x => x.GetItemType<ICorpse>() is not null);
			if (!open && corpse is null)
			{
				if (current.EverOccupied || grave.Contents.Any())
				{ localReason = "A used plot requires verified release, and all tokens must be removed first."; return false; }
				if (!StageEmptyGraveRemoval(actor, grave))
				{ localReason = "This grave cannot safely be backfilled. Ask a keeper to inspect it."; return false; }
				registry.Remove(reservation.ZoneId, PlotKind, key);
				RecordCompletion(actor, reservation, operation);
				return true;
			}
			if (!open && corpse is not null && !CivilProtection.CanBury(actor, corpse, out localReason)) return false;
			var nativeComponent = (GameItemComponent)grave;
			if (nativeComponent.CaptureCustodyRollback() is not { } restore)
				throw new InvalidOperationException("The grave cannot be restored safely.");
			LoanService.OnRollback(() => { restore(); nativeComponent.Changed = true; });
			if (!open && corpse is not null)
			{
				var name = CivilProtection.RegisterBurial(actor, corpse);
				Append(actor, current, "buried", name);
			}
			if (open)
			{
				Append(actor, current, illicit ? "disturbed" : "reopened", "a grave");
				if (!illicit) ConsumeWarrant(world, current, actor.Id);
			}
			grave.SetCover(open);
			registry.Put(current.ZoneId, PlotKind, key, current with
			{
				Open = open, Occupied = corpse is not null, EverOccupied = current.EverOccupied || corpse is not null,
				WorkToken = null, ReservedUntil = null
			});
			RecordCompletion(actor, reservation, operation);
			return true;
		}, committed => committed && ReceiptCommitted(world, reservation, operation));
		reason = result ? string.Empty : localReason;
		return result;
	}

	internal sealed record TransferReceipt(long ZoneId, long GraveId, long ItemId, string Token);

	// All native custody changes and the register update share the same guarded write.
	// The unique receipt resolves a lost commit reply without repeating a transfer.
	internal static void Transfer(ICharacter actor, BurialPlot plot, IGameItem item, Action action)
	{
		var world = actor.Gameworld;
		var token = Guid.NewGuid().ToString("N");
		lock (Gate)
		{
			LoanService.GuardedTransaction(world, () =>
			{
				action();
				Registry(world).Put(plot.ZoneId, "BurialTransferReceipt", token,
					new TransferReceipt(plot.ZoneId, plot.ItemId, item.Id, token));
				return true;
			}, committed =>
			{
				if (!committed) return false;
				using var independent = FMDB.BeginIndependentScope(requireWrites: true);
				return Registry(world).GetFresh<TransferReceipt>(plot.ZoneId, "BurialTransferReceipt", token) is not null;
			});
		}
	}

	private static void Append(ICharacter actor, BurialPlot plot, string action, string name, string? entryKey = null)
	{
		var ground = Ground(actor.Gameworld, plot.RoomId);
		var entry = new BurialEntry(plot.ZoneId, plot.RoomId, plot.ItemId, plot.Reference, action, name,
			actor.Id, Now(actor.Gameworld, plot.ZoneId).GetDateTimeString(), ground?.Consecrated ?? false);
		Registry(actor.Gameworld).Put(plot.ZoneId, EntryKind, entryKey ?? Guid.NewGuid().ToString("N"), entry);
	}

	public static BurialPlot? Find(ICharacter actor, string reference) =>
		Registry(actor.Gameworld).All<BurialPlot>(PlotKind)
			.FirstOrDefault(x => x.ItemId != 0 && x.RoomId == actor.Location?.Id &&
				x.Reference.Equals(reference, StringComparison.OrdinalIgnoreCase));

	public static bool CanUseGround(ICharacter actor, BurialGround? ground)
	{
		if (ground is null) return false;
		if (ground.PublicAccess || Keeper(actor, ground)) return true;
		var permit = Registry(actor.Gameworld).Get<BurialPermit>(ground.ZoneId, "BurialPermit", $"{ground.RoomId}:{actor.Id}");
		return permit is not null && MudDateTime.TryParse(permit.ExpiresAt, actor.Gameworld, out var expiry) &&
		       Now(actor.Gameworld, ground.ZoneId) < expiry;
	}

	public static bool IssuePermit(ICharacter actor, ICharacter recipient)
	{
		var ground = Ground(actor.Gameworld, actor.Location?.Id ?? 0);
		if (ground is null || !Keeper(actor, ground) || recipient.Location != actor.Location ||
		    recipient.RoomLayer != actor.RoomLayer || !actor.CanSee(recipient)) return false;
		Registry(actor.Gameworld).Put(ground.ZoneId, "BurialPermit", $"{ground.RoomId}:{recipient.Id}",
			new BurialPermit(ground.ZoneId, ground.RoomId, recipient.Id, actor.Id, Deadline(actor.Gameworld, ground.ZoneId)));
		return true;
	}

	public static bool Keeper(ICharacter actor, BurialGround? ground)
	{
		if (actor.IsAdministrator()) return true;
		if (ground is null) return false;
		if (actor.ClanMemberships.Any(m => !m.IsArchivedMembership && m.Clan.Id == ground.KeeperClanId &&
		        m.Appointments.Any(a => ground.KeeperAppointmentIds.Contains(a.Id)))) return true;
		// The receiving service can also tend its own public common ground when
		// responsible for an ossuary. This confers no authority in other yards.
		return ground.PublicAccess && actor.Gameworld.EconomicZones.Get(ground.ZoneId) is { } zone &&
		       MortuaryService.Office(zone) is { OssuaryItemId: > 0 } office && office.CommonRoomId == ground.RoomId &&
		       MortuaryService.HasOffice(actor, office.OfficerAppointmentIds);
	}

	private static BurialGround? GroundForPlot(ICharacter actor, BurialPlot plot)
	{
		var room = actor.Gameworld.Rooms.Get(plot.RoomId);
		var ground = room is null ? null : Ground(actor, room);
		return ground?.ZoneId == plot.ZoneId ? ground : null;
	}

	public static bool CanReopen(ICharacter actor, BurialPlot plot, bool illicit, out string reason)
	{
		if (!CanUseGround(actor, GroundForPlot(actor, plot))) { reason = "You do not have permission to work in this burial ground."; return false; }
		if (illicit) { reason = string.Empty; return true; }
		var warrant = Registry(actor.Gameworld).Get<BurialWarrant>(plot.ZoneId, WarrantKind, WarrantKey(plot.ItemId, actor.Id));
		if (warrant is not null && !warrant.Used && MudDateTime.TryParse(warrant.ExpiresAt, actor.Gameworld, out var expiry) &&
		    Now(actor.Gameworld, plot.ZoneId) < expiry)
		{ reason = string.Empty; return true; }
		reason = "Reopening requires a keeper's warrant. You may explicitly choose illicit work when beginning the craft.";
		return false;
	}

	public static bool IssueWarrant(ICharacter actor, BurialPlot plot, ICharacter recipient, string reason)
	{
		if (!Keeper(actor, GroundForPlot(actor, plot)) || plot.Open || string.IsNullOrWhiteSpace(reason) ||
		    actor.Location?.Id != plot.RoomId || recipient.Location != actor.Location || recipient.RoomLayer != actor.RoomLayer ||
		    !actor.CanSee(recipient) || actor.Gameworld.TryGetItem(plot.ItemId, false) is not { } grave ||
		    !Reachable(actor, grave) || !Available(actor.Gameworld, plot.ItemId)) return false;
		var warrant = new BurialWarrant(plot.ZoneId, plot.ItemId, recipient.Id, actor.Id, reason,
			Deadline(actor.Gameworld, plot.ZoneId), false);
		Registry(actor.Gameworld).Put(plot.ZoneId, WarrantKind, WarrantKey(plot.ItemId, recipient.Id), warrant);
		return true;
	}

	private static void ConsumeWarrant(IFuturemud world, BurialPlot plot, long actorId)
	{
		var registry = Registry(world);
		var key = WarrantKey(plot.ItemId, actorId);
		if (registry.Get<BurialWarrant>(plot.ZoneId, WarrantKind, key) is { } warrant)
			registry.Put(plot.ZoneId, WarrantKind, key, warrant with { Used = true });
	}

	private static void CheckScarcity(ICharacter actor, BurialGround? ground)
	{
		if (ground?.WarningFreeCounts is null || ground.WarningFreeCounts.Length == 0) return;
		var grounds = Registry(actor.Gameworld).All<BurialGround>("BurialGround")
			.Where(x => x.ZoneId == ground.ZoneId && x.GroupKey.Equals(ground.GroupKey, StringComparison.OrdinalIgnoreCase)).ToList();
		var (capacity, allocated, _) = CountPlaces(actor.Gameworld, grounds);
		var free = capacity - allocated;
		if (!ground.WarningFreeCounts.Contains(free)) return;
		var notice = new BurialNotice(ground.ZoneId, ground.GroupKey, free, Now(actor.Gameworld, ground.ZoneId).GetDateTimeString());
		Registry(actor.Gameworld).Put(ground.ZoneId, "BurialNotice", Guid.NewGuid().ToString("N"), notice);
		LoanService.AfterCommit(() => actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ set|sets aside earth for grave work. Only {free} places remain in this burial ground.", actor))));
	}

	public static BurialRegisterAccess? RegisterAccess(ICharacter actor, string? group)
	{
		if (actor.Location is not { } room) return null;
		// A configured desk selects its own jurisdiction even when a local ground
		// happens to use the same group name in another economic zone.
		var desk = Registry(actor.Gameworld).All<BurialRegisterAccess>("BurialRegisterAccess")
			.FirstOrDefault(x => x.RoomId == room.Id && (group is null || x.GroupKey.Equals(group, StringComparison.OrdinalIgnoreCase)));
		if (desk is not null) return desk;
		var local = Ground(actor.Gameworld, room.Id);
		return local is not null && (group is null || local.GroupKey.Equals(group, StringComparison.OrdinalIgnoreCase)) &&
		       (local.PublicAccess || Keeper(actor, local))
			? new BurialRegisterAccess(local.ZoneId, room.Id, local.GroupKey)
			: null;
	}

	public static IEnumerable<BurialGround> Grounds(IFuturemud world) => Registry(world).All<BurialGround>("BurialGround");
	public static IEnumerable<BurialNotice> Notices(IFuturemud world) => Registry(world).All<BurialNotice>("BurialNotice");
	public static string PublicName(IFuturemud world, BurialEntry entry) =>
		Registry(world).Get<BurialNameCorrection>(entry.ZoneId, "BurialNameCorrection", entry.GraveItemId.ToString())?.PublicName
		?? entry.PublicName;

	public static bool CorrectName(ICharacter actor, long graveId, string name)
	{
		if (name.Length is < 1 or > 120 || name.Any(char.IsControl) || name.Contains('#')) return false;
		var world = actor.Gameworld;
		var entry = Entries(world).FirstOrDefault(x => x.GraveItemId == graveId && x.Event == "buried");
		if (entry is null || Ground(world, entry.RoomId) is not { } ground || !Keeper(actor, ground) ||
		    RegisterAccess(actor, ground.GroupKey) is not { } access || access.ZoneId != ground.ZoneId) return false;
		var token = Guid.NewGuid().ToString("N");
		return LoanService.GuardedTransaction(world, () =>
		{
			Registry(world).Put(ground.ZoneId, "BurialNameCorrection", graveId.ToString(),
				new BurialNameCorrection(ground.ZoneId, graveId, name, actor.Id, Now(world, ground.ZoneId).GetDateTimeString(), token));
			var plot = new BurialPlot(ground.ZoneId, ground.RoomId, 0, entry.Reference, graveId, null, null, false, true);
			Append(actor, plot, "name corrected", name);
			return true;
		}, committed =>
		{
			if (!committed) return false;
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			return Registry(world).GetFresh<BurialNameCorrection>(ground.ZoneId, "BurialNameCorrection", graveId.ToString())?.Token == token;
		});
	}

	public static string? Marker(IFuturemud world, BurialPlot plot) => Marker(world, plot.ZoneId, plot.ItemId);
	public static string? Marker(IFuturemud world, long zoneId, long graveId) =>
		Registry(world).Get<BurialMarker>(zoneId, "BurialMarker", graveId.ToString())?.Inscription;

	public static bool Mark(ICharacter actor, BurialPlot plot, string text)
	{
		var world = actor.Gameworld;
		if (text.Length is < 1 or > 120 || text.Any(char.IsControl) || text.Contains('#') ||
		    actor.Location?.Id != plot.RoomId || world.TryGetItem(plot.ItemId, false) is not { } grave || !Reachable(actor, grave) ||
		    !Keeper(actor, GroundForPlot(actor, plot)) &&
		    !Entries(world).Any(x => x.ZoneId == plot.ZoneId && x.GraveItemId == plot.ItemId && x.ActorId == actor.Id && x.Event == "buried"))
			return false;
		var token = Guid.NewGuid().ToString("N");
		return LoanService.GuardedTransaction(world, () =>
		{
			var registry = Registry(world);
			if (text.Equals("clear", StringComparison.OrdinalIgnoreCase))
				registry.Remove(plot.ZoneId, "BurialMarker", plot.ItemId.ToString());
			else registry.Put(plot.ZoneId, "BurialMarker", plot.ItemId.ToString(), new BurialMarker(plot.ZoneId, plot.ItemId, text));
			Append(actor, plot, "marker changed", "a grave", token);
			return true;
		}, committed =>
		{
			if (!committed) return false;
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			return Registry(world).GetFresh<BurialEntry>(plot.ZoneId, EntryKind, token) is not null;
		});
	}

	public static bool Reclaim(ICharacter actor, BurialPlot plot, string destination)
	{
		lock (Gate)
		{
			var world = actor.Gameworld;
			var current = Registry(world).Get<BurialPlot>(plot.ZoneId, PlotKind, PlotKey(plot.RoomId, plot.Number));
			if (current is null || current.ItemId != plot.ItemId || !current.EverOccupied || !current.Open ||
			    actor.Location?.Id != current.RoomId || !Keeper(actor, GroundForPlot(actor, current)) ||
			    !long.TryParse(destination, out var destinationId) ||
			    world.TryGetItem(current.ItemId, false)?.GetItemType<GraveGameItemComponent>() is not { IsOpen: true } grave ||
			    !Reachable(actor, grave.Parent) || grave.Contents.Any() || !Available(world, current.ItemId)) return false;
			var removed = LastRemoval(world, current);
			var remains = removed == 0 ? null : world.TryGetItem(removed, false);
			if (remains is null || remains.Deleted || remains.Destroyed || remains.ContainedIn == grave.Parent) return false;
			var floor = ComponentItemTransfer.DirectLocationOf(remains);
			var destinationGrave = remains.ContainedIn?.GetItemType<GraveGameItemComponent>();
			var verifiedFloor = destinationId != current.RoomId && floor?.Id == destinationId && remains.InInventoryOf is null &&
			                    remains.ContainedIn is null && floor.GameItems.Contains(remains);
			var verifiedGrave = destinationGrave is not null && destinationGrave.Parent.Location?.Id == destinationId &&
			                    destinationGrave.Contents.Contains(remains) && Plots(world).Any(x =>
				                    x.ItemId == destinationGrave.Parent.Id && x.RoomId == destinationId && x.Occupied);
			var zone = world.EconomicZones.Get(current.ZoneId);
			if (zone is not null && MortuaryService.Office(zone) is { OssuaryItemId: > 0 } office)
			{
				if (!MayReleasePlot(world, current, remains, destinationId, office, verifiedGrave, destinationGrave))
					return false;
			}
			else if (!verifiedFloor && !verifiedGrave) return false;
			var token = Guid.NewGuid().ToString("N");
			return LoanService.GuardedTransaction(world, () =>
			{
				if (!StageEmptyGraveRemoval(actor, grave)) return false;
				Registry(world).Put(current.ZoneId, "BurialReclamation", token,
					new BurialReclamation(current.ZoneId, current.ItemId, actor.Id, destination, Now(world, current.ZoneId).GetDateTimeString()));
				Append(actor, current, "released", "a grave");
				Registry(world).Remove(current.ZoneId, PlotKind, PlotKey(current.RoomId, current.Number));
				return true;
			}, committed =>
			{
				if (!committed) return false;
				using var independent = FMDB.BeginIndependentScope(requireWrites: true);
				return Registry(world).GetFresh<BurialReclamation>(current.ZoneId, "BurialReclamation", token) is not null;
			});
		}
	}

public static IEnumerable<BurialEntry> Entries(IFuturemud world) => Registry(world).All<BurialEntry>(EntryKind);
	public static IEnumerable<BurialPlot> Plots(IFuturemud world) => Registry(world).All<BurialPlot>(PlotKind);

	public static bool Dedicate(ICharacter actor, BurialPlot plot, IGameItem item)
	{
		if (!plot.Open || actor.Location?.Id != plot.RoomId || !CanUseGround(actor, GroundForPlot(actor, plot)) ||
		    !Available(actor.Gameworld, plot.ItemId) || actor.Gameworld.TryGetItem(plot.ItemId, false) is not { } grave ||
		    !Reachable(actor, grave) || item.IsItemType<IBodyRemains>() || item.Weight > 2000 || item.Quantity != 1 ||
		    item.GetItemType<IContainer>() is not null || CivilProtection.IsHeld(item) ||
		    item.HasOwner && !item.IsOwnedBy(actor)) return false;
		var key = $"{plot.ItemId}:{item.Id}";
		Registry(actor.Gameworld).Put(plot.ZoneId, DedicationKind, key,
			new BurialDedication(plot.ZoneId, plot.ItemId, item.Id, actor.Id));
		return true;
	}

	internal static bool IsDedicated(ICharacter actor, long zoneId, long graveId, long itemId) =>
		Registry(actor.Gameworld).Get<BurialDedication>(zoneId, DedicationKind, $"{graveId}:{itemId}")?.ActorId == actor.Id;

	internal static void ConsumeDedication(IFuturemud world, long zoneId, long graveId, long itemId) =>
		Registry(world).Remove(zoneId, DedicationKind, $"{graveId}:{itemId}");

	internal static void Lowered(ICharacter actor, BurialPlot plot)
	{
		lock (Gate)
		{
			var registry = Registry(actor.Gameworld);
			var key = PlotKey(plot.RoomId, plot.Number);
			if (registry.Get<BurialPlot>(plot.ZoneId, PlotKind, key) is { } current && current.ItemId == plot.ItemId)
				registry.Put(plot.ZoneId, PlotKind, key, current with { Occupied = true, EverOccupied = true, LastRemovalItemId = 0 });
		}
	}

	internal static void Lifted(ICharacter? actor, BurialPlot plot, IGameItem remains)
	{
		lock (Gate)
		{
			var key = PlotKey(plot.RoomId, plot.Number);
			var world = remains.Gameworld;
			var registry = Registry(world);
			var current = registry.Get<BurialPlot>(plot.ZoneId, PlotKind, key);
			if (current is null || current.ItemId != plot.ItemId || !current.Open)
				throw new InvalidOperationException("The open plot could not be verified.");
			if (actor is not null) Append(actor, current, "lifted", "a grave");
			else registry.Put(plot.ZoneId, EntryKind, Guid.NewGuid().ToString("N"),
				new BurialEntry(plot.ZoneId, plot.RoomId, plot.ItemId, plot.Reference, "rose", "a grave", 0,
					Now(world, plot.ZoneId).GetDateTimeString(), Ground(world, plot.RoomId)?.Consecrated ?? false));
			MortuaryService.RecordExhumation(actor, remains, current.ItemId);
			registry.Put(plot.ZoneId, "BurialRemoval", Guid.NewGuid().ToString("N"),
				new BurialRemoval(plot.ZoneId, plot.ItemId, remains.Id, actor?.Id ?? 0, Now(world, plot.ZoneId).GetDateTimeString()));
			registry.Put(plot.ZoneId, PlotKind, key, current with
			{
				Occupied = false, EverOccupied = true, LastRemovalItemId = remains.Id
			});
		}
	}
}
