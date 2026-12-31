#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;

namespace MudSharp.Economy.Commerce;

/// <summary>Read only for one visitor and one command. Never share these records with settlement.</summary>
internal sealed class MarketEnquiry(ICharacter actor)
{
	private readonly long _identity = CommercialBoard.Identity(actor);
	private ILookup<long, EmploymentRole>? _roles;
	private readonly Dictionary<(CommercialPrincipal Type, long Id, long Currency), CommercialStanding> _standing = [];

	internal CommercialStanding Standing(CommercialTerms terms)
	{
		var key = (terms.PrincipalType, terms.PrincipalId, terms.CurrencyId);
		if (!_standing.TryGetValue(key, out var standing))
		{
			standing = CommercialBoard.Relationship(terms, _identity);
			_standing.Add(key, standing);
		}

		return standing;
	}

	// On cold shops accessing Employment would call LoadOrCreate and persist a new staff board.
	// Check all of this character's saved shop roles in one query. Live contracts take precedence.
	private IEnumerable<EmploymentRole> Roles(Shop shop)
	{
		if (_roles is null)
		{
			using (new FMDB())
			{
				var db = FMDB.Context;
				var rows = from contract in db.EmploymentContracts.AsNoTracking()
					join host in db.EmploymentHostStates.AsNoTracking() on contract.EmploymentHostStateId equals host.Id
					where contract.EmployeeId == _identity && contract.Status == (int)EmploymentStatus.Active &&
					      host.HostType == nameof(EmploymentHostType.Shop)
					select new { host.HostId, contract.Role };
				_roles = rows.AsEnumerable().ToLookup(x => x.HostId, x => (EmploymentRole)x.Role);
			}
		}

		return _roles[shop.Id];
	}

	internal bool? Represents(IShop? principal) =>
		principal is Shop { HasUnloadedEmployment: true } shop
			? actor.IsAdministrator() || Roles(shop).Any(x => x is EmploymentRole.Manager or EmploymentRole.Proprietor)
			: null;

	internal bool? Employed(IPermanentShop buyer) =>
		buyer is Shop { HasUnloadedEmployment: true } shop ? Roles(shop).Any() : null;
}
