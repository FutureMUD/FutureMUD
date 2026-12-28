#nullable enable

using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;

namespace MudSharp.Economy.Burial;

public static partial class BurialService
{
	internal static IGameItem? BonesAtOssuary(ICharacter actor, string token)
	{
		if (MortuaryService.ForRoom(actor.Location) is not { } office || office.OssuaryRoomId != actor.Location.Id)
			return null;
		var floor = actor.Location.LayerGameItems(actor.RoomLayer).Where(x => actor.CanSee(x)).ToArray();
		var bodies = floor.Concat(floor.Where(x => x.IsItemType<IDragAid>() && x.GetItemType<IOpenable>()?.IsOpen != false)
				.SelectMany(x => x.GetItemType<IContainer>()?.Contents ?? []))
			.Where(x => x.IsItemType<ICorpse>() && actor.CanSee(x)).ToList();
		var plots = Plots(actor.Gameworld)
			.Where(x => x.ZoneId == office.ZoneId && x.Open && !x.Occupied && x.EverOccupied && x.Reference.EqualTo(token))
			.Select(x => LastRemoval(actor.Gameworld, x))
			.ToHashSet();
		if (plots.Count > 0)
			return bodies.Where(x => plots.Contains(x.Id)).ToList() is [var match] ? match : null;
		return bodies.GetFromItemListByKeyword(token, actor);
	}

	private static long LastRemoval(IFuturemud world, BurialPlot plot)
	{
		if (plot.LastRemovalItemId > 0) return plot.LastRemovalItemId;
		// Older plots have no current-removal field. Do not guess between conflicting receipts.
		var ids = Registry(world).All<BurialRemoval>("BurialRemoval")
			.Where(x => x.ZoneId == plot.ZoneId && x.GraveItemId == plot.ItemId)
			.Select(x => x.ItemId).Distinct().Take(2).ToList();
		return ids.Count == 1 ? ids[0] : 0;
	}

	private static bool MayReleasePlot(IFuturemud world, BurialPlot plot, IGameItem remains, long destination,
		MortuaryOffice office, bool verifiedGrave, GraveGameItemComponent? grave)
	{
		if (CivilProtection.IsCourtHeld(remains) ||
		    MortuaryService.ForCorpse(remains) is not { } record || record.ZoneId != plot.ZoneId ||
		    record.Status == FuneralStatus.RevivalReview || MortuaryService.Deceased(remains)?.Id != record.CharacterId)
			return false;
		if (verifiedGrave && grave is { IsOpen: false } && record.Status == FuneralStatus.Interred &&
		    record.GraveId == grave.Parent.Id && Available(world, grave.Parent.Id)) return true;

		// The same remains may have been reburied and lifted again before the first plot
		// was released. Every open plot must independently identify these exact bones.
		return record.Status == FuneralStatus.Ossuary && record.Ossuary is { } receipt &&
		       LastRemoval(world, plot) == remains.Id && receipt.RackId == office.OssuaryItemId &&
		       receipt.RoomId == destination && office.OssuaryRoomId == destination &&
		       remains.ContainedIn is { } rack && rack.Id == receipt.RackId && rack.Location?.Id == destination &&
		       rack.Location.GameItems.Contains(rack) &&
		       rack.GetItemType<OssuaryGameItemComponent>()?.Contents.Contains(remains) == true;
	}

	internal static bool RegisterBones(ICharacter actor, IGameItem body, out string reason)
	{
		lock (Gate)
		{
			reason = "Bring the skeletal remains from an open grave to the ossuary. Set them down here or leave them on the litter.";
			if (body is not GameItem item || MortuaryService.ForRoom(actor.Location) is not { OssuaryItemId: > 0 } office ||
			    office.OssuaryRoomId != actor.Location.Id ||
			    actor.Gameworld.EconomicZones.Get(office.ZoneId) is not { } zone ||
			    actor.Gameworld.Items.Get(office.OssuaryItemId) is not { } rack ||
			    rack.GetItemType<OssuaryGameItemComponent>() is not { } shelves || !Reachable(actor, rack) ||
			    item.GetItemType<ICorpse>() is not { Decay: DecayState.Skeletal } corpse ||
			    corpse.Body.ExternalItems.Any() || item.IsInProtectedCustody ||
			    MortuaryService.Find(zone, item.Id) is not { Ossuary: null } record ||
			    record.Status is not (FuneralStatus.Released or FuneralStatus.AtLarge) ||
			    record.InTransit || record.ActiveWorkId != 0 || record.HasHold(zone) || record.HasVigil(zone) ||
			    record.Return is { Rites: not null, NpcId: > 0, Spent: false }) return false;

			var root = item.ContainedIn ?? item;
			if (item.InInventoryOf is not null || !Reachable(actor, root) || !actor.CanSee(item) ||
			    !actor.Location.CanGet(root, actor) || root != item && (!root.IsItemType<IDragAid>() ||
				    root.GetItemType<IOpenable>()?.IsOpen == false ||
				    root.GetItemType<IContainer>()?.Contents.Contains(item) != true)) return false;
			if (!MortuaryService.CanBury(actor, item, out reason)) return false;
			reason = "A keeper of the open plot or an officer of the mortuary must check the tally.";
			var world = zone.Gameworld;
			var candidates = Plots(world).Where(x => x.ZoneId == zone.Id && x.ItemId > 0 && x.EverOccupied &&
					(record.LastExhumedGraveId == 0 || x.ItemId == record.LastExhumedGraveId) &&
					x.Open && !x.Occupied && LastRemoval(world, x) == item.Id)
				.ToList();
			if (candidates is not [var plot] || !Available(world, plot.ItemId) ||
			    world.Items.Get(plot.ItemId)?.GetItemType<GraveGameItemComponent>() is not { IsOpen: true } grave ||
			    grave.Parent.Location?.Id != plot.RoomId ||
			    !(Keeper(actor, GroundForPlot(actor, plot)) || MortuaryService.HasOffice(actor, office.OfficerAppointmentIds)))
				return false;

			reason = "The remains could not be lodged. The original burial place is still reserved.";
			if (!MortuaryService.Transfer(zone, record, () =>
			    {
				    if (record.Ossuary is not null || !Reachable(actor, rack) || !Reachable(actor, root) ||
				        !Available(world, plot.ItemId) ||
				        Registry(world).Get<BurialPlot>(plot.ZoneId, PlotKind, PlotKey(plot.RoomId, plot.Number)) != plot ||
				        !MortuaryService.CanBury(actor, item, out _))
					    throw new InvalidOperationException("The receiving place or the remains have changed.");
				    shelves.Lodge(actor, item);
				    record.Ossuary = new OssuaryReceipt(plot.ItemId, plot.Reference, rack.Location.Id, rack.Id, actor.Id,
					    FuneralCase.Now(zone).GetDateTimeString());
				    record.Status = FuneralStatus.Ossuary;
				    record.GraveId = 0;
				    record.ReleasedTo = 0;
				    if (record.Return is { NpcId: 0 } unattended) record.Return = unattended with { Spent = true };
				    MortuaryService.Log(zone, record, actor, "Lodged in ossuary", plot.Reference, rack.Id);
				    Append(actor, plot, "ossuary", record.PublicName);
				    LoanService.AfterCommit(() => MortuaryService.CompleteReports(zone, item.Id, true));
			    })) return false;
			reason = string.Empty;
			return true;
		}
	}
}
