#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Commands.Trees;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.GameItems;
using MudSharp.Models;

namespace MudSharp.Commands.Modules;

internal static class SecurityBuilder
{
	private const string Help = @"#3security site list|new <name>|show <id>#0
#3security site employer <id> <host type> <host id> <principal here|none>#0
#3security site property <id> <property id|none>#0
#3security site entry <id> <street room id> private|public#0 - stand just inside the door
#3security site hours <id> <calendar> <opening hour> <closing hour>#0 - equal hours cover all day
#3security site introductions <id> <prog|none>#0 - boolean (guest), for introductions and vouching
#3security site willing <id> <prog|none>#0 - boolean (worker, target, response text)
#3security site orders <id> civil|[escort] [defend] [injure] [kill] [lethaldefence]#0
#3security site post <id> <name> door|floor|patrol|table|response|keeper [table item here]#0 - set station here
#3security site profile <id> <post> required|optional <orders as above>#0
#3security site route <id> <post> <room ids in order|none>#0 - patrol circuit or one inward door destination
#3security site job <id> <post> <Job number|none>#0 - reserves the listing for local applications
#3security site worker <id> <post> <NPC here|any|off>#0 - a contracted worker with CanStandWatch. Name the keeper individually.
#3security site deletepost <id> <post>#0
#3security site enable|disable <id>#0
Disable before editing. Use quoted names for posts containing spaces. Orders on both the post and site are required.
Injury, killing and lethal defence also require a willingness prog. Staff retain ordinary civil and criminal liability.";

	private sealed class InvalidSite(string message) : Exception(message);

	internal static SecurityPost? GetByIdOrNameForWatch(this IEnumerable<SecurityPost> posts, string key) =>
		long.TryParse(key, out var id)
			? posts.FirstOrDefault(x => x.Id == id)
			: posts.FirstOrDefault(x => x.Name.EqualTo(key));

	private static string Name(string name, int length)
	{
		if (string.IsNullOrWhiteSpace(name) || name.Length > length || name.Any(char.IsControl) ||
		    name.Contains('#') || long.TryParse(name, out _))
			throw new InvalidSite($"Supply a plain, non-numeric name of up to {length} characters.");
		return name;
	}

	internal static bool TryOrders(StringStack input, out FacilityOrders orders)
	{
		orders = FacilityOrders.Civil;
		if (input.IsFinished) return false;
		while (!input.IsFinished)
		{
			var token = input.PopSpeech();
			if (!Enum.TryParse<FacilityOrders>(token, true, out var value) ||
			    !token.EqualTo(value.ToString()) || !Enum.IsDefined(value)) return false;
			if (value == FacilityOrders.Civil) return input.IsFinished && orders == FacilityOrders.Civil;
			orders |= value;
		}
		return true;
	}

	internal static void Execute(ICharacter actor, StringStack input)
	{
		if (!actor.IsAdministrator())
		{
			actor.OutputHandler.Send("Only game staff may configure a facility.");
			return;
		}

		try
		{
			actor.OutputHandler.Send(Edit(actor, input));
		}
		catch (InvalidSite error)
		{
			actor.OutputHandler.Send(error.Message.ColourError());
		}
		catch (DbUpdateException)
		{
			actor.OutputHandler.Send("The facility could not be saved. Check for conflicting edits and duplicate names.");
		}
	}

	private static string Edit(ICharacter actor, StringStack input)
	{
		var service = FacilitySecurity.For(actor.Gameworld);
		var world = actor.Gameworld;
		var verb = input.PopSpeech().ToLowerInvariant();
		if (verb is "help" or "") return Help.SubstituteANSIColour();
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var database = new FMDB();
		var db = FMDB.Context;
		var sites = db.SecuritySites;
		if (verb == "list")
		{
			var entries = sites.AsNoTracking().OrderBy(x => x.Id).ToList();
			return entries.Count == 0 ? "There are no facilities." : entries.Select(x =>
				$"#{x.Id.ToString("0", actor)} {x.Name.ColourName()} enabled {x.Enabled.ToColouredString()}").ListToLines();
		}
		if (verb == "new")
		{
			var name = Name(input.SafeRemainingArgument, 160);
			if (sites.Any(x => x.Name == name)) return "A facility already has that name.";
			var created = sites.Add(new SecuritySite { Name = name }).Entity;
			db.SaveChanges();
			return $"Created disabled facility #{created.Id.ToString("0", actor)} {name.ColourName()}.";
		}
		if (!long.TryParse(input.PopSpeech(), out var id) ||
		    sites.Include(x => x.Posts).SingleOrDefault(x => x.Id == id) is not { } site)
			return "Specify a facility number. See security site list.";
		if (verb == "show") return Show(actor, site, service);
		if (site.Enabled && verb != "disable") return "Disable the facility before editing it.";
		SecurityPost ReadPost() => site.Posts.GetByIdOrNameForWatch(input.PopSpeech()) ??
			throw new InvalidSite("Supply a post name or number at that facility.");
		switch (verb)
		{
			case "employer":
				if (!Enum.TryParse<EmploymentHostType>(input.PopSpeech(), true, out var type) ||
				    !long.TryParse(input.PopSpeech(), out var employer) ||
				    !EmploymentHostDiscovery.LoadedHosts(world).Any(x => x.Id == employer && x.EmploymentHostType == type))
					return $"Choose a loaded employer by type and number. Types include {Enum.GetNames<EmploymentHostType>().ListToString()}.";
				site.HostType = (int)type;
				site.HostId = employer;
				var name = input.PopSpeech();
				if (name.EqualTo("none")) site.PrincipalId = null;
				else if (actor.TargetActor(name) is { } principal && FacilitySecurity.Id(principal) > 0)
					site.PrincipalId = FacilitySecurity.Id(principal);
				else return "Designate a proprietor here, or none.";
				break;
			case "property":
				var property = input.PopSpeech();
				if (property.EqualTo("none")) site.PropertyId = null;
				else if (long.TryParse(property, out var propertyId) && world.Properties.Get(propertyId) is not null)
					site.PropertyId = propertyId;
				else return "Choose a property number, or none.";
				break;
			case "entry":
				var street = input.PopSpeech();
				var policy = input.PopSpeech().ToLowerInvariant();
				if (!long.TryParse(street, out var outside) || policy is not ("private" or "public") ||
				    !actor.Location.ExitsFor(actor).Any(x => x.Destination.Id == outside && !x.IsFallExit && !x.IsClimbExit))
					return "Supply an adjacent public room number, then private or public.";
				site.EntranceId = actor.Location.Id;
				site.StreetId = outside;
				site.InvitationOnly = policy == "private";
				break;
			case "hours":
				var calendar = world.Calendars.GetByIdOrName(input.PopSpeech());
				if (calendar is null || !int.TryParse(input.PopSpeech(), out var opens) ||
				    !int.TryParse(input.PopSpeech(), out var closes) || opens < 0 || closes < 0 ||
				    opens >= calendar.FeedClock.HoursPerDay || closes >= calendar.FeedClock.HoursPerDay)
					return "Choose a calendar and two valid hours.";
				site.CalendarId = calendar.Id;
				site.Opens = opens;
				site.Closes = closes;
				break;
			case "introductions":
			case "willing":
				var token = input.PopSpeech();
				long? prog = null;
				if (!token.EqualTo("none"))
				{
					List<ProgVariableTypes[]> signatures = verb == "introductions"
						? [[ProgVariableTypes.Character]]
						: [[ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Text]];
					prog = new ProgLookupFromBuilderInput(actor, token, ProgVariableTypes.Boolean, signatures).LookupProg()?.Id;
					if (prog is null) return "No matching program was selected.";
				}
				if (verb == "willing") site.ConsentProgId = prog;
				else site.AdmissionProgId = prog;
				break;
			case "orders":
				if (!TryOrders(input, out var orders)) return "Choose civil alone or a list of permitted orders.";
				site.Orders = (int)orders;
				break;
			case "post":
				var title = Name(input.PopSpeech(), 80);
				if (!Enum.TryParse<FacilityDuty>(input.PopSpeech(), true, out var duty) || !Enum.IsDefined(duty))
					return "Specify door, floor, patrol, table, response or keeper.";
				var post = site.Posts.GetByIdOrNameForWatch(title);
				if (post is null)
				{
					post = new SecurityPost { Name = title, Site = site };
					site.Posts.Add(post);
				}
				if (post.Duty != (int)duty)
				{
					post.Route = "";
					post.Orders = 0;
				}
				post.Duty = (int)duty;
				post.RoomId = actor.Location.Id;
				post.SurfaceId = null;
				if (duty is FacilityDuty.Table or FacilityDuty.Keeper)
				{
					var surface = actor.TargetLocalItem(input.PopSpeech());
					if (surface?.IsItemType<ITable>() != true || surface.Location != actor.Location ||
					    !actor.ColocatedWith(surface)) return "Which table here?";
					post.SurfaceId = surface.Id;
				}
				break;
			case "profile":
				var profile = ReadPost();
				var requirement = input.PopSpeech().ToLowerInvariant();
				if (requirement is not ("required" or "optional") || !TryOrders(input, out var allowed))
					return "Specify required or optional followed by standing orders.";
				profile.Required = requirement == "required";
				profile.Orders = (int)allowed;
				break;
			case "route":
				var patrol = ReadPost();
				var path = new List<long>();
				if (input.PeekSpeech().EqualTo("none")) input.PopSpeech();
				else while (!input.IsFinished)
				{
					if (!long.TryParse(input.PopSpeech(), out var room) || world.Rooms.Get(room) is null ||
					    path.Count >= 32) return "Specify at most 32 room numbers or none.";
					path.Add(room);
				}
				if (path.Count > 0 && (FacilityDuty)patrol.Duty != FacilityDuty.Patrol &&
				    (path.Count > 1 || (FacilityDuty)patrol.Duty != FacilityDuty.Door))
					return "Only a patrol or a single inward door exit takes a route.";
				patrol.Route = string.Join(" ", path);
				break;
			case "job":
				var staff = ReadPost();
				var listing = input.PopSpeech();
				if (listing.EqualTo("none")) staff.JobListingId = null;
				else if (long.TryParse(listing, out var number) && world.JobListings.Get(number) is { IsArchived: false } job &&
				         service.Employer(site) is { } owner && SameEmployer(job.Employer, owner) &&
				         !db.SecurityPosts.Any(x => x.SiteId != site.Id && x.JobListingId == number))
					staff.JobListingId = number;
				else return "Choose an active listing from this employer that is not reserved elsewhere.";
				break;
			case "worker":
				SetWorker(actor, service, site, ReadPost(), input);
				break;
			case "deletepost":
				var deleted = ReadPost();
				db.SecurityPosts.Remove(deleted);
				break;
			case "enable":
				if (Validate(actor, site, service) is { } error) return error;
				site.Enabled = true;
				break;
			case "disable":
				site.Enabled = false;
				break;
			default:
				return Help.SubstituteANSIColour();
		}
		if (!input.IsFinished) return "Unexpected extra input. See security site help.";
		site.Version++;
		db.SaveChanges();
		service.Reload();
		return $"Updated {site.Name.ColourName()} to revision {site.Version.ToString("N0", actor).ColourValue()}.";
	}

	private static bool SameEmployer(IFrameworkItem item, IEmploymentHost host) =>
		item.Id == host.Id && item.FrameworkItemType.EqualTo(host.FrameworkItemType);

	private static string? Validate(ICharacter actor, SecuritySite site, FacilitySecurity service)
	{
		var world = actor.Gameworld;
		if (service.Employer(site) is not { } employer || !service.Controls(site))
			return "Check the employer and the property title or lease.";
		if (site.CalendarId is not { } calendar || world.Calendars.Get(calendar) is null)
			return "Choose a calendar and hours first.";
		if (site.EntranceId is not { } inside || site.StreetId is not { } street ||
		    world.Rooms.Get(inside) is not { } entrance || !entrance.ExitsFor(actor).Any(x =>
			    x.Destination.Id == street && !x.IsClimbExit && !x.IsFallExit))
			return "Set an entrance with an adjacent public exit.";
		if (site.Posts.Count == 0 || site.Posts.Any(p => p.RoomId is null))
			return "Give every post a physical station. At least one is required.";
		if (site.InvitationOnly && !site.Posts.Any(p => FacilitySecurity.Is(p, FacilityDuty.Door) && p.RoomId == inside))
			return "A private facility requires a door post at the entrance.";
		if (((FacilityOrders)site.Orders & (FacilityOrders.Injure | FacilityOrders.Kill | FacilityOrders.LethalDefence)) != 0 &&
		    (site.ConsentProgId is not { } consent || world.FutureProgs.Get(consent) is null))
			return "These standing orders require an explicit willingness program.";
		var rooms = FacilitySecurity.Rooms(site).ToHashSet();
		if (rooms.Contains(street) || rooms.Any(r => world.Rooms.Get(r) is not { } room ||
			    service.Local(room).Any(s => s.Id != site.Id && s.StreetId != r)))
			return "Stations and routes must stay inside a single facility and off the public boundary.";
		if (site.PropertyId is { } property && (world.Properties.Get(property) is not { } premises ||
			    !rooms.IsSubsetOf(premises.PropertyLocations.Select(r => r.Id))))
			return "A station or route falls outside the property.";

		// Check physical layout, independently of the current state of doors and travellers.
		if (!CanReachEntrance(inside, rooms, actor))
			return "Connect every duty room to the entrance without falls or climbs.";
		foreach (var post in site.Posts)
		{
			if (post.JobListingId is { } id && (world.JobListings.Get(id) is not { IsArchived: false } job ||
			    !SameEmployer(job.Employer, employer))) return $"Check the employer and Job for {post.Name}.";
			if (post.WorkerId is { } worker && !employer.ActiveEmploymentContracts().Any(x =>
				    FacilitySecurity.Id(x.Employee) == worker)) return $"Check the contract for {post.Name}.";
			if (FacilitySecurity.Is(post, FacilityDuty.Keeper) && post.AcceptWorkers && post.WorkerId is null)
				return $"Assign a named keeper to {post.Name}, or turn worker assignments off.";
			if (post.SurfaceId is { } surface && (world.Items.Get(surface) is not { } item ||
			    item.Location?.Id != post.RoomId || !item.IsItemType<ITable>())) return $"Check the table at {post.Name}.";
			if (FacilitySecurity.Is(post, FacilityDuty.Patrol) && !FacilitySecurity.Route(post).Any())
				return $"Give {post.Name} a patrol route.";
			if (FacilitySecurity.Is(post, FacilityDuty.Door))
			{
				var side = FacilitySecurity.Route(post).FirstOrDefault();
				var ways = world.Rooms.Get(post.RoomId!.Value)!.ExitsFor(actor)
					.Where(x => rooms.Contains(x.Destination.Id) && (side == 0 || x.Destination.Id == side)).ToList();
				if (ways.Count != 1 && (site.InvitationOnly || side > 0 || ways.Count > 1))
					return $"Specify a single inward destination for {post.Name}.";
			}
		}
		return null;
	}

	private static bool CanReachEntrance(long entrance, HashSet<long> rooms, ICharacter actor)
	{
		var reached = new HashSet<long> { entrance };
		while (reached.Count < rooms.Count)
		{
			var before = reached.Count;
			foreach (var id in rooms.Except(reached).ToList())
			{
				if (actor.Gameworld.Rooms.Get(id)?.ExitsFor(actor).Any(x => reached.Contains(x.Destination.Id) &&
				    !x.IsClimbExit && !x.IsFallExit) == true) reached.Add(id);
			}
			if (before == reached.Count) return false;
		}
		return true;
	}

	private static void SetWorker(ICharacter actor, FacilitySecurity service, SecuritySite site,
		SecurityPost post, StringStack input)
	{
		var target = input.PopSpeech();
		if (target.EqualTo("any") || target.EqualTo("off"))
		{
			if (target.EqualTo("any") && FacilitySecurity.Is(post, FacilityDuty.Keeper))
				throw new InvalidSite("A keeper accepts personal liability. Choose a specific employee or off.");
			post.WorkerId = null;
			post.AcceptWorkers = target.EqualTo("any");
			return;
		}
		if (actor.TargetActor(target) is not { IsPlayerCharacter: false } worker || !actor.ColocatedWith(worker) ||
		    service.Employer(site) is not { } employer || !employer.ActiveEmploymentContracts().Any(x =>
			    x.Employee == worker) || !FacilitySecurity.Capable(worker))
			throw new InvalidSite("Choose a contracted worker here with watch duty enabled, any, or off.");
		post.WorkerId = FacilitySecurity.Id(worker);
		post.AcceptWorkers = true;
	}

	internal static string Assign(ICharacter actor, SecuritySite site, SecurityPost post, StringStack input)
	{
		var service = FacilitySecurity.For(actor.Gameworld);
		if (!service.CanManage(site, actor)) return "Only a local manager can make this assignment.";
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var row = FMDB.Context.SecurityPosts.SingleOrDefault(x => x.Id == post.Id && x.Site.Version == site.Version);
		if (row is null) return "The roster has changed. Review the new roster first.";
		try
		{
			SetWorker(actor, service, site, row, input);
			if (!input.IsFinished) return "Provide just one assignment.";
			FMDB.Context.SaveChanges();
			post.WorkerId = row.WorkerId;
			post.AcceptWorkers = row.AcceptWorkers;
			return $"You change the assignment for {post.Name.ColourName()}.";
		}
		catch (InvalidSite error)
		{
			return error.Message;
		}
	}

	private static string Show(ICharacter actor, SecuritySite site, FacilitySecurity service)
	{
		string N(long? value) => value?.ToString("0", actor).ColourValue() ?? "none";
		var text = new StringBuilder();
		text.AppendLine($"#{N(site.Id)} {site.Name.ColourName()} v{N(site.Version)} enabled {site.Enabled.ToColouredString()}");
		text.AppendLine($"Employer {((EmploymentHostType)site.HostType).DescribeEnum().ColourName()} #{N(site.HostId)}, principal #{N(site.PrincipalId)}, property #{N(site.PropertyId)}");
		text.AppendLine($"Calendar #{N(site.CalendarId)}, {N(site.Opens)} to {N(site.Closes)}, open {service.Shift(site).Open.ToColouredString()}");
		text.AppendLine($"Entry #{N(site.EntranceId)}, public boundary #{N(site.StreetId)}, invitation only {site.InvitationOnly.ToColouredString()}");
		text.AppendLine($"Orders {((FacilityOrders)site.Orders).DescribeEnum()}, willingness prog #{N(site.ConsentProgId)}, introduction prog #{N(site.AdmissionProgId)}");
		foreach (var post in site.Posts)
		{
			var worker = post.AcceptWorkers ? post.WorkerId is null ? "any" : N(post.WorkerId) : "off";
			text.AppendLine($"#{N(post.Id)} {post.Name.ColourName()} ({((FacilityDuty)post.Duty).DescribeEnum()}) at #{N(post.RoomId)}, table #{N(post.SurfaceId)}, " +
				$"required {post.Required.ToColouredString()}, orders {((FacilityOrders)post.Orders).DescribeEnum()}, " +
				$"worker {worker}, Job #{N(post.JobListingId)}, covered {(site.Enabled && service.Covered(post)).ToColouredString()}, route {post.Route}.");
		}
		return text.ToString();
	}
}
