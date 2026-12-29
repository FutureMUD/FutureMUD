#nullable enable
using System;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	internal const string JusticeHelp = @"Court business at the municipal bench

#3municipal justice incidents#0 lists incidents you still recall.
#3municipal justice report <incident id> [statement]#0 gives a witnessed report to a staffed clerk.
#3municipal justice complaint <statement>#0 gives an ordinary oral complaint to a staffed clerk.
#3municipal justice complaints#0 and #3municipal justice receipt <number>#0 show your receipts.
#3municipal justice supplement <receipt> <incident id>#0 links a request for details to a witnessed incident.
#3municipal justice supplement <receipt> details <text>#0 adds further particulars.
#3municipal justice attach <receipt> <source> <record>#0 and #3municipal justice charge <receipt> <exhibit> <person> <law> <grounds>#0 handle documentary matters. See #3help casefile#0.

#3municipal justice docket [crime id]#0 lists cases or shows a case you may inspect.
#3municipal justice answer <crime id> admit|acknowledge|dispute#0 records your own answer.
#3municipal justice testify <crime id> support|dispute <statement>#0 files a witness statement.
#3municipal justice claim <crime id>#0 reserves a case for a qualified judge in court.
#3municipal justice reasons <crime id> <reason>#0 records the judge's grounds.
#3municipal justice release <crime id>#0 returns an uncompleted claim to the desk.
#3municipal justice appeal <crime id> <reason>#0 requests review of a provisional finding.
#3municipal justice review <crime id> affirm|reverse <reason>#0 records an independent review.
#3municipal justice signoria <crime id> approve <reason>#0 records the required signorial review.
#3municipal justice offer|accept|withdraw <crime id> defend|present#0 arranges a willing party's representation in court.
#3municipal justice recuse <crime id> self|<judge id> <reason>#0 records a conflict. A court notary may record another judge's conflict.

A judge uses the usual convict and acquit commands after claiming the case and recording reasons.
Findings remain provisional during the appeal period. Custody is reviewed separately.";

	private static ICrime? JusticeCrime(IFuturemud world, Municipality office, long id)
	{
		var crime = world.Crimes.Get(id);
		return crime is not null && crime.LegalAuthority.Id == office.Justice!.AuthorityId &&
		       crime.IsKnownCrime && crime.CriminalIdentityIsKnown ? crime : null;
	}

	private static MunicipalJusticeCase? OpenJustice(IFuturemud world, Municipality office, ICrime crime,
		bool forRelease = false)
	{
		if (crime.Id <= 0 || crime.HasBeenFinalised || !crime.IsKnownCrime ||
		    !forRelease && !crime.CriminalIdentityIsKnown) return null;
		var existing = JusticeCase(world, office, crime.Id);
		if (existing is not null) return existing;
		var item = new MunicipalJusticeCase
		{
			ZoneId = office.ZoneId, CrimeId = crime.Id, CriminalId = crime.CriminalId,
			OpenedAt = Seconds(world, office), OpenedDate = Date(world, office).GetDateTimeString(),
			History = ["Entered on the court docket"]
		};
		SaveJusticeCase(world, office, item);
		return item;
	}

	private static bool JusticeDesk(Municipality office, ICharacter actor) =>
		actor.Location?.Id == office.Justice!.CourtRoomId ||
		actor.Location?.Id == office.Justice.IntakeRoomId ||
		office.Justice.RemandRoomIds.Contains(actor.Location?.Id ?? 0);

	private static bool JusticeJudgeAtDesk(IFuturemud world, Municipality office, ICharacter actor, ICrime crime,
		MunicipalJusticeCase item, out ICharacter? defendant)
	{
		defendant = JusticeDefendant(world, office, crime.CriminalId);
		return defendant is not null && JusticePresent(actor, office.Justice!.CourtRoomId) &&
		       JusticeQualified(world, office, actor, crime, defendant, false) &&
		       item.ClaimantId == JusticeIdentity(actor) &&
		       !MunicipalJusticeRules.IsDeadline(Seconds(world, office), item.ClaimUntil, 0);
	}

	internal static void JusticeCommand(ICharacter actor, Municipality office, StringStack args)
	{
		var policy = office.Justice;
		if (policy is not { Valid: true }) { actor.OutputHandler.Send("This court has no active docket."); return; }
		var world = actor.Gameworld;
		var action = args.IsFinished ? "docket" : args.PopSpeech().ToLowerInvariant();
		if (action is "attach" or "charge" or "challenge" or "order" or "settle" or "decline" or "refer" or "restitution")
		{
			MudSharp.Commands.Modules.EconomyModule.ProcessCasefile(actor, action, args, office.ZoneId);
			return;
		}
		if (action is "incidents" or "report" or "complaint" or "complaints" or "receipt" or "supplement")
		{
			JusticeIntakeCommand(actor, office, action, args);
			return;
		}
		if (action == "docket" && args.IsFinished)
		{
			var id = JusticeIdentity(actor);
			var canSee = Officer(actor, policy.JudgeAppointmentId) || Officer(actor, policy.SeniorJudgeAppointmentId);
			var entries = CivilRegistry.For(world).All<MunicipalJusticeCase>(JusticeCaseKind)
				.Where(x => x.ZoneId == office.ZoneId && (canSee || x.CriminalId == id ||
					x.DefenceRepresentativeId == id || x.PresentationRepresentativeId == id) &&
				            x.State is not ("Final" or "Closed"))
				.OrderBy(x => x.OpenedAt).Select(x => $"#{x.CrimeId} {x.State}").ToArray();
			actor.OutputHandler.Send(entries.Length == 0 ? "No cases are visible to you." : "Court docket\n" + string.Join("\n", entries));
			return;
		}

		if (args.IsFinished || !long.TryParse(args.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var crimeId) ||
		    JusticeCrime(world, office, crimeId) is not { } crime)
		{
			actor.OutputHandler.Send("Use municipal justice docket or specify a known crime ID. See help municipal.");
			return;
		}
		var actorId = JusticeIdentity(actor);
		var party = actorId == crime.CriminalId || actorId == crime.VictimId || actorId == crime.AccuserId;
		var judge = Officer(actor, policy.JudgeAppointmentId) || Officer(actor, policy.SeniorJudgeAppointmentId);
		var witness = crime.WitnessMemories.Any(x => x.Kind == CrimeWitnessSourceKind.Character && x.SourceId == actorId);
		if (!(action switch
		    {
			    "docket" => party || judge || DocumentaryRepresentative(actor, crime),
			    "appeal" => party || judge,
			    "answer" => actorId == crime.CriminalId,
			    "testify" => witness,
			    "claim" or "reasons" or "release" or "review" => judge,
			    "recuse" => judge || JusticeIdentityOrZero(AtPost(world, office, "CourtNotary")) == actorId,
			    "offer" or "accept" or "withdraw" => JusticePresent(actor, policy.CourtRoomId),
			    "signoria" => policy.RegentAppointmentId > 0 && Officer(actor, policy.RegentAppointmentId),
			    _ => false
		    }))
		{
			actor.OutputHandler.Send("You cannot perform that action for this case.");
			return;
		}
		var item = OpenJustice(world, office, crime) ?? JusticeCase(world, office, crimeId);
		if (item is null) { actor.OutputHandler.Send("There is no open court record for that charge."); return; }
		switch (action)
		{
			case "docket":
			{
				var allowed = actorId == crime.CriminalId || actorId == crime.VictimId || actorId == crime.AccuserId ||
				              item.DefenceRepresentativeId == actorId || item.PresentationRepresentativeId == actorId ||
				              Officer(actor, policy.JudgeAppointmentId) || Officer(actor, policy.SeniorJudgeAppointmentId);
				if (!allowed || !JusticeDesk(office, actor)) break;
				actor.OutputHandler.Send($"Case #{crime.Id} {crime.Name} {item.State}\n" +
					$"Answer {item.Answer ?? "not filed"}\n" +
					(DocumentaryRegistry.Charge(crime) is { } linked ? $"See CASEFILE SHOW {linked.Receipt} for documents.\n" : "") +
					string.Join("\n", item.Testimony.Select(x => $"Witness #{x.WitnessId} {(x.Supports ? "supports" : "disputes")} the charge: {x.Statement}")) +
					"\n" + string.Join("\n", item.History));
				return;
			}
			case "answer":
			{
				var answer = args.IsFinished ? "" : args.PopSpeech().ToLowerInvariant();
				if (actorId != crime.CriminalId || !JusticeDesk(office, actor) ||
				    item.State is not ("Open" or "Claimed") || answer is not ("admit" or "acknowledge" or "dispute") ||
				    !args.IsFinished) break;
				item = AppendJustice(item with { Answer = answer }, $"Defendant #{actorId} answered {answer}");
				SaveJusticeCase(world, office, item);
				actor.OutputHandler.Send("Your answer has been entered in the docket.");
				return;
			}
			case "testify":
			{
				var stance = args.IsFinished ? "" : args.PopSpeech().ToLowerInvariant();
				var statement = args.SafeRemainingArgument;
				var memory = crime.WitnessMemories.FirstOrDefault(x => x.Kind == CrimeWitnessSourceKind.Character &&
					x.SourceId == actorId);
				if (!JusticeDesk(office, actor) || item.State is not ("Open" or "Claimed") ||
				    stance is not ("support" or "dispute") || string.IsNullOrWhiteSpace(statement) || statement.Length > 1000 ||
				    item.Testimony.Length >= 16 || stance == "support" && memory?.IdentityKnown != true ||
				    !MunicipalJusticeRules.CanWitness(actorId, crime.CriminalId, memory is not null,
					    memory?.CanRecall(RuntimeClock.UtcNow) == true, item.Testimony.Any(x => x.WitnessId == actorId)))
					break;
				item = AppendJustice(item with
				{
					Testimony = [.. item.Testimony, new MunicipalJusticeTestimony(actorId, stance == "support", statement,
						Seconds(world, office))]
				}, $"Witness #{actorId} filed {stance} testimony");
				SaveJusticeCase(world, office, item);
				actor.OutputHandler.Send("Your statement has been entered in the docket.");
				return;
			}
			case "claim":
			{
				var defendant = JusticeDefendant(world, office, crime.CriminalId);
				var now = Seconds(world, office);
				var claimed = item.State == "Claimed" && item.ClaimUntil > now;
				if (DocumentaryRegistry.ManualOnly(crime) && !DocumentaryRegistry.HumanJudge(actor)) break;
				var qualified = defendant is not null && JusticeQualified(world, office, actor, crime, defendant, false);
				if (!MunicipalJusticeRules.CanClaim(item.State is "Open" or "Claimed", qualified, false,
					    JusticePresent(actor, policy.CourtRoomId) && defendant is not null, false, claimed)) break;
				var authority = world.LegalAuthorities.Get(policy.AuthorityId);
				if (authority is null || defendant is null || !JusticeEscort(world, office, defendant, authority)) break;
				item = AppendJustice(item with { State = "Claimed", ClaimantId = actorId, ClaimUntil = checked(now + policy.ClaimSeconds),
					OfferedTo = actorId, OfferUntil = 0, DisconnectedAt = null,
					Reasons = null, Restitution = null }, $"Judge #{actorId} claimed the hearing");
				SaveJusticeCase(world, office, item);
				actor.OutputHandler.Send("The case is yours for this sitting. Record reasons before using convict or acquit.");
				return;
			}
			case "reasons":
			{
				var reason = args.SafeRemainingArgument;
				if (string.IsNullOrWhiteSpace(reason) || reason.Length > 1000 || item.State != "Claimed" ||
				    !JusticeJudgeAtDesk(world, office, actor, crime, item, out var defendant) ||
				    defendant is null || !JusticePresent(defendant, policy.CourtRoomId)) break;
				SaveJusticeCase(world, office, AppendJustice(item with { Reasons = reason,
					ClaimUntil = checked(Seconds(world, office) + policy.ClaimSeconds) }, $"Judge #{actorId} recorded reasons"));
				actor.OutputHandler.Send("Your reasons have been recorded.");
				return;
			}
			case "release":
				if (item.State != "Claimed" || item.ClaimantId != actorId) break;
				SaveJusticeCase(world, office, AppendJustice(item with { State = "Open", ClaimantId = null, ClaimUntil = 0,
					Reasons = null }, $"Judge #{actorId} relinquished the hearing"));
				actor.OutputHandler.Send("The case has been returned to the desk.");
				return;
			case "appeal":
			{
				var reason = args.SafeRemainingArgument;
				if (item.State != "Provisional" || JusticeDatePassed(world, office, item.VerdictDate) ||
				    actorId != crime.CriminalId && actorId != crime.VictimId && actorId != crime.AccuserId ||
				    !JusticeDesk(office, actor) || string.IsNullOrWhiteSpace(reason) || reason.Length > 1000) break;
				SaveJusticeCase(world, office, AppendJustice(item with { State = "Appealed", AppellantId = actorId,
					AppealReason = reason, ReviewDate = JusticeDateAfter(world, office, policy.AppealDays),
					ReviewNpcAfter = checked(Seconds(world, office) + policy.ClaimSeconds) },
					$"Review requested by #{actorId}"));
				actor.OutputHandler.Send("The finding and related property orders are stayed for review.");
				return;
			}
			case "review":
			{
				var decision = args.IsFinished ? "" : args.PopSpeech().ToLowerInvariant();
				var reason = args.SafeRemainingArgument;
				var defendant = JusticeDefendant(world, office, crime.CriminalId) ?? crime.Criminal;
				if (item.State != "Appealed" || JusticeDatePassed(world, office, item.ReviewDate) ||
				    DocumentaryRegistry.ManualOnly(crime) && !DocumentaryRegistry.HumanJudge(actor) ||
				    item.JudgeId == actorId || defendant is null ||
				    item.PresenterId == actorId || item.AdvocateId == actorId ||
				    !JusticePresent(actor, policy.CourtRoomId) || !JusticeQualified(world, office, actor, crime, defendant, false) ||
				    decision is not ("affirm" or "reverse") || string.IsNullOrWhiteSpace(reason) || reason.Length > 1000) break;
				SaveJusticeCase(world, office, AppendJustice(item with { State = "ReviewReady", ReviewerId = actorId,
					Guilty = decision == "affirm" ? item.Guilty : false,
					Sentence = decision == "affirm" ? item.Sentence : null, Reasons = reason },
					$"Judge #{actorId} decided to {decision} the finding"));
				actor.OutputHandler.Send("The review decision has been entered.");
				return;
			}
			case "offer":
			case "accept":
			case "withdraw":
			{
				var side = args.IsFinished ? "" : args.PopSpeech().ToLowerInvariant();
				if (!args.IsFinished || side is not ("defend" or "present") ||
				    !JusticePresent(actor, policy.CourtRoomId) || item.State is not ("Open" or "Claimed")) break;
				var defence = side == "defend";
				if (!defence && (JusticeDefendant(world, office, crime.CriminalId) is not { } defendant ||
				    JusticeProtected(world, office, crime, defendant))) break;
				var offer = defence ? item.DefenceOfferId : item.PresentationOfferId;
				var until = defence ? item.DefenceOfferUntil : item.PresentationOfferUntil;
				var accepted = defence ? item.DefenceRepresentativeId : item.PresentationRepresentativeId;
				var partyForSide = defence ? actorId == crime.CriminalId :
					actorId == crime.VictimId || actorId == crime.AccuserId;
				var now = Seconds(world, office);
				if (action == "offer")
				{
					if (!JusticeCanRepresent(world, office, actor, crime, item) || accepted is not null ||
					    offer is not null && until > now && offer != actorId) break;
					var expiry = checked(now + policy.ClaimSeconds);
					item = defence ? item with { DefenceOfferId = actorId, DefenceOfferUntil = expiry } :
						item with { PresentationOfferId = actorId, PresentationOfferUntil = expiry };
				}
				else if (action == "accept")
				{
					if (!partyForSide || offer is null || until <= now || accepted is not null ||
					    JusticeActor(world, offer.Value) is not { } candidate ||
					    !JusticeCanRepresent(world, office, candidate, crime, item)) break;
					item = defence ? item with { DefenceRepresentativeId = offer, DefenceOfferId = null } :
						item with { PresentationRepresentativeId = offer, PresentationOfferId = null };
				}
				else
				{
					if (!partyForSide && accepted != actorId && offer != actorId) break;
					item = defence ? item with { DefenceRepresentativeId = null, DefenceOfferId = null, DefenceOfferUntil = 0 } :
						item with { PresentationRepresentativeId = null, PresentationOfferId = null, PresentationOfferUntil = 0 };
				}
				SaveJusticeCase(world, office, AppendJustice(item, $"Representation {action} for {side} by #{actorId}"));
				actor.OutputHandler.Send("The representation record has been updated.");
				return;
			}
			case "recuse":
			{
				var subject = args.IsFinished ? "" : args.PopSpeech();
				var reason = args.SafeRemainingArgument;
				var subjectId = subject.Equals("self", StringComparison.OrdinalIgnoreCase) ? actorId :
					long.TryParse(subject.TrimStart('#'), NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
				var subjectActor = JusticeActor(world, subjectId);
				var notaryId = JusticeIdentityOrZero(AtPost(world, office, "CourtNotary"));
				var reserveId = JusticeIdentityOrZero(AtPost(world, office, "ReserveJudge"));
				if (item.State is not ("Open" or "Claimed") || subjectActor is null ||
				    subjectId != actorId && actorId != notaryId ||
				    subjectId != reserveId && !Officer(subjectActor, policy.JudgeAppointmentId) &&
				        !Officer(subjectActor, policy.SeniorJudgeAppointmentId) ||
				    string.IsNullOrWhiteSpace(reason) || reason.Length > 1000 ||
				    item.Recusals.Any(x => x.OfficerId == subjectId)) break;
				item = item with { Recusals = [.. item.Recusals, new MunicipalJusticeRecusal(subjectId, actorId, reason)] };
				if (item.ClaimantId == subjectId)
					item = item with { State = "Open", ClaimantId = null, ClaimUntil = 0, Reasons = null };
				SaveJusticeCase(world, office, AppendJustice(item, $"Recusal of #{subjectId} recorded by #{actorId}: {reason}"));
				actor.OutputHandler.Send("The conflict has been recorded for this case.");
				return;
			}
			case "signoria":
			{
				var decision = args.IsFinished ? "" : args.PopSpeech().ToLowerInvariant();
				var reason = args.SafeRemainingArgument;
				if (policy.RegentAppointmentId <= 0 || !Officer(actor, policy.RegentAppointmentId) ||
				    !JusticeNeedsSignorial(policy, crime) || JusticeConflict(actor, crime, item) ||
				    !(JusticePresent(actor, policy.CourtRoomId) || office.CouncilRoomIds.Contains(actor.Location?.Id ?? 0)) ||
				    decision != "approve" || string.IsNullOrWhiteSpace(reason) || reason.Length > 1000 ||
				    item.State is not ("Open" or "Claimed")) break;
				SaveJusticeCase(world, office, AppendJustice(item with { SignorialReviewerId = actorId,
					SignorialReason = reason }, $"Signoria review recorded by #{actorId}"));
				actor.OutputHandler.Send("The signorial review has been recorded.");
				return;
			}
		}
		actor.OutputHandler.Send("You cannot perform that action for this case. See help municipal.");
	}
}
