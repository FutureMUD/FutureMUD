#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Cards;
using MudSharp.Models;

namespace MudSharp.Economy.Employment;

internal sealed partial class FacilitySecurity
{
	private const string Pass = "Guest";
	private const string Bar = "Excluded";
	private const string Sponsor = "Sponsor";

	private void Record(SecuritySite site, ICharacter actor, ICharacter? guest, string kind, string detail,
		TimeSpan? lifetime = null)
	{
		var now = RuntimeClock.UtcNow;
		var record = new SecurityRecord
		{
			SiteId = site.Id, SiteVersion = site.Version, RoomId = actor.Location?.Id, ActorId = Id(actor),
			SubjectId = guest is null ? null : Id(guest), Kind = kind,
			Detail = guest is null ? detail : $"{guest.HowSeen(actor, colour: false)}. {detail}",
			RecordedAt = now, ExpiresAt = now + lifetime, Shift = Shift(site).Window
		};
		using var scope = new FMDB();
		FMDB.Context.SecurityRecords.Add(record);
		FMDB.Context.SaveChanges();
		if (lifetime is not null) _passes.Add(record);
	}

	private void Revoke(SecuritySite site, ICharacter guest, params string[] kinds)
	{
		var ids = _passes.Where(x => x.SiteId == site.Id && x.SubjectId == Id(guest) && kinds.Contains(x.Kind))
			.Select(x => x.Id).ToHashSet();
		if (ids.Count == 0) return;
		using var database = new FMDB();
		foreach (var row in FMDB.Context.SecurityRecords.Where(x => ids.Contains(x.Id)))
		{
			row.ExpiresAt = RuntimeClock.UtcNow;
		}
		FMDB.Context.SaveChanges();
		_passes.RemoveAll(x => ids.Contains(x.Id));
	}

	private bool Has(SecuritySite site, ICharacter guest, string kind) =>
		_passes.Any(x => x.SiteId == site.Id && x.SiteVersion == site.Version && x.Kind == kind &&
			x.SubjectId == Id(guest) && x.ExpiresAt > RuntimeClock.UtcNow &&
			(kind == Bar || Shift(site) is { Open: true } shift && shift.Window == x.Shift));

	internal bool HasPass(SecuritySite site, ICharacter guest) => Has(site, guest, Pass);
	internal bool Excluded(SecuritySite site, ICharacter guest) => Has(site, guest, Bar);
	private bool Introduced(SecuritySite site, ICharacter actor) => site.AdmissionProgId is { } id &&
		world.FutureProgs.Get(id)?.ExecuteBool(actor) == true;
	private bool Staff(SecuritySite site, ICharacter actor) => IsPrincipal(site, actor) ||
		DutyOf(actor) is { } watch && watch.Site.Id == site.Id && Valid(watch);

	internal bool CanApply(ICharacter actor, long siteId, long listing) =>
		_sites.TryGetValue(siteId, out var site) && Local(actor.Location).Contains(site) &&
		!At(actor, site.StreetId) && actor.IsPlayerCharacter && Free(actor) && Controls(site) &&
		Shift(site).Open && !Excluded(site, actor) && (!site.InvitationOnly || HasPass(site, actor) || Staff(site, actor)) &&
		site.Posts.Any(x => x.JobListingId == listing);

	private static bool Leaving(SecuritySite site, ICharacter actor, IRoom room) =>
		site.EntranceId == room.Id && actor.Location is { } from && from.Id != site.StreetId &&
		Rooms(site).Contains(from.Id);

	private void ClearDoor(Watch watch)
	{
		if (watch.Guard is not { } guard) return;
		watch.Guard = null;
		if (watch.Worker.EffectsOfType<GuardingExit>().Contains(guard)) watch.Worker.RemoveEffect(guard, true);
	}

	private void GuardDoor(Watch watch)
	{
		if (watch.Duty != FacilityDuty.Door) return;
		var guard = watch.Worker;
		var site = watch.Site;
		if (!watch.Present)
		{
			ClearDoor(watch);
			return;
		}
		if (watch.Guard is not null && guard.EffectsOfType<GuardingExit>().Contains(watch.Guard)) return;
		// Guard the inward passage only. The street and the route back out are never blocked by this task.
		var sides = watch.Station.ExitsFor(guard).Where(x => x.Destination.Id != site.StreetId &&
			Rooms(site).Contains(x.Destination.Id)).ToList();
		var exit = sides.FirstOrDefault(x => Route(watch.Post).FirstOrDefault() == x.Destination.Id) ??
		           (sides.Count == 1 ? sides[0] : null);
		if (exit is null || guard.EffectsOfType<GuardingExit>().Any()) return;
		watch.Guard = new GuardingExit(guard, exit, false)
		{
			DutyPermissions = guest => !watch.OnStation || !Valid(watch) || !guard.CanSee(guest) ||
				guest.IsAdministrator() || site.Posts.Any(p => Eligible(p, guest)) ||
				(!Excluded(site, guest) || CharacterRecognitionAuthority.IsObscured(guest, guard)) &&
				(!site.InvitationOnly || HasPass(site, guest))
		};
		guard.AddEffect(watch.Guard);
	}

	internal string Admission(SecuritySite site, ICharacter caller, ICharacter guest, bool vouch)
	{
		if (!Free(caller) || !Free(guest) || !At(guest, site.EntranceId) || caller.Location != guest.Location ||
		    !caller.ColocatedWith(guest) || !caller.CanSee(guest) || !Shift(site).Open || !Controls(site))
			return "Introductions must be made together at the entrance during a shift.";

		var duty = site.Posts.Where(x => Is(x, FacilityDuty.Door) && At(guest, x.RoomId))
			.Select(Attendant).FirstOrDefault(x => x is not null && x.CanSee(guest) && x.CanSee(caller) &&
				x.ColocatedWith(guest));
		if (duty is null) return "Nobody is taking introductions here.";
		if (Excluded(site, guest) && !CharacterRecognitionAuthority.IsObscured(guest, duty))
			return "The attendant refuses entry.";
		if (HasPass(site, guest)) return "That guest has already been admitted.";
		var officer = Staff(site, caller) || CanManage(site, caller);
		if (vouch && (!officer && (!HasPass(site, caller) || !Introduced(site, caller) || Excluded(site, caller)) ||
		              guest == caller)) return "You cannot vouch for that guest.";
		if (vouch)
		{
			Record(site, caller, guest, Sponsor, "Vouched for this visitor.", TimeSpan.FromMinutes(2));
		}
		if (duty.IsPlayerCharacter && duty != caller)
		{
			var request = vouch
				? $"{caller.HowSeen(duty, true)} vouches for {guest.HowSeen(duty)}."
				: $"{guest.HowSeen(duty, true)} requests entry. " +
				  (Introduced(site, guest) ? "You recognise their introduction." : "They offer no introduction of their own.");
			duty.OutputHandler.Send($"{request} " +
				"Use security admit <guest> to grant it.");
			return "The attendant has your request.";
		}
		if (site.InvitationOnly && !officer && !Introduced(site, guest) && !Has(site, guest, Sponsor))
			return "The attendant asks who can vouch for you.";
		if (site.Posts.Any(p => p.Required && !Covered(p))) return "The house is still waiting for staff.";
		Record(site, duty, guest, Pass, "Admitted for this shift.", TimeSpan.FromDays(1));
		Revoke(site, guest, Sponsor);
		guest.OutputHandler.Send($"{duty.HowSeen(guest, true)} welcomes you in for this shift. " +
			$"Use {"security jobs".ColourCommand()} to ask about work." +
			(site.Posts.Any(p => Is(p, FacilityDuty.Keeper))
				? $" At the keeper's table, start a game and use {"game lock".ColourCommand()} and " +
				  $"{"game stakes house".ColourCommand()} to ask for terms. You may decline without paying."
				: ""));
		return "The introduction is accepted.";
	}

	internal string SetBan(SecuritySite site, ICharacter actor, ICharacter guest, bool remove)
	{
		if (!CanManage(site, actor) && !(Staff(site, actor) && DutyOf(actor)?.Duty is FacilityDuty.Door or FacilityDuty.Keeper))
			return "You cannot change the guest list.";
		if (guest == actor || site.Posts.Any(p => Eligible(p, guest)) || !actor.CanSee(guest) ||
		    CharacterRecognitionAuthority.IsObscured(guest, actor)) return "You cannot identify a guest to exclude.";
		Revoke(site, guest, Bar, Pass, Sponsor);
		if (!remove)
		{
			Record(site, actor, guest, Bar, "Service refused for one day.", TimeSpan.FromDays(1));
			guest.OutputHandler.Send("You have been refused further service. Any existing winnings are still yours.");
			return "You bar the guest for one real day.";
		}
		Record(site, actor, guest, "Readmit", "Exclusion lifted.");
		return "The exclusion is lifted. They may ask for admission again.";
	}
}
