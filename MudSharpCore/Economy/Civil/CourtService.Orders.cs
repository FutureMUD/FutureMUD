#nullable enable
using System;
using System.Linq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Estates;
using MudSharp.Community;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

public static partial class CourtService
{
	private static ICrime? Crime(IFuturemud world, CourtExhibit exhibit) => world.Crimes.Get(exhibit.CrimeId);

	private static bool SameContents(IGameItem item, CourtExhibit exhibit)
	{
		var actual = item.DeepItems.DistinctBy(x => x.Id).Select(x =>
			new CourtContent(x.Id, x.Quantity, x.OwnershipReference?.Id, x.OwnershipReference?.FrameworkItemType))
			.OrderBy(x => x.ItemId).ToArray();
		return actual.SequenceEqual(exhibit.Contents.OrderBy(x => x.ItemId));
	}

	/// <summary>Protected things and third-party contents can never pass through an open civic sale.</summary>
	internal static bool IsRestrictedArticle(IGameItem item, CourtOffice? office) =>
		item.IsItemType<IBodyRemains>() || item.IsItemType<IKey>() || item.IsItemType<IKeycard>() ||
		SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) ||
		office?.RestrictedTagIds.Any(id => item.Gameworld.Tags.Get(id) is not { } tag || item.IsA(tag)) == true;

	private static bool Eligible(IGameItem item, CourtExhibit exhibit, CourtOffice office)
	{
		if (exhibit.PresumedOwner || item.OwnershipReference is null ||
		    CivilProtection.IsHeldOutsideCourt(item) || !SameContents(item, exhibit) ||
		    exhibit.OwnerId != exhibit.CriminalId || !string.Equals(exhibit.OwnerType, "Character", StringComparison.OrdinalIgnoreCase) ||
		    IsOtherHeld(item.Gameworld, item, exhibit.Id)) return false;
		foreach (var part in item.DeepItems)
		{
			if (part.Id != item.Id && part.OwnershipReference is null) return false;
			if (!SameOwner(part.OwnershipReference, exhibit.OwnerId, exhibit.OwnerType)) return false;
			if (IsRestrictedArticle(part, office) || CivilProtection.IsHeldOutsideCourt(part)) return false;
		}
		return !LoanService.SecuresOutstandingLoan(item);
	}

	private static bool GamingEquipment(IGameItem item, CourtOffice office)
	{
		if (office.GamingPrototypeIds.Contains(item.Prototype.Id)) return true;
		return office.GamingTagIds.Any(id => item.Gameworld.Tags.Get(id) is { } tag && item.IsA(tag));
	}

	internal static bool Order(ICharacter actor, CourtExhibit exhibit, string action, string reason,
		int holdDays, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, exhibit.ZoneId);
		var crime = Crime(world, exhibit);
		if (office is null || crime is null || actor.Location?.Id != office.CourtRoomId ||
		    !CanJudge(actor, office, crime) || !MunicipalService.MayRuleOnProperty(actor, crime) ||
		    string.IsNullOrWhiteSpace(reason) ||
		    !IsActive(exhibit))
		{
			message = "You cannot make that order for this exhibit here.";
			return false;
		}
		var item = world.TryGetItem(exhibit.ItemId, true);
		if (item is null || item.Deleted || item.Destroyed)
		{
			message = "The exhibit is missing. Its receipt requires review.";
			return false;
		}
		if (action is "forfeit" or "restitute" or "resolve" && MunicipalService.JusticeHold(world, crime.Id))
		{
			message = "Judicial review must finish before the court disposes of this exhibit.";
			return false;
		}
		if (action == "forfeit" && (!crime.HasBeenConvicted || !crime.HasBeenFinalised ||
		    crime.Law.Id != office.LawId || !GamingEquipment(item, office) || !Eligible(item, exhibit, office)))
		{
			message = "Forfeiture requires a final conviction under the configured law and the defendant's eligible gaming equipment.";
			return false;
		}
		if (action == "restitute" && (!crime.VictimId.HasValue || world.TryGetCharacter(crime.VictimId.Value, true) is null))
		{
			message = "This case has no identified victim to receive restitution.";
			return false;
		}
		if (action == "return" && (exhibit.OwnerId is null || exhibit.OwnerType is null))
		{
			message = "The rightful owner has not been established.";
			return false;
		}
		if (action == "hold" && (holdDays < 1 || holdDays > 365))
		{
			message = "A hold must specify between one and 365 game days for review.";
			return false;
		}
		if (action == "resolve" && exhibit.State != "Objected")
		{
			message = "That exhibit has no objection to resolve.";
			return false;
		}
		if (action is not ("forfeit" or "return" or "restitute" or "hold" or "resolve"))
		{
			message = "Unknown order.";
			return false;
		}
		if (action == "forfeit" && (exhibit.State == "Objected" || exhibit.ObjectorId.HasValue))
		{
			message = "Resolve the outstanding objection before making a forfeiture order.";
			return false;
		}
		if (exhibit.State != "Listed" && !InStore(item, office))
		{
			message = "The exhibit is outside its court store. Review its custody first.";
			return false;
		}
		var operation = Guid.NewGuid().ToString("N");
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				RequireCurrent(world, exhibit);
				if (!WithdrawListing(world, exhibit, reason, out _, operation))
					throw new InvalidOperationException("The listing could not be withdrawn.");
				var current = Exhibit(world, exhibit.Id)!;
				var now = Now(world, office)!;
				var state = action switch
				{
					"forfeit" => "Notice", "return" => "ReturnDue", "restitute" => "RestitutionDue",
					"hold" => "Hold", _ => "Custody"
				};
				Entry(world, office, current, actor.Id, action, reason, x => x with
				{
					State = state, DecidedBy = actor.Id, OrderOperationId = operation,
					RecipientId = action == "return" ? x.OwnerId : action == "restitute" ? crime.VictimId : null,
					RecipientType = action == "return" ? x.OwnerType : action == "restitute" ? "Character" : null,
					NoticeEnds = action == "forfeit" ? (new MudDateTime(now) + MudTimeSpan.FromSeconds(office.NoticeSeconds)).GetDateTimeString() : null,
					ReviewAfter = action == "hold" ? (new MudDateTime(now) + MudTimeSpan.FromSeconds(checked(DaySeconds(office, world) * holdDays))).GetDateTimeString() : null,
					ObjectorId = action is "resolve" or "return" or "restitute" ? null : x.ObjectorId,
					ConsignedBy = null, Reserve = null
				});
				if (action == "forfeit")
				{
					var notice = $"Public notice of civic forfeiture, exhibit #{exhibit.Id}, {exhibit.Description}. Objections may be filed at the court office before {(new MudDateTime(now) + MudTimeSpan.FromSeconds(office.NoticeSeconds)).GetDateTimeString()}.";
					LoanService.AfterCommit(() =>
					{
						Room(world, office.OfficeRoomId)?.Handle(notice);
						House(world, office)?.AuctionHouseRoom.Handle(notice);
					});
				}
				return true;
			}, _ => Committed(world, exhibit, operation, "order"));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The order could not be completed. Review the receipt before retrying.";
			return false;
		}
		message = $"Order recorded for exhibit #{exhibit.Id}.";
		return true;
	}

	internal static bool Object(ICharacter actor, CourtExhibit exhibit, string reason, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, exhibit.ZoneId);
		if (office is null || actor.Location?.Id != office.OfficeRoomId ||
		    (exhibit.State is not ("Notice" or "Listed" or "Unsold") &&
		     !(exhibit.PresumedOwner && exhibit.State is "Custody" or "Hold" or "ReturnDue")) ||
		    string.IsNullOrWhiteSpace(reason))
		{
			message = "You cannot lodge an objection to that exhibit here.";
			return false;
		}
		var operation = Guid.NewGuid().ToString("N");
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				RequireCurrent(world, exhibit);
				if (!WithdrawListing(world, exhibit, "Objection: " + reason, out _, operation))
					throw new InvalidOperationException("The listing could not be withdrawn.");
				var current = Exhibit(world, exhibit.Id)!;
				Entry(world, office, current, actor.Id, "Objected", reason, x => x with
				{
					State = "Objected", ObjectorId = CharacterInstanceIdentityComparer.IdentityId(actor), NoticeEnds = null, ConsignedBy = null,
					Reserve = null, OrderOperationId = operation
				});
				return true;
			}, _ => Committed(world, exhibit, operation, "order"));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The objection could not be recorded. Review the receipt before retrying.";
			return false;
		}
		message = $"Your objection to exhibit #{exhibit.Id} has been recorded. The sale is suspended.";
		return true;
	}

	private static bool WithdrawListing(IFuturemud world, CourtExhibit exhibit, string reason, out string message,
		string? operation = null)
	{
		message = "";
		if (exhibit.State == "Recovery")
		{
			var recoveryHouse = world.AuctionHouses.Get(exhibit.HouseId);
			var unclaimed = recoveryHouse?.UnclaimedItems.FirstOrDefault(x =>
				x.AuctionItem.CivicExhibitId == exhibit.Id && x.WinningBid is null);
			if (recoveryHouse is null || unclaimed is null ||
			    !OnAuctionWithdrawn(world, unclaimed.AuctionItem, reason, operation))
			{
				message = "The withdrawn exhibit cannot be returned to its store.";
				return false;
			}
			recoveryHouse.ClaimItem(unclaimed.AuctionItem);
			return true;
		}
		if (exhibit.State != "Listed") return true;
		var house = world.AuctionHouses.Get(exhibit.HouseId);
		var lot = house?.ActiveAuctionItems.FirstOrDefault(x => x.CivicExhibitId == exhibit.Id);
		if (house is null || lot is null)
		{
			message = "The listing cannot be reconciled automatically. Ask a keeper to review it.";
			return false;
		}
		if (operation is not null && LoanService.GuardingSettlement && house is AuctionHouse native)
			native.CancelCivicForCourt(lot, operation);
		else house.CancelItem(lot);
		return Exhibit(world, exhibit.Id)?.State == "Unsold";
	}

	internal static bool Consign(ICharacter actor, CourtExhibit exhibit, decimal reserve, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, exhibit.ZoneId);
		var now = office is null ? null : Now(world, office);
		var crime = Crime(world, exhibit);
		var item = world.TryGetItem(exhibit.ItemId, true);
		var house = world.AuctionHouses.Get(exhibit.HouseId);
		var account = world.BankAccounts.Get(exhibit.TreasuryAccountId);
		var clan = world.EconomicZones.Get(exhibit.ZoneId)?.ControllingClan;
		if (office is null || now is null || actor.Location?.Id != office.OfficeRoomId ||
		    !HasRole(actor, office, "consign") || exhibit.State is not ("Notice" or "Unsold") ||
		    exhibit.ObjectorId.HasValue || exhibit.NoticeEnds is null ||
		    !MudDateTime.TryParseStored(exhibit.NoticeEnds, world, out var noticeEnds, out _) || now < noticeEnds ||
		    crime is null || !crime.HasBeenConvicted || !crime.HasBeenFinalised || crime.Law.Id != office.LawId ||
		    MunicipalService.JusticeHold(world, crime.Id) ||
		    item is null || !InStore(item, office) || !GamingEquipment(item, office) || !Eligible(item, exhibit, office) ||
		    house is null || house.EconomicZone.Id != office.ZoneId || account is null || clan is null ||
		    account.Currency != house.EconomicZone.Currency || account.AccountStatus != BankAccountStatus.Active ||
		    reserve <= 0 || reserve <= house.AuctionListingFeeFlat)
		{
			message = "The notice, custody, authority, treasury or reserve does not permit this consignment.";
			return false;
		}
		if (item is not GameItem native)
		{
			message = "This item cannot be transferred into a reversible court consignment.";
			return false;
		}
		var operation = Guid.NewGuid().ToString("N");
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				RequireCurrent(world, exhibit);
				LoanService.OnRollback(() =>
				{
					native.ReleaseFromAuctionEscrow();
					if (!native.Deleted) { world.Add(native); native.Login(); }
				});
				native.EnlistLendingCustody();
				var lot = new AuctionItem
				{
					Asset = item, Seller = clan, PayoutTarget = account, CivicExhibitId = exhibit.Id,
					MinimumPrice = reserve, BuyoutPrice = null, ListingDateTime = now,
					FinishingDateTime = new MudDateTime(now) + house.DefaultListingTime
				};
				using (CivilProtection.AuthoriseTransfer(item))
				{
					if (!Detach(item, actor)) throw new InvalidOperationException("The exhibit could not be removed from storage.");
					house.AddAuctionItem(lot);
				}
				Entry(world, office, exhibit, actor.Id, "Consigned", "Public sale", x => x with
				{
					State = "Listed", ConsignedBy = actor.Id, Reserve = reserve, ListingOperationId = operation
				});
				return true;
			}, _ => Committed(world, exhibit, operation, "listing"));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The consignment could not be completed. Review the receipt before retrying.";
			return false;
		}
		message = $"Exhibit #{exhibit.Id} has been consigned to the civic auction.";
		return true;
	}

	/// <summary>Check immediately before taking money or completing a civic lot.</summary>
	public static bool CanBid(AuctionItem lot, ICharacter bidder) =>
		CanBid(bidder.Gameworld, lot, CharacterInstanceIdentityComparer.IdentityId(bidder));

	internal static bool CanBid(IFuturemud world, AuctionItem lot, long bidderId)
	{
		if (lot.CivicExhibitId is not { } id) return CanSettle(world, lot);
		var exhibit = Exhibit(world, id);
		return exhibit is { State: "Listed" } && bidderId > 0 &&
		       exhibit.DecidedBy != bidderId && exhibit.ConsignedBy != bidderId &&
		       !MunicipalService.InvolvedInCase(world, exhibit, bidderId) && CanSettle(world, lot);
	}

	public static bool CanSettle(IFuturemud world, AuctionItem lot)
	{
		if (lot.CivicExhibitId is not { } id)
			return (lot.Seller is not IEstate estate ||
					!CivilProtection.IsRevivalHold(estate) && estate is Estate native && native.CivilSaleAllowed(lot.Asset)) &&
				(lot.Item is null || !IsHeld(world, lot.Item));
		var exhibit = Exhibit(world, id);
		if (exhibit is null || exhibit.State != "Listed" || lot.Item is not { } item) return false;
		var office = Office(world, exhibit.ZoneId);
		var crime = Crime(world, exhibit);
		return office is not null && crime is { HasBeenConvicted: true, HasBeenFinalised: true } &&
			!MunicipalService.JusticeHold(world, crime.Id) && exhibit.ObjectorId is null &&
			crime.Law.Id == office.LawId && item.Id == exhibit.ItemId && lot.BuyoutPrice is null &&
			lot.MinimumPrice > 0 && lot.PayoutTarget?.Id == exhibit.TreasuryAccountId &&
			GamingEquipment(item, office) && Eligible(item, exhibit, office);
	}

	public static string? PublicLabel(AuctionItem lot) =>
		lot.CivicExhibitId is { } id ? $"Civic sale, exhibit #{id}" : lot.Seller is IEstate ? "Probate sale" : null;

	/// <summary>Reconcile an unsold or cancelled lot into its original store without changing title.</summary>
	public static bool OnAuctionWithdrawn(IFuturemud world, AuctionItem lot, string reason, string? operation = null)
	{
		if (!LoanService.GuardingSettlement || lot.CivicExhibitId is not { } id || lot.Item is not { } item) return false;
		var exhibit = Exhibit(world, id);
		var office = exhibit is null ? null : Office(world, exhibit.ZoneId);
		if (exhibit is null || office is null || item.Id != exhibit.ItemId ||
		    exhibit.State is not ("Listed" or "Recovery")) return false;
		var store = Room(world, office.StoreRoomId);
		if (store is null || item is not GameItem native || store is not ICustodyRollbackLocation room) return false;
		if (LoanService.GuardingSettlement)
		{
			// The auction item starts suspended. Restore that state after restoring room membership.
			LoanService.OnRollback(() => native.SuspendForAuctionEscrow());
			native.EnlistLendingCustody();
			LoanService.OnRollback(room.CaptureCustodyMembershipRollback(new[] { item }));
		}
		using (CivilProtection.AuthoriseTransfer(item))
		{
			if (!ComponentItemTransfer.IsDetached(item))
				throw new InvalidOperationException("The auction item has acquired another custodian.");
			native.ReleaseFromAuctionEscrow();
			store.Insert(item, true);
		}
		if (!InStore(item, office)) throw new InvalidOperationException("The exhibit did not reach its store.");
		LoanService.AfterCommit(() => { world.Add(item); item.Login(); });
		Entry(world, office, exhibit, 0, "Withdrawn", reason, x => x with
		{
			State = "Unsold", ConsignedBy = null, SettlementOperationId = operation ?? x.SettlementOperationId
		});
		return true;
	}

	internal static void OnWithdrawalPending(IFuturemud world, AuctionItem lot, string operation)
	{
		var exhibit = lot.CivicExhibitId is { } id ? Exhibit(world, id) : null;
		var office = exhibit is null ? null : Office(world, exhibit.ZoneId);
		if (exhibit is null || office is null || exhibit.State != "Listed")
			throw new InvalidOperationException("The civic receipt cannot record the withdrawn lot.");
		Entry(world, office, exhibit, 0, "Recovery required", "The store could not receive the lot.",
			x => x with { State = "Recovery", SettlementOperationId = operation });
	}

	public static void OnAuctionSold(IFuturemud world, AuctionItem lot, AuctionBid bid, decimal proceeds, bool paid,
		string operation)
	{
		if (lot.CivicExhibitId is not { } id) return;
		var exhibit = Exhibit(world, id);
		var office = exhibit is null ? null : Office(world, exhibit.ZoneId);
		if (exhibit is null || office is null || exhibit.State != "Listed" || lot.Item?.Id != exhibit.ItemId)
			throw new InvalidOperationException("The civic receipt cannot record this sale.");
		Entry(world, office, exhibit, 0, "Sold", "Auction completed", x => x with
		{
			State = "Sold", BuyerId = bid.BidderId, SalePrice = bid.Bid, Proceeds = proceeds,
			PaymentPending = !paid, SettlementOperationId = operation
		});
	}

	internal static CourtExhibit[] PendingPayments(IFuturemud world, long houseId, long accountId) =>
		Exhibits(world).Where(x => x.HouseId == houseId && x.TreasuryAccountId == accountId && x.PaymentPending).ToArray();

	internal static void OnPaymentSettled(IFuturemud world, CourtExhibit[] pending, string operation)
	{
		foreach (var exhibit in pending)
		{
			var office = Office(world, exhibit.ZoneId) ??
				throw new InvalidOperationException("The civic payment office is unavailable.");
			Entry(world, office, exhibit, 0, "Paid", "Deferred treasury payment settled",
				x => x with { PaymentPending = false, PaymentOperationId = operation });
		}
	}

	/// <summary>Acquittal clears only this case's hold. Independent cases retain their orders.</summary>
	internal static void OnAcquitted(IFuturemud world, ICrime crime, Action resolve)
	{
		var receipts = Exhibits(world).Where(x => x.CrimeId == crime.Id && IsActive(x)).ToArray();
		if (receipts.Length == 0)
		{
			resolve();
			return;
		}
		var operation = Guid.NewGuid().ToString("N");
		bool Clear()
		{
			foreach (var exhibit in receipts)
			{
				RequireCurrent(world, exhibit);
				var office = Office(world, exhibit.ZoneId) ?? throw new InvalidOperationException("The court is unavailable.");
				if (!WithdrawListing(world, exhibit, "Acquittal", out _, operation))
					throw new InvalidOperationException("The listing could not be withdrawn.");
				var current = Exhibit(world, exhibit.Id)!;
				var other = Exhibits(world).Where(x => x.ItemId == exhibit.ItemId && x.Id != exhibit.Id && IsActive(x)).ToArray();
				Entry(world, office, current, 0, "Acquitted", "This case's hold has ended", x => x with
				{
					State = other.Length == 0 ? "ReturnDue" : "Cleared",
					RecipientId = other.Length == 0 ? x.OwnerId : null,
					RecipientType = other.Length == 0 ? x.OwnerType : null,
					NoticeEnds = null, ObjectorId = null, ConsignedBy = null, OrderOperationId = operation
				});
			}
			resolve();
			return true;
		}
		if (LoanService.GuardingSettlement) Clear();
		else LoanService.GuardedTransaction(world, Clear, _ => receipts.All(x => Committed(world, x, operation, "order")));
	}

	/// <summary>Uphold an objector's claim to an unmarked root and explicitly identified unmarked contents.</summary>
	internal static bool Uphold(ICharacter actor, CourtExhibit exhibit, long[] contents, string reason, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, exhibit.ZoneId);
		var crime = Crime(world, exhibit);
		var item = world.TryGetItem(exhibit.ItemId, true);
		var claimant = exhibit.ObjectorId is { } claimantId ? world.TryGetCharacter(claimantId, true) : null;
		if (office is null || crime is null || actor.Location?.Id != office.CourtRoomId || !CanJudge(actor, office, crime) ||
		    !MunicipalService.MayRuleOnProperty(actor, crime) || MunicipalService.JusticeHold(world, crime.Id) ||
		    exhibit.State != "Objected" || !exhibit.PresumedOwner || claimant is null ||
		    item is null || item.HasOwner || !InStore(item, office) || !SameContents(item, exhibit) ||
		    string.IsNullOrWhiteSpace(reason) || contents.Distinct().Count() != contents.Length ||
		    contents.Any(id => id == item.Id || !item.DeepItems.Any(x => x.Id == id && !x.HasOwner)))
		{
			message = "That claim cannot be upheld. The root and each selected content item must be unmarked.";
			return false;
		}
		var operation = Guid.NewGuid().ToString("N");
		var linked = Exhibits(world).Where(x => x.ItemId == exhibit.ItemId && IsActive(x)).ToArray();
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				foreach (var receipt in linked) RequireCurrent(world, receipt);
				foreach (var receipt in linked)
				{
					var receiptOffice = Office(world, receipt.ZoneId) ??
						throw new InvalidOperationException("The court is unavailable.");
					Entry(world, receiptOffice, receipt, actor.Id, "Claim upheld", reason, x => x with
					{
						State = x.Id == exhibit.Id ? "ReturnDue" : x.State,
						OwnerId = CharacterInstanceIdentityComparer.IdentityId(claimant), OwnerType = "Character",
						PresumedOwner = false,
						RecipientId = x.Id == exhibit.Id ? CharacterInstanceIdentityComparer.IdentityId(claimant) : x.RecipientId,
						RecipientType = x.Id == exhibit.Id ? "Character" : x.RecipientType,
						CorrectedTitleItemIds = [item.Id, .. contents],
						ObjectorId = x.Id == exhibit.Id ? null : x.ObjectorId,
						NoticeEnds = x.Id == exhibit.Id ? null : x.NoticeEnds,
						ConsignedBy = x.Id == exhibit.Id ? null : x.ConsignedBy,
						Reserve = x.Id == exhibit.Id ? null : x.Reserve,
						DecidedBy = x.Id == exhibit.Id ? actor.Id : x.DecidedBy, OrderOperationId = operation
					});
				}
				return true;
			}, _ => linked.All(x => Committed(world, x, operation, "order")));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The finding could not be recorded. Review the receipt before retrying.";
			return false;
		}
		message = $"The claim to exhibit #{exhibit.Id} has been upheld. The claimant may collect it when all holds permit release.";
		return true;
	}

	/// <summary>A death may not settle while part of the deceased's property still awaits a court disposition.</summary>
	internal static bool AwaitingCourtDisposition(IEstate estate)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(estate.Character);
		return Exhibits(estate.Gameworld).Any(x => x.ZoneId == estate.EconomicZone.Id && IsActive(x) &&
			(x.OwnerType == "Character" && x.OwnerId == id || x.RecipientType == "Character" && x.RecipientId == id));
	}

	private static Estate? ProbateRecipient(ICharacter actor, CourtOffice office, CourtExhibit exhibit)
	{
		if (exhibit.RecipientType != "Character" || !CanUse(actor, office, "clerk")) return null;
		var matches = actor.Gameworld.Estates.OfType<Estate>().Where(x => x.EconomicZone.Id == office.ZoneId &&
			x.EstateStatus is EstateStatus.Undiscovered or EstateStatus.ClaimPhase &&
			Estate.CivilCase(x) is { Initialised: true, HeldForRevival: false, RevivalRecorded: false } death &&
			death.CharacterId == exhibit.RecipientId && x.Character?.Status == CharacterStatus.Deceased).Take(2).ToArray();
		return matches.Length == 1 ? matches[0] : null;
	}

	internal static bool Collect(ICharacter actor, CourtExhibit exhibit, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, exhibit.ZoneId);
		var item = world.TryGetItem(exhibit.ItemId, true);
		var linked = Exhibits(world).Where(x => x.ItemId == exhibit.ItemId && IsActive(x)).ToArray();
		var linkedIds = linked.Select(x => x.Id).ToHashSet();
		var conflicting = linked.Any(x => x.State is not ("ReturnDue" or "RestitutionDue") ||
			x.RecipientId != exhibit.RecipientId || !string.Equals(x.RecipientType, exhibit.RecipientType, StringComparison.OrdinalIgnoreCase));
		if (office is null || actor.Location?.Id != office.OfficeRoomId ||
		    exhibit.State is not ("ReturnDue" or "RestitutionDue") ||
		    exhibit.RecipientId is null || exhibit.RecipientType is null || conflicting ||
		    item is null || !InStore(item, office) ||
		    Exhibits(world).Any(x => !linkedIds.Contains(x.Id) && IsActive(x) &&
		        (InTree(item, x.ItemId) || item.DeepItems.Any(y => y.Id == x.ItemId))))
		{
			message = "That exhibit is not ready for collection here.";
			return false;
		}
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		var personal = exhibit.RecipientType.Equals("Character", StringComparison.OrdinalIgnoreCase) && exhibit.RecipientId == identity;
		var clan = exhibit.RecipientType.Equals("Clan", StringComparison.OrdinalIgnoreCase) &&
			actor.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Clan.Id == exhibit.RecipientId &&
				x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageEstates));
		var estate = ProbateRecipient(actor, office, exhibit);
		if (!personal && !clan && estate is null)
		{
			message = "Only the recorded recipient, their clan representative or a clerk returning an exhibit to probate may collect it.";
			return false;
		}

		var recipient = estate?.Character ?? new FrameworkItemReference(exhibit.RecipientId.Value, exhibit.RecipientType, world).GetItem;
		if (recipient is null) { message = "The recorded recipient cannot be resolved."; return false; }
		if (linked.Any(x => !SameContents(item, x)))
		{
			message = "The exhibit's contents or title have changed. Review the receipt.";
			return false;
		}
		var corrected = linked.Where(x => x.State == "ReturnDue" && x.OwnerId == x.RecipientId)
			.SelectMany(x => x.CorrectedTitleItemIds).ToHashSet();
		if (corrected.Any(id => !item.DeepItems.Any(x => x.Id == id && !x.HasOwner)))
		{
			message = "The corrected title no longer matches the exhibit.";
			return false;
		}
		var operation = Guid.NewGuid().ToString("N");
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				foreach (var receipt in linked) RequireCurrent(world, receipt);
				if (estate is null)
				{
					MoveToRoom(item, actor.Location, actor);
				}
				else
				{
					if (estate.EconomicZone.MorgueStorageRoom is not { } store)
						throw new InvalidOperationException("The probate store is unavailable.");
					EnlistMove(item, store);
					using var transfer = CivilProtection.AuthoriseTransfer(item);
					if (!Detach(item, actor)) throw new InvalidOperationException("The sealed exhibit could not be detached.");
				}
				if (corrected.Count > 0)
				{
					foreach (var part in item.DeepItems.Where(x => corrected.Contains(x.Id))) part.SetOwner(recipient);
				}
				else if (linked.Any(x => x.State == "RestitutionDue")) item.SetOwner(recipient);
				// Returning an unmarked item restores possession without inventing title.
				foreach (var receipt in linked)
				{
					var receiptOffice = Office(world, receipt.ZoneId) ??
						throw new InvalidOperationException("The court is unavailable.");
					Entry(world, receiptOffice, receipt, actor.Id, "Collected",
						estate is null ? "Recipient signed the receipt" : $"Transferred to probate case #{estate.Id}.", x => x with
					{
						State = x.State == "RestitutionDue" ? "Restituted" : "Returned", OrderOperationId = operation
					});
				}
				if (estate is not null)
				{
					estate.AcceptCourtReturn(actor, item, exhibit.Id);
					return true;
				}

				LoanService.AfterCommit(() =>
				{
					if (ReferenceEquals(actor.Location, ComponentItemTransfer.DirectLocationOf(item)) &&
					    actor.Body.CanGet(item, 0) && actor.Body is MudSharp.Body.Implementations.Body body)
						body.GetWithoutMerge(item);
				});
				return true;
			}, _ => linked.All(x => Committed(world, x, operation, "order")));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The collection could not be completed. Review the receipt before retrying.";
			return false;
		}
		message = estate is null ? $"You receive exhibit #{exhibit.Id} and sign the receipt." :
			$"Exhibit #{exhibit.Id} has been delivered under seal to probate case #{estate.Id}.";
		return true;
	}
}
