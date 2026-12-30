#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Economy;
using MudSharp.Economy.Civil;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static void CivilMorgue(ICharacter actor, IEconomicZone zone, MortuaryOffice office, StringStack args)
	{
		if (actor.Location != zone.MorgueOfficeRoom || zone.MorgueStorageRoom is null)
		{
			actor.Send("Visit the receiving desk to use the mortuary.");
			return;
		}

		var action = args.PopForSwitch();
		var officer = MortuaryService.HasOffice(actor, office.OfficerAppointmentIds);
		var judge = CourtService.Office(actor.Gameworld, zone.Id) is null
			? MortuaryService.HasOffice(actor, office.JudgeAppointmentIds)
			: CourtService.JudicialAuthority(actor, zone.Id);
		var registrar = MortuaryService.HasOffice(actor, office.RegistrarAppointmentIds);
		switch (action)
		{
			case "list":
				CivilMorgueList(actor, zone, office);
				return;
			case "reports":
				CivilMorgueReports(actor, zone, officer);
				return;
			case "admit":
				var body = actor.TargetItem(args.SafeRemainingArgument);
				if (body is null || !actor.CanReachItem(body).Truth || MortuaryService.UnderCareOfAnother(body, actor) ||
				    !MortuaryService.Intake(zone, body, actor, out _))
				{
					actor.Send("Bring an unclaimed body into this room, on the ground or on a drag litter. The desk cannot take it from another bearer.");
					return;
				}

				actor.Send($"The desk receives body #{body.Id.ToString("N0", actor)} and gives you a receipt. Personal effects are held separately.");
				return;
			case "nominate":
				var whom = args.SafeRemainingArgument;
				if (whom.EqualTo("none"))
				{
					MortuaryService.Nominate(zone, actor, null);
					actor.Send("You withdraw your funeral nomination.");
					return;
				}

				if (actor.TargetActor(whom) is not { IsGuest: false } nominee || nominee == actor)
				{
					actor.Send("Name another person here, or specify NONE to withdraw your nomination.");
					return;
				}

				MortuaryService.Nominate(zone, actor, nominee);
				actor.Send($"You name {nominee.HowSeen(actor)} to arrange your funeral. Your will is unchanged.");
				return;
			case "shroud":
				IssueShroud(actor, zone, office, args);
				return;
			case "claim":
				var kind = args.PopForSwitch();
				if (kind == "item")
				{
					CollectEffect(actor, zone, args.SafeRemainingArgument);
					return;
				}

				if (kind != "corpse")
				{
					actor.Send("Specify CORPSE or ITEM and the receipt number.");
					return;
				}

				break;
			case "history" or "identify" or "hold" or "releasehold" or "vigil" or "delegate" or "retry":
				break;
			default:
				actor.Send(MorgueHelp.SubstituteANSIColour());
				return;
		}

		var bodyText = args.PopSpeech().TrimStart('#');
		if (!long.TryParse(bodyText, NumberStyles.Integer | NumberStyles.AllowThousands, actor, out var id) || MortuaryService.Find(zone, id) is not { } record ||
		    record.Status == FuneralStatus.RevivalReview && action != "history")
		{
			actor.Send("Specify a current body number from the mortuary register.");
			return;
		}

		var mayArrange = MortuaryService.MayArrange(actor, zone, record);
		switch (action)
		{
			case "claim":
				actor.Send(MortuaryService.Release(zone, actor, record)
					? $"Body #{id.ToString("N0", actor)} has been released into your care. The effects remain sealed."
					: "The desk cannot release that body. It must be in storage, free of holds and yours to collect.");
				return;
			case "history" when officer || judge || registrar || CanManageEstate(actor, zone):
				var log = new StringBuilder();
				log.AppendLine($"Receipt book for {record.PublicName.ColourName()}, body #{id.ToString("N0", actor)}");
				foreach (var entry in record.Entries)
				{
					var time = new MudDateTime(entry.Date, actor.Gameworld);
					log.AppendLine($"{time}  {entry.Action.ColourName()}  " +
					               $"{(entry.ActorId == 0 ? "Office" : $"#{entry.ActorId.ToString("N0", actor)}")} " +
					               $"{(entry.ItemId > 0 ? $"item #{entry.ItemId.ToString("N0", actor)} " : "")}{entry.Details}");
				}

				if (CanManageEstate(actor, zone) || judge)
				{
					foreach (var article in record.Inventory)
					{
						log.AppendLine($"#{article.ItemId.ToString("N0", actor)} × {article.Quantity.ToString("N0", actor)}, " +
						               $"inside #{article.ParentId.ToString("N0", actor)}, " +
						               (article.OwnerId == 0 ? "unmarked" : $"{article.OwnerType} #{article.OwnerId.ToString("N0", actor)}"));
					}
				}

				actor.OutputHandler.Send(log.ToString());
				return;
			case "identify" when registrar || officer:
				var name = args.SafeRemainingArgument.Trim();
				if (name.Length is < 2 or > 80 || name.Any(x => !char.IsLetter(x) && x is not (' ' or '-' or '\'' or '’')))
				{
					actor.Send("Enter a public name of 2 to 80 letters, spaces, apostrophes or hyphens.");
					return;
				}

				var old = record.PublicName;
				record.Identification = name;
				MortuaryService.Log(zone, record, actor, "Identification", $"{old} → {name}");
				actor.Send("The correction is recorded. The original entry remains in the receipt book.");
				return;
			case "hold" when judge:
			case "vigil" when mayArrange:
				if (record.Status is not (FuneralStatus.Reported or FuneralStatus.Stored or FuneralStatus.Released) ||
				    !int.TryParse(args.PopSpeech(), out var days) || days is < 1 or > 28 || action == "hold" && args.IsFinished)
				{
					actor.Send("Specify a period of 1 to 28 game days on a current case. Judicial holds require a reason.");
					return;
				}

				var until = FuneralCase.AfterDays(zone, days);
				if (action == "hold") record.HoldUntil = until;
				else record.VigilUntil = until;
				MortuaryService.Log(zone, record, actor, action == "hold" ? "Judicial hold" : "Vigil",
					$"Until {until}. {args.SafeRemainingArgument}");
				actor.Send($"The entry is valid until {new MudDateTime(until, actor.Gameworld)}.");
				return;
			case "releasehold" when judge && !args.IsFinished && record.HoldUntil is not null:
				record.HoldUntil = null;
				MortuaryService.Log(zone, record, actor, "Judicial hold lifted", args.SafeRemainingArgument);
				actor.Send("The court releases the body from its hold.");
				return;
			case "delegate" when mayArrange && record.Status == FuneralStatus.Stored:
				if (actor.TargetActor(args.SafeRemainingArgument) is not { IsGuest: false } person || person == actor)
				{
					actor.Send("Which person here should receive the body?");
					return;
				}

				record.DelegateId = CharacterInstanceIdentityComparer.IdentityId(person);
				MortuaryService.Log(zone, record, actor, "Delegated", $"Representative #{record.DelegateId}.");
				actor.Send($"The desk may release the body to {person.HowSeen(actor)}.");
				return;
			case "retry" when officer && record.Delay is not null:
				record.RetryAfterUtc = null;
				record.Delay = null;
				MortuaryService.Log(zone, record, actor, "Collection reopened");
				actor.Send("The bearers will check the route again.");
				return;
			default:
				actor.Send("The desk cannot accept that instruction for this entry.");
				return;
		}
	}

	private static IEnumerable<IGameItem> Reclaimable(ICharacter actor, IEconomicZone zone) =>
		zone.MorgueStorageRoom.GameItems.Where(x => x.EffectsOfType<MorgueBelongings>()
				.Any(y => y.EconomicZoneId == zone.Id && (y.EstateId == 0 ||
					zone.Gameworld.Estates.Get(y.EstateId) is { } estate && !CivilProtection.IsRevivalHold(estate))))
			.SelectMany(x => x.GetItemType<IContainer>()?.Contents ?? [])
			.Where(x => MortuaryService.CanCollectItem(actor, x));

	private static void CivilMorgueList(ICharacter actor, IEconomicZone zone, MortuaryOffice office)
	{
		var text = new StringBuilder();
		text.AppendLine($"Receiving desk of {zone.Name.ColourName()}");
		var stored = MortuaryService.Cases(zone).Where(x => x.Status == FuneralStatus.Stored).ToList();
		if (stored.Count == 0) text.AppendLine("No bodies are awaiting collection.");
		foreach (var entry in stored)
		{
			var detail = MortuaryService.MayArrange(actor, zone, entry) ?
				entry.HasHold(zone) ? "  Release suspended" :
				entry.HasVigil(zone) ? "  Vigil arranged" : "  You may collect" : "";
			text.AppendLine($"#{entry.CorpseId.ToString("N0", actor)}  {entry.PublicName.ColourName()}{detail}");
		}

		text.AppendLine("Effects you may collect");
		var effects = Reclaimable(actor, zone).ToList();
		if (effects.Count == 0) text.AppendLine("None");
		foreach (var item in effects)
		{
			text.AppendLine($"#{item.Id.ToString("N0", actor)}  " +
			                item.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreLoadThings));
		}

		text.AppendLine($"Unclaimed bodies are provided a free funeral after {office.BurialDays.ToString("N0", actor)} game days, subject to holds and vigils.");
		actor.OutputHandler.Send(text.ToString());
	}

	private static void CivilMorgueReports(ICharacter actor, IEconomicZone zone, bool officer)
	{
		var jobs = MortuaryService.Cases(zone)
			.Where(x => x.Status == FuneralStatus.Reported || x.Delay is not null || x.Due(zone)).ToList();
		if (jobs.Count == 0)
		{
			actor.Send("No outstanding collections or charitable burials.");
			return;
		}

		foreach (var job in jobs)
		{
			var state = job.Delay ?? (job.Status == FuneralStatus.Reported ? "Awaiting collection" : "Awaiting burial");
			var location = officer && job.ReportRoomId != 0 ? $"  Room #{job.ReportRoomId.ToString("N0", actor)}" : "";
			actor.Send($"#{job.CorpseId.ToString("N0", actor)}  {job.PublicName.ColourName()}  {state}{location}");
		}
	}

	private static void CollectEffect(ICharacter actor, IEconomicZone zone, string text)
	{
		var items = Reclaimable(actor, zone).ToList();
		var item = long.TryParse(text.TrimStart('#'), NumberStyles.Integer | NumberStyles.AllowThousands, actor, out var id) ? items.FirstOrDefault(x => x.Id == id)
			: items.GetFromItemListByKeyword(text, actor);
		if (item is null || !MortuaryService.Collect(zone, actor, item))
		{
			actor.Send("The desk has no such article available to release to you.");
			return;
		}
		actor.Send($"{item.HowSeen(actor, true)} has been released into this office under receipt.");
	}

	private static void IssueShroud(ICharacter actor, IEconomicZone zone, MortuaryOffice office, StringStack args)
	{
		long corpseId = 0;
		if (!args.IsFinished && (!long.TryParse(args.SafeRemainingArgument, out corpseId) || corpseId <= 0))
		{
			actor.Send("Use morgue shroud followed by the body number from morgue list.");
			return;
		}

		var eligible = MortuaryService.Cases(zone).Where(x => x.Status is FuneralStatus.Stored or FuneralStatus.Released &&
			(corpseId == 0 || x.CorpseId == corpseId) && MortuaryService.MayArrange(actor, zone, x) &&
			!x.Entries.Any(e => e.Action == "Shroud issued")).Take(2).ToList();
		if (eligible.Count > 1)
		{
			actor.Send("Specify which funeral. Use morgue shroud followed by the body number from morgue list.");
			return;
		}

		var record = eligible.SingleOrDefault();
		var shroud = zone.MorgueStorageRoom.GameItems.FirstOrDefault(x => x.Prototype.Id == office.ShroudPrototypeId &&
			x.Quantity == 1 && !x.IsInProtectedCustody);
		if (record is null || shroud is null || !MortuaryService.Issue(zone, actor, record, shroud))
		{
			actor.Send("No shroud is available for a funeral in your care.");
			return;
		}

		actor.Send("The desk issues a linen shroud for the funeral.");
	}
}
