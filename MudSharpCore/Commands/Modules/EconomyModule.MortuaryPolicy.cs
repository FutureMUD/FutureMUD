#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Civil;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.NPC.AI;
using MudSharp.Work.Crafts.Products;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string MortuaryPolicyHelp = @"Configure an optional civilian service after setting the economic zone's morgue office and storage.
	#3morgue policy <economic zone> show#0
	#3morgue policy <economic zone> create <physical zone> <legal authority> <race>#0
	#3morgue policy <economic zone> officers|judges|registrars <appointment ids or none>#0
	#3morgue policy <economic zone> excluded <room ids or none>#0
	#3morgue policy <economic zone> bearers <leader NPC> <helper NPC> <drag aid item> <shovel item>#0
	#3morgue policy <economic zone> funeral <common ground room> <dig craft> <fill craft> <shroud prototype>#0
	#3morgue policy <economic zone> times <volunteer seconds> <burial days> <route length>#0
	#3morgue policy <economic zone> ossuary <fixed ossuary item id>#0
	#3morgue policy <economic zone> returns <Hollow template> <race> <Returned template> <race> <holding room> <clan> <rank ids>#0
	#3morgue policy <economic zone> returntimes <days> <warning seconds> <maximum walking> <interval seconds>#0
	#3morgue policy <economic zone> hollowskills|returnedskills <skill id> <rating> ...|none#0
	#3morgue policy <economic zone> suspendreturns|resumereturns|arrivals#0
	#3morgue policy <economic zone> pause|delete#0
Use numeric IDs separated by spaces. Pausing stops automatic collections. The desk remains open.";

	private static void MortuaryPolicy(ICharacter actor, StringStack command)
	{
		if (!actor.IsAdministrator())
		{
			actor.Send("Only administrators can configure a mortuary.");
			return;
		}

		var world = actor.Gameworld;
		if (!long.TryParse(command.PopSpeech(), out var id) || world.EconomicZones.Get(id) is not { } zone ||
		    command.IsFinished)
		{
			actor.Send(MortuaryPolicyHelp.SubstituteANSIColour());
			return;
		}

		var registry = CivilRegistry.For(world);
		var key = id.ToString(CultureInfo.InvariantCulture);
		var office = MortuaryService.Office(zone);
		var action = command.PopForSwitch();
		if (action == "show")
		{
			if (office is null)
			{
				actor.Send("There is no civilian service in that economic zone.");
				return;
			}

			string List(long[] ids) => ids.Length == 0 ? "none" : ids.Select(i => i.ToString("F0", actor)).ListToString();
			actor.Send($@"Civilian mortuary for {zone.Name.ColourName()}
Office #{zone.MorgueOfficeRoom?.Id}    Storage #{zone.MorgueStorageRoom?.Id}
Physical zone #{office.PhysicalZoneId}    Authority #{office.AuthorityId}    Race #{office.RaceId}
Officers {List(office.OfficerAppointmentIds)}    Judges {List(office.JudgeAppointmentIds)}    Registrars {List(office.RegistrarAppointmentIds)}
Bearers {List(office.BearerIds)}    Litter #{office.LitterId}    Shovel #{office.ShovelId}
Ground #{office.CommonRoomId}    Dig #{office.DigCraftId}    Fill #{office.FillCraftId}    Shroud #{office.ShroudPrototypeId}
Volunteer time {TimeSpan.FromSeconds(office.VolunteerSeconds).Describe(actor)}    Burial after {office.BurialDays} game days
Route length {office.MaximumDistance}    Excluded rooms {List(office.NoEntryRoomIds)}
Ossuary room #{office.OssuaryRoomId}    Shelves #{office.OssuaryItemId}");
			if (office.Returns is { } policy)
			{
				string Skills(Dictionary<long, double> skills) => skills.Count == 0 ? "none" :
					skills.Select(x => $"{world.Traits.Get(x.Key)?.Name ?? "unknown"} {x.Value.ToString("N0", actor)}").ListToString();
				actor.Send($@"Return policy    Paused {policy.Paused.ToColouredString()}
Hollow template #{policy.HollowTemplateId}    Race #{policy.HollowRaceId}    Skills {Skills(policy.HollowSkills)}
Returned template #{policy.ReturnedTemplateId}    Race #{policy.ReturnedRaceId}    Minimum skills {Skills(policy.ReturnedSkills)}
Holding room #{policy.HoldingRoomId}    Clergy clan #{policy.ClergyClanId}    Ranks {List(policy.ClergyRankIds)}
After {policy.Days.ToString("N0", actor)} days    Warning {TimeSpan.FromSeconds(policy.WarningSeconds).Describe(actor)}
Walking limit {policy.MaximumHollows.ToString("N0", actor)}    Spacing {TimeSpan.FromSeconds(policy.IntervalSeconds).Describe(actor)}");
			}
			else actor.Send("No return policy is configured.");
			return;
		}

		if (office is not null && action == "arrivals" && command.IsFinished)
		{
			var cases = MortuaryService.Cases(zone).Where(x => x.Return is { Spent: false })
				.OrderBy(x => x.CorpseId).ToList();
			actor.Send(cases.Count == 0 ? "There are no outstanding returns." :
				string.Join("\n", cases.Select(x => DeathReturnService.Describe(zone, x, actor))));
			return;
		}

		if (office is not null && action == "delete" && command.IsFinished)
		{
			if (MortuaryService.Cases(zone).Any() || DeathRiteRegistry.HasReceipts(zone))
			{
				actor.Send("This office has receipts. Pause it to stop dispatch without breaking custody.");
				return;
			}

			registry.Remove(id, MortuaryService.OfficeKind, key);
			actor.Send("The unused civilian service has been removed.");
			return;
		}

		if (zone.MorgueOfficeRoom is not { } desk || zone.MorgueStorageRoom is not { } storage || desk == storage)
		{
			actor.Send("Set a distinct public office and storage room on the economic zone first.");
			return;
		}

		var ids = new List<long>();
		if (!command.SafeRemainingArgument.EqualTo("none"))
		{
			while (!command.IsFinished)
			{
				if (!long.TryParse(command.PopSpeech(), out var n) || n < 0)
				{
					actor.Send(MortuaryPolicyHelp.SubstituteANSIColour());
					return;
				}

				ids.Add(n);
			}
		}

		var unique = ids.Distinct().Count() == ids.Count;
		if (office is null && action == "create" && ids.Count == 3 && desk.Zone.Id == ids[0] &&
		    storage.Zone == desk.Zone && world.LegalAuthorities.Get(ids[1]) is not null &&
		    world.Races.Get(ids[2]) is not null && MortuaryService.ForRoom(desk) is null)
		{
			office = new MortuaryOffice { ZoneId = id, PhysicalZoneId = ids[0], AuthorityId = ids[1], RaceId = ids[2] };
		}
		else if (office is null)
		{
			actor.Send("Use create with the physical zone of both rooms, a legal authority and a race. Each physical zone has one receiving service.");
			return;
		}
		else
		{
			var values = ids.ToArray();
			var appointments = unique && ids.All(i => world.Clans.Any(c => c.Appointments.Any(a => a.Id == i)));
			switch (action)
			{
				case "ossuary" when ids.Count == 1 && world.Items.Get(ids[0]) is { } rack &&
					rack.Location?.Zone == desk.Zone && rack.Location.GameItems.Contains(rack) &&
					rack.IsItemType<OssuaryGameItemComponent>() && !rack.Location.Temporary &&
					!registry.All<MortuaryOffice>(MortuaryService.OfficeKind).Any(x => x.ZoneId != id && x.OssuaryItemId == rack.Id) &&
					!MortuaryService.Cases(zone).Any(x => x.Ossuary is not null):
					office = office with { OssuaryRoomId = rack.Location.Id, OssuaryItemId = rack.Id };
					break;
				case "returns" when ids.Count >= 7 && ids[0] != ids[2] && ids[1] != ids[3] &&
					world.NpcTemplates.Get(ids[0])?.ArtificialIntelligences.OfType<HollowAI>().Any() == true &&
					world.NpcTemplates.Get(ids[2])?.ArtificialIntelligences.Any() == false &&
					world.Races.Get(office.RaceId) is { } source &&
					world.Races.Get(ids[1])?.BaseBody == source.BaseBody && world.Races.Get(ids[3])?.BaseBody == source.BaseBody &&
					world.Rooms.Get(ids[4]) is { } pool && DeathReturnService.IsHoldingRoom(pool) &&
					world.Clans.Get(ids[5]) is { } clan && ids.Skip(6).All(i => clan.Ranks.Any(rank => rank.Id == i)):
					var policy = office.Returns ?? new DeathReturnPolicy(ids[0], ids[1], ids[2], ids[3], ids[4], ids[5], values[6..]);
					office = office with { Returns = policy with
					{
						HollowTemplateId = ids[0], HollowRaceId = ids[1], ReturnedTemplateId = ids[2],
						ReturnedRaceId = ids[3], HoldingRoomId = ids[4], ClergyClanId = ids[5], ClergyRankIds = values[6..]
					} };
					break;
				case "returntimes" when office.Returns is { } timing && ids.Count == 4 &&
					ids[0] is >= 1 and <= 3650 && ids[1] is >= 1 and <= 86400 &&
					ids[2] is >= 1 and <= 1000 && ids[3] <= 604800:
					office = office with { Returns = timing with
					{
						Days = (int)ids[0], WarningSeconds = (int)ids[1], MaximumHollows = (int)ids[2],
						IntervalSeconds = (int)ids[3]
					} };
					break;
				case "hollowskills" or "returnedskills" when office.Returns is { } training && ids.Count % 2 == 0:
					var ratings = new Dictionary<long, double>();
					foreach (var pair in ids.Chunk(2))
					{
						if (world.Traits.Get(pair[0])?.TraitType != MudSharp.Body.Traits.TraitType.Skill || pair[1] > 1000 ||
						    !ratings.TryAdd(pair[0], pair[1]))
						{
							actor.Send("Use one pair per ordinary skill, with its numeric id and a rating from 0 to 1000.");
							return;
						}
					}
					office = office with { Returns = action == "hollowskills"
						? training with { HollowSkills = ratings } : training with { ReturnedSkills = ratings } };
					break;
				case "suspendreturns" or "resumereturns" when ids.Count == 0 && office.Returns is { } arrivals:
					office = office with { Returns = arrivals with { Paused = action == "suspendreturns" } };
					break;
				case "officers" when appointments:
					office = office with { OfficerAppointmentIds = values };
					break;
				case "judges" when appointments:
					office = office with { JudgeAppointmentIds = values };
					break;
				case "registrars" when appointments:
					office = office with { RegistrarAppointmentIds = values };
					break;
				case "excluded" when unique && ids.All(i => world.Rooms.Get(i)?.Zone == desk.Zone && i != desk.Id):
					office = office with { NoEntryRoomIds = values };
					break;
				case "bearers" when ids.Count == 4 && ids[0] != ids[1] &&
					ids.Take(2).All(i => world.NPCs.Get(i) is { IsPlayerCharacter: false } &&
						!registry.All<MortuaryOffice>(MortuaryService.OfficeKind).Any(o => o.ZoneId != id && o.BearerIds.Contains(i))) &&
					world.Items.Get(ids[2])?.GetItemType<IDragAid>() is { MaximumUsers: >= 2 } &&
					ids[2] != ids[3] && world.Items.Get(ids[3]) is not null:
					office = office with { BearerIds = values[..2], LitterId = ids[2], ShovelId = ids[3] };
					break;
				case "funeral" when ids.Count == 4 &&
					BurialService.Ground(world, ids[0]) is { PublicAccess: true } ground && ground.ZoneId == id &&
					world.Rooms.Get(ids[0])?.Zone == desk.Zone &&
					world.Crafts.Get(ids[1])?.Products.OfType<GraveStateProduct>().Any(x => x.Operation == GraveWorkOperation.Dig) == true &&
					world.Crafts.Get(ids[2])?.Products.OfType<GraveStateProduct>().Any(x => x.Operation == GraveWorkOperation.Fill) == true &&
					world.ItemProtos.Get(ids[3]) is not null:
					office = office with { CommonRoomId = ids[0], DigCraftId = ids[1], FillCraftId = ids[2], ShroudPrototypeId = ids[3] };
					break;
				case "times" when ids.Count == 3 && ids[0] <= 86400 && ids[1] is >= 1 and <= 365 && ids[2] is >= 1 and <= 128:
					office = office with { VolunteerSeconds = (int)ids[0], BurialDays = (int)ids[1], MaximumDistance = (int)ids[2] };
					break;
				case "pause" when ids.Count == 0:
					office = office with { BearerIds = [] };
					break;
				default:
					actor.Send(MortuaryPolicyHelp.SubstituteANSIColour());
					return;
			}
		}

		registry.Put(zone.Id, MortuaryService.OfficeKind, key, office);
		actor.Send($"The mortuary policy for {zone.Name.ColourName()} has been saved.");
	}
}
