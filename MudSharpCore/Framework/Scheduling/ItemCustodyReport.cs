#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Magic;
using MudSharp.Models;

namespace MudSharp.Framework.Scheduling;

/// <summary>
/// Positive evidence of custody can exclude an item. Its absence cannot authorise deletion.
/// Components, crafts, historical imports and escrow can hold IDs outside these relationships.
/// </summary>
internal static class ItemCustodyReport
{
	private const int DisplayLimit = 20;

	internal static MaintenanceResult Inspect(IFuturemud world, long cursor) =>
		ServerMaintenanceJobs.Read(db =>
		{
			var page = db.GameItems.AsNoTracking().Where(x => x.Id > cursor)
				.OrderBy(x => x.Id).Select(x => x.Id)
				.Take(ServerMaintenanceJobs.BatchSize + 1).ToArray();
			var scanned = page.Take(ServerMaintenanceJobs.BatchSize).ToArray();
			var unloaded = scanned.Where(id => !world.Items.Has(id)).ToArray();
			var candidates = unloaded.Length == 0 ? [] : WithoutKnownClaims(db)
				.Where(x => unloaded.Contains(x.Id) && !x.RoomsGameItems.Any())
				.OrderBy(x => x.Id).Select(x => x.Id).ToArray();
			var (matches, protectedCount, incomplete) = ProcessItemClaims.Exclude(db, candidates);
			// Do not advance past a candidate whose ID did not fit the receipt.
			var end = matches.Length > DisplayLimit ? matches[DisplayLimit - 1] : scanned.LastOrDefault();
			var next = page.Length > scanned.Length || matches.Length > DisplayLimit ? end : 0;
			var found = matches.Length == 0 ? "No candidates." :
				$"Review {string.Join(", ", matches.Take(DisplayLimit).Select(x => $"#{x}"))}.";
			var range = scanned.Length == 0 ? "No further items." : $"Checked #{scanned[0]} through #{end}.";
			return new MaintenanceResult($"Report only. {range} {found} " +
				(protectedCount > 0 ? $"Excluded {protectedCount} process {(protectedCount == 1 ? "claim" : "claims")} on this page. " : "") +
				(incomplete ? "Craft, auction or animation scan incomplete. " : "") +
				(next == 0 ? "End of scan." : $"Continue after #{next}."), next,
				KeepReceipt: matches.Length != 0 || incomplete);
		});

	// Callers must restrict this to a page of primary keys, and check location separately.
	internal static IQueryable<GameItem> WithoutKnownClaims(FuturemudDatabaseContext db) =>
		db.GameItems.AsNoTracking().Where(x =>
			x.NativeDeletionStage == null && x.ContainerId == null && x.OwnerId == null &&
			x.PositionTargetId == null && !x.InverseContainer.Any() &&
			!db.GameItems.Any(y => y.PositionTargetId == x.Id && (y.PositionTargetType == "GameItem" || y.PositionTargetType == "Item")) &&
			!db.GameItems.Any(y => y.OwnerId == x.Id && (y.OwnerType == "GameItem" || y.OwnerType == "Item")) &&
			!db.Characters.Any(y => y.PositionTargetId == x.Id && (y.PositionTargetType == "GameItem" || y.PositionTargetType == "Item")) &&
			!db.CharacterInstances.Any(y => y.PositionTargetId == x.Id && (y.PositionTargetType == "GameItem" || y.PositionTargetType == "Item")) &&
			!x.BodiesGameItems.Any() && !x.BodiesImplants.Any() && !x.BodiesProsthetics.Any() &&
			!x.WoundsLodgedItem.Any() && !x.WoundsGameItem.Any() && !x.WoundsToolOrigin.Any() &&
			!x.Merchandises.Any() && !x.ShopsTills.Any() && !x.HooksPerceivables.Any() &&
			!db.Crimes.Any(y => y.ThirdPartyId == x.Id && (y.ThirdPartyIItemType == "GameItem" || y.ThirdPartyIItemType == "Item")) &&
			!db.PerceiverMerits.Any(y => y.GameItemId == x.Id) &&
			!db.PropertyKeys.Any(y => y.GameItemId == x.Id) &&
			!db.Exits.Any(y => y.DoorId == x.Id) &&
			!db.CorpseRecoveryReports.Any(y => y.CorpseId == x.Id) &&
			!db.ShopDisplayContainers.Any(y => y.GameItemId == x.Id) &&
			!db.EmploymentEquipmentItems.Any(y => y.GameItemId == x.Id) &&
			!db.HotelRoomFurnishings.Any(y => y.GameItemId == x.Id) &&
			!db.HotelLostProperties.Any(y => y.BundleId == x.Id) &&
			!db.StableStays.Any(y => y.TicketItemId == x.Id) &&
			!db.RestaurantTables.Any(y => y.GameItemId == x.Id) &&
			!db.RestaurantStorageContainers.Any(y => y.GameItemId == x.Id) &&
			!db.RestaurantOrderItems.Any(y => y.GameItemId == x.Id) &&
			!db.EstateAssets.Any(y => (y.FrameworkItemType == "GameItem" || y.FrameworkItemType == "Item") &&
				y.FrameworkItemId == x.Id) &&
			!db.LendingContracts.Any(y => y.SecurityKey == "Item:" + x.Id.ToString()) &&
			!db.ComputerMailDomains.Any(y => y.HostItemId == x.Id) &&
			!db.CharacterComputerExecutables.Any(y => y.OwnerHostItemId == x.Id || y.OwnerStorageItemId == x.Id) &&
			!db.MagicPortalEndpoints.Any(y => y.GameItemId == x.Id) &&
			!db.MagicSpellOwnedEntities.Any(y => y.Kind == (int)SpellOwnedEntityKind.GameItem && y.EntityId == x.Id) &&
			!db.MagicSpellLifecycles.Any(y => y.RemainsItemId == x.Id) &&
			!db.VancianMagicOperations.Any(y => y.SourceItemId == x.Id || y.DestinationItemId == x.Id) &&
			!db.Vehicles.Any(y => y.ExteriorItemId == x.Id) &&
			!db.VehicleAccessPointLocks.Any(y => y.LockItemId == x.Id) &&
			!db.VehicleAccessPoints.Any(y => y.ProjectionItemId == x.Id) &&
			!db.VehicleCargoSpaces.Any(y => y.ProjectionItemId == x.Id) &&
			!db.VehicleHitchLinks.Any(y => y.HitchItemId == x.Id) &&
			!db.VehicleTowLinks.Any(y => y.HitchItemId == x.Id) &&
			!db.VehicleInstallations.Any(y => y.InstalledItemId == x.Id));
}
