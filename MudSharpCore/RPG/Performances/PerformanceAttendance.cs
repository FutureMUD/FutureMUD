#nullable enable

using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.TimeAndDate;

namespace MudSharp.RPG.Performances;

public sealed partial class PerformanceService
{
	internal bool Committed(ICharacter actor)
	{
		if (actor.AffectedBy<PerformanceClaimEffect>()) return true;
		var member = CastMember.From(actor);
		return Plans.Any(p =>
			p.CleanupDueUtc.HasValue && p.PerformerReturns.Any(r => r.Member == member) ||
			p.Active && (p.LiveCast.ContainsValue(member) || p.Cast.ContainsValue(member) ||
				p.Understudies.ContainsValue(member) || p.Registrations.Values.Any(x => x.Contains(member))));
	}

	// A recurring production is rebooked as soon as its current run ends. Check the new
	// date against the production clock so an audience never waits for the next occurrence.
	internal string Phase(long id, IRoom place)
	{
		var plan = Plans.FirstOrDefault(p => p.Id == id);
		if (plan is null || plan.State == PerformanceState.Draft || !plan.Places.Values.Any(x => x.Room == place.Id))
			return "";

		if (plan.State != PerformanceState.Booked)
			return plan.State.ToString().ToLowerInvariant();

		if (plan.ConditionProgId != 0) return "conditional";
		if (string.IsNullOrEmpty(plan.ScheduledDate) || _world.Rooms.Get(plan.ClockRoomId) is not { } clockRoom)
			return "";

		var when = new MudDateTime(plan.ScheduledDate, _world);
		var now = clockRoom.DateTime();
		return when.Date is not null && when.Calendar?.Id == now.Calendar?.Id && when.Date.Equals(now.Date)
			? "booked"
			: "otherday";
	}
}
