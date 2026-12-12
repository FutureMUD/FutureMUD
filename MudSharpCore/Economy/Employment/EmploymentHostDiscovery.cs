using MudSharp.Arenas;
using MudSharp.Community;
using MudSharp.Economy.Property;

#nullable enable

namespace MudSharp.Economy.Employment;

internal static class EmploymentHostDiscovery
{
	internal static bool IsLoaded(IFuturemud world, IEmploymentHost host) => host switch
	{
		IShop => ReferenceEquals(world.Shops.Get(host.Id), host),
		IAuctionHouse => ReferenceEquals(world.AuctionHouses.Get(host.Id), host),
		ICombatArena => ReferenceEquals(world.CombatArenas.Get(host.Id), host),
		IBank => ReferenceEquals(world.Banks.Get(host.Id), host),
		IStable => ReferenceEquals(world.Stables.Get(host.Id), host),
		IHospital => ReferenceEquals(world.Hospitals.Get(host.Id), host),
		IClan clan => !clan.IsTemplate && ReferenceEquals(world.Clans.Get(host.Id), host),
		IHotel hotel => ReferenceEquals(world.Properties.Get(hotel.Property.Id)?.ExistingHotel, host),
		_ => false
	};

	public static IEnumerable<IEmploymentHost> LoadedHosts(IFuturemud gameworld)
	{
		foreach (var shop in gameworld.Shops ?? Enumerable.Empty<IShop>())
		{
			yield return shop;
		}

		foreach (var auction in gameworld.AuctionHouses ?? Enumerable.Empty<IAuctionHouse>())
		{
			yield return auction;
		}

		foreach (var arena in gameworld.CombatArenas ?? Enumerable.Empty<ICombatArena>())
		{
			yield return arena;
		}

		foreach (var bank in gameworld.Banks ?? Enumerable.Empty<IBank>())
		{
			yield return bank;
		}

		foreach (var stable in gameworld.Stables ?? Enumerable.Empty<IStable>())
		{
			yield return stable;
		}

		foreach (var hospital in gameworld.Hospitals ?? Enumerable.Empty<IHospital>())
		{
			yield return hospital;
		}

		foreach (var clan in (gameworld.Clans ?? Enumerable.Empty<IClan>())
		         .Where(x => !x.IsTemplate))
		{
			yield return clan;
		}

		foreach (var hotel in (gameworld.Properties ?? Enumerable.Empty<IProperty>())
		                  .Select(x => x.ExistingHotel)
		                  .Where(x => x is not null)
		                  .Cast<IHotel>())
		{
			yield return hotel;
		}
	}
}
