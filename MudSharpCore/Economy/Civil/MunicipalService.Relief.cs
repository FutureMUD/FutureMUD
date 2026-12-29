#nullable enable
using System.Globalization;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Events;
using MudSharp.FutureProg.Variables;
using MudSharp.NPC;
using MudSharp.NPC.Templates;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public Dictionary<string, MunicipalRelief> Successors { get; init; } = [];
	public Dictionary<string, string[]> Substitutes { get; init; } = [];
}

internal sealed record MunicipalRelief(long Template, long Clan, long Rank, long[] Appointments, string[] Sponsors,
	long Liege = 0, string DutyVariable = "", long[]? Hooks = null);
internal sealed record MunicipalVacancy(long Zone, string Post, long Predecessor, long Due, long[] Offices,
	string State = "Vacant", long Successor = 0, long Witness = 0);

internal static partial class MunicipalService
{
	private const string VacancyKind = "MunicipalVacancy";

	private static void SaveVacancy(IFuturemud world, MunicipalVacancy entry) =>
		CivilRegistry.For(world).Put(entry.Zone, VacancyKind, entry.Predecessor.ToString(CultureInfo.InvariantCulture), entry);

	internal static void OnMunicipalDeath(ICharacter character)
	{
		var world = character.Gameworld;
		if (!character.IsPrimaryInstance || !CivilRegistry.For(world).HasRecords(CharterKind)) return;
		var id = character.Id;
		OnCouncilDeath(world, id);
		foreach (var office in Offices(world))
		{
			// A faulty cabinet must not interrupt probate or lose the vacancy.
			RunService(world, office, (game, district) => AuditKeys(game, district, id));
			var key = office.StaffIds.FirstOrDefault(x => x.Value == id).Key;
			if (key is null) continue;
			var clans = new[] { office.CivicClanId, office.LordshipClanId, office.CourtClanId };
			var memberships = character.ClanMemberships.Where(x => !x.IsArchivedMembership && clans.Contains(x.Clan.Id)).ToList();
			var seats = memberships.SelectMany(x => x.Appointments).Select(x => x.Id).ToArray();
			var posted = office.Successors.ContainsKey(key);
			SaveVacancy(world, new MunicipalVacancy(office.ZoneId, key, id, Seconds(world, office) + 60, seats,
				posted ? "Vacant" : "Reserved"));
			Notice(world, office, posted ? "An officer has died. The duty register has opened a vacancy." :
				"A reserved office has fallen vacant. Ordinary warrants remain in force.");

			foreach (var member in memberships)
			{
				foreach (var election in member.Clan.Appointments.SelectMany(x => x.Elections)
					         .Where(x => !x.IsFinalised && x.Nominees.Contains(member)).ToList())
					election.WithdrawNomination(member);
				member.Clan.RemoveMembership(member);
			}
		}
	}

	private static void ReliefPulse(IFuturemud world, Municipality office)
	{
		AuditKeys(world, office);
		var now = Seconds(world, office);
		var jobs = CivilRegistry.For(world).All<MunicipalVacancy>(VacancyKind);
		foreach (var job in jobs.Where(x => x.Zone == office.ZoneId && x.Due <= now &&
			         x.State is "Vacant" or "Selected" or "Preparing"))
		{
			if (!office.Successors.TryGetValue(job.Post, out var warrant)) continue;
			if (office.StaffIds.GetValueOrDefault(job.Post) == job.Successor && job.Successor > 0)
			{
				SaveVacancy(world, job with { State = "Confirmed" });
				continue;
			}
			if (office.StaffIds.GetValueOrDefault(job.Post) != job.Predecessor) continue;
			var witness = warrant.Sponsors.Select(key => AtPost(world, office, key)).FirstOrDefault(x => x is not null);
			if (witness is null && warrant.Sponsors.Length != 0) continue;
			CommissionRelief(world, office, job, warrant, witness?.Id ?? 0);
			break; // a commission can replace the charter. Read its new roll on the next pulse.
		}
	}

	private static void CommissionRelief(IFuturemud world, Municipality office, MunicipalVacancy job,
		MunicipalRelief rule, long sponsor)
	{
		var room = world.Rooms.Get(office.Stations[job.Post]);
		if (room is null || world.NpcTemplates.Get(rule.Template) is not VariableNPCTemplate template) return;
		var marker = $"Duty relief {job.Zone}/{job.Predecessor}";
		ICharacter? npc = job.Successor != 0 ? world.NPCs.Get(job.Successor) :
			world.NPCs.FirstOrDefault(x => x.LongTermPlan == marker);
		if (npc is null)
		{
			// An interrupted selection is kept for review rather than spawning a second person.
			if (job.State != "Vacant" || job.Successor != 0) return;
			job = job with { State = "Preparing", Witness = sponsor };
			SaveVacancy(world, job);
			var fresh = new MudSharp.NPC.NPC(world, template.GetCharacterTemplate(room), template) { LongTermPlan = marker };
			fresh.MoveTo(CharacterInstanceService.CreateDefaultSpawnLocation(room, RoomLayer.GroundLevel), noSave: true);
			world.Add(fresh, true);
			var failures = template.ApplyTemplateLoadAdditions(fresh, false).ToArray();
			if (rule.DutyVariable.Length > 0)
			{
				if (!world.VariableRegister.SetValue(fresh, rule.DutyVariable, new BooleanVariable(true)))
					throw new InvalidOperationException("The relief duty variable was not registered.");
			}
			else template.OnLoadProg?.Execute(fresh);
			foreach (var hook in rule.Hooks ?? [])
				if (fresh.InstallHook(world.Hooks.Get(hook))) fresh.HooksChanged = true;
			room.Login(fresh);
			fresh.HandleEvent(EventType.NPCOnGameLoadFinished, fresh);
			fresh.Changed = true;
			world.SaveManager.Flush();
			npc = fresh;
			if (failures.Length > 0)
			{
				SaveVacancy(world, job with { State = "Review", Successor = fresh.Id });
				throw new InvalidOperationException("The relief appointment requires an equipment review.");
			}
		}
		if (!npc.State.IsAble() || npc.Location != room || npc.IsPlayerCharacter) return;
		if (job.Successor == 0)
		{
			job = job with { State = "Selected", Successor = npc.Id };
			SaveVacancy(world, job);
		}
		if (rule.Clan != 0)
		{
			var clan = world.Clans.Get(rule.Clan);
			if (clan is null || !TryEnroll(world, clan, npc, rule.Rank, out var member, out _) || member is null) return;
			foreach (var id in rule.Appointments.Where(x => job.Offices.Contains(x)))
			{
				var appointment = clan.Appointments.FirstOrDefault(x => x.Id == id);
				if (appointment is null || appointment.IsAppointedByElection) return;
				if (member.Appointments.Contains(appointment)) continue;
				if (rule.Liege != 0)
				{
					var control = clan.ExternalControls.FirstOrDefault(x => x.LiegeClan.Id == rule.Liege &&
						x.VassalClan == clan && x.ControlledAppointment == appointment);
					if (control is null || !clan.FreePosition(appointment, control.LiegeClan)) return;
					if (!control.Appointees.Contains(member)) control.Appointees.Add(member);
					control.Changed = true;
				}
				else if (!clan.FreePosition(appointment)) return;
				member.AppointToPosition(appointment);
				member.Changed = true;
			}
		}

		long[] Rekey(long[] source) => source.Select(x => x == job.Predecessor ? npc.Id : x).ToArray();
		var council = office.Council;
		var revised = office with
		{
			StaffIds = new Dictionary<string, long>(office.StaffIds) { [job.Post] = npc.Id },
			RetainerIds = Rekey(office.RetainerIds),
			Council = council is null ? null : council with
			{
				ContinuingNpcIds = Rekey(council.ContinuingNpcIds),
				RotatingNpcIds = Rekey(council.RotatingNpcIds)
			}
		};
		world.SaveManager.Flush();
		SaveCharter(world, revised);
		SaveVacancy(world, job with { State = "Confirmed", Witness = sponsor });
		Notice(world, revised, $"A successor has been sworn at {room.Name}. The old commission has ended.");
	}
}
