#nullable enable
using System;
using System.Linq;
using MudSharp.Character;
using MudSharp.Economy.Lending;

namespace MudSharp.Economy.Civil;

public static partial class CourtService
{
	internal static bool Recover(ICharacter actor, CourtExhibit exhibit, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, exhibit.ZoneId);
		var house = world.AuctionHouses.Get(exhibit.HouseId);
		if (office is null || house is null || actor.Location?.Id != office.OfficeRoomId ||
		    !CanUse(actor, office, "consign") || exhibit.State != "Recovery")
		{
			message = "You cannot recover that exhibit here.";
			return false;
		}
		var lot = house.UnclaimedItems.FirstOrDefault(x => x.AuctionItem.CivicExhibitId == exhibit.Id && x.WinningBid is null);
		if (lot is null)
		{
			message = "The withdrawn lot cannot be recovered automatically. Review its custody.";
			return false;
		}
		var operation = Guid.NewGuid().ToString("N");
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				RequireCurrent(world, exhibit);
				if (!OnAuctionWithdrawn(world, lot.AuctionItem, "Keeper recovered withdrawn listing", operation))
					throw new InvalidOperationException("The withdrawn lot could not be returned.");
				house.ClaimItem(lot.AuctionItem);
				return true;
			}, _ => Committed(world, exhibit, operation, "settlement"));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The withdrawn lot could not be recovered. Review its custody before retrying.";
			return false;
		}
		message = $"Exhibit #{exhibit.Id} is back in court custody.";
		return true;
	}
}
