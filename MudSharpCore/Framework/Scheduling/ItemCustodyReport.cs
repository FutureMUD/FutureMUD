#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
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
	internal const int DisplayLimit = 20;
	private sealed record ScanPage(long First, long Last, bool More, long[] Unloaded);

	// Snapshot loaded IDs on their owning thread. Only the report's read-only database
	// work can leave that thread. A preview uses the same page without publishing IDs.
	private static ScanPage Capture(IFuturemud world, long cursor)
	{
		var ids = ServerMaintenanceJobs.Read(db => db.GameItems.AsNoTracking().Where(x => x.Id > cursor)
			.OrderBy(x => x.Id).Select(x => x.Id).Take(ServerMaintenanceJobs.BatchSize + 1).ToArray());
		var count = Math.Min(ids.Length, ServerMaintenanceJobs.BatchSize);
		return new ScanPage(ids.FirstOrDefault(), count > 0 ? ids[count - 1] : cursor, ids.Length > count,
			ids.Take(count).Where(id => !world.Items.Has(id)).ToArray());
	}

	internal static Task<MaintenanceResult> Start(IFuturemud world, long cursor, PhysicalReferenceDocuments documents)
	{
		var page = Capture(world, cursor);
		return Task.Run(() =>
		{
			// The service serialises passes. Only this worker uses the report cache.
			if (cursor == 0) documents.Clear();
			var result = Inspect(page, documents);
			if (!page.More) documents.Clear();
			return result;
		});
	}

	internal static MaintenanceResult Inspect(IFuturemud world, long cursor) => Inspect(Capture(world, cursor));

	private static MaintenanceResult Inspect(ScanPage page, PhysicalReferenceDocuments? documents = null) =>
		ServerMaintenanceJobs.Read(db =>
		{
			var candidates = page.Unloaded.Length == 0 ? [] : UnplacedItems(db, page.Unloaded);
			var (unclaimed, processes, incomplete) = ProcessItemClaims.Exclude(db, candidates);
			var (matches, components, partial) = ComponentItemClaims.Exclude(db, unclaimed, documents);
			incomplete |= partial;
			var found = matches.Length == 0 ? "No candidates." :
				$"Review {string.Join(", ", matches.Take(DisplayLimit).Select(x => $"#{x}"))}.";
			if (matches.Length > DisplayLimit)
				found += $" Showing {DisplayLimit} of {matches.Length}. Use maintenance report orphans after the pass.";
			var range = page.First == 0 ? "No further items." : $"Checked #{page.First} through #{page.Last}.";
			return new MaintenanceResult($"Report only. {range} {found} " +
				(processes + components > 0 ? $"Excluded {processes} process and {components} component claims. " : "") +
				(incomplete ? "Some custody records could not be checked. " : "") +
				(page.More ? $"Continue after #{page.Last}." : "End of scan."), page.More ? page.Last : 0,
				KeepReceipt: matches.Length != 0 || incomplete,
				Report: new ItemReportPage(page.Last, matches, incomplete));
		});

	// Polymorphic positions and owners need both type and ID. Their ID columns often
	// have no index. Scan each channel once for the page, not once per candidate.
	private static IEnumerable<IQueryable<long>> IncomingClaims(FuturemudDatabaseContext db)
	{
		yield return db.GameItems.Where(x => x.PositionTargetId != null &&
				(x.PositionTargetType == "GameItem" || x.PositionTargetType == "Item"))
			.Select(x => x.PositionTargetId!.Value);
		yield return db.GameItems.Where(x => x.OwnerId != null && (x.OwnerType == "GameItem" || x.OwnerType == "Item"))
			.Select(x => x.OwnerId!.Value);
		yield return db.Characters.Where(x => x.PositionTargetId != null &&
				(x.PositionTargetType == "GameItem" || x.PositionTargetType == "Item"))
			.Select(x => x.PositionTargetId!.Value);
		yield return db.CharacterInstances.Where(x => x.PositionTargetId != null &&
				(x.PositionTargetType == "GameItem" || x.PositionTargetType == "Item"))
			.Select(x => x.PositionTargetId!.Value);
		yield return db.Crimes.Where(x => x.ThirdPartyId != null &&
				(x.ThirdPartyIItemType == "GameItem" || x.ThirdPartyIItemType == "Item"))
			.Select(x => x.ThirdPartyId!.Value);
	}

	internal static long[] UnplacedItems(FuturemudDatabaseContext db, long[] unloaded)
	{
		var candidates = WithoutLinkedRows(db).Where(x => unloaded.Contains(x.Id) && !x.RoomsGameItems.Any())
			.OrderBy(x => x.Id).Select(x => x.Id).ToArray();
		if (candidates.Length == 0) return [];
		var held = new HashSet<long>();
		foreach (var channel in IncomingClaims(db))
			held.UnionWith(channel.Where(id => candidates.Contains(id)).Distinct());
		return candidates.Where(id => !held.Contains(id)).ToArray();
	}

	// Physical callers still check every channel in their own transaction and must
	// also prove the expected room. Never authorise deletion from a report snapshot.
	internal static IQueryable<GameItem> WithoutKnownClaims(FuturemudDatabaseContext db)
	{
		var query = WithoutLinkedRows(db);
		foreach (var channel in IncomingClaims(db))
			query = query.Where(x => !channel.Any(id => id == x.Id));
		return query;
	}

	private static IQueryable<GameItem> WithoutLinkedRows(FuturemudDatabaseContext db) =>
		db.GameItems.AsNoTracking().Where(x =>
			x.NativeDeletionStage == null && x.ContainerId == null && x.OwnerId == null &&
			x.PositionTargetId == null && !x.InverseContainer.Any() &&
			!x.BodiesGameItems.Any() && !x.BodiesImplants.Any() && !x.BodiesProsthetics.Any() &&
			!x.WoundsLodgedItem.Any() && !x.WoundsGameItem.Any() && !x.WoundsToolOrigin.Any() &&
			!x.Merchandises.Any() && !x.ShopsTills.Any() && !x.HooksPerceivables.Any() &&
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
