#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Commands.Trees;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Models;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string SecurityHelp = @"Security covers admission, paid watches and local calls for help. Facility staff have no police powers.
	#3security introduce#0 - ask the attendant at the entrance for admission
	#3security vouch <guest>#0 - introduce somebody who is here with you
	#3security jobs#0 or #3security apply <listing>#0 - ask locally about work
	#3security call <person> [reason]#0 - draw attention to a disturbance
	#3security comply#0 or #3security refuse#0 - answer a request to leave
	#3surrender <guard>#0 - yield during an intervention

While employed or authorised:
	#3security roster#0 - show local posts and coverage
	#3security take|relieve <post> [confirm]#0 - report for work at the station or relieve an NPC
	#3security duty|off#0 - review your brief or finish your watch
	#3security admit|bar|readmit <guest>#0 - work the guest list
	#3security focus <person>#0 - watch one visible guest before the deal or cast while on table duty
	#3security inspect <pack>#0 - check the backs and count of a returned pack
	#3security leave <person>#0 - end service and indicate the exit
	#3security remove <person>#0 - call for removal after a valid warning and refusal
	#3security log#0 - read recent local staff reports
	#3security standdown <person>#0 - withdraw the response
	#3security assign <post> <employee|any|off>#0 - set the NPC assignment
	#3security order <person> injure|kill confirm#0 - exceptionally, request punishment under explicit house orders
	#3security site help#0 - staff configuration

An invitation grants limited access for a shift. Locks still apply. Calling a guard cannot change a wager.";

	[PlayerCommand("Security", "security")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("security", SecurityHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Security(ICharacter actor, string command)
	{
		var input = new StringStack(command.RemoveFirstWord());
		var action = input.PopSpeech().ToLowerInvariant();
		var service = FacilitySecurity.For(actor.Gameworld);
		void Send(string message) => actor.OutputHandler.Send(message);
		if (action == "site")
		{
			SecurityBuilder.Execute(actor, input);
			return;
		}
		if (action is "comply" or "refuse")
		{
			Send(service.Answer(actor, action == "comply"));
			return;
		}
		var duty = service.DutyOf(actor);
		if (action == "off")
		{
			if (duty is null) Send("You are not on duty.");
			else service.Release(duty, "You finish your watch.");
			return;
		}
		if (action == "duty")
		{
			Send(duty is null ? "You are not on duty." : SecurityBrief(actor, duty));
			return;
		}
		var sites = service.Local(actor.Location).Where(x => x.StreetId != actor.Location.Id &&
			service.Controls(x) && service.Shift(x).Open).ToList();
		var site = sites.FirstOrDefault(x => duty?.Site.Id == x.Id) ?? sites.FirstOrDefault();
		if (site is null)
		{
			Send("There is no staffed facility here at present.");
			return;
		}
		var manager = service.CanManage(site, actor);
		var staff = manager || duty is not null && duty.Site.Id == site.Id && duty.OnStation;
		var employee = site.Posts.Any(x => service.Eligible(x, actor));
		if (action is "take" or "relieve" or "assign")
		{
			var post = site.Posts.GetByIdOrNameForWatch(input.PopSpeech());
			if (post is null || !employee && !manager)
			{
				Send("You have no such post here.");
				return;
			}
			if (action == "assign")
			{
				Send(SecurityBuilder.Assign(actor, site, post, input));
				return;
			}
			if (FacilitySecurity.Is(post, FacilityDuty.Keeper) && !input.PopSpeech().EqualTo("confirm"))
			{
				Send("The keeper accepts responsibility for unlicensed wagers at this table for the shift. " +
					"You could be reported for keeping a game. Repeat the command with confirm if you agree.");
				return;
			}
			if (!input.IsFinished)
			{
				Send("See help security for the syntax.");
				return;
			}
			Send(service.Start(post, actor, relieve: action == "relieve")
				? $"You take up {post.Name.ColourName()}. Use {"security duty".ColourCommand()} for your brief."
				: "Check your employment, the station, the shift and the person you are relieving.");
			return;
		}
		if (action == "roster" && (staff || employee))
		{
			Send(site.Posts.OrderBy(p => p.Id).Select(p =>
			{
				var covered = service.Covered(p);
				return $"#{p.Id.ToString("N0", actor)} {p.Name.ColourName()} ({((FacilityDuty)p.Duty).DescribeEnum()}), " +
				       $"station {actor.Gameworld.Rooms.Get(p.RoomId ?? 0)?.Name ?? "unset"}, required {p.Required.ToColouredString()}, " +
				       $"covered {covered.ToColouredString()}" + (covered ? "" : $" ({service.Vacancy(p)})");
			}).ListToLines());
			return;
		}
		if (action == "log" && staff)
		{
			using var scope = new FMDB();
			var records = FMDB.Context.SecurityRecords.AsNoTracking().Where(x => x.SiteId == site.Id &&
				x.SiteVersion == site.Version).OrderByDescending(x => x.Id).Take(16).ToList();
			Send(records.Count == 0 ? "There are no local reports." :
				records.Select(x => $"#{x.Id.ToString("N0", actor)} {x.RecordedAt.ToString("g", actor)} UTC {x.Kind.ColourName()} - {x.Detail}").ListToLines());
			return;
		}
		if (action == "introduce")
		{
			Send(service.Admission(site, actor, actor, false));
			return;
		}
		if (action == "jobs")
		{
			var jobs = actor.Gameworld.JobListings.Where(x => !x.IsArchived && x.IsReadyToBePosted &&
				service.CanApply(actor, site.Id, x.Id)).ToList();
			Send(jobs.Count == 0 ? "There is no work on offer to you here." :
				jobs.Select(x => $"#{x.Id.ToString("N0", actor)} {x.Name.ColourName()} - {x.PayDescriptionForJobListing()}\n{x.Description}").ListToLines());
			return;
		}
		if (action == "apply")
		{
			JobApply(actor, input, site.Id);
			return;
		}
		if (action == "inspect" && staff)
		{
			Send(service.Inspect(site, actor, actor.TargetHeldItem(input.SafeRemainingArgument)));
			return;
		}

		var guest = actor.TargetActor(input.PopSpeech());
		if (guest is null || guest == actor || !actor.ColocatedWith(guest))
		{
			Send("Indicate someone here. See help security for the available actions.");
			return;
		}
		switch (action)
		{
			case "focus" when staff && input.IsFinished:
				Send(service.Focus(site, actor, guest));
				return;
			case "vouch":
				Send(service.Admission(site, actor, guest, true));
				return;
			case "admit" when staff && (manager || duty?.Duty == FacilityDuty.Door):
				Send(service.Admission(site, actor, guest, true));
				return;
			case "bar" or "readmit" when staff:
				Send(service.SetBan(site, actor, guest, action == "readmit"));
				return;
			case "leave" when staff:
				Send(service.Warn(site, actor, guest));
				return;
			case "remove" when staff:
				Send(service.RequestRemoval(site, actor, guest));
				return;
			case "standdown" when staff:
				Send(service.Withdraw(site, actor, guest));
				return;
			case "call":
				Send(service.Complain(site, actor, guest, input.SafeRemainingArgument));
				return;
			case "order" when manager:
				var request = input.PopSpeech().ToLowerInvariant();
				if (request is not ("injure" or "kill") || !input.PopSpeech().EqualTo("confirm") || !input.IsFinished)
				{
					Send("Deliberate violence can be a crime. Specify injure or kill followed by confirm.");
					return;
				}
				Send(service.Call(site, actor, guest, FacilityIncident.ObservedHandling,
					request == "kill" ? FacilityResponse.Kill : FacilityResponse.Injure));
				return;
			default:
				Send("That duty is unavailable to you here.");
				return;
		}
	}

	private static string SecurityBrief(ICharacter actor, FacilitySecurity.Watch duty)
	{
		var site = duty.Site;
		var orders = (FacilityOrders)(duty.Post.Orders & site.Orders);
		string RoomName(long? id) => actor.Gameworld.Rooms.Get(id ?? 0)?.Name.ColourName() ?? "an unspecified room";
		var text = new StringBuilder();
		text.AppendLine($"You are working {duty.Post.Name.ColourName()} at {duty.Station.Name.ColourName()}. " +
		                $"On station {duty.OnStation.ToColouredString()}. Orders {orders.DescribeEnum().ColourName()}.");
		text.AppendLine($"Your shift ends at hour {site.Closes.ToString("N0", actor).ColourValue()}. " +
		                $"The way out leads through {RoomName(site.EntranceId)} to {RoomName(site.StreetId)}.");
		switch (duty.Duty)
		{
			case FacilityDuty.Door:
				if (duty.Guard is { } guard)
					text.AppendLine($"You guard the way to {guard.Exit.OutboundDirectionDescription.ColourName()}. Keep the way out clear.");
				text.AppendLine(site.InvitationOnly
					? "Ask for an introduction. Staff and admitted guests with introductions can vouch for others."
					: "Receive visitors and enforce recognised exclusions.");
				text.AppendLine($"Use {"security admit <guest>".ColourCommand()} to admit a guest for this shift.");
				break;
			case FacilityDuty.Keeper:
				text.AppendLine("You are responsible for games accepted under your name. Stay beside the table and do not take a seat.");
				break;
			case FacilityDuty.Table:
				text.AppendLine($"Watch the table. Use {"security inspect <pack>".ColourCommand()} on a returned pack. " +
				                "A missing card alone cannot identify who took it.");
				break;
			case FacilityDuty.Patrol:
				text.AppendLine($"Patrol {FacilitySecurity.Route(duty.Post).Select(id => RoomName(id)).ListToString()} and return here.");
				break;
			default:
				text.AppendLine("Listen for local calls and identify the people involved before intervening.");
				break;
		}
		if (orders.HasFlag(FacilityOrders.Escort))
			text.AppendLine("Ask the guest to leave first. After an explicit refusal, you may try to shove them out " +
			                "or engage, gain complete control in a grapple and drag them out. Stop on surrender.");
		text.Append($"Use {"security roster".ColourCommand()} to check relief, {"security log".ColourCommand()} for reports " +
		            $"and {"security off".ColourCommand()} to finish.");
		return text.ToString();
	}
}
