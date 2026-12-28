#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Economy.Estates;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Economy.Civil;

/// <summary>Access checks shared by court, probate, mortuary and burial operations.</summary>
internal static class CivilProtection
{
	// Delegated movement is synchronous on the world thread. Do not let a callback
	// handling a different item use the permission issued for this transfer.
	[ThreadStatic] private static Transfer? _transfer;

	private sealed class Transfer(IGameItem item, Transfer? previous) : IDisposable
	{
		public IGameItem Item { get; } = item;
		public void Dispose() => _transfer = previous;
	}

	public static IDisposable AuthoriseTransfer(IGameItem item) => _transfer = new Transfer(item, _transfer);

	public static bool IsHeld(IGameItem item) =>
		!ReferenceEquals(_transfer?.Item, item) && (IsHeldOutsideCourt(item) || IsCourtHeld(item));

	public static bool IsCourtHeld(IGameItem item) =>
		item.Gameworld is { } world && CivilRegistry.For(world).HasRecords(CourtService.ExhibitKind) &&
		CourtService.IsHeld(item);

	public static bool IsHeldOutsideCourt(IGameItem item)
	{
		// Keep even an open plot out of generic get/put and force-move paths.
		// Grave commands move one specific item after validating the work.
		IGameItem? fast = item;
		for (IGameItem? current = item; current is not null; current = current.ContainedIn)
		{
			if (current.IsItemType<GraveGameItemComponent>() || current.IsItemType<OssuaryGameItemComponent>() ||
			    current.IsItemType<ICorpse>() && DeathReturnService.IsWalkingBody(current) ||
			    current.AffectedBy<MorgueBelongings>() || current.AffectedBy<MorgueStoredCorpse>())
			{
				return true;
			}

			// Fail closed for a corrupt containment loop.
			fast = fast?.ContainedIn?.ContainedIn;
			if (fast is not null && ReferenceEquals(current.ContainedIn, fast))
			{
				return true;
			}
		}

		return false;
	}

	public static bool IsRevivalHold(IEstate estate) => Estate.IsCivilHold(estate);

	public static string PublicName(ICharacter deceased) =>
		MortuaryService.Latest(deceased)?.PublicName ?? "An unidentified person";

	public static IEnumerable<IGameItem> RemainingRemandItems(ICharacter character) =>
		MortuaryService.RemandBundles(character)
			.SelectMany(x => x.GetItemType<IContainer>()?.Contents ?? [])
			.Where(x => !IsCourtHeld(x));

	public static bool CanReleaseForEstate(IEstate estate, IGameItem item)
	{
		if (IsRevivalHold(estate) || item.Deleted || item.Destroyed || IsCourtHeld(item) ||
		    item.ContainedIn is not { } bundle || bundle.Location is null ||
		    bundle.Location != estate.EconomicZone.MorgueStorageRoom ||
		    !bundle.EffectsOfType<MorgueBelongings>().Any(x => x.EstateId == estate.Id &&
			    x.CharacterOwnerId == estate.Character.Id && x.EconomicZoneId == estate.EconomicZone.Id) ||
		    bundle.GetItemType<IContainer>()?.Contents.Contains(item) != true)
		{
			return false;
		}

		return estate.Assets.Any(x => x.Asset == item && !x.IsTransferred && !x.IsLiquidated) &&
		       (!item.HasOwner || item.IsOwnedBy(estate.Character) || item.IsOwnedBy(estate)) &&
		       !item.DeepItems.Any(x => x != item && (x.HasOwner || x.ContainedIn is not null));
	}

	public static bool ReleaseForEstate(IEstate estate, IGameItem item)
	{
		if (!CanReleaseForEstate(estate, item) || !MortuaryService.UnsealItem(item))
		{
			return false;
		}

		MortuaryService.LogForEstate(estate, item, "Consigned", "Released from custody for probate sale.");
		return true;
	}

	public static bool StoreForEstate(IEstate estate, IGameItem item)
	{
		var zone = estate.EconomicZone;
		if (MortuaryService.Office(zone) is null || zone.MorgueStorageRoom is null || item.Deleted ||
		    item.Destroyed || item.Location is not null || item.InInventoryOf is not null ||
		    item.ContainedIn is not null || IsCourtHeld(item))
		{
			return false;
		}

		if (!LoanService.GuardingSettlement) return false;
		if (zone.Gameworld.Items.Get(item.Id) is null)
		{
			LoanService.PublishOnCommit(() => zone.Gameworld.Add(item));
		}

		// The auction has enlisted the item before releasing its escrow. The new
		// seal is published on commit only. A rollback restores the original lot.
		MortuaryService.Seal(zone, estate.Character, estate, [item]);
		MortuaryService.LogForEstate(estate, item, "Returned", "Returned unsold to probate custody.");
		return true;
	}

	public static bool CanBury(ICharacter actor, IGameItem corpse, out string reason) =>
		MortuaryService.CanBury(actor, corpse, out reason);

	public static bool PrepareBurial(ICharacter actor, IGameItem corpse) =>
		MortuaryService.PrepareBurial(actor, corpse);

	public static string RegisterBurial(ICharacter actor, IGameItem corpse) =>
		MortuaryService.RegisterBurial(actor, corpse);
}
