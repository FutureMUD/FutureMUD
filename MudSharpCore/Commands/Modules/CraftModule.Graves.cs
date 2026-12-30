#nullable enable

using MudSharp.Body;
using MudSharp.Commands.Helpers;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Civil;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

namespace MudSharp.Commands.Modules;

internal partial class CraftModule
{
	private static MudDateTime RegisterDate(ICharacter actor, string date) =>
		MudDateTime.TryParseStored(date, actor.Gameworld, out var parsed, out _) ? parsed : MudDateTime.Never;

	[PlayerCommand("Grave", "grave")]
	[HelpInfo("grave", @"The #3grave#0 command works with fixed burial plots.

	#3grave show <reference>#0 - inspect an open or covered grave here
	#3grave lower <item> <reference>#0 - lower remains, a shroud or a dedicated token
	#3grave lift <reference> [item]#0 - lift remains or a token from an open grave
	#3grave dedicate <item> <reference>#0 - dedicate a small item for burial
	#3grave mark <reference> <inscription|clear>#0 - inscribe or clear a marker
	#3grave register [group]#0 - read a burial register at an authorised desk
	#3grave correct <grave item id> <public name>#0 - record a keeper's name correction
	#3grave notices#0 - read the latest notice here or at a register desk
	#3grave warrant <reference> <person> <reason>#0 - issue a keeper's warrant to reopen
	#3grave permit <person>#0 - give a visitor one day of access to an enclosed ground
	#3grave lodge <grave reference or item>#0 - deposit exhumed skeletal remains at the ossuary
	#3grave reclaim <reference> <ossuary|destination room id>#0 - release a verified empty used plot

	Use #3craft begin <craft> at <reference>#0 to fill or reopen a grave. Add #3illicit#0 to attempt an open disturbance without a warrant.", AutoHelp.HelpArgOrNoArg)]
	protected static void Grave(ICharacter actor, string input)
	{
		var args = new StringStack(input.RemoveFirstWord());
		if (args.IsFinished) { actor.Send("Use grave show, lower, lift, dedicate, mark, register or notices."); return; }
		var action = args.PopForSwitch();
		if (action is "ground" or "fieldpolicy" or "desk") { ConfigureGraves(actor, action, args); return; }
		if (action == "lodge")
		{
			if (!actor.CanPerformManualAction(out var obstruction)) { actor.Send(obstruction); return; }
			if (args.IsFinished) { actor.Send("Which skeletal remains do you wish to lodge?"); return; }
			var token = args.PopSpeech();
			var remains = BurialService.BonesAtOssuary(actor, token);
			if (remains is null || !args.IsFinished)
			{
				actor.Send("At the ossuary, give the original grave reference or name one set of remains here or on a litter.");
				return;
			}

			if (!BurialService.RegisterBones(actor, remains, out var refusal)) { actor.Send(refusal); return; }
			actor.OutputHandler.Handle(new EmoteOutput(new Emote(
				"@ lay|lays the bones on the shelves and tie|ties the tally in place.", actor)));
			actor.Send($"A keeper may now use {"grave reclaim <reference> ossuary".ColourCommand()} back at the empty plot.");
			return;
		}
		if (action == "register")
		{
			var group = args.IsFinished ? null : args.PopSpeech();
			var access = BurialService.RegisterAccess(actor, group);
			if (access is null) { actor.Send("There is no such public register available here."); return; }
			var grounds = BurialService.Grounds(actor.Gameworld)
				.Where(x => x.ZoneId == access.ZoneId && x.GroupKey.Equals(access.GroupKey, StringComparison.OrdinalIgnoreCase) &&
				            (x.PublicAccess || BurialService.Keeper(actor, x))).ToList();
			if (grounds.Count == 0) { actor.Send("There is no such public register available here."); return; }
			var rooms = grounds.Select(x => x.RoomId).ToHashSet();
			var (capacity, allocated, reserved) = BurialService.CountPlaces(actor.Gameworld, grounds);
			var heading = $"{access.GroupKey.ColourName()}   {(capacity - allocated - reserved).ToString("N0", actor).ColourValue()} of " +
			              $"{capacity.ToString("N0", actor).ColourValue()} places available. " +
			              $"{reserved.ToString("N0", actor).ColourValue()} temporarily reserved.";
			var entries = BurialService.Entries(actor.Gameworld)
				.Where(x => x.ZoneId == access.ZoneId && rooms.Contains(x.RoomId) && x.Event == "buried").ToList();
			var lines = entries.OrderBy(x => RegisterDate(actor, x.Date))
				.Select(x => $"{x.Reference} (#{x.GraveItemId})  {BurialService.PublicName(actor.Gameworld, x)}  {x.Date}");
			actor.Send(heading + "\n" + (entries.Count == 0 ? "The register has no burials recorded." : string.Join("\n", lines)));
			return;
		}
		if (action == "correct")
		{
			if (args.IsFinished || !long.TryParse(args.PopSpeech(), out var graveId) || args.IsFinished ||
			    !BurialService.CorrectName(actor, graveId, args.SafeRemainingArgument))
			{ actor.Send("A keeper at an authorised register must name a recorded grave and a short plain public name."); return; }
			actor.Send("The register now shows the corrected name. The original entry remains in the record.");
			return;
		}
		if (action == "notices")
		{
			var access = BurialService.RegisterAccess(actor, null);
			if (access is null) { actor.Send("There are no burial notices posted here."); return; }
			var notice = BurialService.Notices(actor.Gameworld)
				.Where(x => x.ZoneId == access.ZoneId && x.GroupKey.Equals(access.GroupKey, StringComparison.OrdinalIgnoreCase))
				.OrderByDescending(x => RegisterDate(actor, x.Date)).ThenBy(x => x.Free).FirstOrDefault();
			actor.Send(notice is null ? "No notice has been posted for this ground." :
				$"The latest notice records {notice.Free.ToString("N0", actor).ColourValue()} places remaining. See the register for current availability.");
			return;
		}
		if (action == "permit")
		{
			if (args.IsFinished || actor.TargetActor(args.PopSpeech()) is not { } recipient ||
			    !BurialService.IssuePermit(actor, recipient))
			{ actor.Send("A keeper at the enclosed ground must name a visitor here."); return; }
			actor.Send("You record the visitor's permission to work here for one day.");
			return;
		}
		if (action is "lower" or "dedicate")
		{
			if (args.IsFinished) { actor.Send($"Use grave {action} <item> <reference>."); return; }
			var itemText = args.PopSpeech();
			if (args.IsFinished) { actor.Send($"Use grave {action} <item> <reference>."); return; }
			var plot = BurialService.Find(actor, args.PopSpeech());
			var grave = plot is null ? null : actor.Gameworld.TryGetItem(plot.ItemId, false)?.GetItemType<GraveGameItemComponent>();
			if (plot is null || grave is null || !BurialService.Reachable(actor, grave.Parent))
			{ actor.Send("There is no grave within reach with that reference."); return; }
			var item = actor.TargetItem(itemText) ?? actor.Location.LayerGameItems(actor.RoomLayer)
				.Where(x => x.GetItemType<IDragAid>() is not null && x.GetItemType<IOpenable>()?.IsOpen != false)
				.Select(x => x.GetItemType<IContainer>()).Where(x => x is not null)
				.Select(x => x!.Contents.GetFromItemListByKeyword(itemText, actor)).FirstOrDefault(x => x is not null);
			if (item is null) { actor.Send("You cannot find that item here."); return; }
			if (action == "dedicate")
			{
				if (!actor.CanManipulateItem(item).Truth || !BurialService.Dedicate(actor, plot, item))
				{ actor.Send("You can only dedicate a small unencumbered item of your own."); return; }
				actor.Send($"You dedicate {item.HowSeen(actor)} to grave {plot.Reference}.");
				return;
			}
			if (!actor.CanPerformManualAction(out var manual)) { actor.Send(manual); return; }
			if (!grave.TryLower(actor, item, plot, out var reason)) { actor.Send(reason); return; }
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ lower|lowers $0 into $1.", actor, item, grave.Parent)));
			return;
		}
		if (args.IsFinished) { actor.Send("Which grave reference?"); return; }
		var reference = args.PopSpeech();
		var target = BurialService.Find(actor, reference);
		if (target is null) { actor.Send("There is no grave with that reference here."); return; }
		var component = actor.Gameworld.TryGetItem(target.ItemId, false)?.GetItemType<GraveGameItemComponent>();
		if (component is null || !BurialService.Reachable(actor, component.Parent))
		{ actor.Send("The grave is beyond your reach."); return; }
		switch (action)
		{
			case "show":
				actor.Send($"Grave {target.Reference} is {(component.IsOpen ? "open" : "covered with earth")}." +
					(BurialService.Marker(actor.Gameworld, target) is { } inscription ? $" Its marker reads {inscription}." : string.Empty) +
					(component.IsOpen ? $" It contains {component.Contents.Count()} item(s)." : string.Empty) +
					DeathReturnService.GraveSign(component));
				return;
			case "lift":
				if (!actor.CanPerformManualAction(out var manual)) { actor.Send(manual); return; }
				if (!component.IsOpen) { actor.Send("The grave is covered with earth."); return; }
				var item = args.IsFinished
					? component.Contents.FirstOrDefault(x => x.GetItemType<ICorpse>() is not null)
					: component.Contents.GetFromItemListByKeyword(args.PopSpeech(), actor);
				if (item is null) { actor.Send("There is no such item in the open grave."); return; }
				if (!component.TryLift(actor, item, target, out var reason)) { actor.Send(reason); return; }
				actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ lift|lifts $0 out of $1.", actor, item, component.Parent)));
				return;
			case "mark":
				if (args.IsFinished || !BurialService.Mark(actor, target, args.SafeRemainingArgument))
				{ actor.Send("Only a keeper or the person who recorded the burial may change a short, plain inscription."); return; }
				actor.Send("The marker has been updated. The burial book retains its record.");
				return;
			case "warrant":
				if (args.IsFinished || actor.TargetActor(args.PopSpeech()) is not { } recipient || args.IsFinished ||
				    !BurialService.IssueWarrant(actor, target, recipient, args.SafeRemainingArgument))
				{ actor.Send("A keeper must name a local recipient and give a reason for reopening."); return; }
				actor.Send("You issue a warrant to reopen the grave within one day.");
				return;
			case "reclaim":
				var destination = args.PopSpeech();
				var roomId = destination.EqualTo("ossuary") && actor.Gameworld.EconomicZones.Get(target.ZoneId) is { } zone
					? MortuaryService.Office(zone)?.OssuaryRoomId ?? 0L
					: long.TryParse(destination, out var number) ? number : 0L;
				if (roomId == 0 || !args.IsFinished ||
				    !BurialService.Reclaim(actor, target, roomId.ToString()))
				{ actor.Send("A keeper must verify the destination of the lifted remains. Where an ossuary is in use, lodge the bones there or complete another burial first."); return; }
				actor.Send("The empty place has been released and the destination recorded.");
				return;
			default:
				actor.Send("Unknown grave action. See HELP GRAVE.");
				return;
		}
	}
}
