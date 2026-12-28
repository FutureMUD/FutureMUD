#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy.Estates;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

/// <summary>
/// Body custody and title to personal property are separate. Every service operation
/// resolves the particular body, not just the latest character with the same identity.
/// </summary>
internal static partial class MortuaryService
{
	internal const string OfficeKind = "MortuaryOffice";
	internal const string CaseKind = "FuneralCase";
	private const string DelegateKind = "FuneralDelegate";
	private static string Key(long id) => id.ToString(CultureInfo.InvariantCulture);

	internal static MortuaryOffice? Office(IEconomicZone zone) =>
		zone.Gameworld is { } world ? CivilRegistry.For(world).Get<MortuaryOffice>(zone.Id, OfficeKind, Key(zone.Id)) : null;

	internal static FuneralCase? Find(IEconomicZone zone, long corpseId) =>
		CivilRegistry.For(zone.Gameworld).Get<FuneralCase>(zone.Id, CaseKind, Key(corpseId));

	internal static FuneralCase? Latest(ICharacter character) =>
		CivilRegistry.For(character.Gameworld).All<FuneralCase>(CaseKind)
			.Where(x => x.CharacterId == CharacterInstanceIdentityComparer.IdentityId(character))
			.MaxBy(x => x.CorpseId);

	internal static IEnumerable<FuneralCase> Cases(IEconomicZone zone) =>
		CivilRegistry.For(zone.Gameworld).All<FuneralCase>(CaseKind).Where(x => x.ZoneId == zone.Id);

	internal static void Save(IEconomicZone zone, FuneralCase record) =>
		CivilRegistry.For(zone.Gameworld).Put(zone.Id, CaseKind, Key(record.CorpseId), record);

	internal static void Log(IEconomicZone zone, FuneralCase record, ICharacter? actor, string action,
		string detail = "", long itemId = 0)
	{
		record.Entries.Add(new FuneralEntry(FuneralCase.Now(zone).GetDateTimeString(), actor?.Id ?? 0, action,
			detail, itemId));
		Save(zone, record);
	}

	internal static void LogForEstate(IEstate estate, IGameItem item, string action, string detail)
	{
		if (Cases(estate.EconomicZone).FirstOrDefault(x => x.EstateId == estate.Id) is { } record)
		{
			if (item.ContainedIn is { } bundle && bundle.AffectedBy<MorgueBelongings>() &&
			    !record.Inventory.Any(x => x.ItemId == item.Id))
			{
				Inventory(estate.EconomicZone, record, bundle, [item]);
			}

			Log(estate.EconomicZone, record, null, action, detail, item.Id);
		}
	}

	internal static void ReceiveCourtReturn(IEstate estate, ICharacter actor, IGameItem item, long receipt)
	{
		var zone = estate.EconomicZone;
		if (Cases(zone).SingleOrDefault(x => x.EstateId == estate.Id) is not { } record ||
		    record.Status == FuneralStatus.RevivalReview)
			throw new InvalidOperationException("The mortuary cannot identify this probate case.");

		var bundle = Seal(zone, estate.Character, estate, [item]);
		Inventory(zone, record, bundle, [item]);
		Log(zone, record, actor, "Court return", $"Exhibit #{receipt} received under seal.", item.Id);
	}

	internal static long DelegateFor(IEconomicZone zone, long characterId) =>
		CivilRegistry.For(zone.Gameworld).Get<FuneralDelegate>(zone.Id, DelegateKind, Key(characterId))?.RepresentativeId ?? 0;

	internal static void Nominate(IEconomicZone zone, ICharacter actor, ICharacter? representative)
	{
		var registry = CivilRegistry.For(zone.Gameworld);
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (representative is null)
		{
			registry.Remove(zone.Id, DelegateKind, Key(id));
			return;
		}

		registry.Put(zone.Id, DelegateKind, Key(id),
			new FuneralDelegate(id, CharacterInstanceIdentityComparer.IdentityId(representative)));
	}

	internal static bool HasOffice(ICharacter actor, long[] appointments) =>
		actor.IsAdministrator() || actor.ClanMemberships.Any(x =>
			!x.IsArchivedMembership && x.Appointments.Any(a => appointments.Contains(a.Id)));

	internal static bool CanCollectItem(ICharacter actor, IGameItem item)
	{
		if (CivilProtection.IsCourtHeld(item) || !item.HasOwner)
		{
			return false;
		}

		bool CanRepresent(IGameItem article) => article.IsOwnedBy(actor) ||
			actor.ClanMemberships.Any(m => !m.IsArchivedMembership && article.IsOwnedBy(m.Clan) &&
				(m.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageEstates) ||
				 m.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageClanProperty)));

		return CanRepresent(item) && item.DeepItems.All(CanRepresent);
	}

	internal static bool MayArrange(ICharacter actor, IEconomicZone zone, FuneralCase record)
	{
		if (Office(zone) is not { } office || record.Status == FuneralStatus.RevivalReview)
		{
			return false;
		}

		if (HasOffice(actor, office.OfficerAppointmentIds) ||
		    record.DelegateId == CharacterInstanceIdentityComparer.IdentityId(actor))
		{
			return true;
		}

		// An institution inheriting an intestate residue is not itself a funeral representative.
		var heir = zone.Gameworld.Estates.Get(record.EstateId)?.Inheritor ??
		           zone.Gameworld.TryGetCharacter(record.CharacterId, true)?.EstateHeir;
		return heir is ICharacter person && CharacterInstanceIdentityComparer.SameIdentity(person, actor);
	}

	private static FuneralCase NewCase(IEconomicZone zone, ICharacter deceased, long corpseId, IEstate? estate) =>
		new()
		{
			ZoneId = zone.Id,
			CorpseId = corpseId,
			CharacterId = CharacterInstanceIdentityComparer.IdentityId(deceased),
			EstateId = estate?.Id ?? 0,
			DelegateId = DelegateFor(zone, CharacterInstanceIdentityComparer.IdentityId(deceased))
		};

	internal static bool IsEligible(IEconomicZone zone, ICharacter deceased)
	{
		return Office(zone) is { } office && !deceased.IsGuest && deceased.IsPrimaryInstance &&
		       (office.RaceId == 0 || zone.Gameworld.Races.Get(office.RaceId) is { } race && deceased.Race.SameRace(race));
	}

	internal static ICharacter? Deceased(IGameItem? corpse)
	{
		if (corpse is null || corpse.Deleted || corpse.Destroyed ||
		    corpse.GetItemType<ICorpse>() is not { RemainsContext: BodyRemainsContext.FinalCharacterDeath } remains ||
		    remains.GetOriginalCharacterWithMatchingBody() is not
			    { Status: CharacterStatus.Deceased } deceased)
		{
			return null;
		}

		return deceased;
	}

	internal static void RecordDeath(ICharacter deceased, IGameItem? corpse, IEnumerable<IEstate> estates)
	{
		foreach (var estate in estates.Where(x => IsEligible(x.EconomicZone, deceased)))
		{
			var zone = estate.EconomicZone;
			if (zone.MorgueStorageRoom is null)
			{
				continue;
			}

			var id = corpse?.Id ?? -estate.Id;
			if (Find(zone, id) is not null)
			{
				continue;
			}

			var record = NewCase(zone, deceased, id, estate);
			if (corpse is not null && Office(zone)?.Returns is { } policy &&
			    !DeathReturnService.IsReturn(deceased))
			{
				record.Return = new DeathReturn(deceased.Body.Id, FuneralCase.AfterDays(zone, policy.Days),
					DeathRiteRegistry.Current(zone, deceased));
			}
			Log(zone, record, null, "Death recorded");
			if (record.Return?.Rites is not null) DeathRiteRegistry.EndLife(zone, record.CharacterId);
			foreach (var bundle in RemandBundles(deceased).ToList())
			{
				var articles = bundle.GetItemType<IContainer>()?.Contents.ToList() ?? [];
				if (articles.Count == 0 || articles.Any(CivilProtection.IsCourtHeld))
				{
					Log(zone, record, null, "Remand review", "An exhibit or empty bundle remains at court.", bundle.Id);
					continue;
				}

				if (!Transfer(zone, record, () =>
				{
					EnlistTransfer(bundle, zone.MorgueStorageRoom);
					var seal = bundle.EffectsOfType<PrisonerBelongings>().First();
					LoanService.OnRollback(() =>
					{
						bundle.RemoveAllEffects<MorgueBelongings>();
						if (!bundle.AffectedBy<PrisonerBelongings>()) bundle.AddEffect(seal);
					});
					bundle.Location.Extract(bundle);
					bundle.RemoveAllEffects<PrisonerBelongings>();
					bundle.SetEmote(null);
					bundle.AddEffect(new MorgueBelongings(bundle, deceased, estate, zone));
					zone.MorgueStorageRoom.Insert(bundle, true);
					Inventory(zone, record, bundle, articles);
					Log(zone, record, null, "Remand receipt", "Personal effects transferred from remand.", bundle.Id);
				}))
				{
					var restored = Find(zone, id)!;
					Log(zone, restored, null, "Remand review", "Personal effects retained at court for reconciliation.", bundle.Id);
					break;
				}
			}
		}
	}

	internal static IEnumerable<IGameItem> RemandBundles(ICharacter character) =>
		character.Gameworld.LegalAuthorities
			.Select(x => x.PrisonerBelongingsStorageLocation)
			.Where(x => x is not null).Distinct().SelectMany(x => x.GameItems)
			.Where(x => x.EffectsOfType<PrisonerBelongings>().Any(e =>
				e.CharacterOwnerId == CharacterInstanceIdentityComparer.IdentityId(character)));

	internal static void Revived(ICharacter character)
	{
		Estate.HoldForRevival(character);
		var world = character.Gameworld;
		var identity = CharacterInstanceIdentityComparer.IdentityId(character);
		foreach (var record in CivilRegistry.For(world).All<FuneralCase>(CaseKind)
			         .Where(x => x.CharacterId == identity && x.Status != FuneralStatus.RevivalReview).ToList())
		{
			var zone = world.EconomicZones.Get(record.ZoneId);
			if (zone is null) continue;
			record.PreviousStatus = record.Status;
			record.Status = FuneralStatus.RevivalReview;
			record.Delay = null;
			record.InTransit = false;
			record.Charity = false;
			CompleteReports(zone, record.CorpseId, false);
			Log(zone, record, character, "Revival review", "Suspend all further release, sale and burial.");
		}
	}

	internal static void ReviewRevival(IEstate estate, ICharacter actor, bool alive, string reason)
	{
		var zone = estate.EconomicZone;
		var record = Cases(zone).FirstOrDefault(x => x.EstateId == estate.Id);
		if (record is not { Status: FuneralStatus.RevivalReview }) return;

		// A superseded body stays permanently out of the funeral queue. The separate
		// probate ruling can release titled effects after the person returns alive.
		if (!alive)
		{
			record.Status = record.PreviousStatus is FuneralStatus.Stored or FuneralStatus.Interred or FuneralStatus.Released or FuneralStatus.Ossuary
				? record.PreviousStatus.Value : FuneralStatus.AtLarge;
			record.PreviousStatus = null;
		}

		Log(zone, record, actor, alive ? "Revival confirmed" : "Original death confirmed", reason);
	}

	internal static bool Intake(IEconomicZone zone, IGameItem corpse, ICharacter? actor, out IEstate? estate)
	{
		estate = null;
		if (Deceased(corpse) is not { } deceased || !IsEligible(zone, deceased) ||
		    zone.MorgueStorageRoom is null || zone.MorgueOfficeRoom is null ||
		    corpse.ContainedIn is not null || corpse.AffectedBy<MorgueStoredCorpse>() ||
		    CivilProtection.IsCourtHeld(corpse) || corpse.Location != zone.MorgueOfficeRoom ||
		    corpse.InInventoryOf is not null || corpse.GetItemType<ICorpse>()?.Body is null)
		{
			return false;
		}

		estate = Estate.ForCharacterDeath(deceased, zone, corpse.Id);
		var record = Find(zone, corpse.Id) ?? NewCase(zone, deceased, corpse.Id, estate);
		if (record.CharacterId != CharacterInstanceIdentityComparer.IdentityId(deceased) ||
		    record.Status is FuneralStatus.Interred or FuneralStatus.Stored or FuneralStatus.RevivalReview or FuneralStatus.Ossuary)
		{
			return false;
		}

		var probate = estate;
		return Transfer(zone, record, () =>
		{
			EnlistTransfer(corpse, zone.MorgueStorageRoom);
			if (!Strip(zone, record, deceased, probate, corpse))
				throw new InvalidOperationException("An article could not safely be inventoried.");

			StopDragging(corpse);
			corpse.Location.Extract(corpse);
			corpse.RoomLayer = RoomLayer.GroundLevel;
			LoanService.OnRollback(() => corpse.RemoveAllEffects<MorgueStoredCorpse>());
			corpse.AddEffect(new MorgueStoredCorpse(corpse, deceased, probate, zone));
			zone.MorgueStorageRoom.Insert(corpse, true);
			record.Status = FuneralStatus.Stored;
			record.InTransit = false;
			record.Charity = false;
			record.EstateId = probate?.Id ?? record.EstateId;
			record.Admitted ??= FuneralCase.Now(zone).GetDateTimeString();
			record.BurialDue ??= FuneralCase.AfterDays(zone, Office(zone)!.BurialDays);
			record.Delay = null;
			record.RetryAfterUtc = null;
			record.ReleasedTo = 0;
			Log(zone, record, actor, "Admitted");
			OpenProbate(probate);
			LoanService.AfterCommit(() => CompleteReports(zone, corpse.Id, true));
		});
	}

	private static void OpenProbate(IEstate? estate)
	{
		if (estate is not null && estate.EstateStatus is not (EstateStatus.Finalised or EstateStatus.Cancelled) &&
		    !Estate.IsCivilHold(estate))
		{
			if (estate is Estate native && LoanService.GuardingSettlement)
				LoanService.OnRollback(native.CaptureLendingRollback());
			estate.OpenProbate();
		}
	}

	private static bool Strip(IEconomicZone zone, FuneralCase record, ICharacter deceased, IEstate? estate,
		IGameItem bodyItem)
	{
		var corpse = bodyItem.GetItemType<ICorpse>()!;
		var articles = corpse.Body.ExternalItems.Distinct().ToList();
		if (articles.Any(CivilProtection.IsCourtHeld))
		{
			return false;
		}

		// The body snapshot restores its equipment lists. Rebuild the derived inventory
		// views only after all of the individual wearable profiles have been restored.
		if (articles.Count > 0 && corpse.Body is MudSharp.Body.Implementations.Body original)
			LoanService.OnRollback(original.RecalculateItemHelpers);
		var stripped = new List<IGameItem>();
		foreach (var article in articles)
		{
			if (article is not GameItem native) return false;
			native.EnlistLendingCustody();
			if (corpse.Take(article))
			{
				stripped.Add(article);
			}
		}

		if (stripped.Count > 0)
		{
			var bundle = Seal(zone, deceased, estate, stripped);
			Inventory(zone, record, bundle, stripped);
			Log(zone, record, null, "Inventory receipt", "Clothing and effects sealed separately from the body.", bundle.Id);
		}

		return !corpse.Body.ExternalItems.Any();
	}

	private static void Inventory(IEconomicZone zone, FuneralCase record, IGameItem bundle, List<IGameItem> roots)
	{
		var contents = bundle.GetItemType<IContainer>()!;
		var seen = record.Inventory.Select(x => x.ItemId).ToHashSet();
		var pieces = roots.SelectMany(x => x.DeepItems).Distinct().ToList();
		foreach (var item in pieces)
		{
			if (!seen.Add(item.Id)) continue;
			var owner = item.OwnershipReference;
			record.Inventory.Add(new InventoryLine(item.Id, item.ContainedIn?.Id ?? 0, item.Quantity,
				owner?.FrameworkItemType ?? "", owner?.Id ?? 0));
		}

		// Separate nested titles while retaining original parentage on the receipt.
		// Never merge stacks. An inseparable component stays with its host for review.
		foreach (var item in pieces.AsEnumerable().Reverse())
		{
			if (item.ContainedIn is not { } parent || parent == bundle ||
			    parent.GetItemType<IContainer>()?.Contents.Contains(item) != true)
			{
				continue;
			}

			if (item is not GameItem native)
				throw new InvalidOperationException("This article cannot be inventoried safely.");
			native.EnlistLendingCustody();
			using var permission = CivilProtection.AuthoriseTransfer(item);
			parent.Take(item);
			if (item.ContainedIn is null && item.Location is null && item.InInventoryOf is null)
			{
				contents.Put(null, item, false);
			}
			else
			{
				Log(zone, record, null, "Inventory exception", "Attached item requires review.", item.Id);
			}
		}
	}

	internal static bool UnsealItem(IGameItem item)
	{
		if (item.ContainedIn is not { } bundle || !bundle.AffectedBy<MorgueBelongings>() ||
		    bundle.GetItemType<IContainer>() is not { } container || !container.Contents.Contains(item))
		{
			return false;
		}

		if (LoanService.GuardingSettlement && item is GameItem native)
		{
			native.EnlistLendingCustody();
			LoanService.OnRollback(() =>
			{
				native.ReleaseFromAuctionEscrow();
				if (native.Gameworld.Items.Get(native.Id) is null)
				{
					native.Gameworld.Add(native);
					native.Login();
				}
			});
		}

		using var permission = CivilProtection.AuthoriseTransfer(item);
		bundle.Take(item);
		if (item.ContainedIn is not null || item.InInventoryOf is not null || item.Location is not null)
		{
			return false;
		}

		LoanService.AfterCommit(() =>
		{
			if (bundle.Deleted || container.Contents.Any()) return;
			bundle.RemoveAllEffects<MorgueBelongings>();
			bundle.Delete();
		});

		return true;
	}

	internal static bool Release(IEconomicZone zone, ICharacter actor, FuneralCase record, bool charitable = false)
	{
		var office = Office(zone);
		if (office is null || actor.Location != zone.MorgueOfficeRoom ||
		    record.Status != FuneralStatus.Stored || record.HasHold(zone) ||
		    (charitable ? !office.BearerIds.Contains(actor.Id) || !record.Due(zone) : !MayArrange(actor, zone, record)))
		{
			return false;
		}

		var corpse = zone.MorgueStorageRoom.GameItems.FirstOrDefault(x => x.Id == record.CorpseId &&
			x.EffectsOfType<MorgueStoredCorpse>().Any(e => e.EconomicZoneId == zone.Id &&
				e.CharacterOwnerId == record.CharacterId));
		if (corpse is null || Deceased(corpse) is null || CivilProtection.IsCourtHeld(corpse))
		{
			return false;
		}

		return Transfer(zone, record, () =>
		{
			EnlistTransfer(corpse, actor.Location);
			var seal = corpse.EffectsOfType<MorgueStoredCorpse>().Single();
			LoanService.OnRollback(() =>
			{
				if (!corpse.AffectedBy<MorgueStoredCorpse>()) corpse.AddEffect(seal);
			});
			using var permission = CivilProtection.AuthoriseTransfer(corpse);
			corpse.RemoveAllEffects<MorgueStoredCorpse>();
			zone.MorgueStorageRoom.Extract(corpse);
			corpse.RoomLayer = actor.RoomLayer;
			corpse.InsertAtSource(actor, true);
			record.Status = FuneralStatus.Released;
			record.ReleasedTo = actor.Id;
			record.InTransit = charitable;
			record.Charity = charitable;
			record.Delay = null;
			Log(zone, record, actor, charitable ? "Charitable funeral" : "Released");
		});
	}
}
