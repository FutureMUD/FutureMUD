#nullable enable

using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.GameItems.Cards;
using MudSharp.Models;

namespace MudSharp.Economy.Employment;

/// <summary>World-thread registry. Entries exist only for configured sites. A scheduled worker never
/// counts as coverage until the worker actually arrives and takes the post.</summary>
internal sealed partial class FacilitySecurity(IFuturemud world)
{
	private static readonly ConditionalWeakTable<IFuturemud, FacilitySecurity> Worlds = new();
	internal static FacilitySecurity For(IFuturemud game) => Worlds.GetValue(game, w => new FacilitySecurity(w));
	private readonly Dictionary<long, SecuritySite> _sites = [];
	private readonly Dictionary<long, SecurityPost> _posts = [];
	private readonly Dictionary<long, Watch> _watch = [];
	private readonly HashSet<long> _privateJobs = [];
	private readonly Dictionary<long, List<SecuritySite>> _rooms = [];
	private readonly List<SecurityRecord> _passes = [];

	internal static long Id(ICharacter person) => GameLedger.Identity(person);
	internal static bool Able(ICharacter person) =>
		person.State.IsAble() && !person.State.IsInStatis() && CardSession.Connected(person);
	internal static bool Free(ICharacter person) => Able(person) && person.Combat is null && person.Movement is null;
	internal static bool At(ICharacter person, long? room) => person.Location?.Id == room && room is > 0;
	internal static bool Is(SecurityPost post, FacilityDuty duty) => post.Duty == (int)duty;
	internal static bool IsPrincipal(SecuritySite site, ICharacter person) => site.PrincipalId == Id(person);
	internal static bool IsJob(IActiveJob job, SecurityPost post) =>
		job.Listing.Id == post.JobListingId && GamingDuty.JobCurrent(job);

	internal void Reload()
	{
		using var scope = new FMDB();
		var db = FMDB.Context;
		var sites = db.SecuritySites.AsNoTrackingWithIdentityResolution().Include(x => x.Posts).ToList();
		var now = RuntimeClock.UtcNow;
		_passes.Clear();
		_passes.AddRange(db.SecurityRecords.AsNoTracking().Where(x => x.ExpiresAt > now));
		_sites.Clear();
		_posts.Clear();
		_rooms.Clear();
		_privateJobs.Clear();
		foreach (var site in sites)
		{
			foreach (var post in site.Posts)
			{
				if (post.JobListingId is { } job) _privateJobs.Add(job);
			}

			if (!site.Enabled) continue;
			_sites.Add(site.Id, site);
			foreach (var post in site.Posts) _posts.Add(post.Id, post);
			foreach (var room in Rooms(site).Append(site.StreetId ?? 0).Where(x => x > 0).Distinct())
			{
				if (!_rooms.TryGetValue(room, out var list)) _rooms[room] = list = [];
				list.Add(site);
			}
		}

		foreach (var duty in _watch.Values.ToArray())
		{
			if (!_posts.TryGetValue(duty.PostId, out var current) || current.Site.Version != duty.Site.Version)
			{
				Release(duty, "The duty roster changed.");
			}
		}

		world.HeartbeatManager.FuzzyFiveSecondHeartbeat -= Heartbeat;
		foreach (var site in _sites.Values)
		{
			if (Employer(site) is { } employer) _hosts.Add(employer);
		}

		if (_sites.Count > 0 || _hosts.Count > 0 || _withdrawals.Count > 0)
		{
			world.HeartbeatManager.FuzzyFiveSecondHeartbeat += Heartbeat;
		}
	}

	internal static IEnumerable<long> Route(SecurityPost post) => post.Route.Split(' ', StringSplitOptions.RemoveEmptyEntries)
		.Select(x => long.TryParse(x, out var id) ? id : 0L).Where(x => x > 0);
	internal static IEnumerable<long> Rooms(SecuritySite site) => site.Posts
		.SelectMany(x => Route(x).Append(x.RoomId ?? 0)).Append(site.EntranceId ?? 0).Where(x => x > 0).Distinct();
	internal IEnumerable<SecuritySite> Local(IRoom? room) =>
		room is not null && _rooms.TryGetValue(room.Id, out var sites) ? sites : [];
	internal bool PrivateJob(long listing) => _privateJobs.Contains(listing);
	internal SecurityPost? Post(long id) => _posts.GetValueOrDefault(id);
	internal GamingShift Shift(SecuritySite site) =>
		site.Enabled ? GamingShift.Current(world, site.CalendarId, site.Opens, site.Closes) : default;

	internal IEmploymentHost? Employer(SecuritySite site)
	{
		if (site.HostId is not { } id) return null;
		var existing = _hosts.FirstOrDefault(x => x.Id == id && (int)x.EmploymentHostType == site.HostType);
		if (existing is not null && EmploymentHostDiscovery.IsLoaded(world, existing)) return existing;
		return EmploymentHostDiscovery.LoadedHosts(world).FirstOrDefault(x => x.Id == id && (int)x.EmploymentHostType == site.HostType);
	}

	// A designation made by staff is bounded by the actual lease or title. No residual access after transfer.
	internal bool Controls(SecuritySite site)
	{
		if (site.PropertyId is not { } propertyId) return true;
		if (world.Properties.Get(propertyId) is not { } property) return false;
		bool Matches(IFrameworkItem? holder) => holder is ICharacter principal && IsPrincipal(site, principal) ||
			holder is IEmploymentHost host && host.Id == site.HostId && (int)host.EmploymentHostType == site.HostType;
		return property.Lease is { } lease ? Matches(lease.Leaseholder) : property.PropertyOwners.Any(x => Matches(x.Owner));
	}

	internal bool CanManage(SecuritySite site, ICharacter person) => person.IsAdministrator() ||
		Controls(site) && (IsPrincipal(site, person) ||
		                   Employer(site)?.Employment.HasAuthority(person, EmploymentAuthority.AssignTasks) == true);

	internal bool CurrentEmployer(SecuritySite stored) =>
		_sites.TryGetValue(stored.Id, out var site) && SameMandate(stored, site);

	// The employing host and the owner of its spending ledger can be different entities.
	// In particular, hotels spend the cash of their property.
	internal static bool SameMandate(SecuritySite stored, SecuritySite site) =>
		stored.Enabled && site.Enabled && stored.Id == site.Id && stored.Version == site.Version &&
		stored.HostType == site.HostType && stored.HostId == site.HostId &&
		stored.PrincipalId == site.PrincipalId && stored.PropertyId == site.PropertyId;

	internal bool CanOperate(GamingOperation op) =>
		op.Professional && op.SecuritySiteId is { } id && _sites.TryGetValue(id, out var site) &&
		site.PropertyId == op.PropertyId && Controls(site) && Employer(site) is { } host &&
		op.CurrencyId is { } currencyId && world.Currencies.Get(currencyId) is { } currency &&
		EmploymentFinanceService.VirtualCashPayee(host, currency) is not null &&
		StakeTerms.ValidAmount(op.HouseFee, GameLedger.SmallestCoin(currency), 1) &&
		site.Posts.Any(p => Is(p, FacilityDuty.Keeper) && p.RoomId == op.RoomId && p.SurfaceId == op.SurfaceId);

	internal bool TryKeep(long siteId, GamingOperation op, CardSession session, out ICharacter keeper,
		out HouseCharge charge)
	{
		keeper = null!;
		charge = null!;
		if (op.SecuritySiteId != siteId || !_sites.TryGetValue(siteId, out var site) ||
		    Shift(site) is not { Open: true } shift || !CanOperate(op) || Employer(site) is not { } employer ||
		    site.Posts.Any(p => p.Required && !Covered(p)) || session.Table.Seats.Any(s =>
			    session.Player(s.Number) is not { } guest || !MayPlay(siteId, guest))) return false;

		var post = site.Posts.FirstOrDefault(x => Is(x, FacilityDuty.Keeper) && x.SurfaceId == op.SurfaceId);
		if (post is null || Attendant(post) is not { } person ||
		    world.Currencies.Get(op.CurrencyId!.Value) is not { } currency ||
		    EmploymentFinanceService.VirtualCashPayee(employer, currency) is not { } payee ||
		    !Free(person) || !session.AtTable(person) || Playing(person) ||
		    !CardSession.CanObserve(person, person, session.Anchor) ||
		    op.KeeperId is { } assigned && Id(person) != assigned) return false;
		keeper = person;
		charge = new HouseCharge(site.Id, site.Version, shift.Window, payee.FrameworkItemType, payee.Id, op.HouseFee);
		return true;
	}

	internal bool MayPlay(long id, ICharacter guest) => _sites.TryGetValue(id, out var site) &&
		!IsPrincipal(site, guest) && DutyOf(guest) is null && !Excluded(site, guest) &&
		(!site.InvitationOnly || HasPass(site, guest));

	internal bool Covered(SecurityPost post) => Attendant(post) is not null;

	private static bool Playing(ICharacter person) => person.Location is not null &&
		CardSession.Nearby(person, true).Any(s => s.Seat(person) is not null);

	internal static bool OnWatch(ICharacter person) =>
		person.Gameworld is { } game && Worlds.TryGetValue(game, out var service) &&
		(service.DutyOf(person) is not null || !person.IsPlayerCharacter && service.Local(person.Location).Any(s =>
			IsPrincipal(s, person) && service.Shift(s).Open && service.Controls(s) &&
			s.Posts.Any(p => Is(p, FacilityDuty.Keeper) && At(person, p.RoomId))));

	internal ICharacter? Attendant(SecurityPost post)
	{
		if (_watch.TryGetValue(post.Id, out var watch) && watch.OnStation && Valid(watch)) return watch.Worker;
		// The designated NPC proprietor has a standing mandate at their own table. PCs must sign on.
		if (!Is(post, FacilityDuty.Keeper) || post.Site.PrincipalId is null || post.RoomId is not { } room ||
		    !Shift(post.Site).Open || !Controls(post.Site)) return null;
		return world.Rooms.Get(room)?.Characters.FirstOrDefault(x => !x.IsPlayerCharacter &&
			IsPrincipal(post.Site, x) && Free(x) && DutyOf(x) is null && !Playing(x));
	}

	internal bool CanWork(SecurityPost post, ICharacter employee, IEmploymentHost host)
	{
		if (!post.AcceptWorkers || post.WorkerId is { } worker && worker != Id(employee) ||
		    Is(post, FacilityDuty.Keeper) && post.WorkerId is null ||
		    post.Site.HostId != host.Id || post.Site.HostType != (int)host.EmploymentHostType ||
		    !Shift(post.Site).Open || !Controls(post.Site) || employee.IsPlayerCharacter) return false;
		var now = EmploymentClock.CurrentInstant(host);
		return host.ActiveEmploymentContracts().Any(x => Id(x.Employee) == Id(employee) && GamingDuty.OnDuty(x, now));
	}

	internal bool Eligible(SecurityPost post, ICharacter employee) =>
		IsPrincipal(post.Site, employee) ||
		(employee.IsPlayerCharacter
			? employee.ActiveJobs.Any(x => IsJob(x, post) && Id(x.Character) == Id(employee))
			: Employer(post.Site) is { } host && CanWork(post, employee, host));

	internal bool HasAccess(long propertyId, IRoom room, ICharacter person) =>
		Local(room).Any(s => s.PropertyId == propertyId && s.StreetId != room.Id && Controls(s) &&
			(IsPrincipal(s, person) || Shift(s).Open && (s.Posts.Any(p => Eligible(p, person)) ||
				s.EntranceId == room.Id && s.Posts.Any(p => Is(p, FacilityDuty.Door) && Covered(p)) ||
				!Excluded(s, person) && HasPass(s, person)) || Leaving(s, person, room)));

	internal static bool HasAccessIfLoaded(long propertyId, IRoom room, ICharacter person) =>
		person.Gameworld is { } game && Worlds.TryGetValue(game, out var service) &&
		service.HasAccess(propertyId, room, person);
}
