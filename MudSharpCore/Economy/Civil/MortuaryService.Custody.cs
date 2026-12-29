#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Estates;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Economy.Civil;

internal static partial class MortuaryService
{
	// These transfers can run within a grave or sale transaction. In that case the caller
	// owns the commit receipt and receives any failure so the entire operation rolls back.
	internal static bool Transfer(IEconomicZone zone, FuneralCase record, Action change)
	{
		if (LoanService.GuardingSettlement)
		{
			change();
			return true;
		}

		var world = zone.Gameworld;
		var receipt = Guid.NewGuid().ToString("N");
		try
		{
			return LoanService.GuardedTransaction(world, () =>
			{
				change();
				record.TransactionReceipt = receipt;
				Save(zone, record);
				return true;
			}, _ =>
			{
				using var independent = FMDB.BeginIndependentScope(requireWrites: true);
				using var handle = new FMDB();
				return CivilRegistry.For(world).GetFresh<FuneralCase>(zone.Id, CaseKind, Key(record.CorpseId))
					?.TransactionReceipt == receipt;
			});
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			MudSharp.Server.ExceptionReporter.WriteFallback(null,
				MudSharp.Server.ExceptionReporter.Format(failure, "Mortuary release or intake deferred", false));
			return false;
		}
	}

	internal static void EnlistTransfer(IGameItem item, IRoom destination)
	{
		if (item is not GameItem native || destination is not ICustodyRollbackLocation room ||
		    !LoanService.GuardingSettlement)
		{
			throw new InvalidOperationException("The article cannot be transferred under receipt.");
		}

		native.EnlistLendingCustody();
		LoanService.OnRollback(room.CaptureCustodyMembershipRollback([item]));
	}

	internal static IGameItem Seal(IEconomicZone zone, ICharacter deceased, IEstate? estate, List<IGameItem> items)
	{
		if (!LoanService.GuardingSettlement || zone.MorgueStorageRoom is not Room room ||
		    room is not ICustodyRollbackLocation target || items.Count == 0 ||
		    items.Any(item => !ComponentItemTransfer.IsDetached(item)))
		{
			throw new InvalidOperationException("Mortuary storage is unavailable or an article is still in custody.");
		}

		var world = zone.Gameworld;
		var proto = PileGameItemComponentProto.ItemPrototype;
		var bundle = new GameItem(proto, null, proto.BaseItemQuality);
		LoanService.OnRollback(() =>
		{
			world.SaveManager.Abort(bundle);
			foreach (var component in bundle.Components) world.SaveManager.Abort(component);
		});
		var pile = bundle.GetItemType<PileGameItemComponent>();
		pile.SetContents(items);
		bundle.AddEffect(new MorgueBelongings(bundle, deceased, estate, zone));
		if (bundle.Id <= 0) throw new InvalidOperationException("The sealed effects could not be recorded.");
		LoanService.OnRollback(target.CaptureCustodyMembershipRollback([bundle]));
		var destination = new SpatialLocation(room, RoomLayer.GroundLevel, null);
		bundle.SetLendingPosition(destination);
		room.SetPreparedCurrencyRoomMembership(bundle, true);
		room.ContentsChanged = true;
		LoanService.PublishOnCommit(() =>
		{
			world.Add(bundle);
			RouteSpatialService.Instance.TrackPerceivable(bundle);
		});
		LoanService.AfterCommit(() =>
		{
			room.FinishPreparedCurrencyInsertion(bundle, destination);
			proto.ExecuteOnLoadProgs(bundle, null);
			bundle.Login();
			bundle.HandleEvent(EventType.ItemFinishedLoading, bundle);
		});
		return bundle;
	}

	internal static bool Collect(IEconomicZone zone, ICharacter actor, IGameItem item)
	{
		if (actor.Location != zone.MorgueOfficeRoom || item.ContainedIn is not { } bundle ||
		    bundle.Location != zone.MorgueStorageRoom || !CanCollectItem(actor, item) ||
		    bundle.EffectsOfType<MorgueBelongings>().FirstOrDefault(x => x.EconomicZoneId == zone.Id) is not { } seal ||
		    Cases(zone).FirstOrDefault(x => x.CharacterId == seal.CharacterOwnerId && x.EstateId == seal.EstateId &&
			    x.Inventory.Any(line => line.ItemId == item.Id)) is not { } record ||
		    zone.Gameworld.Estates.Get(record.EstateId) is { } estate && CivilProtection.IsRevivalHold(estate) ||
		    record.Status == FuneralStatus.RevivalReview &&
		    (zone.Gameworld.Estates.Get(record.EstateId) is not { } reviewed ||
		     Estate.CivilCase(reviewed) is not { RevivalReconciled: true }))
		{
			return false;
		}

		return Transfer(zone, record, () =>
		{
			if (actor.Location is not ICustodyRollbackLocation room || !UnsealItem(item))
				throw new InvalidOperationException("The effects cannot be released here.");
			LoanService.OnRollback(room.CaptureCustodyMembershipRollback([item]));
			item.RoomLayer = actor.RoomLayer;
			item.InsertAtSource(actor, true);
			if (item.Location != actor.Location)
				throw new InvalidOperationException("The effects could not be placed at the desk.");
			Log(zone, record, actor, "Effects collected", itemId: item.Id);
		});
	}

	internal static bool Issue(IEconomicZone zone, ICharacter actor, FuneralCase record, IGameItem shroud)
	{
		if (actor.Location != zone.MorgueOfficeRoom || !MayArrange(actor, zone, record) ||
		    record.Status is not (FuneralStatus.Stored or FuneralStatus.Released) ||
		    shroud.Location != zone.MorgueStorageRoom || shroud.IsInProtectedCustody ||
		    shroud.Quantity != 1 || shroud.ContainedIn is not null || shroud.InInventoryOf is not null ||
		    shroud.Prototype.Id != Office(zone)?.ShroudPrototypeId || record.Entries.Any(x => x.Action == "Shroud issued"))
		{
			return false;
		}

		return Transfer(zone, record, () =>
		{
			EnlistTransfer(shroud, actor.Location);
			zone.MorgueStorageRoom.Extract(shroud);
			shroud.RoomLayer = actor.RoomLayer;
			shroud.InsertAtSource(actor, true);
			shroud.SetOwner(actor);
			Log(zone, record, actor, "Shroud issued", itemId: shroud.Id);
		});
	}
}
