#nullable enable

using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.Models;
using MudSharp.PerceptionEngine.Outputs;
using MudSharp.PerceptionEngine.Parsers;

namespace MudSharp.Economy.Employment;

internal sealed partial class FacilitySecurity
{
	// Intent is never raised by a timer. A direct observation can justify ending service.
	// Only a separate local order can turn that observation into punitive force.
	internal static FacilityResponse Decide(FacilityIncident incident, FacilityOrders site, FacilityOrders post,
		FacilityResponse request, bool authorised, bool willing)
	{
		var policy = site & post;
		if (incident is FacilityIncident.Complaint or FacilityIncident.Suspicion or FacilityIncident.IrregularPack)
			return FacilityResponse.Observe;
		if (incident == FacilityIncident.Leave || !willing) return FacilityResponse.Warn;
		if (incident == FacilityIncident.Refusal)
			return policy.HasFlag(FacilityOrders.Escort) ? FacilityResponse.Escort : FacilityResponse.Warn;
		if (incident == FacilityIncident.ObservedHandling)
			return authorised && ((request == FacilityResponse.Injure && policy.HasFlag(FacilityOrders.Injure)) ||
			                      (request == FacilityResponse.Kill && policy.HasFlag(FacilityOrders.Kill)))
				? request : FacilityResponse.Warn;
		if (incident == FacilityIncident.ArmedAssault && policy.HasFlag(FacilityOrders.LethalDefence))
			return FacilityResponse.Kill;
		return incident is FacilityIncident.Assault or FacilityIncident.ArmedAssault && policy.HasFlag(FacilityOrders.Defend)
			? FacilityResponse.Defend : FacilityResponse.Warn;
	}

	private sealed record Notice(SecuritySite Site, ICharacter Issuer, ICharacter Guest, DateTime At,
		FacilityIncident Evidence, bool Served, bool Refused = false);
	private readonly List<Notice> _notices = [];
	private readonly Dictionary<(long Site, long Person), DateTime> _lastCall = [];

	// Resisting an escort can take several contested turns for the clinch and each limb.
	// This is a hard limit from the original call, never a trigger for more force.
	internal static TimeSpan ResponseLimit(FacilityResponse response) =>
		TimeSpan.FromMinutes(response == FacilityResponse.Escort ? 4 : 2);

	internal sealed class Intervention(ICharacter person, ICharacter caller, FacilityIncident incident,
		FacilityResponse response, DateTime until, IRoom origin)
	{
		internal ICharacter Target { get; } = person;
		internal ICharacter Caller { get; } = caller;
		internal FacilityIncident Incident { get; } = incident;
		internal FacilityResponse Response { get; } = response;
		internal IRoom Origin { get; } = origin;
		internal DateTime Until { get; } = until;
		internal bool Engaged { get; set; }
		internal bool Arrived { get; set; }
		internal bool Shoved { get; set; }
		internal bool UsingDrag { get; set; }
		internal CombatStrategyMode? PriorStrategy { get; set; }
	}

	private static bool Together(ICharacter a, ICharacter b) => a.Location is not null && a.Location == b.Location &&
		a.RoomLayer == b.RoomLayer && a.ColocatedWith(b);

	private static bool AtRisk(ICharacter guest) =>
		CardSession.Nearby(guest, true).Any(s => s.Seat(guest) is not null && s.Table.Game is { Funded: true, InProgress: true });

	private static bool CanSignal(ICharacter caller, ICharacter responder) =>
		caller == responder || caller.RoomLayer == responder.RoomLayer && responder.CanHear(caller) &&
		(Together(caller, responder) || caller.Location.ExitsFor(caller).Any(x =>
			x.Destination == responder.Location && x.Exit.Door?.IsOpen != false));

	private static bool OnFloor(SecuritySite site, ICharacter person) =>
		person.Location is { } room && Rooms(site).Contains(room.Id);

	private bool Identified(ICharacter viewer, ICharacter person) =>
		Together(viewer, person) && viewer.CanSee(person) && !CharacterRecognitionAuthority.IsObscured(person, viewer);

	private static void Announce(ICharacter person, ICharacter guest, string emote) =>
		person.OutputHandler.Handle(new EmoteOutput(new Emote(emote, person, person, guest)));

	internal string Warn(SecuritySite site, ICharacter actor, ICharacter guest,
		FacilityIncident evidence = FacilityIncident.Leave)
	{
		if (guest == actor || !Together(actor, guest) || !actor.CanSee(guest) ||
		    (!CanManage(site, actor) && !Staff(site, actor)) || !OnFloor(site, guest) ||
		    IsPrincipal(site, guest) || guest.IsAdministrator()) return "You cannot end service for that person.";
		if (_notices.Any(x => x.Guest == guest && x.Site.Id == site.Id)) return "The matter is already being handled.";
		var notice = new Notice(site, actor, guest, RuntimeClock.UtcNow, evidence, false);
		_notices.Add(notice);
		Record(site, actor, guest, "Leave", "Service ended. The guest was asked to leave.");
		Revoke(site, guest, Pass, Sponsor);
		if (!AtRisk(guest)) Serve(notice);
		else guest.OutputHandler.Send("The house asks you to leave after this hand. Your stake and winnings remain yours.");
		return "You end service. A funded hand must finish before a routine removal.";
	}

	private bool Serve(Notice notice)
	{
		var guest = notice.Guest;
		var agent = notice.Issuer;
		if (!Together(agent, guest) || !agent.CanSee(guest) || !guest.CanHear(agent) ||
		    !Staff(notice.Site, agent) && !CanManage(notice.Site, agent) ||
		    !Able(guest) || !Free(agent) || guest.Movement is not null || guest.IsHelpless ||
		    RouteTo(notice.Site, guest, notice.Site.StreetId) is not { } exit) return false;
		Announce(agent, guest, "@ ask|asks $1 to leave and point|points the way out.");
		guest.OutputHandler.Send($"Please leave via {exit.OutboundDirectionDescription.ColourCommand()}. " +
			"Use security comply to acknowledge, or security refuse to refuse explicitly.");
		var index = _notices.IndexOf(notice);
		if (index < 0) return false;
		_notices[index] = notice with { At = RuntimeClock.UtcNow, Served = true };
		return true;
	}

	internal string Answer(ICharacter guest, bool comply)
	{
		var notice = _notices.FirstOrDefault(x => x.Guest == guest && x.Served);
		if (notice is null || !Able(guest)) return "Nobody is waiting for your answer.";
		if (comply)
		{
			_notices.Remove(notice);
			foreach (var w in _watch.Values.Where(x => x.Response is { Incident: FacilityIncident.Refusal } call &&
				         call.Target == guest && x.Site.Id == notice.Site.Id).ToArray()) StandDown(w, yielded: true);
			Record(notice.Site, guest, null, "Comply", "Agreed to leave.");
			return "You agree to go. You can now walk out.";
		}
		if (!MayRemove(notice)) return "No removal can proceed now.";
		_notices[_notices.IndexOf(notice)] = notice with { Refused = true };
		Announce(guest, notice.Issuer, "@ refuse|refuses to leave.");
		Record(notice.Site, notice.Issuer, guest, "Refusal", "Explicitly refused to leave.");
		return Call(notice.Site, notice.Issuer, guest, FacilityIncident.Refusal, FacilityResponse.Escort);
	}

	private bool MayRemove(Notice notice) =>
		notice.Served && Free(notice.Guest) && !notice.Guest.IsHelpless && !AtRisk(notice.Guest) &&
		Together(notice.Issuer, notice.Guest) && Able(notice.Issuer) && notice.Issuer.CanSee(notice.Guest) &&
		(Staff(notice.Site, notice.Issuer) || CanManage(notice.Site, notice.Issuer)) &&
		RouteTo(notice.Site, notice.Guest, notice.Site.StreetId) is not null;

	private void ReviewIncidents()
	{
		var now = RuntimeClock.UtcNow;
		_passes.RemoveAll(x => x.ExpiresAt <= now);
		_sightings.RemoveAll(x => x.Until <= now);
		foreach (var key in _lastCall.Where(x => x.Value <= now).Select(x => x.Key).ToArray()) _lastCall.Remove(key);
		foreach (var notice in _notices.ToArray())
		{
			if (!_sites.TryGetValue(notice.Site.Id, out var site) || site.Version != notice.Site.Version ||
			    !Shift(site).Open || !Controls(site) || !OnFloor(site, notice.Guest) ||
			    now - notice.At > TimeSpan.FromMinutes(5) && !AtRisk(notice.Guest))
			{
				_notices.Remove(notice);
				continue;
			}

			if (!notice.Served && !AtRisk(notice.Guest)) Serve(notice);
		}
	}

	internal string Call(SecuritySite site, ICharacter caller, ICharacter guest, FacilityIncident incident,
		FacilityResponse request)
	{
		if (caller == guest || !Together(caller, guest) || !OnFloor(site, guest) || !caller.CanSee(guest) ||
		    !Able(caller) || guest.IsAdministrator() || IsPrincipal(site, guest) && incident != FacilityIncident.Complaint || !Shift(site).Open ||
		    !Controls(site)) return "There is nobody you can identify to security.";
		var manager = CanManage(site, caller);
		var key = (site.Id, Id(guest));
		if (incident == FacilityIncident.ObservedHandling &&
		    (!manager || AtRisk(guest) || !_sightings.Any(x => x.Site == site.Id && x.Version == site.Version &&
			    x.Subject == guest && x.Until > RuntimeClock.UtcNow && Free(x.Witness) &&
			    Identified(x.Witness, guest) && Staff(site, x.Witness)) || !Identified(caller, guest)))
			return "A present manager needs a recent, first-hand identification before issuing that order.";
		if (incident == FacilityIncident.Refusal && !_notices.Any(x =>
			    x.Site.Id == site.Id && x.Guest == guest && x.Issuer == caller && x.Refused && MayRemove(x)))
			return "There is no valid refusal.";
		if (_watch.Values.Any(x => x.Response?.Target == guest)) return "Someone is already responding.";
		if (incident == FacilityIncident.Complaint && _lastCall.ContainsKey(key)) return "Give the staff time to respond.";

		_lastCall[key] = RuntimeClock.UtcNow.AddSeconds(15);
		var candidates = _watch.Values.Where(x => x.Site.Id == site.Id && x.Response is null &&
				x.Duty is FacilityDuty.Floor or FacilityDuty.Patrol or FacilityDuty.Response or FacilityDuty.Door &&
				Valid(x) && x.Worker != guest && CanSignal(caller, x.Worker) &&
				(x.OnStation || x.Worker.CombatTarget == guest && Together(x.Worker, guest)))
			.OrderByDescending(x => Together(x.Worker, guest)).ThenBy(x => x.Duty == FacilityDuty.Door).ToList();
		var urgent = incident is FacilityIncident.Assault or FacilityIncident.ArmedAssault;
		if (!urgent) Announce(caller, guest, "@ call|calls for security, indicating $1.");
		foreach (var guard in candidates)
		{
			var employee = guard.Worker;
			if (!Together(employee, guest) && RouteTo(site, employee, caller.Location.Id) is null) continue;
			employee.OutputHandler.Send($"A call for help reaches you from {caller.Location.Name.ColourName()}.");
			var decision = Decide(incident, (FacilityOrders)site.Orders, (FacilityOrders)guard.Post.Orders,
				request, manager, true);
			// An armed incident can propose a different response from the one requested.
			// Verify that specific order before assigning it or presenting it to the guard.
			if (decision is not (FacilityResponse.Observe or FacilityResponse.Warn) && !Willing(guard, guest, decision))
				decision = FacilityResponse.Warn;
			if (request is FacilityResponse.Kill or FacilityResponse.Injure && decision != request && !urgent) continue;
			Record(site, caller, guest, incident.ToString(), $"Requested security. Response permitted up to {decision.DescribeEnum()}.");
			if (incident == FacilityIncident.ObservedHandling)
				_sightings.RemoveAll(x => x.Site == site.Id && x.Subject == guest);
			if (employee.IsPlayerCharacter)
			{
				employee.OutputHandler.Send($"Your instructions permit {decision.DescribeEnum().ColourName()}. " +
					"Identify the person yourself and decide how to respond.");
				return "The guard has heard you.";
			}

			guard.Response = new Intervention(guest, caller, incident, decision, RuntimeClock.UtcNow + ResponseLimit(decision),
				caller.Location);
			ClearDoor(guard);
			return "A guard answers the call.";
		}
		return "No available guard accepts that call.";
	}

	internal static void WitnessAttack(ICharacter assailant, ICharacter victim)
	{
		if (assailant.Gameworld is not { } game || !Worlds.TryGetValue(game, out var service) ||
		    assailant.Combat?.Friendly != false || !Together(assailant, victim)) return;
		foreach (var site in service.Local(assailant.Location))
		{
			if (!OnFloor(site, victim) || service.Staff(site, assailant)) continue;
			var witness = service._watch.Values.Where(x => x.Site.Id == site.Id && service.Valid(x))
				.Select(x => x.Worker).Append(victim)
				.FirstOrDefault(x => Together(x, assailant) && x.CanSee(assailant) && x.CanSee(victim) &&
					(x == victim || service.Staff(site, x)));
			if (witness is null) continue;
			var armed = assailant.Body.WieldedItems.Any(x => x.IsItemType<IMeleeWeapon>() && witness.CanSee(x));
			service.Call(site, witness, assailant, armed ? FacilityIncident.ArmedAssault : FacilityIncident.Assault,
				FacilityResponse.Defend);
		}
	}
}
