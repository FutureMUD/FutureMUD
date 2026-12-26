#nullable enable

using System.Globalization;
using System.Text.Json;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Movement;
using Db = MudSharp.Models;

namespace MudSharp.Character;

public sealed partial class CharacterArchiveService
{
	// Several subsystems store a typed framework reference or keep it inside the owning
	// document. An obligation can require the actual character even for an Archive template.
	internal static (string? Hold, bool History) OrdinaryClaims(FuturemudDatabaseContext db, long id)
	{
		if (db.BankAccounts.Any(x => x.AccountOwnerFrameworkItemType == "Character" && x.AccountOwnerFrameworkItemId == id) ||
		    db.PropertyOwners.Any(x => x.FrameworkItemType == "Character" && x.FrameworkItemId == id) ||
		    db.Estates.Any(x => x.InheritorType == "Character" && x.InheritorId == id) ||
		    db.EstateAssets.Any(x => x.FrameworkItemType == "Character" && x.FrameworkItemId == id &&
		        !x.IsTransferred && !x.IsLiquidated))
			return ("A bank account, title or unsettled estate still requires this character.", false);

		if (db.EmploymentHostStates.Any(x => x.HostType == "Character" && x.HostId == id) ||
		    db.JobListings.Any(x => x.PosterType == "Character" && x.PosterId == id && !x.IsArchived) ||
		    db.EmploymentActiveTasks.Any(x => x.AssignedEmployeeId == id &&
		        x.Status != (int)EmploymentTaskStatus.Completed && x.Status != (int)EmploymentTaskStatus.Failed &&
		        x.Status != (int)EmploymentTaskStatus.Cancelled))
			return ("A job listing, workplace or assigned task still requires this character.", false);

		if (db.EmploymentPayables.Any(x => x.EmployeeId == id &&
				x.Status != (int)EmploymentPayableStatus.Claimed && x.Status != (int)EmploymentPayableStatus.Settled &&
				x.Status != (int)EmploymentPayableStatus.Waived) ||
		    db.ProjectPayables.Any(x => x.ClaimedAt == null && (x.CharacterId == id || x.ProjectOwnerCharacterId == id)))
			return ("Outstanding wages or a project payment still require this character.", false);

		var token = id.ToString(CultureInfo.InvariantCulture);
		var leaseholder = token + "|Character";
		var history = db.EmploymentPayables.Any(x => x.EmployeeId == id) ||
			db.ProjectPayables.Any(x => x.CharacterId == id || x.ProjectOwnerCharacterId == id);
		var records = 0;
		long characters = 0;
		bool TooLarge(string? data) => ++records > 4096 || data?.Length > 1_048_576 ||
		                               (characters += data?.Length ?? 0) > 4_194_304;
		try
		{
			var loans = db.LendingContracts.AsNoTracking()
				.Where(x => x.BorrowerId == id || x.Definition.Contains(token)).Take(4097);
			foreach (var loan in loans)
			{
				if (TooLarge(loan.Definition)) return ("Loan reference scan exceeded its limit.", false);
				var terms = JsonSerializer.Deserialize<LoanTerms>(loan.Definition);
				if (terms?.SellerShares is null || terms.SellerShares.Any(x => x is null))
					return ("A loan has incomplete seller attribution.", false);
				var claimant = loan.BorrowerId == id || terms.SuccessorId == id;
				// Settlement pays the previous owners and transfers title before activating
				// the mortgage. Their share list then identifies the sale, not the debtor.
				var seller = terms.SellerShares.Any(x =>
					string.Equals(x.OwnerType, "Character", StringComparison.OrdinalIgnoreCase) && x.OwnerId == id);
				if (seller && loan.Status is not ("Closed" or "Declined" or "Withdrawn") &&
				    !(terms.Kind == "Mortgage" && loan.Status is "Active" or "Recovery" or "Paid"))
					return ("A pending property sale still requires this seller.", false);
				if (claimant && (loan.Status is not ("Closed" or "Declined" or "Withdrawn") ||
					    loan.Surplus != 0 || loan.SecurityKey is not null || terms.CustodyStatus == "Held"))
					return ("A loan, collateral or uncollected proceeds still require this character.", false);
				history |= claimant || seller || terms.ApprovedBy == id || terms.Amendment?.ManagerId == id;
			}

			var leases = db.PropertyLeases.AsNoTracking()
				.Where(x => x.LeaseholderReference == leaseholder || x.TenantInfo.Contains(token) || x.TenantInfo.Contains("&#"))
				.Select(x => new { x.LeaseholderReference, x.TenantInfo, x.BondReturned,
					Current = db.Properties.Any(y => y.LeaseId == x.Id) }).Take(4097);
			foreach (var lease in leases)
			{
				if (TooLarge(lease.TenantInfo)) return ("Lease reference scan exceeded its limit.", false);
				var holder = string.Equals(leaseholder, lease.LeaseholderReference, StringComparison.OrdinalIgnoreCase);
				if (!holder && (string.IsNullOrWhiteSpace(lease.TenantInfo) ||
				    !XElement.Parse(lease.TenantInfo).Elements("Tenant").Any(x => NamesCharacter(x, id, "id", "type"))))
					continue;
				if (lease.Current || holder && !lease.BondReturned)
					return ("A current tenancy or unreturned bond still requires this character.", false);
				history = true;
			}

			var auctions = db.AuctionHouses.AsNoTracking()
				.Where(x => x.Definition.Contains(token) || x.Definition.Contains("&#"))
				.Select(x => x.Definition).Take(4097);
			foreach (var definition in auctions)
			{
				if (TooLarge(definition)) return ("Auction reference scan exceeded its limit.", false);
				var auction = AuctionClaims(XElement.Parse(definition), id);
				if (auction.Hold is not null) return auction;
				history |= auction.History;
			}
		}
		catch (Exception error) when (error is XmlException or JsonException or FormatException or OverflowException or ArgumentNullException)
		{
			return ("A possible loan, lease or auction reference is unreadable.", false);
		}

		return (null, history);
	}

	private static bool NamesCharacter(XElement row, long id, string key, string type) =>
		string.Equals((string?)row.Attribute(type), "Character", StringComparison.OrdinalIgnoreCase) &&
		(long?)row.Attribute(key) == id;

	internal static (string? Hold, bool History) AuctionClaims(XElement root, long id)
	{
		if (root.Name != "Definition") return ("An auction house has an unreadable definition.", false);
		bool Party(XElement row) => NamesCharacter(row, id, "sellerid", "sellertype") ||
			NamesCharacter(row, id, "payoutid", "payouttype") || (long?)row.Attribute("character") == id;
		var unclaimed = root.Elements("Unclaimed").ToArray();
		var lots = root.Elements("ActiveItem").Concat(unclaimed.Elements("ActiveItem"));
		var payments = root.Elements("Refund").Where(x => (long?)x.Attribute("character") == id)
			.Concat(root.Elements("SellerPayment").Where(x => NamesCharacter(x, id, "targetid", "targettype")))
			.ToArray();
		// ClaimRefund leaves a zero counter in the saved XML. Missing or malformed
		// amounts cannot prove settlement.
		if (lots.Any(Party) || lots.Elements("Bid").Concat(unclaimed.Elements("Bid")).Any(x => (long?)x.Attribute("bidder") == id) ||
		    payments.Any(x => (decimal?)x.Attribute("amount") != 0m))
			return ("An active auction, unclaimed lot or payment still requires this character.", false);
		return (null, payments.Length > 0 || root.Elements("Result").Any(x => Party(x) || (long?)x.Attribute("soldto") == id));
	}

	// Some persisted instance ID columns deliberately have no foreign key. Guard them
	// even when the corresponding identity field is missing or disagrees.
	internal static bool HasInstanceClaims(FuturemudDatabaseContext db, long id, long[] instances)
	{
		var actorIds = instances.Append(id).Distinct().ToArray();
		if (db.ActiveRouteMotions.Any(x => x.MoverType == DatabaseRouteMotionPersistence.CharacterMoverType &&
		        actorIds.Contains(x.MoverId)) ||
		    db.RouteMotionResourceLedgers.Any(x => x.ResourceOwnerType == DatabaseRouteMotionPersistence.CharacterResourceOwnerType &&
		        actorIds.Contains(x.ResourceOwnerId))) return true;
		if (instances.Length == 0) return false;
		return db.VehicleOccupancies.Any(x => x.CharacterInstanceId != null && instances.Contains(x.CharacterInstanceId.Value)) ||
			db.VehicleHitchLinks.Any(x => x.SourceCharacterInstanceId != null && instances.Contains(x.SourceCharacterInstanceId.Value) ||
				x.TargetCharacterInstanceId != null && instances.Contains(x.TargetCharacterInstanceId.Value)) ||
			db.StableStays.Any(x => x.MountInstanceId != null && instances.Contains(x.MountInstanceId.Value)) ||
			db.Patrols.Any(x => x.PatrolLeaderInstanceId != null && instances.Contains(x.PatrolLeaderInstanceId.Value)) ||
			db.Set<Db.PatrolMember>().Any(x => instances.Contains(x.CharacterInstanceId)) ||
			db.ArenaSignups.Any(x => x.ActiveCharacterInstanceId != null && instances.Contains(x.ActiveCharacterInstanceId.Value));
	}
}
