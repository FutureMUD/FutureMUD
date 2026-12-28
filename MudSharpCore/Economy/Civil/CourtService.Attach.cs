#nullable enable
using System.Linq;
using System;
using MudSharp.Character;
using MudSharp.Economy.Lending;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

public static partial class CourtService
{
	/// <summary>Record a second case's independent hold on an exhibit already in this store.</summary>
	internal static bool Attach(ICharacter actor, CourtExhibit source, ICrime crime, string reason, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, source.ZoneId);
		var item = world.TryGetItem(source.ItemId, true);
		if (office is null || actor.Location?.Id != office.OfficeRoomId || !CanUse(actor, office, "seize") ||
		    !IsActive(source) || crime.LegalAuthority.Id != office.AuthorityId || !crime.IsKnownCrime ||
		    crime.Id == source.CrimeId || string.IsNullOrWhiteSpace(reason) || item is null ||
		    (source.State != "Listed" && !InStore(item, office)) ||
		    Exhibits(world).Any(x => x.ItemId == item.Id && x.CrimeId == crime.Id && IsActive(x)))
		{
			message = "You cannot attach that case to this exhibit.";
			return false;
		}
		var id = Exhibits(world).Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
		var operation = Guid.NewGuid().ToString("N");
		var additional = source with
		{
			Id = id, CrimeId = crime.Id, CriminalId = crime.CriminalId, State = "Custody",
			RecipientId = null, RecipientType = null, DecidedBy = null, ConsignedBy = null,
			ReviewAfter = null, NoticeEnds = null, ObjectorId = null, Reserve = null, Entries = [],
			OrderOperationId = operation, ListingOperationId = null, SettlementOperationId = null,
			PaymentOperationId = null, CorrectedTitleItemIds = [], Version = 0
		};
		try
		{
			LoanService.GuardedTransaction(world, () =>
			{
				RequireCurrent(world, source);
				if (Exhibit(world, id) is not null || !WithdrawListing(world, source, "A further case requires the exhibit.", out _, operation))
					throw new InvalidOperationException("The exhibit could not be withdrawn.");
				Entry(world, office, additional, actor.Id, "Attached case", reason);
				return true;
			}, _ => Committed(world, additional, operation, "order"));
		}
		catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
		{
			message = "The additional case could not be recorded. Review the receipt before retrying.";
			return false;
		}
		message = $"Case #{crime.Id} has a separate hold under receipt #{id}.";
		return true;
	}
}
