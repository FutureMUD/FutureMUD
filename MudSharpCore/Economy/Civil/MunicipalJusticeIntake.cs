#nullable enable
using System;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal sealed record MunicipalJusticeComplaint
{
	public long ZoneId { get; init; }
	public long Number { get; init; }
	public long ReporterId { get; init; }
	public long ReceiverId { get; init; }
	public long FiledAt { get; init; }
	public string FiledDate { get; init; } = "";
	public long? CrimeId { get; init; }
	public string Statement { get; init; } = "";
	public string[] Supplements { get; init; } = [];
	public string State { get; init; } = "Received";
	public long? ReviewedBy { get; init; }
	public string ReviewNote { get; init; } = "";
	public DocumentaryPapers Papers { get; init; } = new();
	public RestitutionOrder? Restitution { get; init; }
}

internal static partial class MunicipalService
{
	private const string JusticeComplaintKind = DocumentaryRegistry.ComplaintKind;

	private static ICharacter? JusticeIntakeReceiver(ICharacter actor, Municipality office)
	{
		var world = actor.Gameworld;
		return new[]
			{
				LocalClerk(actor, office), AtPost(world, office, "CourtNotary"),
				AtPost(world, office, "CourtCopyist"), AtPost(world, office, "Usher")
			}
			.FirstOrDefault(x => x is not null && x.Location == actor.Location &&
				x.RoomLayer == actor.RoomLayer && x.State.IsAble() && x.Combat is null);
	}

	private static MunicipalJusticeComplaint? JusticeComplaint(IFuturemud world, Municipality office, long number) =>
		CivilRegistry.For(world).Get<MunicipalJusticeComplaint>(office.ZoneId, JusticeComplaintKind, JusticeKey(number));

	private static void SaveJusticeComplaint(IFuturemud world, Municipality office, MunicipalJusticeComplaint receipt) =>
		CivilRegistry.For(world).Put(office.ZoneId, JusticeComplaintKind, JusticeKey(receipt.Number), receipt);

	private static bool JusticeWitnessReport(ICharacter actor, Municipality office, long id, out ICrime? crime)
	{
		crime = actor.Gameworld.Crimes.Get(id);
		var identity = JusticeIdentity(actor);
		return crime is not null && crime.LegalAuthority.Id == office.Justice!.AuthorityId &&
		       (!DocumentaryRegistry.Manages(crime.Law) || crime.LegalAuthority.KnownCrimes.Contains(crime)) &&
		       !crime.HasBeenFinalised && crime.CriminalId != identity && crime.CanWitnessRecall(identity);
	}

	private static void DeliverJusticeComplaint(IFuturemud world, Municipality office, MunicipalJusticeComplaint receipt)
	{
		if (receipt.State != "Received") return;
		var clerk = AtPost(world, office, "CourtNotary") ?? AtPost(world, office, "Chief");
		if (clerk is null) return;
		if (receipt.CrimeId is not { } crimeId)
		{
			SaveJusticeComplaint(world, office, receipt with
			{
				State = "NeedsDetails", ReviewedBy = JusticeIdentity(clerk),
				ReviewNote = "The clerk requests an identified incident or further particulars. No charge has been laid."
			});
			return;
		}
		var crime = world.Crimes.Get(crimeId);
		if (crime is null || crime.HasBeenFinalised || crime.LegalAuthority.Id != office.Justice!.AuthorityId ||
		    DocumentaryRegistry.Manages(crime.Law) && !crime.LegalAuthority.KnownCrimes.Contains(crime))
		{
			SaveJusticeComplaint(world, office, receipt with
			{
				State = "NeedsDetails", ReviewedBy = JusticeIdentity(clerk),
				ReviewNote = "The incident is no longer available for referral. No new charge has been laid."
			});
			return;
		}
		var memory = crime.WitnessMemories.FirstOrDefault(x =>
			x.Kind == CrimeWitnessSourceKind.Character && x.SourceId == receipt.ReporterId);
		if (memory is null || !memory.CanRecall(RuntimeClock.UtcNow))
		{
			SaveJusticeComplaint(world, office, receipt with
			{
				State = "NeedsDetails", ReviewedBy = JusticeIdentity(clerk),
				ReviewNote = "The reporter can no longer give a direct account. No new charge has been laid."
			});
			return;
		}
		if (!memory.ReportDelivered)
		{
			var reporter = JusticeActor(world, receipt.ReporterId);
			if (reporter is null) return;
			var identityKnown = reporter.Dubs.Any(x => x.TargetType == "Character" && x.TargetId == crime.CriminalId);
			crime.LegalAuthority.ReportCrime(crime, reporter, identityKnown, 1.0);
			if (!memory.ReportDelivered) return;
		}
		SaveJusticeComplaint(world, office, receipt with
		{
			State = "Referred", ReviewedBy = JusticeIdentity(clerk),
			ReviewNote = "The witness report has been referred to the court. Any charge remains subject to a hearing."
		});
	}

	private static void JusticeIntakePulse(IFuturemud world, Municipality office)
	{
		foreach (var receipt in CivilRegistry.For(world).All<MunicipalJusticeComplaint>(JusticeComplaintKind)
			.Where(x => x.ZoneId == office.ZoneId && x.State == "Received").ToArray())
		{
			try { DeliverJusticeComplaint(world, office, receipt); }
			catch (Exception error)
			{
				MudSharp.Server.ExceptionReporter.WriteFallback(null,
					MudSharp.Server.ExceptionReporter.Format(error, $"Municipal complaint #{receipt.Number}", false));
			}
		}
	}

	private static void JusticeIntakeCommand(ICharacter actor, Municipality office, string action, StringStack args)
	{
		var world = actor.Gameworld;
		var id = JusticeIdentity(actor);
		if (action == "complaints")
		{
			var own = CivilRegistry.For(world).All<MunicipalJusticeComplaint>(JusticeComplaintKind)
				.Where(x => x.ZoneId == office.ZoneId && x.ReporterId == id)
				.OrderByDescending(x => x.Number).Select(x => $"#{x.Number} {x.State}").ToArray();
			actor.OutputHandler.Send(own.Length == 0 ? "You have no court receipts." : "Your court receipts\n" + string.Join("\n", own));
			return;
		}
		if (action == "incidents")
		{
			var incidents = world.Crimes.Where(x => x.LegalAuthority.Id == office.Justice!.AuthorityId &&
				(!DocumentaryRegistry.Manages(x.Law) || x.LegalAuthority.KnownCrimes.Contains(x)) &&
				x.Id > 0 && !x.HasBeenFinalised && x.CriminalId != id && x.CanWitnessRecall(id))
				.OrderByDescending(x => x.RealTimeOfCrime).Select(x => $"#{x.Id} {x.Name}").ToArray();
			actor.OutputHandler.Send(incidents.Length == 0 ? "You recall no incidents to report." :
				"Incidents you recall\n" + string.Join("\n", incidents));
			return;
		}
		if (action == "receipt")
		{
			if (args.IsFinished || !long.TryParse(args.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ||
			    !args.IsFinished || JusticeComplaint(world, office, number) is not { } receipt)
			{
				actor.OutputHandler.Send("Specify a valid receipt number.");
				return;
			}
			var judge = JusticePresent(actor, office.Justice!.CourtRoomId) &&
				(Officer(actor, office.Justice.JudgeAppointmentId) || Officer(actor, office.Justice.SeniorJudgeAppointmentId));
			if (receipt.ReporterId != id && !judge)
			{
				actor.OutputHandler.Send("That receipt is private.");
				return;
			}
			actor.OutputHandler.Send($"Receipt #{receipt.Number}  {receipt.State}\n" +
				(receipt.CrimeId is { } crimeId ? $"Incident #{crimeId}\n" : "") +
				$"Statement: {receipt.Statement}\n" +
				string.Join("\n", receipt.Supplements.Select(x => "Further particulars: " + x)) +
				$"\n{receipt.ReviewNote}");
			return;
		}
		var receiver = JusticeIntakeReceiver(actor, office);
		if (receiver is null)
		{
			actor.OutputHandler.Send("Bring your report to a staffed public counter or court clerk.");
			return;
		}
		if (action == "supplement")
		{
			if (args.IsFinished || !long.TryParse(args.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ||
			    JusticeComplaint(world, office, number) is not { State: "NeedsDetails" } prior || prior.ReporterId != id ||
			    args.IsFinished)
			{
				actor.OutputHandler.Send("Use municipal justice supplement <your receipt> <incident id>|details <text>.");
				return;
			}
			var kind = args.PopSpeech();
			if (kind.Equals("details", StringComparison.OrdinalIgnoreCase))
			{
				var details = args.SafeRemainingArgument.Trim();
				if (string.IsNullOrWhiteSpace(details) || details.Length > 1000 || details.Any(char.IsControl) ||
				    prior.Supplements.Sum(x => x.Length) + details.Length > 2000)
				{
					actor.OutputHandler.Send("Supply further particulars within the receipt's 2000-character limit.");
					return;
				}
				prior = prior with { Supplements = [.. prior.Supplements, details] };
			}
			else
			{
				if (!long.TryParse(kind, NumberStyles.None, CultureInfo.InvariantCulture, out var crimeId) ||
				    !args.IsFinished || !JusticeWitnessReport(actor, office, crimeId, out _))
				{
					actor.OutputHandler.Send("Specify an incident you witnessed and still recall, or use details <text>.");
					return;
				}
				prior = prior with { CrimeId = crimeId };
			}
			SaveJusticeComplaint(world, office, prior with
			{
				State = "Received", ReceiverId = JusticeIdentity(receiver), ReviewedBy = null, ReviewNote = ""
			});
			actor.OutputHandler.Send($"Your receipt #{number} has been supplemented.");
			return;
		}
		long? linked = null;
		if (action == "report")
		{
			if (args.IsFinished || !long.TryParse(args.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var crimeId) ||
			    !JusticeWitnessReport(actor, office, crimeId, out _))
			{
				actor.OutputHandler.Send("Specify an incident you personally witnessed and still recall. See municipal justice incidents.");
				return;
			}
			linked = crimeId;
		}
		var statement = args.SafeRemainingArgument.Trim();
		if (linked is not null && statement.Length == 0) statement = "I witnessed this incident.";
		if (string.IsNullOrWhiteSpace(statement) || statement.Length > 1000 || statement.Any(char.IsControl))
		{
			actor.OutputHandler.Send("Give a statement of up to 1000 characters.");
			return;
		}
		var next = checked(CivilRegistry.For(world).All<MunicipalJusticeComplaint>(JusticeComplaintKind)
			.Where(x => x.ZoneId == office.ZoneId).Select(x => x.Number).DefaultIfEmpty(0).Max() + 1);
		var item = new MunicipalJusticeComplaint
		{
			ZoneId = office.ZoneId, Number = next, ReporterId = id, ReceiverId = JusticeIdentity(receiver),
			FiledAt = Seconds(world, office), FiledDate = Date(world, office).GetDateTimeString(),
			CrimeId = linked, Statement = statement
		};
		SaveJusticeComplaint(world, office, item);
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ give|gives an oral report to $1.", actor, actor, receiver)));
		actor.OutputHandler.Send($"The clerk has issued receipt #{next}. Use municipal justice receipt {next} to read it.");
	}
}
