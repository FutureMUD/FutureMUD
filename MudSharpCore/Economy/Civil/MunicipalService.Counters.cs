#nullable enable
using MudSharp.Accounts;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public Dictionary<string, MunicipalExercise> Exercises { get; init; } = [];
	public Dictionary<string, MunicipalDuty> Duties { get; init; } = [];
}

internal sealed record MunicipalExercise(string Examiner, string[] Questions, string[] Answers);
internal sealed record MunicipalDuty(long AppointmentId, string Clerk, string[] Examples);
internal sealed record MunicipalExam(long CharacterId, string Activity, int Question, long Expires, long RetryAfter);
internal sealed record MunicipalDutyOrder(long ZoneId, long Author, string Office, string Text, string Date,
	long Deadline, string Status = "Submitted", long Recipient = 0, long Number = 0, string Advice = "", long AwaySince = 0)
{
	public MunicipalSignature[] Signatures { get; init; } = [];
}

internal sealed record MunicipalSignature(string Step, long Signer, long At);

internal static partial class MunicipalService
{
	private const string ExamKind = "MunicipalExam";
	private const string DutyKind = "MunicipalDuties";

	internal static void Command(ICharacter actor, StringStack args)
	{
		var office = Offices(actor.Gameworld).FirstOrDefault(x => x.PhysicalZoneId == actor.Location?.Zone.Id);
		if (office is null)
		{
			actor.OutputHandler.Send("There is no municipal office serving this district.");
			return;
		}

		var action = args.PopForSwitch();
		if (actor.IsGuest || !actor.IsPlayerCharacter || actor.State.IsInStatis())
		{
			actor.OutputHandler.Send("The register is for residents and visitors acting in person.");
			return;
		}

		switch (action)
		{
			case "council": CouncilCommand(actor, office, args); return;
			case "justice": JusticeCommand(actor, office, args); return;
			case "finance": FinanceCommand(actor, office, args); return;
			case "watch": WatchCommand(actor, office, args); return;
			case "key": KeyCommand(actor, office, args); return;
			case "work": WorkCommand(actor, office, args); return;
			case "practice": Practice(actor, office, args); return;
			case "duty": DutyCommand(actor, office, args); return;
			case "appointments":
			case "posts": ShowPosts(actor, office, false); return;
			case "read":
			case "notices":
				ShowPosts(actor, office, action == "read", true);
				return;
			case "":
			case "hours":
				actor.OutputHandler.Send(PublicHours(actor, office) + "\n" +
					"Use " + "municipal posts".ColourCommand() + " to find work, " +
					"municipal read".ColourCommand() + " at a staffed counter or " +
					"help municipal".ColourCommand() + " for the register.");
				return;
			default:
				actor.OutputHandler.Send($"Use {"help municipal".ColourCommand()} to see the services of the district.");
				return;
		}
	}

	private static string PublicHours(ICharacter actor, Municipality office)
	{
		var date = Date(actor.Gameworld, office);
		var time = date.ToString(CalendarDisplayMode.Long, TimeDisplayTypes.Short);
		var open = IsOpen(date.Time.Hours, office.Opens, office.Closes);
		return $"{office.PublicName.ColourName()}  {time.ColourValue()}\n{office.Directions}\n" +
		       $"Ordinary business {office.Opens.ToString("00", actor)}.00 to {office.Closes.ToString("00", actor)}.00. " +
		       (open ? "The offices are open." : "The duty desk can receive papers.") +
		       " Reports, custody, bail and release are available at all hours.";
	}

	internal static bool IsOpen(int hour, int start, int end) =>
		start == end || (start < end ? hour >= start && hour < end : hour >= start || hour < end);

	private static ICharacter? LocalClerk(ICharacter actor, Municipality office) =>
		office.PublicClerks.Select(key => AtPost(actor.Gameworld, office, key))
			.FirstOrDefault(x => x is not null && x.Location == actor.Location && x.RoomLayer == actor.RoomLayer);

	private static void ShowPosts(ICharacter actor, Municipality office, bool spoken, bool news = false)
	{
		var clerk = LocalClerk(actor, office);
		if (spoken && clerk is null)
		{
			actor.OutputHandler.Send("Ask for a reading at a staffed public counter. " + office.Directions);
			return;
		}

		if (news && !spoken && !office.BoardRooms.Contains(actor.Location.Id) && clerk is null)
		{
			actor.OutputHandler.Send("Consult the posted notices at a public board or ask a clerk to read them.");
			return;
		}

		var world = actor.Gameworld;
		var text = new StringBuilder();
		if (spoken)
			text.AppendLine($"{clerk!.HowSeen(actor, true)} reads the roll aloud for you.");
		text.AppendLine(PublicHours(actor, office));
		if (office.Council is { } council)
		{
			foreach (var (name, role) in council.Roles.Where(x => x.Value.PcCapacity > 0 && !x.Value.Reserved))
			{
				var clan = world.Clans.Get(role.ClanId);
				if (clan is null) continue;
				var held = clan.Memberships.Count(x => !x.IsArchivedMembership && !office.RetainerIds.Contains(x.MemberId) &&
					x.Appointments.Any(p => p.Id == role.AppointmentId));
				var open = Math.Max(0, role.PcCapacity - held);
				var rate = office.Finance.Rates.FirstOrDefault(x => x.AppointmentId == role.AppointmentId);
				var payment = rate is null ? "Unpaid" : $"{WorkMoney(world, office, rate.MonthlyAmount)} per game month";
				var availability = role.RequiresCouncilVote
					? $"Requires {council.ExtraordinaryThreshold.ToString("N0", actor)} votes and the chair’s commission."
					: $"{open.ToString("N0", actor)} open.";
				text.AppendLine($"{name.ColourName()}  {payment}.  {availability}");
				foreach (var (activity, days) in new[] { (role.Qualification, role.RequiredDays),
					(role.AdditionalQualification, role.AdditionalDays) })
				{
					if (days <= 0 || string.IsNullOrWhiteSpace(activity)) continue;
					var count = ActivityDays(world, office, CharacterInstanceIdentityComparer.IdentityId(actor), activity);
					var place = office.Exercises.TryGetValue(activity, out var exercise)
						? world.Rooms.Get(office.Stations.GetValueOrDefault(exercise.Examiner))?.Name
						: null;
					var task = place is null ? "Complete a public delivery" : $"Practise {activity.ColourName()} at {place}";
					text.AppendLine($"  {task}. Recorded days {count.ToString("N0", actor)}/{days.ToString("N0", actor)}.");
				}
			}

			text.AppendLine($"Use {"municipal practice <trade>".ColourCommand()} for directions, then " +
				$"{"municipal council apply <office>".ColourCommand()} at the public desk. " +
				$"For a seat, bring a sponsor or serve on {council.SeatServiceDays.ToString("N0", actor)} separate game days and apply as a citizen.");
			text.AppendLine($"A commission brings membership and can change citizenship and public influence. " +
				"One commission and one compatible seat per player. A judge cannot also hold the chair.");
			if (office.Finance.Enabled)
			{
				text.AppendLine($"Stipends accrue for commissioned service. Payday is day {office.Finance.PayDay.ToString("N0", actor)} " +
					$"at {office.Finance.PayHour.ToString("00", actor)}.00. A funded term lasts up to " +
					$"{office.Finance.ReserveMonths.ToString("N0", actor)} game months. " +
					$"Collect earned pay with {"municipal finance claim".ColourCommand()} even after your term.");
			}
		}

		text.AppendLine($"Try {"municipal work".ColourCommand()} for an errand. " +
			$"{"municipal duty".ColourCommand()} lists an officer’s other business.");
		if (news)
		{
			foreach (var entry in ReadNotices(world, office).Items.TakeLast(10).Reverse())
				text.AppendLine($"{entry.Date.ColourValue()}  {entry.Message}");
		}

		actor.OutputHandler.Send(text.ToString());
	}

	private static void Practice(ICharacter actor, Municipality office, StringStack args)
	{
		var name = args.PopForSwitch();
		if (name == "delivery" && !office.Exercises.ContainsKey(name))
		{
			actor.OutputHandler.Send("Complete a signed public delivery. At the petition desk use " +
				"municipal work take".ColourCommand() + " or " + "municipal work take volunteer".ColourCommand() + ".");
			return;
		}
		if (!office.Exercises.TryGetValue(name, out var practice) || practice.Questions.Length == 0 ||
		    practice.Questions.Length != practice.Answers.Length)
		{
			actor.OutputHandler.Send($"Choose a practical exercise with {"municipal practice <trade>".ColourCommand()}. " +
				office.Exercises.Keys.Select(x => x.ColourName()).ListToString());
			return;
		}

		var world = actor.Gameworld;
		var examiner = AtPost(world, office, practice.Examiner);
		if (examiner is null || examiner.Location != actor.Location || examiner.RoomLayer != actor.RoomLayer)
		{
			var station = world.Rooms.Get(office.Stations.GetValueOrDefault(practice.Examiner));
			actor.OutputHandler.Send($"Take the {name.ColourName()} exercise at {station?.Name ?? "the public desk"} with the examiner on duty.");
			return;
		}

		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var key = id.ToString(System.Globalization.CultureInfo.InvariantCulture);
		var time = Seconds(world, office);
		var registry = CivilRegistry.For(world);
		var prior = registry.Get<MunicipalExam>(office.ZoneId, ExamKind, key);
		var day = Date(world, office).Date.GetRoundtripString();
		if (RecordFor(world, office, id)?.Activities.GetValueOrDefault(name)?.Contains(day) == true)
		{
			actor.OutputHandler.Send("You already passed that exercise today. Come back on another day.");
			return;
		}

		if (prior?.RetryAfter > time)
		{
			actor.OutputHandler.Send("The examiner asks you to wait a minute before trying again.");
			return;
		}

		var answer = args.SafeRemainingArgument.Trim();
		if (prior is null || prior.Activity != name || prior.Expires <= time || prior.Question >= practice.Questions.Length)
		{
			var index = ActivityDays(world, office, id, name) % practice.Questions.Length;
			prior = new MunicipalExam(id, name, index, time + 300, 0);
			registry.Put(office.ZoneId, ExamKind, key, prior);
			answer = "";
		}

		if (answer.Length == 0)
		{
			actor.OutputHandler.Send($"{examiner.HowSeen(actor, true)} asks you to consider a practical case.\n" +
				practice.Questions[prior.Question] + "\n" + $"Reply with {$"municipal practice {name} <answer>".ColourCommand()}.");
			return;
		}

		if (!answer.EqualTo(practice.Answers[prior.Question]))
		{
			registry.Put(office.ZoneId, ExamKind, key, prior with { RetryAfter = time + 60 });
			actor.OutputHandler.Send("The examiner asks you to reconsider the case. Try again in one minute.");
			return;
		}

		Credit(actor, office, name, true);
		registry.Remove(office.ZoneId, ExamKind, key);
		actor.OutputHandler.Send($"The examiner records your successful {name.ColourName()} exercise for today.");
	}
}
