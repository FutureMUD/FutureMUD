#nullable enable
using System.Globalization;
using MudSharp.Community;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Estates;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static void EstatePolicy(ICharacter actor, StringStack ss)
	{
		if (!actor.IsAdministrator())
		{
			actor.OutputHandler.Send("Only administrators can configure probate policies.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Use estate policy <economic-zone> <show|create|human|add|remove|clan|delete> ...");
			return;
		}

		var zoneName = ss.PopSpeech();
		var zone = long.TryParse(zoneName, out var zoneId)
			? actor.Gameworld.EconomicZones.Get(zoneId)
			: actor.Gameworld.EconomicZones.GetByName(zoneName);
		if (zone == null || ss.IsFinished)
		{
			actor.OutputHandler.Send("Specify an existing economic zone and a policy operation.");
			return;
		}

		var registry = CivilRegistry.For(actor.Gameworld);
		var key = zone.Id.ToString(CultureInfo.InvariantCulture);
		var policy = registry.Get<CivilProbateOffice>(zone.Id, "ProbateOffice", key);
		var operation = ss.PopForSwitch();
		if (operation == "create")
		{
			if (policy != null || !zone.EstatesEnabled || !zone.ProbateOfficeRooms.Any() || ss.IsFinished)
			{
				actor.OutputHandler.Send("Enable estates, configure a probate office and specify a human race before creating a policy.");
				return;
			}

			var raceName = ss.PopSpeech();
			var race = long.TryParse(raceName, out var raceId)
				? actor.Gameworld.Races.Get(raceId)
				: actor.Gameworld.Races.GetByName(raceName);
			if (race == null)
			{
				actor.OutputHandler.Send("There is no such race.");
				return;
			}

			policy = new CivilProbateOffice
			{
				ZoneId = zone.Id,
				RoomId = zone.ProbateOfficeRooms.First().Id,
				HumanRaceId = race.Id
			};
		}
		else if (policy == null)
		{
			actor.OutputHandler.Send("That zone has no human probate policy. Use estate policy <zone> create <race>.");
			return;
		}
		else
		{
			switch (operation)
			{
				case "show":
					actor.OutputHandler.Send($"Probate policy for {zone.Name.ColourName()} uses race #{policy.HumanRaceId}, " +
						$"fallback physical zones {policy.FallbackZoneIds.Select(x => $"#{x}").ListToString()}, " +
						$"and fallback clan {(policy.FallbackClanId.HasValue ? $"#{policy.FallbackClanId}" : "the controlling clan")}.");
					return;
				case "human":
					if (ss.IsFinished)
					{
						actor.OutputHandler.Send("Which race should qualify for human probate?");
						return;
					}

					var raceName = ss.PopSpeech();
					var race = long.TryParse(raceName, out var raceId)
						? actor.Gameworld.Races.Get(raceId)
						: actor.Gameworld.Races.GetByName(raceName);
					if (race == null)
					{
						actor.OutputHandler.Send("There is no such race.");
						return;
					}

					policy.HumanRaceId = race.Id;
					break;
				case "add":
				case "remove":
					if (ss.IsFinished)
					{
						actor.OutputHandler.Send("Which physical zone should be changed?");
						return;
					}

					var physicalName = ss.PopSpeech();
					var physical = long.TryParse(physicalName, out var physicalId)
						? actor.Gameworld.Zones.Get(physicalId)
						: actor.Gameworld.Zones.GetByName(physicalName);
					if (physical == null)
					{
						actor.OutputHandler.Send("There is no such physical zone.");
						return;
					}

					if (operation == "add")
					{
						if (registry.All<CivilProbateOffice>("ProbateOffice")
						    .Any(x => x.ZoneId != zone.Id && x.FallbackZoneIds.Contains(physical.Id)))
						{
							actor.OutputHandler.Send("Another probate policy already covers that physical zone.");
							return;
						}

						if (!policy.FallbackZoneIds.Contains(physical.Id))
						{
							policy.FallbackZoneIds.Add(physical.Id);
						}
					}
					else
					{
						policy.FallbackZoneIds.Remove(physical.Id);
					}

					break;
				case "clan":
					if (ss.IsFinished)
					{
						actor.OutputHandler.Send("Specify a clan or none.");
						return;
					}

					var clanName = ss.PopSpeech();
					var clan = clanName.EqualTo("none") ? null : GetClanByIdOrName(actor, clanName);
					if (clan == null && !clanName.EqualTo("none"))
					{
						actor.OutputHandler.Send("There is no such clan.");
						return;
					}

					policy.FallbackClanId = clan?.Id;
					break;
				case "delete":
					if (registry.All<CivilDeathCase>("DeathCase").Where(x => x.ZoneId == zone.Id)
					    .Any(x => actor.Gameworld.Estates.Get(x.EstateId)?.EstateStatus is not
							(EstateStatus.Finalised or EstateStatus.Cancelled)))
					{
						actor.OutputHandler.Send("This zone has outstanding probate cases.");
						return;
					}

					registry.Remove(zone.Id, "ProbateOffice", key);
					actor.OutputHandler.Send("The human probate policy has been removed.");
					return;
				default:
					actor.OutputHandler.Send("Unknown probate policy operation.");
					return;
			}
		}

		registry.Put(zone.Id, "ProbateOffice", key, policy);
		actor.OutputHandler.Send("The human probate policy has been saved.");
	}
}
