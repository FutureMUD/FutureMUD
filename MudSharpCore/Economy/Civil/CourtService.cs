#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Community;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

/// <summary>Receipted custody and court orders. A receipt never confers title by itself.</summary>
public static partial class CourtService
{
	internal const string OfficeKind = "CourtOffice";
	internal const string ExhibitKind = "CourtExhibit";
	internal const string AppointmentKind = "CourtAppointment";

	private static string Key(long id) => id.ToString(CultureInfo.InvariantCulture);
	private static CivilRegistry Registry(IFuturemud world) => CivilRegistry.For(world);
	internal static IReadOnlyList<CourtOffice> Offices(IFuturemud world) => Registry(world).All<CourtOffice>(OfficeKind);
	internal static IReadOnlyList<CourtExhibit> Exhibits(IFuturemud world) => Registry(world).All<CourtExhibit>(ExhibitKind);
	internal static CourtOffice? Office(IFuturemud world, long zoneId) => Registry(world).Get<CourtOffice>(zoneId, OfficeKind, Key(zoneId));
	internal static CourtExhibit? Exhibit(IFuturemud world, long id) => Exhibits(world).FirstOrDefault(x => x.Id == id);

	internal static void Save(IFuturemud world, CourtOffice office) =>
		Registry(world).Put(office.ZoneId, OfficeKind, Key(office.ZoneId), office);

	private static CourtExhibit Save(IFuturemud world, CourtExhibit exhibit)
	{
		var updated = exhibit with { Version = checked(exhibit.Version + 1) };
		Registry(world).Put(updated.ZoneId, ExhibitKind, Key(updated.Id), updated);
		return updated;
	}

	internal static CourtExhibit? Fresh(IFuturemud world, CourtExhibit exhibit) =>
		Registry(world).GetFresh<CourtExhibit>(exhibit.ZoneId, ExhibitKind, Key(exhibit.Id));

	internal static void RequireCurrent(IFuturemud world, CourtExhibit exhibit)
	{
		var fresh = Fresh(world, exhibit);
		if (fresh is null || fresh.Version != exhibit.Version || fresh.State != exhibit.State)
			throw new InvalidOperationException("The court receipt changed. Review it before retrying.");
	}

	internal static bool Committed(IFuturemud world, CourtExhibit exhibit, string operation, string stage)
	{
		using var independent = MudSharp.Database.FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new MudSharp.Database.FMDB();
		using var transaction = Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.BeginTransaction(
			MudSharp.Database.FMDB.Context.Database, System.Data.IsolationLevel.Serializable);
		var fresh = Fresh(world, exhibit);
		return stage switch
		{
			"order" => fresh?.OrderOperationId == operation,
			"listing" => fresh?.ListingOperationId == operation,
			"settlement" => fresh?.SettlementOperationId == operation,
			"payment" => fresh?.PaymentOperationId == operation,
			_ => false
		};
	}

	private static bool IsActive(CourtExhibit exhibit) =>
		exhibit.State is not ("Returned" or "Restituted" or "Sold" or "Cleared");

	private static bool InTree(IGameItem root, long id)
	{
		var depth = 0;
		for (IGameItem? current = root; current is not null && depth++ < 256; current = current.ContainedIn)
			if (current.Id == id) return true;
		return false;
	}

	private sealed class HeldIndex
	{
		internal IReadOnlyList<CourtExhibit>? Source;
		internal HashSet<long> Items = [];
	}

	private static readonly ConditionalWeakTable<IFuturemud, HeldIndex> HeldIndexes = new();

	/// <summary>Checks both the item and its containing/contained items, including sealed bundles.</summary>
	public static bool IsHeld(IGameItem item) => item.Gameworld is { } world && IsHeld(world, item);

	internal static bool IsHeld(IFuturemud world, IGameItem item)
	{
		var rows = Exhibits(world);
		var index = HeldIndexes.GetValue(world, static _ => new HeldIndex());
		HashSet<long> active;
		lock (index)
		{
			if (!ReferenceEquals(rows, index.Source))
			{
				index.Items = rows.Where(IsActive).Select(x => x.ItemId).ToHashSet();
				index.Source = rows;
			}
			active = index.Items;
		}
		if (active.Count == 0) return false;
		IGameItem? current = item;
		for (var depth = 0; current is not null; depth++, current = current.ContainedIn)
		{
			if (depth > 256 || active.Contains(current.Id)) return true;
		}
		if (!item.IsItemType<IContainer>()) return false;
		var seen = new HashSet<long>();
		var pending = new Stack<IGameItem>();
		pending.Push(item);
		while (pending.TryPop(out var child))
		{
			if (!seen.Add(child.Id)) return true;
			if (active.Contains(child.Id)) return true;
			foreach (var component in child.Components)
				if (component is IContainer container)
					foreach (var contents in container.Contents) pending.Push(contents);
		}
		return false;
	}

	private static bool IsOtherHeld(IFuturemud world, IGameItem item, long exhibitId) =>
		Exhibits(world).Any(x => x.Id != exhibitId && IsActive(x) &&
			(InTree(item, x.ItemId) || item.DeepItems.Any(y => y.Id == x.ItemId)));

	internal static IRoom? Room(IFuturemud world, long id) => world.Rooms.Get(id);
	internal static IAuctionHouse? House(IFuturemud world, CourtOffice office) => world.AuctionHouses.Get(office.HouseId);
	private static ILegalAuthority? Authority(IFuturemud world, CourtOffice office) => world.LegalAuthorities.Get(office.AuthorityId);

	internal static MudDateTime? Now(IFuturemud world, CourtOffice office) =>
		world.EconomicZones.Get(office.ZoneId)?.FinancialPeriodReferenceCalendar.CurrentDateTime;

	private static bool HasRole(ICharacter actor, CourtOffice office, string role)
	{
		var ids = role switch
		{
			"seize" => office.SeizureAppointmentIds,
			"consign" => office.ConsignmentAppointmentIds,
			"clerk" => office.ClerkAppointmentIds,
			"judge" => office.JudgeAppointmentIds,
			"senior" => office.SeniorJudgeAppointmentIds,
			_ => Array.Empty<long>()
		};
		// Appointment IDs belong to their own clans. Court officers may serve a
		// different clan from the economic zone's treasury owner.
		if (actor.ClanMemberships.Any(x => !x.IsArchivedMembership && !x.Clan.IsTemplate &&
		    x.Appointments.Any(a => a.Clan.Id == x.Clan.Id && ids.Contains(a.Id)))) return true;
		var now = Now(actor.Gameworld, office);
		if (now is null) return false;
		return Registry(actor.Gameworld).All<CourtAppointment>(AppointmentKind).Any(x =>
			x.ZoneId == office.ZoneId && x.CharacterId == CharacterInstanceIdentityComparer.IdentityId(actor) && x.Role == role && !x.Revoked &&
			MudDateTime.TryParseStored(x.ExpiresAt, actor.Gameworld, out var expires, out _) && expires > now);
	}

	internal static bool CanUse(ICharacter actor, CourtOffice office, string role) =>
		HasRole(actor, office, role) || role == "judge" && HasRole(actor, office, "senior");

	/// <summary>Whether the actor holds a current judge or senior judge appointment for this court.</summary>
	internal static bool JudicialAuthority(ICharacter actor, long zoneId) =>
		Office(actor.Gameworld, zoneId) is { } office && CanUse(actor, office, "judge");

	private static bool CanJudge(ICharacter actor, CourtOffice office, ICrime crime)
	{
		var authority = Authority(actor.Gameworld, office);
		var criminal = crime.Criminal ?? actor.Gameworld.TryGetCharacter(crime.CriminalId, true);
		if (authority is null || criminal is null || crime.LegalAuthority.Id != authority.Id) return false;
		var legalClass = authority.GetLegalClass(criminal);
		var senior = HasRole(actor, office, "senior");
		if (office.ProtectedLegalClassIds.Contains(legalClass.Id) && !senior) return false;
		if (!senior && !HasRole(actor, office, "judge")) return false;
		if (actor.IsAdministrator()) return true; // An explicit, unexpired appointment is still required.
		var enforcement = authority.GetEnforcementAuthority(actor);
		return enforcement is { CanConvict: true } && enforcement.AccusableClasses.Contains(legalClass);
	}

	private static CourtExhibit Entry(IFuturemud world, CourtOffice office, CourtExhibit exhibit,
		long actorId, string action, string reason, Func<CourtExhibit, CourtExhibit>? change = null)
	{
		var now = Now(world, office) ?? throw new InvalidOperationException("The court has no calendar.");
		var updated = change?.Invoke(exhibit) ?? exhibit;
		return Save(world, updated with
		{
			Entries = [.. exhibit.Entries, new CourtEntry(now.GetDateTimeString(), actorId, action, reason)]
		});
	}

	private static bool Detach(IGameItem item, ICharacter? actor)
	{
		if (item.Deleted || item.Destroyed) return false;
		if (item.ContainedIn is { } parent)
		{
			var container = parent.GetItemType<IContainer>();
			if (container is null || !container.Contents.Contains(item)) return false;
			container.Take(actor!, item, 0);
		}
		else if (item.InInventoryOf is { } body)
		{
			if (LoanService.GuardingSettlement && item is GameItem native && body is MudSharp.Body.Implementations.Body nativeBody)
			{
				nativeBody.TakePledgedItem(native);
				native.SetLendingPosition(null);
			}
			else body.Take(item);
		}
		else
		{
			var room = ComponentItemTransfer.DirectLocationOf(item);
			if (room is not null)
			{
				// Extract changes membership. The item's own spatial position must also be detached.
				if (item is not GameItem native || !LoanService.GuardingSettlement) return false;
				room.Extract(item);
				native.SetLendingPosition(null);
			}
		}
		return ComponentItemTransfer.IsDetached(item);
	}

	private static bool InStore(IGameItem item, CourtOffice office) =>
		item.ContainedIn is null && item.InInventoryOf is null &&
		ComponentItemTransfer.DirectLocationOf(item)?.Id == office.StoreRoomId;

	private static bool FromRemand(IGameItem item, ICrime crime)
	{
		var parent = item.ContainedIn;
		return parent is not null && parent.EffectsOfType<PrisonerBelongings>()
			.Any(x => x.CharacterOwnerId == crime.CriminalId) &&
			ComponentItemTransfer.DirectLocationOf(parent) == crime.LegalAuthority.PrisonerBelongingsStorageLocation;
	}

	private static bool SameOwner(ItemOwnershipReference? owner, long? id, string? type) =>
		owner is null || id.HasValue && owner.Value.Id == id &&
		string.Equals(owner.Value.FrameworkItemType, type, StringComparison.OrdinalIgnoreCase);

	// Capture both endpoints before any native movement. A container may have its own
	// membership state, and an item can carry an entire nested tree.
	private static void EnlistMove(IGameItem item, IRoom destination)
	{
		if (!LoanService.GuardingSettlement || item is not GameItem native ||
		    destination is not ICustodyRollbackLocation target ||
		    ComponentItemTransfer.DirectLocationOf(item) is { } source && source is not ICustodyRollbackLocation ||
		    item.InInventoryOf is not null && item.InInventoryOf is not MudSharp.Body.Implementations.Body ||
		    item.ContainedIn is { } parent && (parent is not GameItem || parent.GetItemType<IContainer>() is not GameItemComponent))
			throw new InvalidOperationException("This custody transfer cannot be reversed.");
		native.EnlistLendingCustody();
		LoanService.OnRollback(target.CaptureCustodyMembershipRollback([item]));
	}

	internal static void MoveToRoom(IGameItem item, IRoom destination, ICharacter? actor)
	{
		EnlistMove(item, destination);
		using (CivilProtection.AuthoriseTransfer(item))
		{
			if (!Detach(item, actor)) throw new InvalidOperationException("The item could not be detached.");
			if (actor is not null) item.RoomLayer = actor.RoomLayer;
			destination.Insert(item, true);
		}
		if (!ReferenceEquals(ComponentItemTransfer.DirectLocationOf(item), destination))
			throw new InvalidOperationException("The item did not reach its destination.");
	}

	internal static bool Receive(ICharacter actor, CourtOffice office, ICrime crime, IGameItem item,
		string reason, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		if (actor.Location?.Id != office.OfficeRoomId || !HasRole(actor, office, "seize") ||
		    crime.LegalAuthority.Id != office.AuthorityId || !crime.IsKnownCrime || string.IsNullOrWhiteSpace(reason))
		{
			message = "You cannot receive this exhibit for that case here.";
			return false;
		}
		if (item.Deleted || item.Destroyed || IsHeld(item) || CivilProtection.IsHeldOutsideCourt(item) ||
		    item.DeepItems.Any(CivilProtection.IsHeldOutsideCourt) || item.IsItemType<ICorpse>() ||
		    SpellOwnedItemValuePolicy.ContainsTemporaryValue(item))
		{
			message = "That item cannot enter court custody.";
			return false;
		}
		var remand = FromRemand(item, crime);
		var voluntary = ReferenceEquals(item.InInventoryOf, actor.Body) && actor.Body.HeldItems.Contains(item) &&
			item.OwnershipReference is { FrameworkItemType: "Character" } own && own.Id == crime.CriminalId;
		if (!remand && !voluntary)
		{
			message = "Receive a directly held item titled to the defendant or an item from their remand bundle.";
			return false;
		}
		var store = Room(actor.Gameworld, office.StoreRoomId);
		if (store is null) { message = "The court store is unavailable."; return false; }
		var source = item.TrueLocations.FirstOrDefault()?.Id ?? actor.Location.Id;
		var owner = item.OwnershipReference;
		var id = Exhibits(world).Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
		var operation = Guid.NewGuid().ToString("N");
		var exhibit = new CourtExhibit
		{
			Id = id, ZoneId = office.ZoneId, AuthorityId = office.AuthorityId, CrimeId = crime.Id,
			CriminalId = crime.CriminalId, ItemId = item.Id, Quantity = item.Quantity,
			Description = item.HowSeen(item, colour: false, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreLoadThings),
			SourceRoomId = source, HouseId = office.HouseId, TreasuryAccountId = office.TreasuryAccountId,
			Contents = item.DeepItems.DistinctBy(x => x.Id).Select(x => new CourtContent(x.Id, x.Quantity, x.OwnershipReference?.Id, x.OwnershipReference?.FrameworkItemType)).ToArray(),
			OwnerId = owner?.Id ?? (remand ? crime.CriminalId : null),
			OwnerType = owner?.FrameworkItemType ?? (remand ? "Character" : null), PresumedOwner = owner is null,
			OrderOperationId = operation
		};
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				if (Exhibit(world, id) is not null) throw new InvalidOperationException("The receipt number has changed.");
				MoveToRoom(item, store, actor);
				Entry(world, office, exhibit, actor.Id, "Received", reason);
				return true;
			}, _ => Committed(world, exhibit, operation, "order"));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The exhibit could not be received. Review its custody before retrying.";
			return false;
		}
		message = $"Received exhibit #{id} for case #{crime.Id}. Give the holder a copy of this receipt.";
		return true;
	}

	/// <summary>Move only receipted exhibits from a deceased prisoner's remand bundle back to court storage.</summary>
	public static void ReturnOnDeath(ICharacter character)
	{
		foreach (var exhibit in Exhibits(character.Gameworld).Where(x => x.CriminalId == character.Id && IsActive(x)).ToArray())
		{
			var office = Office(character.Gameworld, exhibit.ZoneId);
			var authority = office is null ? null : Authority(character.Gameworld, office);
			var item = character.Gameworld.TryGetItem(exhibit.ItemId);
			var bundle = item?.ContainedIn;
			if (office is null || authority is null || item is null || bundle is null ||
			    !bundle.EffectsOfType<PrisonerBelongings>().Any(x => x.CharacterOwnerId == character.Id) ||
			    ComponentItemTransfer.DirectLocationOf(bundle) != authority.PrisonerBelongingsStorageLocation) continue;
			var store = Room(character.Gameworld, office.StoreRoomId);
			if (store is null) continue;
			var operation = Guid.NewGuid().ToString("N");
			try
			{
				LoanService.GuardedTransaction(character.Gameworld, () =>
				{
					RequireCurrent(character.Gameworld, exhibit);
					MoveToRoom(item, store, null);
					Entry(character.Gameworld, office, exhibit, 0, "Remand reconciliation", "Defendant died.",
						x => x with { OrderOperationId = operation });
					return true;
				}, _ => Committed(character.Gameworld, exhibit, operation, "order"));
			}
			catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
			{
				MudSharp.Server.ExceptionReporter.WriteFallback(null,
					MudSharp.Server.ExceptionReporter.Format(failure, "Court remand reconciliation deferred", false));
			}
		}
	}
}
