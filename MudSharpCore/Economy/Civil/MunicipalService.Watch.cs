#nullable enable
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public MunicipalWatchPolicy? Watch { get; init; }
}

internal sealed record MunicipalWatchPolicy
{
	public long AuthorityId { get; init; }
	public long[] Routes { get; init; } = [];
	public long AppointmentId { get; init; }
	public long ChiefAppointmentId { get; init; }
	public long IntakeId { get; init; }
	public string[] OfficerKeys { get; init; } = [];
	public string[][] Coverage { get; init; } = [];
	public int ShiftSeconds { get; init; } = 10800;
	public int PatrolSize { get; init; } = 2;
	public bool Enabled { get; init; }
}

internal sealed record MunicipalWatchReturn(string Day, long Seconds, long Officer, long ReceivedBy,
	string Activity, int PermanentStaff, int ActivePatrols, string Report);

internal sealed record MunicipalMuster(bool Enabled, long Officer, string Date);

internal static partial class MunicipalService
{
	private const string MusterKind = "MunicipalMuster";

	private static bool Mustering(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).Get<MunicipalMuster>(office.ZoneId, MusterKind, RegisterKey)?.Enabled ??
		office.Watch?.Enabled == true;

	internal static bool StaffWalk(ICharacter actor, IRoom? destination)
	{
		if (destination is null || actor.Location is null || actor.Movement is not null || !actor.State.IsAble() ||
		    actor.Combat is not null || actor.IsPlayerCharacter || actor.State.IsInStatis()) return false;
		if (actor.Location == destination) return true;

		bool Traversable(IRoomExit exit) =>
			exit.Destination.Zone == destination.Zone && (exit.Exit.Door?.IsOpen == false
				? PathingAIBase.CanPlanDoor(actor, exit, false)
				: actor.CanCross(exit).Success && actor.CanMoveForPathPlanning(exit));

		var step = actor.PathBetween(destination, 32, Traversable).FirstOrDefault();
		if (step is null) return false;
		if (step.Exit.Door is { IsOpen: false } door)
		{
			if (!actor.Body.CanOpen(door)) return false;
			actor.Body.Open(door, null!, null!);
			if (!door.IsOpen) return false;
		}

		if (actor.CanCross(step).Success) actor.Move(step);
		return actor.Location == destination && actor.Movement is null;
	}

	internal static int WatchStart(int count, int size, int interval, long seconds) =>
		count <= 0 ? 0 : (int)(Math.Max(seconds, 0) / Math.Max(1, interval) % count * Math.Max(1, size) % count);

	private static ICharacter[] WatchMembers(IFuturemud world, Municipality office, ILegalAuthority law)
	{
		var policy = office.Watch!;
		return policy.OfficerKeys.Select(key => world.NPCs.Get(office.StaffIds.GetValueOrDefault(key)))
			.OfType<ICharacter>()
			.Where(x => x is INPC npc && npc.AIs.Any(ai => ai is EnforcerAI) &&
			            Officer(x, policy.AppointmentId) && law.GetEnforcementAuthority(x) is not null)
			.DistinctBy(x => x.Id).ToArray();
	}

	private static void WatchPulse(IFuturemud world, Municipality office)
	{
		if (office.Watch is not { PatrolSize: > 0 } policy ||
		    world.LegalAuthorities.Get(policy.AuthorityId) is not { } law) return;
		var routes = law.PatrolRoutes.Where(x => policy.Routes.Contains(x.Id)).ToList();
		var officers = WatchMembers(world, office, law);
		var intake = world.Rooms.Get(policy.IntakeId);
		var watch = Mustering(world, office);
		var covered = policy.Coverage.All(group => group.Any(key => AtPost(world, office, key) is not null));
		var receiver = AtPost(world, office, "Chief");
		if (receiver is null || receiver.Location != intake || !Officer(receiver, policy.ChiefAppointmentId) ||
		    law.GetEnforcementAuthority(receiver) is null)
		{
			receiver = officers.Where(PatrolController.IsAvailableForDispatch)
				.OrderByDescending(x => x.Location == intake).ThenBy(x => x.Id).FirstOrDefault();
			if (receiver is not null && receiver.Location != intake) StaffWalk(receiver, intake);
		}

		var enabled = watch && intake is not null && receiver?.Location == intake && covered &&
		              routes.Count > 0 && routes.Count == policy.Routes.Distinct().Count();
		var walking = law.Patrols.Where(p => routes.Contains(p.PatrolRoute)).ToList();
		var reserved = walking.SelectMany(x => x.PatrolMembers).Select(x => x.Id).ToHashSet();
		var start = WatchStart(officers.Length, policy.PatrolSize, policy.ShiftSeconds, Seconds(world, office));
		var available = officers.Skip(start).Concat(officers.Take(start))
			.Where(x => x != receiver && PatrolController.IsAvailableForDispatch(x))
			.Take(enabled && walking.Count == 0 ? policy.PatrolSize : 0).ToList();

		foreach (var officer in officers)
		{
			if (reserved.Contains(officer.Id) || !PatrolController.IsAvailableForDispatch(officer)) continue;
			if (available.Contains(officer))
			{
				if (!officer.AffectedBy<EnforcerEffect>(law))
					officer.AddEffect(new EnforcerEffect(officer, law));
			}
			else
			{
				if (officer.AffectedBy<EnforcerEffect>(law))
					officer.RemoveAllEffects<EnforcerEffect>(e => e.LegalAuthority == law);
				if (officer != receiver && officer.Location != law.EnforcerStowingLocation)
					StaffWalk(officer, law.EnforcerStowingLocation);
			}
		}

		// Never strand someone in custody to rotate a shift. Active patrols return normally.
		foreach (var route in routes)
		{
			var ready = enabled && (walking.Count > 0 || available.Count == policy.PatrolSize);
			if (route.IsReady != ready) route.SetReady(ready);
		}

	}


	internal static void RecordWatchHandover(ICharacter officer, ICharacter receiver, ICharacter prisoner,
		ILegalAuthority authority)
	{
		var world = officer.Gameworld;
		var office = JusticeOffice(world, authority.Id);
		if (office?.Watch is not { } policy || policy.AuthorityId != authority.Id ||
		    receiver.Location?.Id != policy.IntakeId || officer.Location != receiver.Location ||
		    JusticeCustody(world, office, JusticeIdentity(prisoner)) is not { State: "Remand" } custody ||
		    RemandedInstance([prisoner], custody) is null ||
		    !prisoner.AffectedBy<AwaitingSentencing>(authority)) return;
		foreach (var person in new[] { officer, receiver }.Where(x => x.IsPlayerCharacter && !x.IsGuest))
		{
			if (CouncilOnLeave(world, office, JusticeIdentity(person))) continue;
			Credit(person, office, "handover", !Officer(person, policy.AppointmentId));
		}
	}

	private static bool FileWatchReport(ICharacter actor, Municipality office, MunicipalWatchPolicy policy,
		ILegalAuthority authority, string action, string body)
	{
		var world = actor.Gameworld;
		var id = JusticeIdentity(actor);
		var captain = action == "muster";
		var supervisor = AtPost(world, office, captain ? "Deputy" : "Chief");
		var appointment = captain ? office.Council?.Roles.GetValueOrDefault("militia-captain")?.AppointmentId ?? 0 :
			policy.AppointmentId;
		if (!actor.IsPlayerCharacter || actor.IsGuest || supervisor is null || actor.Location != supervisor.Location ||
		    actor.RoomLayer != supervisor.RoomLayer || !Officer(actor, appointment) || CouncilOnLeave(world, office, id) ||
		    (!captain && (actor.Location.Id != policy.IntakeId || !Mustering(world, office))) ||
		    !actor.CanSee(supervisor))
		{
			actor.OutputHandler.Send(captain
				? "The commissioned captain can lodge the militia return with the communal deputy."
				: "A serving bailiff may inspect the watch at the receiving office with the Chief.");
			return false;
		}

		var day = Date(world, office).Date.GetRoundtripString();
		var activity = captain ? "command" : "watch-service";
		if (RecordFor(world, office, id)?.Activities.GetValueOrDefault(activity)?.Contains(day) == true)
		{
			actor.OutputHandler.Send("Your return is already recorded for today.");
			return false;
		}
		if (body.Length is < 10 or > 500)
		{
			actor.OutputHandler.Send($"Use municipal watch {action} <duty report of 10 to 500 characters>.");
			return false;
		}
		var record = new MunicipalWatchReturn(day, Seconds(world, office), id, supervisor.Id, activity,
			WatchMembers(world, office, authority).Length,
			authority.Patrols.Count(x => policy.Routes.Contains(x.PatrolRoute.Id)), body);
		CivilRegistry.For(world).Put(office.ZoneId, "MunicipalWatchReturn", $"{id}:{record.Seconds}", record);
		Credit(actor, office, activity);
		actor.OutputHandler.Send("Your signed duty return has been filed.");
		return true;
	}

	internal static bool LocalWatchRoll(ICharacter actor, string action)
	{
		if (actor is INPC || !actor.IsAdministrator() || !actor.State.IsAble() || actor.State.IsInStatis() ||
		    actor.Combat is not null || actor.Location is null || action is not ("on" or "off" or "status"))
			return false;
		var office = Offices(actor.Gameworld).FirstOrDefault(x => x.Watch?.IntakeId == actor.Location.Id);
		if (office?.Watch is null || actor.Gameworld.LegalAuthorities.Get(office.Watch.AuthorityId) is null)
			return false;
		WatchCommand(actor, office, new StringStack(action));
		return true;
	}

	private static void WatchCommand(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		if (office.Watch is not { } policy || world.LegalAuthorities.Get(policy.AuthorityId) is not { } law)
		{
			actor.OutputHandler.Send("There is no civil watch here.");
			return;
		}

		var action = args.PopForSwitch();
		if (action is "muster" or "inspect")
		{
			if (!FileWatchReport(actor, office, policy, law, action, args.SafeRemainingArgument.Trim())) return;
		}
		else if (action is "on" or "off" && args.IsFinished)
		{
			if (!actor.IsAdministrator() || actor.Location.Id != policy.IntakeId)
			{
				actor.OutputHandler.Send("Only staff at the receiving office can change the muster.");
				return;
			}

			CivilRegistry.For(world).Put(office.ZoneId, MusterKind, RegisterKey,
				new MunicipalMuster(action == "on", actor.Id, Date(world, office).GetDateTimeString()));
			WatchPulse(world, office);
		}
		else if (action is not ("" or "status") || !args.IsFinished)
		{
			actor.OutputHandler.Send("Use municipal watch status. Staff at the intake desk can order on or off.");
			return;
		}

		var officers = WatchMembers(world, office, law);
		var ready = law.PatrolRoutes.Count(x => policy.Routes.Contains(x.Id) && x.IsReady);
		var count = law.Patrols.Count(x => policy.Routes.Contains(x.PatrolRoute.Id));
		var text = Mustering(world, office) ? "The watch has been called." : "The watch is standing down.";
		actor.OutputHandler.Send($"{text} {officers.Length.ToString("N0", actor)} permanent bailiffs on the roll, " +
			$"{ready.ToString("N0", actor)} circuits ready, {count.ToString("N0", actor)} out. " +
			$"Bring reports and lawful handovers to {world.Rooms.Get(policy.IntakeId)?.Name.ColourName()}.");
	}
}
